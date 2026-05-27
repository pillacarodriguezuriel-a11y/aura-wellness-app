# Frontend Development & UI/UX Skills

El ecosistema Frontend del proyecto **Aura Wellness** está diseñado bajo el paradigma de una **Single Page Application (SPA)**. El objetivo principal de esta arquitectura es ofrecer una experiencia de usuario (UX) fluida, con tiempos de respuesta inmediatos y transiciones sin recargas de página, acercando la experiencia web a la de una aplicación nativa.

## 🛠️ Tecnologías Core y Ecosistema
* **Blazor WebAssembly (WASM):** Desarrollo de la interfaz de usuario ejecutando C# y el runtime de .NET directamente en el navegador del cliente. Esto permite compartir modelos de datos entre el cliente y las integraciones de backend sin depender de JavaScript para la lógica central.
* **Razor Pages & Components:** Creación de vistas dinámicas combinando marcado HTML con código C#. Se implementó un diseño fuertemente modular creando componentes aislados y parametrizados (ej. `MetricCard.razor`, listas de chat).
* **Framework CSS y Diseño Responsivo:** Uso intensivo de clases utilitarias (basadas en estándares como Flexbox y Grid a través de Bootstrap/CSS moderno) para garantizar que la interfaz se adapte perfectamente tanto a dispositivos móviles como a pantallas de escritorio (`d-flex`, `gap-2`, `overflow-x-auto`).

## 🏗️ Patrones Arquitectónicos y Gestión de Estado
* **Component-Based Architecture (Arquitectura basada en componentes):** Fragmentación de la interfaz gráfica en bloques visuales independientes. Se aplicó el patrón de "Componentes Inteligentes vs. Presentacionales":
  * *Componentes Inteligentes (Smart):* Páginas como `Home.razor` que inyectan servicios, manejan el ciclo de vida asíncrono y gestionan el estado global.
  * *Componentes Presentacionales (Dumb):* Tarjetas como `MetricCard.razor` que solo reciben datos a través de `[Parameter]` y se limitan a renderizar la información, maximizando su reutilización.
* **Inyección de Dependencias (DI):** Consumo de servicios de lógica de negocio (`IGeminiService`, `IFirebaseService`) desde la capa visual sin acoplamiento fuerte, respetando el principio de Inversión de Dependencias (SOLID).
* **Ciclo de Vida de Blazor:** Manejo experto de métodos como `OnInitializedAsync` y `OnAfterRenderAsync` para coordinar la carga de datos de la API sin bloquear la renderización inicial del DOM.

## 🚦 Enrutamiento, Seguridad y Experiencia de Usuario (UX)
* **Control de Acceso y Rutas Protegidas:** Implementación de validaciones de sesión en el cliente. Si un usuario no está autenticado, la interfaz intercepta la navegación y lo redirige automáticamente a la vista de `/login` utilizando `NavigationManager`.
* **Manejo de Estados de Carga (Loading States):** Integración de indicadores visuales (spinners) y renderizado condicional mientras se resuelven las promesas y llamadas a las APIs externas (Firebase/Gemini), evitando que el usuario interactúe con una interfaz vacía o a medio cargar.
* **Interactividad Híbrida (JSInterop):** Aunque la lógica vive en C#, se construyó un puente de comunicación bidireccional con el motor nativo de JavaScript (`IJSRuntime`). Esto permitió ejecutar comandos del navegador en tiempo real, como el desplazamiento automático (auto-scroll) hacia el último mensaje en la interfaz de `ChatCompanion.razor`.

## 🧪 Aseguramiento de Calidad (QA) y Testing de Interfaz
* **bUnit & xUnit:** Renderizado de componentes en un entorno de pruebas en memoria para validación automatizada del árbol DOM, sin requerir la instanciación de un navegador real (headless testing).
* **Aserciones de Interactividad y Estado:** Simulación del comportamiento del usuario interactuando con la interfaz (eventos `.Click()`, `.Input()`).
* **Sincronización de Tareas Asíncronas en Pruebas:** Uso avanzado de aserciones reactivas (`WaitForState`, `WaitForAssertion`) para pausar las pruebas hasta que las pantallas de carga desaparezcan y los elementos generados por la Inteligencia Artificial se rendericen correctamente en el HTML.