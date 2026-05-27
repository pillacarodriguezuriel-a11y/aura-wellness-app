using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AuraWellness.Models
{
    public class DailyLog
    {
        [JsonPropertyName("userId")]
        public string UserId { get; set; } = string.Empty;

        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty; // Formato YYYY-MM-DD

        [JsonPropertyName("rawInput")]
        public string RawInput { get; set; } = string.Empty;

        [JsonPropertyName("diet")]
        public DietInfo Diet { get; set; } = new();

        [JsonPropertyName("exercise")]
        public ExerciseInfo Exercise { get; set; } = new();

        [JsonPropertyName("hydration")]
        public HydrationInfo Hydration { get; set; } = new();

        [JsonPropertyName("sleep")]
        public SleepInfo Sleep { get; set; } = new();

        [JsonPropertyName("stress")]
        public StressInfo Stress { get; set; } = new();

        [JsonPropertyName("empatheticResponse")]
        public string AiReflection { get; set; } = string.Empty;
    }

    public class DietInfo
    {
        [JsonPropertyName("meals")]
        public List<MealItem> Meals { get; set; } = new();

        [JsonPropertyName("summary")]
        public DietSummary Summary { get; set; } = new();
    }

    public class MealItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("calories")]
        public int Calories { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; } = "healthy"; // "healthy" | "cheat"

        [JsonPropertyName("time")]
        public string Time { get; set; } = string.Empty;
    }

    public class DietSummary
    {
        [JsonPropertyName("totalCalories")]
        public int TotalCalories { get; set; }

        [JsonPropertyName("healthyCount")]
        public int HealthyCount { get; set; }

        [JsonPropertyName("cheatCount")]
        public int CheatCount { get; set; }
    }

    public class ExerciseInfo
    {
        [JsonPropertyName("workouts")]
        public List<WorkoutItem> Workouts { get; set; } = new();

        [JsonPropertyName("summary")]
        public ExerciseSummary Summary { get; set; } = new();
    }

    public class WorkoutItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("durationMinutes")]
        public int DurationMinutes { get; set; }

        [JsonPropertyName("intensity")]
        public string Intensity { get; set; } = "medium"; // "low" | "medium" | "high"
    }

    public class ExerciseSummary
    {
        [JsonPropertyName("totalDuration")]
        public int TotalDuration { get; set; }

        [JsonPropertyName("sessionsCount")]
        public int SessionsCount { get; set; }
    }

    public class HydrationInfo
    {
        [JsonPropertyName("totalMl")]
        public int TotalMl { get; set; }
    }

    public class SleepInfo
    {
        [JsonPropertyName("hours")]
        public double Hours { get; set; }

        [JsonPropertyName("quality")]
        public string Quality { get; set; } = "good"; // "poor" | "fair" | "good" | "excellent"
    }

    public class StressInfo
    {
        [JsonPropertyName("level")]
        public int? Level { get; set; } // 1-10

        [JsonPropertyName("notes")]
        public string Notes { get; set; } = string.Empty;
    }
}
