# Especificación Formal de Casos de Uso Críticos: Aura Wellness

---

## 1. CU-01 / CU-02: Registro de Usuario e Inicio de Sesión

| Atributo | Detalle de la Especificación |
| :--- | :--- |
| **Código y Nombre** | **CU-01 / CU-02: Registro de Usuario e Inicio de Sesión** |
| **Actor Principal** | Usuario No Autenticado |
| **Descripción Breve** | Permite a un nuevo usuario crear una cuenta con su correo electrónico y contraseña (inicializando sus metas en Firestore) o permite a un usuario existente iniciar sesión de forma segura para acceder al Dashboard. |
| **Precondiciones** | 1. El usuario debe tener acceso a internet.<br>2. La aplicación debe estar cargada en la pantalla de acceso protegido `/login`. |
| **Flujo Principal** | **Para Registro (CU-01):**<br>1. El usuario selecciona la pestaña de "Registrarse".<br>2. Ingresa su nombre completo, correo electrónico y una contraseña segura.<br>3. Hace clic en el botón "Registrarse".<br>4. El sistema envía las credenciales a Firebase Auth.<br>5. Firebase Auth registra la cuenta y devuelve el identificador único (`UID`).<br>6. El sistema crea un documento en la colección `/users/{UID}` con los datos del perfil y las metas predeterminadas de salud.<br>7. El sistema guarda la sesión persistente de forma local (`LOCAL persistence`).<br>8. El sistema redirige al usuario a la pantalla del Dashboard.<br><br>**Para Inicio de Sesión (CU-02):**<br>1. El usuario selecciona la pestaña de "Iniciar Sesión".<br>2. Introduce su correo electrónico y contraseña.<br>3. Presiona el botón "Ingresar".<br>4. El sistema valida las credenciales contra Firebase Auth.<br>5. Firebase Auth aprueba las credenciales y devuelve el perfil del usuario.<br>6. El sistema guarda la sesión localmente y redirige al usuario al Dashboard. |
| **Flujos Alternativos / Excepciones** | **3a. Contraseña muy corta (< 6 caracteres):**<br>&nbsp;&nbsp;&nbsp;&nbsp;1. El sistema intercepta el intento de envío.<br>&nbsp;&nbsp;&nbsp;&nbsp;2. Muestra el error: *"La contraseña es muy débil. Debe tener al menos 6 caracteres."* y detiene el flujo.<br>**4a. Credenciales incorrectas o inexistentes:**<br>&nbsp;&nbsp;&nbsp;&nbsp;1. Firebase Auth responde con error `auth/wrong-password` o `auth/user-not-found`.<br>&nbsp;&nbsp;&nbsp;&nbsp;2. El puente de JS captura el código y devuelve el mensaje amigable: *"Correo electrónico o contraseña incorrectos."* en pantalla.<br>**5a. Correo ya en uso:**<br>&nbsp;&nbsp;&nbsp;&nbsp;1. Firebase Auth responde con error `auth/email-already-in-use`.<br>&nbsp;&nbsp;&nbsp;&nbsp;2. El sistema avisa: *"El correo electrónico ya está registrado por otro usuario."* e invita a iniciar sesión. |
| **Postcondiciones** | El usuario queda autenticado globalmente en el cliente Blazor. El `UID` de Firebase Auth queda disponible para restringir y consultar la base de datos de manera exclusiva en las siguientes vistas. |

---

## 2. CU-04: Registrar Día mediante Chat con IA (Procesamiento de Lenguaje Natural)

| Atributo | Detalle de la Especificación |
| :--- | :--- |
| **Código y Nombre** | **CU-04: Registrar Log Diario vía Chat con IA** |
| **Actor Principal** | Usuario Autenticado |
| **Descripción Breve** | El usuario redacta cómo fue su día en texto libre. El sistema analiza el mensaje con Gemini, extrae métricas de salud detalladas en formato estructurado de manera automatizada y guarda la información en Firestore para actualizar el Dashboard de inmediato. |
| **Precondiciones** | 1. El usuario debe estar autenticado.<br>2. El usuario debe encontrarse en la pantalla de "Acompañante Aura" (`/chat`). |
| **Flujo Principal** | 1. El usuario ingresa un texto informal describiendo sus hábitos físicos y emocionales del día.<br>2. Presiona el botón "Enviar".<br>3. El sistema añade el mensaje al panel de chat y muestra un indicador de carga animado (*"Aura está procesando..."*).<br>4. El sistema consulta de manera asíncrona a Firestore si existen registros del día anterior del usuario para enviarlo como contexto.<br>5. El sistema realiza una llamada HTTP POST segura al endpoint de **Gemini v1beta** (`gemini-2.5-flash`) enviando el mensaje del usuario, las directrices empáticas del sistema y el **JSON Schema** estructurado.<br>6. El servidor de Google Gemini procesa el mensaje y devuelve un JSON estricto que mapea perfectamente al modelo `DailyLog` de C#.<br>7. El sistema deserializa la respuesta, añade el mensaje de respuesta empática de Aura en pantalla e interrumpe el indicador de carga.<br>8. El sistema guarda de forma automática e inmediata el objeto `DailyLog` en la colección `/daily_logs/{UID}_{FECHA}` de Firestore.<br>9. El estado global se actualiza, y al regresar al Dashboard las métricas se ven reflejadas. |
| **Flujos Alternativos / Excepciones** | **5a. Omisión de métricas por el usuario (ej. no menciona hidratación):**<br>&nbsp;&nbsp;&nbsp;&nbsp;1. Gemini procesa las directrices y asigna automáticamente valores nulos o neutros (`totalMl: 0`) para los campos no provistos.<br>&nbsp;&nbsp;&nbsp;&nbsp;2. El flujo principal continúa sin mostrar alertas de datos incompletos.<br>**6a. Error de red o API de Gemini caída (400 / 500 / Sin conexión):**<br>&nbsp;&nbsp;&nbsp;&nbsp;1. El sistema captura la excepción HTTP en `GeminiService.cs`.<br>&nbsp;&nbsp;&nbsp;&nbsp;2. Escribe una respuesta empática genérica en pantalla: *"Lo siento mucho, he tenido un inconveniente procesando tu mensaje. ¿Podrías volver a describirme tu día?"*.<br>&nbsp;&nbsp;&nbsp;&nbsp;3. No se realiza ningún guardado parcial para evitar corromper el Dashboard. |
| **Postcondiciones** | Se registra o actualiza el documento diario en la base de datos Firestore y las métricas quedan integradas de inmediato para las consultas del panel de mando de Aura Wellness. |

---

## 3. CU-05: Consultar Diario Histórico

| Atributo | Detalle de la Especificación |
| :--- | :--- |
| **Código y Nombre** | **CU-05: Consultar Diario Histórico** |
| **Actor Principal** | Usuario Autenticado |
| **Descripción Breve** | El usuario accede a la vista de historial para revisar el avance de sus hábitos, entrenamientos, alimentación y niveles de estrés registrados en los últimos 30 días, presentados de forma cronológica descendente. |
| **Precondiciones** | 1. El usuario debe estar autenticado.<br>2. Debe existir al menos un registro diario guardado previamente en Cloud Firestore. |
| **Flujo Principal** | 1. El usuario selecciona la opción "Historial" en el menú de navegación.<br>2. El sistema efectúa una consulta de lectura plana a la colección `/daily_logs` buscando coincidencias con el `userId` actual.<br>3. Firestore devuelve los documentos JSON (con un tope seguro de hasta 30 días).<br>4. El cliente Blazor ejecuta un ordenamiento de alto rendimiento en la memoria del navegador utilizando orden cronológico inverso (`logs.sort((a,b) => b.date.localeCompare(a.date))`).<br>5. El sistema renderiza una línea de tiempo estética con tarjetas translúcidas plegables marcadas con gradientes de color.<br>6. El usuario visualiza resúmenes rápidos de agua, calorías y sueño.<br>7. El usuario puede hacer clic en cualquier fecha para expandir la tarjeta y leer las comidas completas, sesiones de ejercicio y la respuesta empática que Aura le dio ese día. |
| **Flujos Alternativos / Excepciones** | **3a. El usuario no posee registros históricos guardados:**<br>&nbsp;&nbsp;&nbsp;&nbsp;1. Firestore devuelve una colección vacía.<br>&nbsp;&nbsp;&nbsp;&nbsp;2. El sistema oculta la línea de tiempo y renderiza una pantalla de bienvenida amigable con el mensaje: *"¡Aún no tienes registros guardados! Escríbele a Aura en el chat para registrar tu primer día."* e incluye un botón de acceso directo. |
| **Postcondiciones** | El usuario visualiza el desglose exacto de su evolución física y mental a lo largo de las semanas sin sobrecargar el límite de lectura ni generar cargos adicionales por la creación de índices compuestos de Firestore. |

---

## 4. CU-10: Generar Consejo IA del Día en la Biblioteca

| Atributo | Detalle de la Especificación |
| :--- | :--- |
| **Código y Nombre** | **CU-10: Generar Consejo IA del Día** |
| **Actor Principal** | Usuario Autenticado |
| **Descripción Breve** | Genera una sugerencia de bienestar inteligente y sumamente personalizada para el usuario analizando el comportamiento de sus últimas 3 bitácoras de hábitos mediante Gemini, resaltando mejoras o reforzando conductas positivas. |
| **Precondiciones** | 1. El usuario debe estar autenticado.<br>2. El usuario debe encontrarse en la pantalla de "Biblioteca" (`/library`). |
| **Flujo Principal** | 1. El usuario hace clic en el botón "Consejo IA del Día".<br>2. El sistema deshabilita el botón temporalmente y activa una animación de carga con destellos de varita mágica.<br>3. El sistema consulta a Firestore los logs guardados por el usuario y los compila en un resumen textual compacto (últimos 3 días).<br>4. El sistema invoca al servicio `GeminiService.GeneratePersonalizedTipAsync(historySummary)`.<br>5. El motor de IA analiza los datos de hábitos (ejemplo: déficit de sueño de 5 horas o excesos de calorías trampa) y redacta un consejo adaptado, motivador y directo de máximo 3 oraciones en español.<br>6. El sistema recibe la respuesta, habilita el botón y renderiza un panel destacado y dinámico sobre la biblioteca de tips.<br>7. El usuario lee su recomendación y puede cerrarla con el botón "x". |
| **Flujos Alternativos / Excepciones** | **3a. El usuario es nuevo y no tiene ningún registro en su historial:**<br>&nbsp;&nbsp;&nbsp;&nbsp;1. El sistema compila el resumen como *"Sin historial previo."*.<br>&nbsp;&nbsp;&nbsp;&nbsp;2. Gemini interpreta el texto y genera un tip de bienvenida inspiracional estándar sobre hábitos (hidratación y paseos cortos).<br>**5a. Error de respuesta de Gemini (Conexión fallida o error HTTP):**<br>&nbsp;&nbsp;&nbsp;&nbsp;1. El sistema captura la excepción en el catch del componente.<br>&nbsp;&nbsp;&nbsp;&nbsp;2. Muestra un consejo por defecto y amigable para salvaguardar la UI: *"Recuerda dar un paseo corto hoy y tomar un vaso de agua. ¡Tu cuerpo te lo agradecerá!"*.<br>&nbsp;&nbsp;&nbsp;&nbsp;3. El botón vuelve a estar interactivo. |
| **Postcondiciones** | El usuario obtiene valor práctico inmediato adaptado a su comportamiento diario en tiempo real sin requerir configuraciones de credenciales locales en su máquina. |

---
*Especificaciones formales redactadas para auditoría de sistemas e ingeniería de requerimientos. UNSCH, 2026.*
