using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Dtos
{
    /// <summary>
    /// Данные для создания или изменения тренировочной программы.
    /// </summary>
    public class TrainingProgramRequest
    {
        /// <summary>
        /// Название программы.
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Тип программы.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Признак того, что программа используется в данный момент.
        /// </summary>
        public bool IsActive { get; set; } = true;
    }

    /// <summary>
    /// Тренировочная программа в ответе API.
    /// </summary>
    public class TrainingProgramResponse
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
        /// Тип программы.
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Признак того, что программа используется в данный момент.
        /// </summary>
        public bool IsActive { get; set; }
    }
}
