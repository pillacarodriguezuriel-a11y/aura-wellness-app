---
name: blazor-serverless-spa
description: >
  Guía maestra para construir aplicaciones web SPA (Single Page Application) full-stack
  serverless con .NET Blazor WebAssembly, Firebase (Auth + Firestore + Hosting) e
  integración de IA generativa (Google Gemini API con Structured Outputs / JSON Schema).
  Usa esta skill siempre que el usuario quiera crear, estructurar o documentar un proyecto
  que combine Blazor WASM con servicios BaaS de Firebase y modelos LLM para procesamiento
  de lenguaje natural, extracción de datos estructurados o generación de respuestas empáticas.
  También aplica cuando el usuario mencione: JS Interop en Blazor, arquitectura serverless
  con Firebase, Firestore NoSQL modeling, despliegue con Firebase Hosting, integración con
  Gemini API, o diseño glassmorphism en SPAs.
---

# Skill: Blazor WebAssembly + Firebase + Gemini — SPA Serverless Full-Stack

Esta skill cubre el ciclo completo de creación de una SPA serverless de costo cero con
.NET 9 Blazor WASM como cliente, Firebase como BaaS y Google Gemini como motor cognitivo.

---

## 1. Arquitectura General (Visión de Alto Nivel)

```
Cliente (Blazor WASM)
  │
  ├──> JS Interop (firebase-bridge.js)
  │       ├──> Firebase Authentication  (auth / sesión persistente)
  │       └──> Cloud Firestore          (lectura / escritura NoSQL)
  │
  └──> HttpClient POST
          └──> Google Gemini API v1beta  (NLP + Structured Outputs JSON)

Firebase Hosting  ──────────────────────>  Distribución global (CDN / HTTPS)
```

**Principios clave:**
- **Zero-cost / Free Tier:** toda la lógica corre en el navegador o en servicios con capa gratuita.
- **Serverless:** no hay backend dedicado; Firebase y Gemini actúan como BaaS y AI-as-a-Service.
- **JS Interop obligatorio:** los SDKs nativos de Firebase en C#/WASM tienen limitaciones; se usa un puente JS propio.

---

## 2. Prerrequisitos y Herramientas

| Herramienta | Versión mínima | Comando de verificación |
|---|---|---|
| .NET SDK | 9.0 | `dotnet --version` |
| Node.js (LTS) | 18.x | `node --version` |
| Firebase CLI | Última | `npx firebase-tools --version` |
| Cuenta Google | — | Firebase Console + Google AI Studio |

---

## 3. Creación del Proyecto Blazor WASM

```bash
# 1. Crear proyecto SPA vacío
dotnet new blazorwasm -n NombreProyecto --no-https
cd NombreProyecto

# 2. Compilar en modo producción con trimming agresivo (reduce tamaño DLLs)
dotnet publish -c Release -o dist

# 3. Los activos finales quedan en:  dist/wwwroot/
```

**Configuración de rutas SPA** — agregar en `wwwroot/index.html` antes de `</body>`:
```html
<script src="firebase-bridge.js"></script>
```

---

## 4. Configuración de Credenciales (`wwwroot/appsettings.json`)

```json
{
  "Firebase": {
    "ApiKey": "TU_FIREBASE_APIKEY",
    "AuthDomain": "tu-proyecto.firebaseapp.com",
    "ProjectId": "tu-proyecto",
    "StorageBucket": "tu-proyecto.appspot.com",
    "MessagingSenderId": "000000000000",
    "AppId": "1:000:web:000"
  },
  "Gemini": {
    "ApiKey": "TU_GEMINI_APIKEY"
  }
}
```

> **Seguridad:** La Gemini API Key va en `appsettings.json` (compilado en el bundle), NO en
> `localStorage`. Esto mitiga ataques XSS de robo de claves en el navegador.

---

## 5. Puente JS Interop — `wwwroot/firebase-bridge.js`

Este archivo es el núcleo de comunicación entre C# y los SDKs de Firebase.

### 5.1 Estructura base obligatoria

```javascript
// Importar SDKs de Firebase (Compat SDK vía CDN)
importScripts o <script src> en index.html:
//   https://www.gstatic.com/firebasejs/10.8.0/firebase-app-compat.js
//   https://www.gstatic.com/firebasejs/10.8.0/firebase-auth-compat.js
//   https://www.gstatic.com/firebasejs/10.8.0/firebase-firestore-compat.js

let _app, _auth, _db;

window.firebaseBridge = {

  // Inicialización protegida (solo una vez)
  initialize: function(config) {
    if (_app) return;
    _app  = firebase.initializeApp(JSON.parse(config));
    _auth = firebase.auth();
    _db   = firebase.firestore();
    _auth.setPersistence(firebase.auth.Auth.Persistence.LOCAL);
  },

  // AUTH
  registerUser: async (email, password, displayName) => { /* ... */ },
  loginUser:    async (email, password)              => { /* ... */ },
  logoutUser:   async ()                             => { /* ... */ },
  getCurrentUser: ()                                 => { /* ... */ },

  // FIRESTORE
  getDocument:  async (collection, docId)            => { /* ... */ },
  setDocument:  async (collection, docId, data)      => { /* ... */ },
  queryByField: async (collection, field, value)     => { /* ... */ },
};
```

### 5.2 Llamada desde C# (`IJSRuntime`)

```csharp
// En Program.cs
builder.Services.AddScoped<IJSRuntime>();

// En cualquier componente o servicio
await JS.InvokeVoidAsync("firebaseBridge.initialize", configJson);
var result = await JS.InvokeAsync<string>("firebaseBridge.loginUser", email, password);
```

---

## 6. Modelos de Dominio C# (Clases de datos)

### 6.1 Perfil de Usuario (`UserProfile.cs`)

```csharp
public class UserProfile
{
    public string Uid          { get; set; }
    public string Email        { get; set; }
    public string DisplayName  { get; set; }
    public DateTime CreatedAt  { get; set; }
    public UserPreferences Preferences { get; set; } = new();
}

public class UserPreferences
{
    public int WaterGoalMl      { get; set; } = 2000;
    public int SleepGoalHours   { get; set; } = 8;
    public int CaloriesGoal     { get; set; } = 2000;
    public int StressThreshold  { get; set; } = 7;
}
```

### 6.2 Log Diario (`DailyLog.cs`)

```csharp
public class DailyLog
{
    public string UserId              { get; set; }
    public string Date                { get; set; }   // "YYYY-MM-DD"
    public string RawInput            { get; set; }
    public string EmpatheticResponse  { get; set; }
    public DietData    Diet           { get; set; }
    public ExerciseData Exercise      { get; set; }
    public HydrationData Hydration    { get; set; }
    public SleepData   Sleep          { get; set; }
    public StressData  Stress         { get; set; }
}
// (sub-clases: Meal, Workout, DietSummary, ExerciseSummary, etc.)
```

---

## 7. Integración Google Gemini API (`GeminiService.cs`)

### 7.1 Endpoint y configuración

```
POST https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={API_KEY}
Content-Type: application/json
```

### 7.2 Payload con Structured Outputs (JSON Schema estricto)

```json
{
  "system_instruction": {
    "parts": [{ "text": "Eres Aura, un asistente de bienestar empático..." }]
  },
  "contents": [
    { "role": "user", "parts": [{ "text": "{rawInput del usuario}" }] }
  ],
  "generationConfig": {
    "responseMimeType": "application/json",
    "responseSchema": {
      "type": "object",
      "properties": {
        "empatheticResponse": { "type": "string" },
        "diet": {
          "type": "object",
          "properties": {
            "meals": {
              "type": "array",
              "items": {
                "type": "object",
                "properties": {
                  "name":     { "type": "string" },
                  "calories": { "type": "integer" },
                  "type":     { "type": "string", "enum": ["healthy","cheat"] },
                  "time":     { "type": "string" }
                }
              }
            },
            "summary": {
              "type": "object",
              "properties": {
                "totalCalories": { "type": "integer" },
                "healthyCount":  { "type": "integer" },
                "cheatCount":    { "type": "integer" }
              }
            }
          }
        },
        "exercise": { /* workouts[] + summary */ },
        "hydration": { "type": "object", "properties": { "totalMl": {"type":"integer"} } },
        "sleep":     { "type": "object", "properties": { "hours": {"type":"number"}, "quality": {"type":"string","enum":["poor","fair","good","excellent"]} } },
        "stress":    { "type": "object", "properties": { "level": {"type":"integer"}, "notes": {"type":"string"} } }
      }
    }
  }
}
```

### 7.3 Deserialización en C#

```csharp
var response = await _http.PostAsJsonAsync(endpoint, payload);
var json     = await response.Content.ReadAsStringAsync();
var log      = JsonSerializer.Deserialize<DailyLog>(json, _options);
```

**Regla de oro:** si el usuario no menciona una métrica, el JSON Schema garantiza que Gemini
devuelva `0` o `null`; nunca inventa datos. Esto se especifica en `system_instruction`.

---

## 8. Modelo de Datos Firestore

### 8.1 Colección `/users`

- **ID del documento:** `{UID de Firebase Auth}`
- Campos: `uid`, `email`, `displayName`, `createdAt`, `preferences` (mapa anidado)

### 8.2 Colección `/daily_logs`

- **ID del documento:** `{userId}_{YYYY-MM-DD}` — garantiza unicidad por usuario/día y
  acceso $O(1)$ sin índices compuestos (ahorra costos en Firestore).
- Campos raíz: `userId`, `date`, `timestamp`, `rawInput`, `empatheticResponse`
- Sub-mapas: `diet`, `exercise`, `hydration`, `sleep`, `stress`

### 8.3 Colección `/tips_library` (catálogo estático)

- **ID:** autogenerado por Firestore
- Campos: `title`, `content`, `category`, `difficulty`, `timeToReadMinutes`
- Regla: `allow read: if true; allow write: if false;` (solo lectura pública)

---

## 9. Reglas de Seguridad Firestore

```javascript
rules_version = '2';
service cloud.firestore {
  match /databases/{database}/documents {

    match /users/{userId} {
      allow read, write: if request.auth != null && request.auth.uid == userId;
    }

    match /daily_logs/{logId} {
      allow read, write: if request.auth != null &&
        (resource == null || resource.data.userId == request.auth.uid) &&
        (request.resource == null || request.resource.data.userId == request.auth.uid);
    }

    match /tips_library/{tipId} {
      allow read:  if true;
      allow write: if false;
    }
  }
}
```

---

## 10. Protección de Rutas (Blazor Router Guard)

```csharp
// En App.razor o RouteView personalizado
@inject NavigationManager Nav
@inject AuthStateService Auth

protected override async Task OnInitializedAsync()
{
    var protectedRoutes = new[] { "/", "/chat", "/history", "/library" };
    var currentUri = Nav.ToBaseRelativePath(Nav.Uri);

    if (protectedRoutes.Contains("/" + currentUri) && !Auth.IsAuthenticated)
        Nav.NavigateTo("/login", forceLoad: false);
}
```

---

## 11. Optimizaciones de Rendimiento Clave

| Técnica | Descripción | Beneficio |
|---|---|---|
| **Assembly Trimming** | `dotnet publish -c Release` activa el linker automático | Reduce el bundle WASM hasta un 60% |
| **ID Compuesto Firestore** | `{userId}_{date}` en daily_logs | Lectura O(1) sin índices compuestos |
| **Ordenamiento en cliente** | `logs.Sort((a,b) => b.Date.CompareTo(a.Date))` | Evita índices paginados de Firestore |
| **Inicialización protegida JS** | `if (_app) return;` en el bridge | Previene inicializaciones duplicadas de Firebase |
| **Merge en Firestore** | `set(doc, data, { merge: true })` | Actualiza sin sobreescribir campos existentes |

---

## 12. Despliegue en Firebase Hosting

```bash
# 1. Instalar Firebase CLI (una sola vez)
npm install -g firebase-tools

# 2. Autenticarse
npx firebase-tools login

# 3. Inicializar hosting (primera vez)
npx firebase-tools init hosting
#    → Public directory: dist/wwwroot
#    → Single-page app rewrite: YES  (rewrite all urls to /index.html)

# 4. Compilar el proyecto
dotnet publish -c Release -o dist

# 5. Desplegar
npx firebase-tools deploy --only hosting
# → Resultado: https://tu-proyecto.web.app  (HTTPS + TLS 1.3 automático)
```

---

## 13. Flujo de Desarrollo Recomendado (Checklist por Fase)

### Fase 1 — Setup
- [ ] Crear proyecto en Firebase Console (Auth + Firestore + Hosting)
- [ ] Obtener Gemini API Key en Google AI Studio
- [ ] Crear proyecto Blazor WASM con `dotnet new blazorwasm`
- [ ] Configurar `appsettings.json` con credenciales

### Fase 2 — Auth y Bridge JS
- [ ] Implementar `firebase-bridge.js` con initialize / register / login / logout
- [ ] Crear `AuthStateService.cs` que envuelva las llamadas JS Interop
- [ ] Implementar guard de rutas en `App.razor`
- [ ] Verificar persistencia `LOCAL` de sesión al recargar la página

### Fase 3 — Modelos y Firestore
- [ ] Definir clases C# (`UserProfile`, `DailyLog` y sub-clases)
- [ ] Implementar métodos CRUD en el bridge JS para `/users` y `/daily_logs`
- [ ] Configurar reglas de seguridad Firestore
- [ ] Probar aislamiento por UID (que un usuario no pueda leer datos de otro)

### Fase 4 — Integración Gemini
- [ ] Implementar `GeminiService.cs` con `HttpClient`
- [ ] Diseñar `system_instruction` empática y sin juicios
- [ ] Definir el JSON Schema completo y probarlo con la API v1beta
- [ ] Verificar manejo de métricas omitidas (valores `0` / `null` por defecto)

### Fase 5 — UI y Dashboard
- [ ] Construir componentes Blazor con estética glassmorphism (CSS custom)
- [ ] Implementar menú lateral (desktop) / barra inferior (mobile) responsivo
- [ ] Conectar Dashboard a Firestore en tiempo real
- [ ] Añadir botones de registro rápido (+250ml, +500ml de agua)

### Fase 6 — Deploy y QA
- [ ] `dotnet publish -c Release -o dist`
- [ ] `npx firebase-tools deploy --only hosting`
- [ ] Verificar HTTPS y tiempo de carga en redes 4G (meta: < 4 seg)
- [ ] Auditar reglas Firestore desde Firebase Console (emulador de reglas)

---

## 14. Errores Comunes y Soluciones

| Error | Causa | Solución |
|---|---|---|
| Firebase no definido en WASM | SDKs cargados antes de que el bridge inicialice | Usar `if (_app) return` y cargar SDKs con `<script>` antes que `blazor.webassembly.js` |
| Gemini responde texto en vez de JSON | Falta `responseMimeType: "application/json"` | Agregar `generationConfig.responseMimeType` en el payload |
| Firestore devuelve "permission denied" | Reglas no actualizadas o UID incorrecto | Verificar reglas en Console → Firestore → Rules |
| Bundle WASM muy grande (>10 MB) | Trimming desactivado | Asegurar `<PublishTrimmed>true</PublishTrimmed>` en `.csproj` |
| Rutas 404 al refrescar la página | Firebase Hosting no redirige al index.html | Activar rewrite SPA: `"rewrites": [{"source":"**","destination":"/index.html"}]` |

---

## 15. Referencias Rápidas

- Firebase Console: https://console.firebase.google.com
- Google AI Studio (Gemini API Key): https://aistudio.google.com
- Gemini API v1beta Docs: https://ai.google.dev/api/generate-content
- Blazor WASM Docs: https://learn.microsoft.com/aspnet/core/blazor
- Firebase JS SDK Compat Docs: https://firebase.google.com/docs/web/setup

---

*Skill generada a partir del proyecto Aura Wellness — UNSCH, 2026.*
*Cubre arquitectura, integración, seguridad, modelado de datos y despliegue.*
