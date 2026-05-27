# Arquitectura Técnica y Flujos de Datos: Aura Wellness

---

## 1. Visión General de la Arquitectura

**Aura Wellness** está estructurada bajo una arquitectura **Single Page Application (SPA)** de cliente único combinada con un paradigma de servicios **Serverless** y **Backend-as-a-Service (BaaS)** provisto por Firebase. Esta estrategia desacopla por completo la capa de presentación de la persistencia de datos, eliminando la necesidad de mantener, aprovisionar y pagar por servidores tradicionales (como máquinas virtuales, balanceadores de carga o APIs backend en contenedores).

```mermaid
graph TD
    Client[Cliente: Blazor WebAssembly / SPA]

    subgraph BaaS [Backend-as-a-Service - Serverless]
        Auth[Firebase Authentication]
        DB[(Cloud Firestore)]
        Hosting[Firebase Hosting]
    end

    subgraph Cognitive [Cognitive Cloud]
        Gemini[Google Gemini API v1beta / gemini-2.5-flash]
    end

    Client -->|Autenticación Seguro / Persistente| Auth
    Client -->|JS Interop - Consultas NoSQL| DB
    Client -->|HttpClient - JSON Schema POST| Gemini
    Hosting -->|Distribución Global de Activos / CDN| Client
```

### Justificación de la Arquitectura Serverless y JS Interop

Para la persistencia de datos y control de accesos, se optó por la suite de Firebase. En lugar de utilizar librerías NuGet nativas de C# dentro de Blazor (las cuales presentan severos problemas de compatibilidad debido al sandbox seguro de WebAssembly y restricciones de networking HTTP del navegador), **se diseñó un puente JS Interop (`firebase-bridge.js`) altamente optimizado**.

Este puente de comunicación interactúa directamente con los SDKs Compat JavaScript oficiales de Firebase compilados para navegadores, lo cual ofrece las siguientes ventajas:

1. **Evita dependencias pesadas de .NET:** Mantiene los assemblies binarios del lado del cliente extremadamente pequeños, acelerando el tiempo de descarga inicial (Trim de WebAssembly).
2. **Máxima compatibilidad en el Navegador:** El SDK de Firebase de Javascript maneja de forma nativa la reconexión de sockets, la persistencia sin conexión (_Offline Persistence_) y las políticas de tokens JWT locales.
3. **Cero costo de ejecución:** Toda la potencia de autenticación y transacciones se delega a las APIs nativas de Firebase Hosting y Firestore, manteniéndose cómodamente en las cuotas gratuitas (_Free Tier_).

---

## 2. Stack Tecnológico Detallado

### A. .NET 9.0 Blazor WebAssembly

Funciona como el núcleo cliente SPA. Los componentes de la interfaz de usuario se compilan en código binario WebAssembly que corre a la velocidad del hardware directamente en el navegador del cliente. Maneja la reactividad de la interfaz, el enrutamiento interno rápido, la inyección de dependencias (`Dependency Injection`) de servicios C# y la serialización y mapeo de tipos JSON con tipado estático fuerte.

### B. Firebase Authentication

Proporciona el sistema de control de accesos. Utiliza mecanismos de autenticación basados en correo y contraseña, cifrando los datos en tránsito y configurando automáticamente mecanismos de almacenamiento seguro en cookies y almacenamiento local. Mantiene persistida la sesión del usuario para evitar bloqueos al actualizar la página.

### C. Cloud Firestore (NoSQL Documental)

Base de datos serverless de escala global estructurada en colecciones y documentos en formato JSON. Ofrece almacenamiento en tiempo real optimizado para lecturas rápidas sin esquemas rígidos. Toda lectura y escritura se valida a través de reglas de seguridad a nivel del servidor de la nube.

### D. Google Gemini API (`gemini-2.5-flash`) con Structured Outputs

Motor cognitivo principal consumido desde el servicio C# `GeminiService.cs` a través de `HttpClient`.

- **Structured Outputs:** Se configuró el envío estricto de un **JSON Schema** en la petición POST a la API v1beta de Google. Esto fuerza al modelo LLM de Google a responder estrictamente con un formato JSON estructurado que respeta exactamente los tipos de datos requeridos por las clases C#, mitigando errores de parseo y reduciendo la latencia de procesamiento al no requerir prompts iterativos de corrección.

### E. Firebase Hosting

Plataforma de entrega de contenido (CDN) de baja latencia con certificados SSL de configuración instantánea automáticos para servir los activos de la aplicación (WebAssembly DLLs, HTML, CSS, JavaScript e imágenes) a nivel mundial.

---

## 3. Modelo de Datos (Cloud Firestore)

Aura Wellness utiliza una estructura documental NoSQL limpia y optimizada en base a dos colecciones principales.

### Colección: `/users`

Almacena el perfil del usuario autenticado y sus metas paramétricas configurables.

- **ID de Documento:** Identificador Único del Usuario (`userId`) asignado por Firebase Auth.

```json
{
  "uid": "w3n8P9bQoMhuY7xKL2mR4pQ9vA32",
  "email": "uriel.carlos@unsch.edu.pe",
  "displayName": "Uriel Carlos Pillaca Rodriguez",
  "createdAt": "2026-05-24T21:30:12Z",
  "preferences": {
    "waterGoalMl": 2000,
    "sleepGoalHours": 8,
    "caloriesGoal": 2000,
    "stressThreshold": 7
  }
}
```

### Colección: `/daily_logs`

Almacena las métricas paramétricas y la respuesta empática asociadas a un día en particular.

- **ID de Documento:** Identificador Compuesto `{userId}_{YYYY-MM-DD}` (ejemplo: `w3n8P9bQoMhuY7xKL2mR4pQ9vA32_2026-05-24`). Esta estrategia de ID de documento compuesto garantiza accesos directos instantáneos $O(1)$ sin generar sobrecargas de lecturas en colecciones masivas.

```json
{
  "userId": "w3n8P9bQoMhuY7xKL2mR4pQ9vA32",
  "date": "2026-05-24",
  "timestamp": "2026-05-24T21:31:05Z",
  "rawInput": "Hoy cené una pizza de 900 calorías, corrí 30 minutos de forma ligera y tomé 1.5 litros de agua. Dormí 7 horas y media muy cansado por el trabajo.",
  "empatheticResponse": "¡Hola Uriel! Agradezco mucho que compartas tu día conmigo. Qué buena sesión de running de 30 minutos, correr siempre nos ayuda a despejar la mente. Aunque la pizza haya sido una cena abundante, lo importante es mantener el equilibrio. Asegúrate de descansar bien esta noche para reponer energías.",
  "diet": {
    "meals": [
      {
        "name": "Pizza de cena",
        "calories": 900,
        "type": "cheat",
        "time": "noche"
      }
    ],
    "summary": {
      "totalCalories": 900,
      "healthyCount": 0,
      "cheatCount": 1
    }
  },
  "exercise": {
    "workouts": [
      {
        "name": "Running",
        "durationMinutes": 30,
        "intensity": "low"
      }
    ],
    "summary": {
      "totalDuration": 30,
      "sessionsCount": 1
    }
  },
  "hydration": {
    "totalMl": 1500
  },
  "sleep": {
    "hours": 7.5,
    "quality": "good"
  },
  "stress": {
    "level": 6,
    "notes": "Cansancio acumulado debido a la jornada laboral."
  }
}
```

---

## 4. Diagrama de Flujo Principal (Secuencia de Procesamiento de Mensajes)

A continuación se detalla la secuencia de interacción asíncrona de extremo a extremo que ocurre cuando el usuario registra sus hábitos enviando un diario conversacional en la ventana del Chat:

```mermaid
sequenceDiagram
    autonumber
    actor Usuario as Usuario final
    participant UI as Interfaz Blazor (Client WASM)
    participant Gemini as API de Gemini (gemini-2.5-flash)
    participant Bridge as JS Interop (firebase-bridge.js)
    participant DB as Cloud Firestore (Firebase BaaS)

    Usuario->>UI: Escribe log diario y pulsa "Enviar"
    UI->>UI: Renderiza mensaje y activa spinner de carga de Aura
    UI->>Gemini: Solicitud HTTP POST (RawInput + JSON Schema + API Key)
    Note over Gemini: Analiza semántica con NLP,<br/>mapea variables y redacta respuesta empática
    Gemini-->>UI: Respuesta HTTP (JSON Estructurado)
    UI->>UI: Deserializa JSON a objeto DailyLog (C#)
    UI->>UI: Muestra la respuesta empática de Aura en la pantalla del chat
    UI->>Bridge: Llama a saveDailyLog(userId, date, logDataJson)
    Bridge->>DB: set(docId, logData, { merge: true })
    DB-->>Bridge: Confirmación de Escritura Exitosa
    Bridge-->>UI: Devuelve true (Operación Exitosa)
    UI->>UI: Actualiza componentes reactivos y Dashboard
    UI-->>Usuario: Muestra métricas cargadas en tiempo real y UI actualizada
```

## _LINK DE ACCESO: https://aura-wellness-bcad3.web.app_

_Arquitectura documentada bajo metodologías estándares para sistemas Cloud Serverless. UNSCH, 2026._
