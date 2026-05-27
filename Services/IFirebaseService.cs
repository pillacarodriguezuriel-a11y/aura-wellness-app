using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AuraWellness.Models;

namespace AuraWellness.Services
{
    public interface IFirebaseService
    {
        // Evento que notifica cuando el estado de autenticación cambia
        event Action<UserSession?>? OnAuthChanged;

        // Usuario autenticado actualmente
        UserSession? CurrentUser { get; }

        // Inicializar Firebase
        Task<bool> InitializeAsync(string firebaseConfigJson);

        // Suscribirse a cambios de autenticación
        Task SubscribeToAuthChangesAsync();

        // Autenticación
        Task<AuthResponse> LoginAsync(string email, string password);
        Task<AuthResponse> RegisterAsync(string email, string password, string displayName);
        Task<bool> LogoutAsync();

        // Firestore - Logs Diarios
        Task<bool> SaveDailyLogAsync(string date, DailyLog log);
        Task<DailyLog?> GetDailyLogAsync(string date);
        Task<List<DailyLog>> GetLogsHistoryAsync();

        // Firestore - Preferencias
        Task<UserPreferences?> GetUserPreferencesAsync();
        Task<bool> SaveUserPreferencesAsync(UserPreferences preferences);
    }
}
