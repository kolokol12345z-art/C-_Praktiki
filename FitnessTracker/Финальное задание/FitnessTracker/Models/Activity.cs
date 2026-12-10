namespace FitnessTracker.Models
{
    /// <summary>
    /// Выполненная активность: время, потраченное на упражнение в конкретный день.
    /// </summary>
    public class Activity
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
        /// Упражнение, которое выполнялось.
        /// </summary>
        public Exercise? Exercise { get; set; }

        /// <summary>
        /// Дата активности (без времени).
        /// </summary>
        public DateOnly Date { get; set; }

        /// <summary>
        /// Количество минут.
        /// </summary>
        public int Minutes { get; set; }

        /// <summary>
        /// Примечания, например "Самочувствие хорошее, вес 50 кг".
        /// </summary>
        public string Notes { get; set; } = string.Empty;
    }
}
