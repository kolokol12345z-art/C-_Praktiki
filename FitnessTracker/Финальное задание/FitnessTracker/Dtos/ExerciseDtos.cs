using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Dtos
{
    /// <summary>
    /// Данные для создания или изменения упражнения.
    /// </summary>
    public class ExerciseRequest
    {
        /// <summary>
        /// Название упражнения.
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Идентификатор тренировочной программы.
        /// </summary>
        [Range(1, int.MaxValue)]
        public int TrainingProgramId { get; set; }

        /// <summary>
        /// Признак того, что упражнение используется в данный момент.
        /// </summary>
        public bool IsActive { get; set; } = true;
    }

    /// <summary>
    /// Упражнение в ответе API.
    /// </summary>
    public class ExerciseResponse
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
        /// Идентификатор тренировочной программы.
        /// </summary>
        public int TrainingProgramId { get; set; }

        /// <summary>
        /// Название тренировочной программы.
        /// </summary>
        public string TrainingProgramName { get; set; } = string.Empty;

        /// <summary>
        /// Признак того, что упражнение используется в данный момент.
        /// </summary>
        public bool IsActive { get; set; }
    }
}
