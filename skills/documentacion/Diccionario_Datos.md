# Diccionario de Datos: Aura Wellness
**Modelado de Persistencia NoSQL en Cloud Firestore**

---

## 1. Introducción al Modelo de Datos

**Aura Wellness** utiliza **Google Cloud Firestore** como su base de datos principal de persistencia de datos. Al ser Firestore una base de datos NoSQL orientada a documentos, la información se almacena de forma jerárquica y flexible en colecciones de documentos JSON.

A diferencia del paradigma relacional clásico (SQL), que utiliza llaves foráneas y normalización estricta para evitar la redundancia (lo que requiere costosos joins en tiempo de ejecución), en el modelado NoSQL de Aura Wellness se utiliza una **desnormalización estratégica**. Los datos anidados y los resúmenes acumulados se almacenan directamente dentro de sub-objetos anidados (`Maps`) e incrementos de arreglos en un único documento. Esto permite:
* Reducir el número de lecturas a la base de datos (optimizando costos en el *Free Tier*).
* Recuperar toda la información de un día del usuario en una sola operación atómica de lectura con complejidad de acceso constante $O(1)$.
* Asegurar una escalabilidad horizontal masiva sin caídas de latencia.

---

## 2. Estructura de Colecciones y Diccionario

A continuación se detalla formalmente el esquema de datos documental del sistema.

### 2.1. Colección: `/users`
* **Descripción:** Almacena la información de perfil básica de los usuarios registrados y sus preferencias individuales de metas de bienestar diarias.
* **Lógica del ID del Documento:** El ID coincide exactamente con el identificador único de usuario (`UID`) provisto y validado por **Firebase Authentication** al crear la cuenta.

| Nombre del Campo | Tipo de Dato | ¿Requerido? | Descripción |
| :--- | :--- | :---: | :--- |
| `uid` | String | Sí | Identificador Único de Usuario (coincide con el ID del documento). |
| `email` | String | Sí | Correo electrónico del usuario (clave de acceso). |
| `displayName` | String | Sí | Nombre completo del usuario para la personalización de saludos de la IA. |
| `createdAt` | Timestamp | Sí | Fecha y hora en el servidor de creación e inicialización de la cuenta. |
| `preferences` | Map (Objeto) | Sí | Sub-esquema anidado con los objetivos diarios del usuario. |
| `preferences.waterGoalMl` | Number (Int) | Sí | Meta diaria de ingesta de agua configurada en mililitros (Por defecto: `2000`). |
| `preferences.sleepGoalHours`| Number (Int) | Sí | Meta diaria de horas de sueño deseadas (Por defecto: `8`). |
| `preferences.caloriesGoal` | Number (Int) | Sí | Meta diaria de calorías en kilocalorías a consumir (Por defecto: `2000`). |
| `preferences.stressThreshold`| Number (Int) | Sí | Límite máximo de nivel de estrés tolerable del 1 al 10 (Por defecto: `7`). |

---

### 2.2. Colección: `/daily_logs`
* **Descripción:** Colección crítica del sistema. Contiene los diarios registrados por los usuarios en lenguaje natural junto con el desglose pormenorizado y estructurado de las métricas extraídas por Gemini AI y su respectiva respuesta motivadora.
* **Lógica del ID del Documento:** ID Compuesto con el formato `{userId}_{YYYY-MM-DD}` (ejemplo: `w3n8P9bQ_2026-05-24`). Esta combinación previene la duplicidad de registros para un mismo usuario en una misma fecha y permite accesos atómicos directos e inmediatos.

| Nombre del Campo | Tipo de Dato | ¿Requerido? | Descripción |
| :--- | :--- | :---: | :--- |
| `userId` | String | Sí | UID del usuario creador (para aislar consultas del historial). |
| `date` | String | Sí | Fecha del registro diario en formato plano `YYYY-MM-DD`. |
| `timestamp` | Timestamp | Sí | Sello de tiempo de la base de datos de creación o actualización del log. |
| `rawInput` | String | Sí | Texto en lenguaje natural original digitado por el usuario en el chat. |
| `empatheticResponse` | String | Sí | Mensaje empático y motivador redactado por Aura (IA) para el usuario. |
| `diet` | Map (Objeto) | Sí | Sub-esquema anidado que consolida las métricas de alimentación. |
| `diet.meals` | Array (Maps) | Sí | Colección de comidas registradas a lo largo del día. |
| `diet.meals[].name` | String | Sí | Nombre del alimento o plato (ejemplo: *"Pizza de Pepperoni"*). |
| `diet.meals[].calories` | Number (Int) | Sí | Calorías estimadas aportadas por la porción. |
| `diet.meals[].type` | String | Sí | Clasificación de calidad de comida (`"healthy"` o `"cheat"`). |
| `diet.meals[].time` | String | Sí | Momento del día de la comida (`"mañana"`, `"tarde"`, `"noche"`). |
| `diet.summary` | Map (Objeto) | Sí | Resumen cuantitativo de la alimentación del día. |
| `diet.summary.totalCalories`| Number (Int) | Sí | Sumatoria total de calorías consumidas en la jornada. |
| `diet.summary.healthyCount` | Number (Int) | Sí | Conteo de porciones de alimentos saludables ingeridas. |
| `diet.summary.cheatCount` | Number (Int) | Sí | Conteo de porciones de alimentos trampa ingeridas. |
| `exercise` | Map (Objeto) | Sí | Sub-esquema anidado que consolida las métricas de fitness. |
| `exercise.workouts` | Array (Maps) | Sí | Colección de rutinas de ejercicio desarrolladas. |
| `exercise.workouts[].name` | String | Sí | Tipo o nombre de la actividad (ejemplo: *"Running"*, *"Fuerza"*). |
| `exercise.workouts[].durationMinutes`| Number (Int)| Sí | Duración neta del entrenamiento expresada en minutos. |
| `exercise.workouts[].intensity`| String | Sí | Nivel de intensidad del esfuerzo (`"low"`, `"medium"`, `"high"`). |
| `exercise.summary` | Map (Objeto) | Sí | Resumen cuantitativo de la actividad física del día. |
| `exercise.summary.totalDuration`| Number (Int) | Sí | Minutos totales acumulados invertidos en ejercicio físico. |
| `exercise.summary.sessionsCount`| Number (Int) | Sí | Cantidad total de rutinas deportivas diferentes iniciadas. |
| `hydration` | Map (Objeto) | Sí | Sub-esquema anidado que consolida las métricas de agua. |
| `hydration.totalMl` | Number (Int) | Sí | Mililitros totales de agua registrados durante la jornada. |
| `sleep` | Map (Objeto) | Sí | Sub-esquema anidado que consolida el registro del sueño. |
| `sleep.hours` | Number (Float)| Sí | Cantidad de horas descansadas (ejemplo: `7.5` horas). |
| `sleep.quality` | String | Sí | Calificación de calidad de sueño (`"poor"`, `"fair"`, `"good"`, `"excellent"`). |
| `stress` | Map (Objeto) | Sí | Sub-esquema anidado que consolida la tensión emocional. |
| `stress.level` | Number (Int) | Sí | Calificación cuantitativa del nivel de estrés del 1 al 10. |
| `stress.notes` | String | No | Notas contextuales cualitativas de la tensión del usuario. |

---

### 2.3. Colección: `/tips_library`
* **Descripción:** Tabla catálogo que nutre las guías estáticas rápidas y la base de filtrado inicial en el módulo de biblioteca.
* **Lógica del ID del Documento:** Autogenerado al azar de forma única por Cloud Firestore al insertar los documentos semilla.

| Nombre del Campo | Tipo de Dato | ¿Requerido? | Descripción |
| :--- | :--- | :---: | :--- |
| `title` | String | Sí | Título conciso del tip de bienestar (ej. *"La regla 10-3-2-1-0"*). |
| `content` | String | Sí | Texto descriptivo detallado con la justificación biológica y pasos a seguir. |
| `category` | String | Sí | Categoría clasificatoria del tip (`"sueño"`, `"nutrición"`, `"ejercicio"`, `"hidratación"`, `"estrés"`). |
| `difficulty` | String | Sí | Nivel de complejidad de adherencia (`"Principiante"`, `"Intermedio"`, `"Avanzado"`). |
| `timeToReadMinutes` | Number (Int) | Sí | Estimación del tiempo necesario para leer la tarjeta en minutos. |

---

## 3. Reglas de Seguridad y Acceso (Resumen)

Para cumplir con las normas estrictas de privacidad (como GDPR o HIPAA) y certificar la calidad de software a nivel de seguridad cloud, **las colecciones están blindadas mediante Firebase Security Rules**. Estas reglas son interpretadas y ejecutadas del lado del servidor de Google antes de conceder cualquier dato al cliente Blazor:

```javascript
rules_version = '2';
service cloud.firestore {
  match /databases/{database}/documents {
    
    // Regla de Aislamiento para Usuarios: Solo el propio usuario puede leer y escribir su meta/perfil
    match /users/{userId} {
      allow read, write: if request.auth != null && request.auth.uid == userId;
    }
    
    // Regla de Aislamiento para Logs: Solo se permite leer/escribir si coincide con el UID
    match /daily_logs/{logId} {
      allow read, write: if request.auth != null && 
        (resource == null || resource.data.userId == request.auth.uid) &&
        (request.resource == null || request.resource.data.userId == request.auth.uid);
    }
    
    // Regla de Catálogo: La biblioteca de tips es de lectura pública, pero nadie del cliente puede escribir en ella
    match /tips_library/{tipId} {
      allow read: if true;
      allow write: if false;
    }
  }
}
```

---
*Diccionario de datos formalizado bajo mejores prácticas y estándares de persistencia en la nube NoSQL. UNSCH, 2026.*
