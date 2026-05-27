using Bunit;
using Xunit;
using labo6_calidad.Components.Dashboard;
using Microsoft.AspNetCore.Components;

namespace AuraWellness.Tests.Components
{
    /// <summary>
    /// Suite de pruebas unitarias para el componente de UI MetricCard.razor usando bUnit.
    /// </summary>
    public class MetricCardTests : TestContext
    {
        [Fact]
        public void MetricCard_RendersCorrectly_WithProvidedParameters()
        {
            // ==========================================
            // ARRANGE & ACT (Preparación y Renderizado)
            // ==========================================
            var cut = RenderComponent<MetricCard>(parameters => parameters
                .Add(p => p.Title, "Horas de Sueño")
                .Add(p => p.Value, "8 hrs")
                .Add(p => p.Goal, "8 hrs")
                .Add(p => p.IconClass, "fa-solid fa-moon")
                .Add(p => p.ColorType, "sleep")
            );

            // ==========================================
            // ASSERT (Verificaciones de Interfaz)
            // ==========================================
            // 1. Verificar la clase de estilo contenedora dinámica (ColorType)
            var cardDiv = cut.Find(".metric-card");
            Assert.True(cardDiv.ClassList.Contains("metric-sleep"));

            // 2. Verificar que se renderiza el título en el elemento <p> correspondiente
            var titleElement = cut.Find("p.text-secondary");
            Assert.Equal("Horas de Sueño", titleElement.TextContent.Trim());

            // 3. Verificar que se renderiza el valor actual en el encabezado <h3>
            var valueElement = cut.Find("h3");
            Assert.Equal("8 hrs", valueElement.TextContent.Trim());

            // 4. Verificar que se renderiza el texto de la meta de salud
            var goalElement = cut.Find("span.text-muted");
            Assert.Contains("Meta: 8 hrs", goalElement.TextContent);

            // 5. Verificar que se renderiza la clase de icono correcta
            var iconElement = cut.Find("i");
            Assert.True(iconElement.ClassList.Contains("fa-solid"));
            Assert.True(iconElement.ClassList.Contains("fa-moon"));
        }

        [Fact]
        public void MetricCard_UpdatesValue_WhenParentStateAndParametersChange()
        {
            // ==========================================
            // ARRANGE (Configuración del flujo interactivo)
            // ==========================================
            var initialWaterMl = 0;
            var buttonClicked = false;

            // Definimos un RenderFragment programático para el ChildContent con un controlador Blazor real
            RenderFragment childContent = builder =>
            {
                builder.OpenElement(0, "button");
                builder.AddAttribute(1, "id", "quick-add-250-btn");
                builder.AddAttribute(2, "class", "btn btn-glass btn-sm");
                // Vinculamos un EventCallback de Blazor real al evento onclick
                builder.AddAttribute(3, "onclick", EventCallback.Factory.Create(this, () => buttonClicked = true));
                builder.AddContent(4, "+ 250ml");
                builder.CloseElement();
            };

            // Renderizamos el componente MetricCard con el ChildContent interactivo
            var cut = RenderComponent<MetricCard>(parameters => parameters
                .Add(p => p.Title, "Hidratación (Agua)")
                .Add(p => p.Value, $"{initialWaterMl} ml")
                .Add(p => p.Goal, "2000 ml")
                .Add(p => p.ColorType, "water")
                .Add(p => p.IconClass, "fa-solid fa-droplet")
                .Add(p => p.ChildContent, childContent)
            );

            // Verificar el estado inicial del valor en el HTML renderizado
            var valueElement = cut.Find("h3");
            Assert.Equal("0 ml", valueElement.TextContent.Trim());

            // ==========================================
            // ACT (Simulación de Interacción y Cambio de Parámetros)
            // ==========================================
            // 1. Localizar y disparar el click del botón que tiene el callback real de Blazor
            var button = cut.Find("#quick-add-250-btn");
            button.Click();

            // 2. Verificar que se disparó la acción (comportamiento en el componente Padre)
            Assert.True(buttonClicked);

            // 3. El componente padre actualizaría su estado local y re-renderizaría pasándole el nuevo Value
            var updatedWaterMl = initialWaterMl + 250;
            cut.SetParametersAndRender(parameters => parameters
                .Add(p => p.Value, $"{updatedWaterMl} ml")
            );

            // ==========================================
            // ASSERT (Verificación Post-Interacción)
            // ==========================================
            // Verificar que tras el cambio de parámetros el contador de la tarjeta refleja visualmente los "250 ml"
            var updatedValueElement = cut.Find("h3");
            Assert.Equal("250 ml", updatedValueElement.TextContent.Trim());
        }
    }
}
