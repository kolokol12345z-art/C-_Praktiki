using System.ComponentModel.DataAnnotations;
using FitnessTracker.Models;

namespace FitnessTracker.Dtos
{
    /// <summary>
    /// Данные для создания или изменения активности.
    /// </summary>
    public class ActivityRequest
    {
        /// <summary>
        /// Идентификатор упражнения. Неактивное упражнение выбрать нельзя.
        /// </summary>
        [Range(1, int.MaxValue)]
        public int ExerciseId { get; set; }

        /// <summary>
        /// Дата активности в формате ГГГГ-ММ-ДД.
        /// </summary>
        public DateOnly Date { get; set; }

        /// <summary>
        /// Количество минут: от 1 до 1440.
        /// </summary>
        [Range(1, 1440)]
        public int Minutes { get; set; }

        /// <summary>
        /// Примечания.
        /// </summary>
        [StringLength(500)]
        public string? Notes { get; set; }
    }

    /// <summary>
    /// Активность в ответе API.
    /// </summary>
    public class ActivityResponse
    {
        /// <summary>
        /// Идентификатор активности.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор упражнения.
        /// </summary>
        public int ExerciseId { get; set; }

        /// <summary>
        /// Название упражнения.
        /// </summary>
        public string ExerciseName { get; set; } = string.Empty;

        /// <summary>
        /// Дата активности.
        /// </summary>
        public DateOnly Date { get; set; }

        /// <summary>
        /// Количество минут.
        /// </summary>
        public int Minutes { get; set; }

        /// <summary>
        /// Примечания.
        /// </summary>
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// Можно ли менять упражнение. Для активности с неактивным упражнением значение false.
        /// </summary>
        public bool IsExerciseEditable { get; set; }
    }

    /// <summary>
    /// Итог за день: сумма минут и стикер.
    /// </summary>
    public class DaySummaryResponse
    {
        /// <summary>
        /// Дата, за которую посчитан итог.
        /// </summary>
        public DateOnly Date { get; set; }

        /// <summary>
        /// Суммарное количество минут за день.
        /// </summary>
        public int TotalMinutes { get; set; }

        /// <summary>
        /// Цвет стикера: Yellow, Green или Red.
        /// </summary>
        public StickerColor Sticker { get; set; }

        /// <summary>
        /// Пояснение к стикеру.
        /// </summary>
        public string Message { get; set; } = string.Empty;
    }
}
