using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using AuraWellness.Models;

namespace AuraWellness.Services
{
    public class FirebaseService : IFirebaseService, IDisposable
    {
        private readonly IJSRuntime _jsRuntime;
        private DotNetObjectReference<FirebaseService>? _dotNetRef;
        
        public event Action<UserSession?>? OnAuthChanged;
        public UserSession? CurrentUser { get; private set; }

        public FirebaseService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        /// <summary>
        /// Inicializa el cliente Firebase (Retorna true inmediatamente, la inicialización ocurre en JS)
        /// </summary>
        public Task<bool> InitializeAsync(string firebaseConfigJson)
        {
            return Task.FromResult(true);
        }

        /// <summary>
        /// Se suscribe a los cambios del estado de autenticación en Firebase
        /// </summary>
        public async Task SubscribeToAuthChangesAsync()
        {
            _dotNetRef = DotNetObjectReference.Create(this);
            await _jsRuntime.InvokeVoidAsync("FirebaseBridge.subscribeToAuthChanges", _dotNetRef);
        }

        /// <summary>
        /// Método invocado desde JavaScript (firebase-bridge.js) cuando onAuthStateChanged se dispara.
        /// </summary>
        [JSInvokable]
        public void OnAuthStateChanged(string? userDataJson)
        {
            if (!string.IsNullOrEmpty(userDataJson))
            {
                try
                {
                    CurrentUser = JsonSerializer.Deserialize<UserSession>(userDataJson);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al deserializar el usuario de sesión: {ex.Message}");
                    CurrentUser = null;
                }
            }
            else
            {
                CurrentUser = null;
            }

            // Disparar evento a la UI de Blazor para re-renderizar componentes reactivos
            OnAuthChanged?.Invoke(CurrentUser);
        }

        /// <summary>
        /// Iniciar sesión
        /// </summary>
        public async Task<AuthResponse> LoginAsync(string email, string password)
        {
            try
            {
                var resultJson = await _jsRuntime.InvokeAsync<string>("FirebaseBridge.loginWithEmail", email, password);
                var response = JsonSerializer.Deserialize<AuthResponse>(resultJson) ?? new AuthResponse { Success = false };
                
                if (response.Success && response.User != null)
                {
                    CurrentUser = response.User;
                }

                return response;
            }
            catch (Exception ex)
            {
                return new AuthResponse
                {
                    Success = false,
                    ErrorMessage = $"Error del sistema: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Registro de usuario
        /// </summary>
        public async Task<AuthResponse> RegisterAsync(string email, string password, string displayName)
        {
            try
            {
                var resultJson = await _jsRuntime.InvokeAsync<string>("FirebaseBridge.registerWithEmail", email, password, displayName);
                var response = JsonSerializer.Deserialize<AuthResponse>(resultJson) ?? new AuthResponse { Success = false };

                if (response.Success && response.User != null)
                {
                    CurrentUser = response.User;
                }

                return response;
            }
            catch (Exception ex)
            {
                return new AuthResponse
                {
                    Success = false,
                    ErrorMessage = $"Error del sistema: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Cerrar sesión
        /// </summary>
        public async Task<bool> LogoutAsync()
        {
            try
            {
                var success = await _jsRuntime.InvokeAsync<bool>("FirebaseBridge.logout");
                if (success)
                {
                    CurrentUser = null;
                }
                return success;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de JS al cerrar sesión: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Guarda el log diario en Firestore
        /// </summary>
        public async Task<bool> SaveDailyLogAsync(string date, DailyLog log)
        {
            if (CurrentUser == null) return false;
            try
            {
                var logJson = JsonSerializer.Serialize(log);
                return await _jsRuntime.InvokeAsync<bool>("FirebaseBridge.saveDailyLog", CurrentUser.Uid, date, logJson);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar log diario: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Obtiene el log de bienestar de un día en específico
        /// </summary>
        public async Task<DailyLog?> GetDailyLogAsync(string date)
        {
            if (CurrentUser == null) return null;
            try
            {
                var resultJson = await _jsRuntime.InvokeAsync<string>("FirebaseBridge.getDailyLog", CurrentUser.Uid, date);
                var response = JsonSerializer.Deserialize<FirestoreResponse<DailyLog>>(resultJson);

                if (response != null && response.Success)
                {
                    return response.Data;
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener log diario: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Obtiene el historial de logs (hasta los últimos 30 registros)
        /// </summary>
        public async Task<List<DailyLog>> GetLogsHistoryAsync()
        {
            if (CurrentUser == null) return new List<DailyLog>();
            try
            {
                var resultJson = await _jsRuntime.InvokeAsync<string>("FirebaseBridge.getLogsHistory", CurrentUser.Uid);
                var response = JsonSerializer.Deserialize<FirestoreListResponse<DailyLog>>(resultJson);

                if (response != null && response.Success)
                {
                    return response.Logs;
                }
                return new List<DailyLog>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener historial: {ex.Message}");
                return new List<DailyLog>();
            }
        }

        /// <summary>
        /// Obtiene las metas configuradas del usuario
        /// </summary>
        public async Task<UserPreferences?> GetUserPreferencesAsync()
        {
            if (CurrentUser == null) return null;
            try
            {
                var resultJson = await _jsRuntime.InvokeAsync<string>("FirebaseBridge.getUserPreferences", CurrentUser.Uid);
                var response = JsonSerializer.Deserialize<FirestoreResponse<UserPreferences>>(resultJson);

                if (response != null && response.Success)
                {
                    return response.Data;
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener preferencias: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Guarda las metas del usuario
        /// </summary>
        public async Task<bool> SaveUserPreferencesAsync(UserPreferences preferences)
        {
            if (CurrentUser == null) return false;
            try
            {
                var preferencesJson = JsonSerializer.Serialize(preferences);
                return await _jsRuntime.InvokeAsync<bool>("FirebaseBridge.saveUserPreferences", CurrentUser.Uid, preferencesJson);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar preferencias: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            _dotNetRef?.Dispose();
        }
    }
}
