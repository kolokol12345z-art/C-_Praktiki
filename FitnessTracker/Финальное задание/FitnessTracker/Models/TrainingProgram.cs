namespace FitnessTracker.Models
{
    /// <summary>
    /// Тренировочная программа, например "Силовая тренировка" или "Бег".
    /// </summary>
    public class TrainingProgram
    {
        /// <summary>
        /// Идентификатор программы.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название программы.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Тип программы, например "Силовая", "Кардио" или "Растяжка".
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Признак того, что программа используется в данный момент.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Упражнения программы.
        /// </summary>
        public List<Exercise> Exercises { get; set; } = new();
    }
}
