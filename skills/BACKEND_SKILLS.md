# Backend, Cloud Integration & AI Skills

La arquitectura lógica de **Aura Wellness** está fundamentada en un modelo **Serverless (BaaS)** combinado con la orquestación de microservicios externos. Este enfoque moderno delega la carga computacional pesada y la infraestructura a la nube, permitiendo construir un cliente robusto que procesa la lógica de negocio, gestiona el estado y se comunica de forma asíncrona con APIs de terceros.

## 🏗️ Arquitectura de Servicios y Patrones de Diseño
* **Inversión de Control (IoC) e Inyección de Dependencias (DI):** Diseño de la capa de servicios utilizando principios SOLID. Se crearon contratos estrictos mediante interfaces (`IFirebaseService`, `IGeminiService`) que luego se registran en el contenedor de dependencias nativo de .NET (`IServiceCollection`). Esto garantiza un alto nivel de desacoplamiento entre las vistas y la lógica de negocio.
* **Patrón de Fachada (Facade Pattern):** Creación de clases de servicio que actúan como intermediarias para simplificar la interacción con los SDKs complejos de Firebase y las llamadas HTTP a la API de Gemini, ocultando la complejidad subyacente al resto de la aplicación.

## 🧠 Integración de Inteligencia Artificial (Gemini API)
* **Consumo de APIs RESTful:** Implementación de clientes HTTP nativos de .NET (`HttpClient`) para establecer conexiones seguras con los endpoints de Google Gemini. Configuración de cabeceras de autorización, manejo de URIs y control de tiempos de espera (timeouts).
* **Ingeniería de Prompts y Contexto:** Construcción dinámica de *payloads* enviando contextos estructurados (historial del usuario, métricas del día) para que el modelo de lenguaje (LLM) devuelva respuestas empáticas, precisas y altamente personalizadas.
* **Serialización y Mapeo de Datos:** Uso avanzado de `System.Text.Json` para transformar objetos C# en cadenas JSON para las peticiones (Serialization) y, críticamente, para parsear las respuestas estructuradas de la IA de vuelta a modelos de dominio fuertemente tipados (`DailyLog`, `DietInfo`, `SleepInfo`).

## ⚡ Programación Asíncrona y Resiliencia
* **Gestión de Hilos con `async/await`:** Implementación estricta de flujos de trabajo asíncronos para evitar el bloqueo del hilo principal de la interfaz de usuario (UI thread) durante operaciones de entrada/salida (I/O), como lecturas de base de datos o llamadas de red.
* **Prevención de Deadlocks:** Manejo cuidadoso del ciclo de vida de las tareas (`Task`), evitando antipatrones como `async void` y asegurando la correcta liberación de recursos en memoria, garantizando que el recolector de basura (Garbage Collector) opere de manera óptima.

## 🌉 Interoperabilidad WebAssembly (JSInterop)
* **Puente .NET - JavaScript:** Implementación del servicio `IJSRuntime` para invocar funciones nativas de JavaScript desde C#. Esta habilidad técnica fue vital para integrar el SDK web de Firebase (que corre en JS) dentro del ciclo de vida de Blazor WebAssembly.
* **Manipulación Directa del DOM:** Uso de interoperabilidad para ejecutar comandos del navegador (como `eval` para cálculos de scroll automáticos en la interfaz del chat), salvando la brecha arquitectónica entre el código compilado (WASM) y el ecosistema web tradicional.

## 🧪 Aseguramiento de Calidad Lógica (Testing & Mocking)
* **Simulación de Red con Moq:** Creación de interceptores para `HttpMessageHandler`, permitiendo simular respuestas HTTP (200 OK, 400 Bad Request, JSONs simulados) sin consumir ancho de banda ni cuotas reales de la API de IA.
* **Aislamiento de Servicios:** Validación de la lógica de deserialización, transformaciones de texto y manejo de errores de forma 100% determinista, aislada de la latencia de internet y caídas de servidores de terceros.
* **Cobertura de Código (Code Coverage):** Instrumentación transversal mediante `Coverlet` y `ReportGenerator` para auditar la ejecución de líneas de código, alcanzando porcentajes de cobertura óptimos en los servicios críticos del sistema.