# Informe Técnico General: Aura Wellness
**Compañero de Bienestar Inteligente y Empático Asistido por IA**

---

## 1. Resumen Ejecutivo

### Contexto Académico e Institucional
* **Autor:** Uriel Carlos Pillaca Rodriguez  
* **Filiación:** Estudiante de Ingeniería de Sistemas, Universidad Nacional de San Cristóbal de Huamanga (UNSCH)  
* **Asignatura / Contexto:** Calidad de Software / Proyecto de Fin de Ciclo  
* **Naturaleza del Proyecto:** Aplicación Web Single Page Application (SPA) 100% Serverless, gratuita y de alto impacto social orientada a la autogestión de la salud física y mental.

### Definición del Problema y Solución
En la actualidad, mantener un estilo de vida saludable representa un desafío debido al ritmo acelerado de la vida moderna y a la falta de herramientas que integren la salud física y mental de forma holística. La mayoría de las aplicaciones de salud obligan al usuario a completar tediosos formularios manuales de calorías, agua, ejercicio o niveles de estrés, lo que genera fricción y desistencia a mediano plazo.

**Aura Wellness** resuelve este problema eliminando la fricción de registro mediante el uso de **Inteligencia Artificial Empática**. En lugar de rellenar tablas, el usuario simplemente redacta un diario conversacional narrando cómo fue su día (ejemplo: *"Hoy almorcé una ensalada con pollo de 600 calorías, corrí 20 minutos de forma intensa pero me sentí muy estresado en el trabajo"*). El sistema procesa este texto mediante lenguaje natural, extrae de manera estructurada las métricas correspondientes, las almacena de forma persistente en tiempo real y ofrece recomendaciones personalizadas e inmediatas con un tono empático y constructivo que fomenta la salud y la autocompasión.

---

## 2. Arquitectura del Sistema

Aura Wellness ha sido diseñada bajo un paradigma **100% Serverless y Zero-Cost (costo cero)**. Al prescindir de servidores dedicados tradicionales (como backend en contenedores o máquinas virtuales en la nube), toda la lógica de presentación, procesamiento inicial y ruteo se ejecuta en el navegador del cliente a través de ensamblados WebAssembly de alto rendimiento.

### Diagrama de Flujo y Arquitectura
La comunicación y flujo de datos se estructuran de la siguiente manera:

```mermaid
graph TD
    User([Usuario]) -->|Interacción / Lenguaje Natural| UI[Blazor WebAssembly App]
    UI -->|JS Interop| Bridge[firebase-bridge.js]
    Bridge -->|SDK Client / TLS| Auth[Firebase Authentication]
    Bridge -->|SDK Client / TLS| Firestore[(Cloud Firestore)]
    UI -->|HttpClient POST / JSON Schema| Gemini[Google Gemini API v1beta / gemini-2.5-flash]
    Gemini -->|Structured Output JSON| UI
```

### Componentes de la Arquitectura

1. **Cliente Web (.NET Blazor WebAssembly):**
   Actúa como la base del sistema de cliente único. Renderiza la interfaz utilizando una estética premium basada en *glassmorphic dark mode* y microanimaciones de alto impacto visual. Maneja el estado de la sesión local, gestiona los modelos de dominio (`UserProfile.cs`, `DailyLog.cs`) y orquesta las llamadas hacia Firebase y Google AI.

2. **Puente de Interoperabilidad (JS Interop - `firebase-bridge.js`):**
   Dado que los SDK de Firebase de tipo nativo en C# pueden tener limitaciones o costos ocultos de compatibilidad en entornos WebAssembly puros, se desarrolló un puente JS (`JavaScript Interop`) altamente optimizado y tolerante a fallos. Este puente expone métodos asíncronos para interactuar con Firebase Authentication (manejo de sesiones persistentes locales) y Cloud Firestore. Además, implementa inicialización protegida mediante *getters* para asegurar un orden secuencial estricto en la carga de las bibliotecas de Firebase (Compat SDK).

3. **Backend Serverless (Firebase Services):**
   * **Firebase Auth:** Maneja de forma segura el registro, inicio de sesión y persistencia local de la sesión en el navegador sin almacenar contraseñas en texto plano ni requerir servidores para tokens JWT.
   * **Cloud Firestore:** Base de datos NoSQL documental utilizada para almacenar perfiles de usuario y diarios históricos (`daily_logs`) usando el identificador único (`UID`) de Firebase Auth.

4. **Motor Cognitivo (Google Gemini API - `gemini-2.5-flash`):**
   El servicio de Blazor (`GeminiService.cs`) se conecta mediante peticiones HTTP `POST` cifradas directamente a la API oficial de Google AI. Mediante la versión de endpoint `v1beta`, la aplicación saca el máximo provecho de **Structured Outputs (Salidas Estructuradas)**. Se envía un **JSON Schema** estricto junto con las instrucciones del sistema (`system_instruction`), garantizando que la IA responda obligatoriamente con una estructura JSON mapeable directamente a los modelos C#, eliminando el margen de error de parseo (controlando casos de omisión mediante valores nulos o por defecto).

---

## 3. Características Principales (Core Features)

Aura Wellness destaca por ofrecer una interfaz unificada donde convergen múltiples herramientas de bienestar diseñadas bajo mejores prácticas de UX/UI moderno:

### A. Dashboard Interactivo de Métricas
El corazón visual de la aplicación. Representa un centro de mando con tarjetas translúcidas de tipo cristal y gradientes armoniosos que muestran el progreso diario del usuario en tiempo real:
* **Calorías consumidas vs. Meta:** Con barra de progreso dinámica.
* **Minutos de ejercicio:** Dividido por sesiones y clasificado según intensidad.
* **Nivel de hidratación (ml):** Gráfico interactivo y botones rápidos para registrar `+250ml` o `+500ml` con un solo clic.
* **Calidad y horas de sueño:** Monitoreo simple con estados calificativos (Malo, Aceptable, Bueno, Excelente).
* **Nivel de estrés:** Muestra un indicador del 1 al 10 con advertencias de color si se superan los límites saludables.

### B. Chat con IA Empática (Compañero Emocional)
Una interfaz conversacional fluida que simula una sesión de acompañamiento. 
* **Extracción de Métricas:** Al finalizar un diálogo, el motor `gemini-2.5-flash` analiza el contenido del mensaje y extrae los datos paramétricos de nutrición, sueño, estrés, hidratación y fitness.
* **Personalidad Inclusiva y Empática:** Diseñada específicamente a través de prompts del sistema. Si el usuario reporta malos hábitos (como insomnio o ingesta excesiva de calorías), la IA responde con un tono cálido, comprensivo y motivador, ofreciendo opciones de compensación saludable en lugar de juzgar o recriminar al usuario.

### C. Diario Histórico Sincronizado
Un histórico de registros diarios persistido en Cloud Firestore. 
* **Optimización de Costos en Firestore:** Para evitar la creación de índices compuestos complejos que requieren tarifas adicionales en bases de datos empresariales, la aplicación consulta de forma plana por `userId` y realiza el ordenamiento cronológico descendente en la memoria del cliente utilizando algoritmos de alto rendimiento.
* **Integridad de Datos:** Almacena tanto el JSON estructurado extraído por la IA como el texto original digitado por el usuario (`RawInput`) para auditoría y futuras consultas.

### D. Biblioteca de Bienestar y Tip IA del Día
* **Biblioteca Estática:** Filtros rápidos por pestañas dinámicas (Sueño, Nutrición, Ejercicio, Hidratación, Estrés) que muestran tarjetas detalladas con tiempos de lectura estimados y dificultades de implementación.
* **Tip de IA Personalizado:** Un generador dinámico que consulta el historial acumulado en la base de datos de los últimos 3 días del usuario e invoca a Gemini para estructurar un consejo motivador exclusivo y adaptado a las carencias del usuario en ese instante (ejemplo: *"Aura nota que has dormido menos de 6 horas últimamente. Prioriza hoy descansar temprano..."*).

---

## 4. Tecnologías Utilizadas

| Capa del Sistema | Tecnología / Servicio | Versión / Detalle | Propósito en el Proyecto |
| :--- | :--- | :--- | :--- |
| **Frontend Core** | .NET Blazor WebAssembly | .NET 9.0 (C#) | Lógica del cliente, ruteo SPA y componentes modulares compilados a WASM. |
| **Diseño / Estilos** | HTML5 / CSS3 Vanilla | Premium Custom | Estética *glassmorphism*, gradientes vibrantes y adaptabilidad responsiva móvil. |
| **Iconografía** | FontAwesome CDN | v6.4.0 | Iconos premium interactivos vectoriales. |
| **Autenticación** | Firebase Authentication | v10.8.0 (Compat SDK) | Gestión de registro, inicio de sesión seguro y persistencia local de sesión. |
| **Base de Datos** | Cloud Firestore | v10.8.0 (Compat SDK) | Base de datos documental NoSQL distribuida para logs diarios y usuarios. |
| **Motor de IA** | Google Gemini API | `gemini-2.5-flash` | Procesamiento del lenguaje natural (NLP) y estructuración JSON Schema. |
| **Versionamiento API** | REST Endpoint v1beta | Google AI Service | Endpoint que soporta instrucciones del sistema y structured outputs nativos. |
| **Compilador / SDK** | dotnet CLI | SDK 9.0.308 | Compilación y optimización de tamaño de ensamblados para producción. |
| **Herramienta de Deploy**| Firebase CLI (Hosting) | Node.js based | Servir la aplicación en la nube de manera rápida y segura vía HTTPS. |

---

## 5. Consideraciones de Seguridad y Privacidad

El diseño arquitectónico de Aura Wellness respeta los estándares modernos de seguridad web:

1. **Políticas de Firestore (Security Rules):**
   La base de datos está protegida mediante reglas estrictas a nivel de servidor en Firebase, garantizando que un usuario autenticado únicamente pueda leer o escribir en documentos donde el `userId` coincida exactamente con su propio UID único generado por Firebase Auth:
   ```javascript
   rules_version = '2';
   service cloud.firestore {
     match /databases/{database}/documents {
       match /users/{userId} {
         allow read, write: if request.auth != null && request.auth.uid == userId;
       }
       match /daily_logs/{logId} {
         allow read, write: if request.auth != null && request.auth.uid == resource.data.userId || request.auth.uid == request.resource.data.userId;
       }
     }
   }
   ```

2. **Cifrado de API Keys:**
   Las llaves públicas de configuración de Firebase se consideran identificadores seguros para el cliente y se autoinicializan estáticamente. La Gemini API Key se almacena de forma segura en el archivo `appsettings.json` local del entorno cliente en el servidor de compilación.

3. **Cifrado en Tránsito:**
   Toda comunicación saliente desde el navegador hacia Cloud Firestore o la API de Gemini se ejecuta bajo protocolos de cifrado robusto TLS 1.3 (HTTPS), imposibilitando los ataques de tipo *Man-in-the-Middle* (MitM).

---

## 6. Guía de Instalación y Despliegue Local

Sigue estos sencillos pasos para clonar el repositorio, configurar el entorno y desplegar tu propia instancia de Aura Wellness en minutos:

### Paso 1: Requisitos Previos
Asegúrate de contar con las siguientes herramientas instaladas en tu sistema local:
* **.NET 9.0 SDK** (ejecuta `dotnet --version` para comprobarlo).
* **Node.js** (LTS recomendado para utilizar comandos de Firebase).

### Paso 2: Configurar las Credenciales de la Aplicación
Crea o edita el archivo `appsettings.json` dentro del directorio `wwwroot/` de tu proyecto (`wwwroot/appsettings.json`) y agrega tu clave de Gemini y configuración del entorno:
```json
{
  "Gemini": {
    "ApiKey": "TU_API_KEY_DE_GEMINI_AQUI"
  }
}
```

### Paso 3: Compilación y Publicación
Para compilar y optimizar la aplicación WebAssembly reduciendo el tamaño de las DLLs mediante el linker del compilador nativo de .NET, ejecuta:
```bash
dotnet publish -c Release -o dist
```
Este comando generará una compilación de producción optimizada y lista para producción en el directorio `dist/wwwroot`.

### Paso 4: Despliegue en Firebase Hosting
1. Instala las herramientas CLI de Firebase en caso de no tenerlas:
   ```bash
   npm install -g firebase-tools
   ```
2. Inicia sesión en tu cuenta de Firebase desde el terminal:
   ```bash
   npx firebase-tools login
   ```
3. Inicializa el despliegue a producción ejecutando el comando de hosting:
   ```bash
   npx firebase-tools deploy --only hosting
   ```
Al finalizar, la consola mostrará la URL pública segura de tipo `https://tu-proyecto.web.app` donde la aplicación ya estará en vivo a nivel global.

---
*Informe generado para fines académicos y de auditoría de calidad de software. UNSCH, 2026.*
