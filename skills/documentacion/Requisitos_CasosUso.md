# Documento de Requisitos y Casos de Uso: Aura Wellness

---

## 1. Requisitos Funcionales (RF)

Los requisitos funcionales detallan los comportamientos, acciones y procesos específicos que el sistema **Aura Wellness** debe realizar para satisfacer las necesidades del usuario final.

### 1.1. Módulo de Autenticación y Perfil de Usuario
* **RF-01: Registro de Nuevos Usuarios**  
  El sistema debe permitir a nuevos usuarios registrarse proporcionando correo electrónico, contraseña de al menos 6 caracteres y nombre completo. Al registrarse, se creará un perfil inicial en Firestore con valores de meta diarios predeterminados (2000 kcal, 2000 ml de agua, 8 horas de sueño, límite de estrés de 7).
* **RF-02: Inicio de Sesión Seguro**  
  El sistema debe validar las credenciales de los usuarios autenticándolos contra Firebase Authentication. En caso de credenciales incorrectas, debe mostrar mensajes de error amigables en español.
* **RF-03: Cierre de Sesión**  
  El sistema debe permitir al usuario invalidar su sesión activa de forma segura. Al hacerlo, se limpiará el estado local en WebAssembly y se le redirigirá inmediatamente a la pantalla de login.
* **RF-04: Persistencia de Sesión**  
  El sistema debe persistir el estado de la sesión activa de forma local en el navegador utilizando almacenamiento local seguro (`LOCAL persistence` de Firebase). Si un usuario ya autenticado cierra la pestaña y vuelve a ingresar a la aplicación, debe entrar directamente sin necesidad de reautenticarse.
* **RF-05: Protección de Rutas (Acceso Protegido)**  
  El sistema debe restringir el acceso a las páginas internas (`/`, `/chat`, `/history`, `/library`). Si un usuario no autenticado intenta acceder a estas rutas, el sistema debe bloquear la navegación y redirigirlo a la pantalla de Login de forma automática.

### 1.2. Módulo de Interacción IA (Chat)
* **RF-06: Procesamiento de Diarios en Lenguaje Natural**  
  El sistema debe ofrecer una caja de texto conversacional donde el usuario pueda redactar cómo fue su día. Al enviar el mensaje, el sistema debe transferir este texto a la API de Gemini para su procesamiento cognitivo.
* **RF-07: Extracción de Métricas Estructuradas (JSON Schema)**  
  El motor de IA (`gemini-2.5-flash`) debe extraer de manera obligatoria y estructurada los siguientes datos paramétricos en formato JSON:
  * **Dieta:** Comidas individuales con sus nombres, estimación de calorías, tipo (saludable/comida trampa), horario y un resumen cuantitativo.
  * **Ejercicio:** Nombre de entrenamientos individuales, duración en minutos e intensidad (baja, media, alta) con su resumen.
  * **Hidratación:** Cantidad total de agua ingerida en mililitros.
  * **Sueño:** Horas de descanso y calidad del sueño (pobre, aceptable, bueno, excelente).
  * **Estrés:** Nivel de estrés del 1 al 10 y notas cualitativas asociadas.
* **RF-08: Generación de Respuestas Empáticas**  
  La IA debe generar una respuesta dirigida al usuario que valide sus sentimientos y esfuerzos diarios. Si el usuario reporta malos hábitos o dificultades, la respuesta debe tener un tono motivador, dulce y no punitivo, sugiriendo mejoras de forma positiva.
* **RF-09: Autoguardado Automático en Firestore**  
  Las métricas extraídas del procesamiento del mensaje deben guardarse de forma transparente y asíncrona en Cloud Firestore asociándolas a la fecha en curso y al UID del usuario autenticado, actualizando automáticamente el estado del Dashboard.
* **RF-10: Asignación de Valores por Defecto**  
  Si el usuario no describe alguna de las métricas en su mensaje diario (ej. no menciona el sueño ni el agua), la IA debe asignar valores inteligentes por defecto (como `0` para agua o `null`/`0` para ejercicio) sin inventar información no provista.

### 1.3. Módulo de Dashboard y Métricas
* **RF-11: Visualización en Tiempo Real**  
  El sistema debe mostrar un panel de control con tarjetas de estilo *glassmorphism* que refleje el avance acumulado del día en curso comparándolo gráficamente con las metas del usuario.
* **RF-12: Registro Rápido de Hidratación**  
  El Dashboard debe proveer botones rápidos de registro rápido para incrementar la ingesta de agua diaria (`+250ml` y `+500ml`) con un solo toque, impactando la base de datos de inmediato.
* **RF-13: Historial Diario Organizado**  
  El sistema debe listar los registros de los últimos 30 días organizados de forma cronológica descendente. El ordenamiento debe ejecutarse en el lado del cliente para mitigar el consumo de consultas indexadas en Firestore.
* **RF-14: Configuración de Metas Diarias**  
  El usuario debe poder editar sus objetivos personales (meta de calorías, meta de hidratación en ml y meta de horas de sueño) desde la aplicación, guardándose permanentemente en su perfil de Firestore.

### 1.5. Módulo de Biblioteca de Bienestar
* **RF-15: Biblioteca Estática de Consejos**  
  El sistema debe renderizar un catálogo de consejos de salud prácticos categorizados. Cada consejo mostrará un título, contenido, categoría, nivel de dificultad y tiempo estimado de lectura.
* **RF-16: Filtrado en Tiempo Real**  
  El usuario debe poder filtrar la lista de consejos seleccionando categorías (Nutrición, Sueño, Ejercicio, Hidratación, Estrés) a través de pestañas interactivas rápidas.
* **RF-17: Generador Dinámico "Tip IA del Día"**  
  El sistema debe proveer un botón para invocar a la IA. La aplicación recuperará los logs de los últimos 3 días del usuario, compilará un resumen del comportamiento físico/emocional y solicitará a Gemini generar un consejo personalizado exclusivo de 2 o 3 oraciones de largo.

---

## 2. Requisitos No Funcionales (RNF)

Los requisitos no funcionales definen los atributos de calidad, restricciones técnicas y estándares de rendimiento bajo los cuales debe operar el sistema.

* **RNF-01: Rendimiento y Velocidad de Carga**  
  La aplicación Single Page Application (SPA) compilada a WebAssembly debe estar optimizada mediante la remoción de código muerto (*assembly trimming*) para garantizar que la descarga inicial de recursos en redes móviles 4G no supere los 4 segundos.
* **RNF-02: Seguridad en el Almacenamiento de API Keys**  
  La API Key de Google Gemini no debe almacenarse en el almacenamiento local del navegador (`localStorage`) para evitar ataques de robo de datos (*Cross-Site Scripting* - XSS). En su lugar, debe estar integrada de forma segura en los recursos internos de compilación (`appsettings.json`) de la aplicación Blazor.
* **RNF-03: Seguridad y Privacidad de los Datos (Aislamiento de Firestore)**  
  La base de datos Cloud Firestore debe contar con reglas de seguridad a nivel de servidor que impidan estrictamente a cualquier usuario no autenticado o autenticado leer, editar o eliminar registros que no pertenezcan a su propio Identificador Único (`UID`) de Firebase Auth.
* **RNF-04: Adaptabilidad e Interfaz Responsiva (Usabilidad)**  
  La interfaz debe ser 100% responsiva, adaptándose perfectamente a pantallas móviles, tablets y ordenadores. El menú lateral en ordenadores debe convertirse automáticamente en una elegante barra de navegación inferior nativa en dispositivos móviles de formato vertical.
* **RNF-05: Alta Disponibilidad e Integridad de Red (Disponibilidad)**  
  El servicio de alojamiento (Firebase Hosting) debe garantizar una disponibilidad del 99.9% anual y servir todos los activos a través de una conexión cifrada obligatoria mediante HTTPS con protocolo TLS 1.3.

---

## 3. Identificación de Casos de Uso

Todos los casos de uso descritos tienen como **Actor Principal** al **Usuario Autenticado** de Aura Wellness.

### Módulo: Autenticación
* **CU-01: Registrar Usuario**
  * **Objetivo:** Permitir al usuario crear una cuenta en la aplicación e inicializar su perfil de bienestar en la base de datos Firestore.
* **CU-02: Iniciar Sesión**
  * **Objetivo:** Validar la identidad del usuario y permitirle el acceso a las funciones de su espacio de bienestar privado.
* **CU-03: Cerrar Sesión**
  * **Objetivo:** Finalizar la sesión de forma segura y volver al estado de no autenticado.

### Módulo: Diario & Chat
* **CU-04: Registrar Log Diario vía Chat**
  * **Objetivo:** Enviar un mensaje de texto narrando el día, procesar las métricas de salud con Gemini AI de forma estructurada, recibir respuesta empática y almacenar los datos automáticamente.
* **CU-05: Consultar Historial de Registros**
  * **Objetivo:** Visualizar en una bitácora detallada los logs guardados cronológicamente de los últimos días.

### Módulo: Métricas & Dashboard
* **CU-06: Ver Dashboard Diario**
  * **Objetivo:** Monitorear el progreso diario de las métricas consumidas en tiempo real.
* **CU-07: Registro Rápido de Agua**
  * **Objetivo:** Aumentar en 250ml o 500ml el agua diaria de manera inmediata desde el Dashboard.
* **CU-08: Editar Preferencias y Metas**
  * **Objetivo:** Personalizar las metas de hidratación, calorías y sueño según las aspiraciones actuales del usuario.

### Módulo: Biblioteca
* **CU-09: Buscar Consejos de Salud**
  * **Objetivo:** Explorar la biblioteca de tips estáticos filtrando por las diversas categorías de salud.
* **CU-10: Obtener Consejo Dinámico de IA**
  * **Objetivo:** Solicitar a Aura un tip personalizado adaptado a los últimos hábitos registrados por el usuario.

---

## 4. Diagrama de Casos de Uso (UML / Mermaid)

A continuación se ilustra la relación entre el Actor Principal (Usuario) y los casos de uso mapeados en los componentes internos del sistema:

```mermaid
graph LR
    subgraph Actor Principal
        U((Usuario))
    end

    subgraph Módulo Autenticación
        CU01[CU-01: Registrar Cuenta]
        CU02[CU-02: Iniciar Sesión]
        CU03[CU-03: Cerrar Sesión]
    end

    subgraph Módulo Diario y Chat IA
        CU04[CU-04: Registrar Log Diario vía Chat]
        CU05[CU-05: Consultar Historial]
    end

    subgraph Módulo Dashboard y Metas
        CU06[CU-06: Ver Dashboard Diario]
        CU07[CU-07: Registro Rápido de Agua]
        CU08[CU-08: Editar Metas Diarias]
    end

    subgraph Módulo Biblioteca
        CU09[CU-09: Filtrar Tips Estáticos]
        CU10[CU-10: Generar Tip IA del Día]
    end

    U --> CU01
    U --> CU02
    U --> CU03
    U --> CU06
    U --> CU07
    U --> CU08
    U --> CU04
    U --> CU05
    U --> CU09
    U --> CU10
```

---
*Documento estructurado bajo estándares de Ingeniería de Software para Aura Wellness, 2026.*
