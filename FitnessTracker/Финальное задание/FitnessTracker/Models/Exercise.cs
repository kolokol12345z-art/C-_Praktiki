namespace FitnessTracker.Models
{
    /// <summary>
    /// Упражнение, которое относится к тренировочной программе.
    /// </summary>
    public class Exercise
    {
        /// <summary>
        /// Идентификатор упражнения.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название упражнения.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Идентификатор программы, к которой относится упражнение.
        /// </summary>
        public int TrainingProgramId { get; set; }

        /// <summary>
        /// Программа, к которой относится упражнение.
        /// </summary>
        public TrainingProgram? TrainingProgram { get; set; }

        /// <summary>
        /// Признак того, что упражнение используется в данный момент.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Выполненные активности по этому упражнению.
        /// </summary>
        public List<Activity> Activities { get; set; } = new();
    }
}
