using System;
using System.Text.Json.Serialization;

namespace AuraWellness.Models
{
    public class UserProfile
    {
        [JsonPropertyName("uid")]
        public string Uid { get; set; } = string.Empty;

        [JsonPropertyName("displayName")]
        public string DisplayName { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("preferences")]
        public UserPreferences Preferences { get; set; } = new();
    }

    public class UserPreferences
    {
        [JsonPropertyName("waterGoalMl")]
        public int WaterGoalMl { get; set; } = 2000; // default 2 Litros

        [JsonPropertyName("sleepGoalHours")]
        public double SleepGoalHours { get; set; } = 8.0; // default 8 horas

        [JsonPropertyName("caloriesGoal")]
        public int CaloriesGoal { get; set; } = 2000; // default 2000 kcal

        [JsonPropertyName("stressThreshold")]
        public int StressThreshold { get; set; } = 7; // escala 1-10
    }
}
