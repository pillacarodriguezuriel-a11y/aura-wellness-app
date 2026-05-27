/**
 * Aura Wellness - Firebase JavaScript Bridge
 * Configuración estática autoinicializada con credenciales de producción
 */

// ==========================================
// CONFIGURACIÓN DE FIREBASE DE PRODUCCIÓN
// ==========================================
if (typeof firebaseConfig === 'undefined') {
    console.warn("Advertencia: firebaseConfig no está definido globalmente. Usando plantilla de desarrollo.");
    var firebaseConfig = {
        apiKey: "TU_FIREBASE_API_KEY_AQUI",
        authDomain: "TU_FIREBASE_AUTH_DOMAIN_AQUI",
        projectId: "TU_FIREBASE_PROJECT_ID_AQUI",
        storageBucket: "TU_FIREBASE_STORAGE_BUCKET_AQUI",
        messagingSenderId: "TU_FIREBASE_MESSAGING_SENDER_ID_AQUI",
        appId: "TU_FIREBASE_APP_ID_AQUI"
    };
}

// Inicialización de Firebase respetando instancias activas
if (typeof firebase !== 'undefined' && firebase.apps.length === 0) {
    firebase.initializeApp(firebaseConfig);
}

var FirebaseBridge = {
    get auth() {
        return typeof firebase !== 'undefined' ? firebase.auth() : null;
    },
    get db() {
        return typeof firebase !== 'undefined' ? firebase.firestore() : null;
    },
    dotnetAuthHelper: null,

    /**
     * Registra el callback de Blazor para cambios en el estado de autenticación
     */
    subscribeToAuthChanges: function (dotnetHelper) {
        this.dotnetAuthHelper = dotnetHelper;
        
        // Configurar persistencia local de sesión en el navegador
        this.auth.setPersistence(firebase.auth.Auth.Persistence.LOCAL);

        this.auth.onAuthStateChanged(async (user) => {
            if (user) {
                const userData = {
                    uid: user.uid,
                    email: user.email,
                    displayName: user.displayName || "Usuario de Aura",
                    photoURL: user.photoURL || ""
                };
                await this.dotnetAuthHelper.invokeMethodAsync("OnAuthStateChanged", JSON.stringify(userData));
            } else {
                await this.dotnetAuthHelper.invokeMethodAsync("OnAuthStateChanged", null);
            }
        });
    },

    /**
     * Iniciar sesión con email y contraseña
     */
    loginWithEmail: async function (email, password) {
        try {
            const userCredential = await this.auth.signInWithEmailAndPassword(email, password);
            const user = userCredential.user;
            return JSON.stringify({
                success: true,
                user: {
                    uid: user.uid,
                    email: user.email,
                    displayName: user.displayName || "Usuario de Aura",
                    photoURL: user.photoURL || ""
                }
            });
        } catch (error) {
            return JSON.stringify({
                success: false,
                errorMessage: this.mapAuthError(error.code)
            });
        }
    },

    /**
     * Registrar usuario con email, contraseña y nombre
     */
    registerWithEmail: async function (email, password, displayName) {
        try {
            const userCredential = await this.auth.createUserWithEmailAndPassword(email, password);
            const user = userCredential.user;

            await user.updateProfile({ displayName: displayName });

            // Crear documento de perfil inicial del usuario en Firestore
            const initialProfile = {
                uid: user.uid,
                email: user.email,
                displayName: displayName,
                createdAt: firebase.firestore.FieldValue.serverTimestamp(),
                preferences: {
                    waterGoalMl: 2000,
                    sleepGoalHours: 8,
                    caloriesGoal: 2000,
                    stressThreshold: 7
                }
            };

            await this.db.collection("users").doc(user.uid).set(initialProfile);

            return JSON.stringify({
                success: true,
                user: {
                    uid: user.uid,
                    email: user.email,
                    displayName: displayName,
                    photoURL: ""
                }
            });
        } catch (error) {
            return JSON.stringify({
                success: false,
                errorMessage: this.mapAuthError(error.code)
            });
        }
    },

    /**
     * Cerrar sesión
     */
    logout: async function () {
        try {
            await this.auth.signOut();
            return true;
        } catch (error) {
            console.error("Error al cerrar sesión:", error);
            return false;
        }
    },

    /**
     * Guarda o actualiza el registro diario en Firestore
     */
    saveDailyLog: async function (userId, date, logDataJson) {
        try {
            const logData = JSON.parse(logDataJson);
            const docId = `${userId}_${date}`;
            
            logData.timestamp = firebase.firestore.FieldValue.serverTimestamp();
            logData.userId = userId;
            logData.date = date;

            await this.db.collection("daily_logs").doc(docId).set(logData, { merge: true });
            return true;
        } catch (error) {
            console.error("Error al guardar el log diario:", error);
            return false;
        }
    },

    /**
     * Obtiene el registro diario de una fecha específica
     */
    getDailyLog: async function (userId, date) {
        try {
            const docId = `${userId}_${date}`;
            const doc = await this.db.collection("daily_logs").doc(docId).get();
            if (doc.exists) {
                return JSON.stringify({ success: true, data: doc.data() });
            } else {
                return JSON.stringify({ success: false, reason: "notFound" });
            }
        } catch (error) {
            console.error("Error al obtener el log diario:", error);
            return JSON.stringify({ success: false, errorMessage: error.message });
        }
    },

    getLogsHistory: async function (userId) {
        try {
            const snapshot = await this.db.collection("daily_logs")
                .where("userId", "==", userId)
                .limit(30)
                .get();

            const logs = [];
            snapshot.forEach(doc => {
                logs.push(doc.data());
            });

            // Ordenar en memoria del cliente por fecha descendente
            logs.sort((a, b) => b.date.localeCompare(a.date));

            return JSON.stringify({ success: true, logs: logs });
        } catch (error) {
            console.error("Error al obtener el historial:", error);
            return JSON.stringify({ success: false, errorMessage: error.message });
        }
    },

    /**
     * Obtiene el perfil/preferencias del usuario de Firestore
     */
    getUserPreferences: async function (userId) {
        try {
            const doc = await this.db.collection("users").doc(userId).get();
            if (doc.exists) {
                const data = doc.data();
                return JSON.stringify({ success: true, preferences: data.preferences });
            } else {
                return JSON.stringify({ success: false, reason: "notFound" });
            }
        } catch (error) {
            console.error("Error al obtener preferencias:", error);
            return JSON.stringify({ success: false, errorMessage: error.message });
        }
    },

    /**
     * Actualiza las metas/preferencias del usuario
     */
    saveUserPreferences: async function (userId, preferencesJson) {
        try {
            const preferences = JSON.parse(preferencesJson);
            await this.db.collection("users").doc(userId).update({
                preferences: preferences
            });
            return true;
        } catch (error) {
            console.error("Error al guardar preferencias:", error);
            return false;
        }
    },

    /**
     * Mapea códigos de error de Firebase Auth a mensajes amigables en español
     */
    mapAuthError: function (code) {
        switch (code) {
            case 'auth/invalid-email':
                return 'El correo electrónico ingresado no es válido.';
            case 'auth/user-disabled':
                return 'Esta cuenta ha sido inhabilitada.';
            case 'auth/user-not-found':
            case 'auth/wrong-password':
            case 'auth/invalid-credential':
                return 'Correo electrónico o contraseña incorrectos.';
            case 'auth/email-already-in-use':
                return 'El correo electrónico ya está registrado por otro usuario.';
            case 'auth/weak-password':
                return 'La contraseña es muy débil. Debe tener al menos 6 caracteres.';
            default:
                return 'Ocurrió un error en la autenticación. Por favor, intenta de nuevo.';
        }
    }
};

window.FirebaseBridge = FirebaseBridge;
