using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Moq;
using Moq.Protected;
using Xunit;
using AuraWellness.Models;
using AuraWellness.Services;

namespace AuraWellness.Tests.Services
{
    public class GeminiServiceTests
    {
        [Fact]
        public async Task ProcessDailyLogAsync_WithValidInput_ReturnsCorrectlyParsedDailyLog()
        {
            // ==========================================
            // ARRANGE (Preparación)
            // ==========================================
            var userInput = "Hoy comí ensalada (350 kcal), corrí 30 minutos a intensidad alta y tomé 1000ml de agua. Dormí 7.5 horas de buena calidad.";
            
            // 1. Simular la respuesta interna que devolvería la API de Gemini estructurada en JSON
            var innerJsonLog = @"
            {
                ""diet"": {
                    ""meals"": [
                        { ""name"": ""Ensalada"", ""calories"": 350, ""type"": ""healthy"", ""time"": ""almuerzo"" }
                    ],
                    ""summary"": {
                        ""totalCalories"": 350,
                        ""healthyCount"": 1,
                        ""cheatCount"": 0
                    }
                },
                ""exercise"": {
                    ""workouts"": [
                        { ""name"": ""Correr"", ""durationMinutes"": 30, ""intensity"": ""high"" }
                    ],
                    ""summary"": {
                        ""totalDuration"": 30,
                        ""sessionsCount"": 1
                    }
                },
                ""hydration"": {
                    ""totalMl"": 1000
                },
                ""sleep"": {
                    ""hours"": 7.5,
                    ""quality"": ""good""
                },
                ""stress"": {
                    ""level"": 2,
                    ""notes"": ""Bajo estrés durante el día""
                },
                ""empatheticResponse"": ""¡Increíble trabajo hoy! Has comido saludable y completado tu ejercicio con alta intensidad. Sigue hidratándote bien.""
            }";

            // 2. Simular el envoltorio (Envelope) de respuesta oficial de Google Gemini API
            var geminiResponseEnvelope = new
            {
                candidates = new[]
                {
                    new
                    {
                        content = new
                        {
                            parts = new[]
                            {
                                new { text = innerJsonLog }
                            }
                        }
                    }
                }
            };

            var serializedEnvelope = JsonSerializer.Serialize(geminiResponseEnvelope);

            // 3. Crear el mock de HttpMessageHandler (única forma correcta de mockear HttpClient en .NET)
            var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(serializedEnvelope, Encoding.UTF8, "application/json")
                })
                .Verifiable();

            // 4. Instanciar HttpClient inyectándole el handler mockeado
            var httpClient = new HttpClient(handlerMock.Object);

            // 5. Mockear IConfiguration para suministrar una API Key simulada
            var configMock = new Mock<IConfiguration>();
            configMock.Setup(c => c["Gemini:ApiKey"]).Returns("MOCK_GEMINI_API_KEY");

            // 6. Instanciar el servicio bajo prueba (System Under Test - SUT)
            var service = new GeminiService(httpClient, configMock.Object);

            // ==========================================
            // ACT (Ejecución)
            // ==========================================
            var result = await service.ProcessDailyLogAsync(userInput);

            // ==========================================
            // ASSERT (Verificación)
            // ==========================================
            Assert.NotNull(result);
            
            // Validar que se asigna el input crudo original
            Assert.Equal(userInput, result.RawInput);
            
            // Validar sección de Hidratación
            Assert.Equal(1000, result.Hydration.TotalMl);
            
            // Validar sección de Dieta
            Assert.Single(result.Diet.Meals);
            Assert.Equal("Ensalada", result.Diet.Meals[0].Name);
            Assert.Equal(350, result.Diet.Meals[0].Calories);
            Assert.Equal(350, result.Diet.Summary.TotalCalories);

            // Validar sección de Ejercicio
            Assert.Single(result.Exercise.Workouts);
            Assert.Equal("Correr", result.Exercise.Workouts[0].Name);
            Assert.Equal(30, result.Exercise.Workouts[0].DurationMinutes);
            Assert.Equal("high", result.Exercise.Workouts[0].Intensity);

            // Validar Sueño y Estrés
            Assert.Equal(7.5, result.Sleep.Hours);
            Assert.Equal("good", result.Sleep.Quality);
            Assert.Equal(2, result.Stress.Level);

            // Validar mapeo de la respuesta empática de la IA
            Assert.Contains("¡Increíble trabajo hoy!", result.AiReflection);

            // Verificar que se hizo exactamente una llamada HTTP POST y validar de forma segura el URI
            handlerMock.Protected().Verify(
                "SendAsync",
                Times.Once(),
                ItExpr.Is<HttpRequestMessage>(req => 
                    req.Method == HttpMethod.Post && 
                    req.RequestUri != null && req.RequestUri.ToString().Contains("gemini-2.5-flash:generateContent")
                ),
                ItExpr.IsAny<CancellationToken>()
            );
        }

        [Fact]
        public async Task GeneratePersonalizedTipAsync_ReturnsExpectedTipText()
        {
            // ==========================================
            // ARRANGE (Preparación)
            // ==========================================
            var historySummary = "Usuario ha bebido menos de 500ml de agua por 3 días seguidos.";
            var mockTipText = "Parece que has estado tomando poca agua últimamente. Intenta llevar una botella contigo hoy y dar pequeños sorbos cada hora.";

            var geminiResponseEnvelope = new
            {
                candidates = new[]
                {
                    new
                    {
                        content = new
                        {
                            parts = new[]
                            {
                                new { text = mockTipText }
                            }
                        }
                    }
                }
            };

            var serializedEnvelope = JsonSerializer.Serialize(geminiResponseEnvelope);

            var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(serializedEnvelope, Encoding.UTF8, "application/json")
                })
                .Verifiable();

            var httpClient = new HttpClient(handlerMock.Object);
            var configMock = new Mock<IConfiguration>();
            configMock.Setup(c => c["Gemini:ApiKey"]).Returns("MOCK_GEMINI_API_KEY");

            var service = new GeminiService(httpClient, configMock.Object);

            // ==========================================
            // ACT (Ejecución)
            // ==========================================
            var result = await service.GeneratePersonalizedTipAsync(historySummary);

            // ==========================================
            // ASSERT (Verificación)
            // ==========================================
            Assert.NotNull(result);
            Assert.Equal(mockTipText, result);
        }
    }
}
