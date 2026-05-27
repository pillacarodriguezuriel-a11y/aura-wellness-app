using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using AuraWellness.Models;

namespace AuraWellness.Services
{
    public class GeminiService : IGeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public GeminiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<DailyLog?> ProcessDailyLogAsync(string userInput, string? previousLogsContext = null)
        {
            try
            {
                // 1. Obtener la API Key de Gemini desde la configuración appsettings.json
                var apiKey = _configuration["Gemini:ApiKey"];
                
                if (string.IsNullOrEmpty(apiKey) || apiKey == "TU_GEMINI_API_KEY_AQUI")
                {
                    Console.WriteLine("Error: No se encontró una API Key de Gemini válida configurada en appsettings.json.");
                    return null;
                }

                // 2. Construir la URL del Endpoint oficial de Gemini 2.5 Flash (Versión Beta v1beta que soporta Structured Outputs)
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

                // 3. Crear el System Instruction (Prompt de Personalidad y Tarea)
                var systemInstructionText = "Eres Aura, un consejero empático de bienestar y estilo de vida. Tu objetivo es procesar el texto ingresado por el usuario con su registro del día, extraer y formatear todas las métricas de salud (comida, ejercicio, hidratación, sueño, nivel de estrés) y guardarlas de acuerdo al esquema JSON solicitado. Además, debes escribir una respuesta empática y motivadora ('empatheticResponse') dirigida al usuario. Si el usuario reporta malos hábitos (ej. comer comida chatarra o dormir poco), NUNCA debes juzgarlo ni reñirlo; en su lugar, sé comprensivo, motívalo a mejorar y sugiérele acciones compensatorias de manera dulce y constructiva. Si no menciona alguna métrica (por ejemplo, si no dice nada de hidratación o estrés), debes estimar valores nulos o por defecto inteligentes (como totalMl: 0 o level: null en el JSON de salida) basándote en el contexto o dejándolos en cero, sin inventar información no mencionada.";

                // Añadir contexto del historial de días anteriores si existe para que la IA dé consejos personalizados
                if (!string.IsNullOrEmpty(previousLogsContext))
                {
                    systemInstructionText += $" Contexto histórico de días anteriores del usuario: {previousLogsContext}";
                }

                // 4. Configurar el request con JSON Schema (Structured Outputs en snake_case para Google AI)
                var requestBody = new
                {
                    contents = new[]
                    {
                        new { parts = new[] { new { text = userInput } } }
                    },
                    generation_config = new
                    {
                        response_mime_type = "application/json",
                        response_schema = new
                        {
                            type = "object",
                            properties = new
                            {
                                diet = new
                                {
                                    type = "object",
                                    properties = new
                                    {
                                        meals = new
                                        {
                                            type = "array",
                                            items = new
                                            {
                                                type = "object",
                                                properties = new
                                                {
                                                    name = new { type = "string" },
                                                    calories = new { type = "integer" },
                                                    type = new { type = "string", @enum = new[] { "healthy", "cheat" } },
                                                    time = new { type = "string" }
                                                },
                                                required = new[] { "name", "calories", "type", "time" }
                                            }
                                        },
                                        summary = new
                                        {
                                            type = "object",
                                            properties = new
                                            {
                                                totalCalories = new { type = "integer" },
                                                healthyCount = new { type = "integer" },
                                                cheatCount = new { type = "integer" }
                                            },
                                            required = new[] { "totalCalories", "healthyCount", "cheatCount" }
                                        }
                                    },
                                    required = new[] { "meals", "summary" }
                                },
                                exercise = new
                                {
                                    type = "object",
                                    properties = new
                                    {
                                        workouts = new
                                        {
                                            type = "array",
                                            items = new
                                            {
                                                type = "object",
                                                properties = new
                                                {
                                                    name = new { type = "string" },
                                                    durationMinutes = new { type = "integer" },
                                                    intensity = new { type = "string", @enum = new[] { "low", "medium", "high" } }
                                                },
                                                required = new[] { "name", "durationMinutes", "intensity" }
                                            }
                                        },
                                        summary = new
                                        {
                                            type = "object",
                                            properties = new
                                            {
                                                totalDuration = new { type = "integer" },
                                                sessionsCount = new { type = "integer" }
                                            },
                                            required = new[] { "totalDuration", "sessionsCount" }
                                        }
                                    },
                                    required = new[] { "workouts", "summary" }
                                },
                                hydration = new
                                {
                                    type = "object",
                                    properties = new
                                    {
                                        totalMl = new { type = "integer" }
                                    },
                                    required = new[] { "totalMl" }
                                },
                                sleep = new
                                {
                                    type = "object",
                                    properties = new
                                    {
                                        hours = new { type = "number" },
                                        quality = new { type = "string", @enum = new[] { "poor", "fair", "good", "excellent" } }
                                    },
                                    required = new[] { "hours", "quality" }
                                },
                                stress = new
                                {
                                    type = "object",
                                    properties = new
                                    {
                                        level = new { type = "integer" },
                                        notes = new { type = "string" }
                                    },
                                    required = new[] { "level", "notes" }
                                },
                                empatheticResponse = new { type = "string" }
                            },
                            required = new[] { "diet", "exercise", "hydration", "sleep", "stress", "empatheticResponse" }
                        }
                    },
                    system_instruction = new
                    {
                        parts = new[]
                        {
                            new { text = systemInstructionText }
                        }
                    }
                };

                // 5. Realizar la llamada HTTP por POST
                var responseMessage = await _httpClient.PostAsJsonAsync(url, requestBody);
                
                if (!responseMessage.IsSuccessStatusCode)
                {
                    var errorDetails = await responseMessage.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error de API de Gemini (Status: {responseMessage.StatusCode}): {errorDetails}");
                    return null;
                }

                // 6. Deserializar la respuesta envoltorio de la API de Google (con tolerancia a mayúsculas/minúsculas)
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                using var responseJson = await responseMessage.Content.ReadAsStreamAsync();
                var geminiEnvelope = await JsonSerializer.DeserializeAsync<GeminiEnvelopeModel>(responseJson, options);

                var generatedText = geminiEnvelope?.Candidates?[0]?.Content?.Parts?[0]?.Text;

                if (string.IsNullOrEmpty(generatedText))
                {
                    Console.WriteLine("Error: La respuesta de Gemini regresó sin texto.");
                    return null;
                }

                // 7. Parsear la cadena de texto JSON interna a nuestro modelo DailyLog estructurado
                var dailyLogResult = JsonSerializer.Deserialize<DailyLog>(generatedText, options);
                
                if (dailyLogResult != null)
                {
                    // Asignar el texto original introducido por el usuario
                    dailyLogResult.RawInput = userInput;
                }

                return dailyLogResult;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción al procesar el log con Gemini: {ex.Message}");
                return null;
            }
        }

        public async Task<string?> GeneratePersonalizedTipAsync(string historySummary)
        {
            try
            {
                var apiKey = _configuration["Gemini:ApiKey"];
                if (string.IsNullOrEmpty(apiKey) || apiKey == "TU_GEMINI_API_KEY_AQUI")
                {
                    Console.WriteLine("Error: No se encontró una API Key de Gemini válida configurada en appsettings.json.");
                    return null;
                }

                var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new { 
                            parts = new[] { 
                                new { 
                                    text = $"Genera un tip de bienestar súper personalizado, empático y motivador para el usuario basado en su historial reciente de hábitos: {historySummary}. La respuesta debe ser corta, de 2 o 3 oraciones de largo máximo, dirigida al usuario de forma directa y amigable. No devuelvas ningún JSON ni código, solo el texto simple en español." 
                                } 
                            } 
                        }
                    }
                };

                var responseMessage = await _httpClient.PostAsJsonAsync(url, requestBody);
                
                if (!responseMessage.IsSuccessStatusCode)
                {
                    var errorDetails = await responseMessage.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error de API de Gemini en GeneratePersonalizedTipAsync (Status: {responseMessage.StatusCode}): {errorDetails}");
                    return null;
                }

                using var responseJson = await responseMessage.Content.ReadAsStreamAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var geminiEnvelope = await JsonSerializer.DeserializeAsync<GeminiEnvelopeModel>(responseJson, options);
                var generatedText = geminiEnvelope?.Candidates?[0]?.Content?.Parts?[0]?.Text;

                return generatedText?.Trim();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción al generar tip con Gemini: {ex.Message}");
                return null;
            }
        }

        // --- Modelos Internos para Deserializar el Envoltorio HTTP de Gemini ---
        private class GeminiEnvelopeModel
        {
            public CandidateModel[]? Candidates { get; set; }
        }

        private class CandidateModel
        {
            public ContentModel? Content { get; set; }
        }

        private class ContentModel
        {
            public PartModel[]? Parts { get; set; }
        }

        private class PartModel
        {
            public string? Text { get; set; }
        }
    }
}
