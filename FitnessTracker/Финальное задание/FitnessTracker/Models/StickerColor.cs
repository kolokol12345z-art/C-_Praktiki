namespace FitnessTracker.Models
{
    /// <summary>
    /// Цвет стикера, который показывает уровень активности за день.
    /// </summary>
    public enum StickerColor
    {
        /// <summary>
        /// Активность низкая: меньше 30 минут.
        /// </summary>
        Yellow,

        /// <summary>
        /// Активность в норме: от 30 до 90 минут.
        /// </summary>
        Green,

        /// <summary>
        /// Активность высокая: больше 90 минут, возможно переутомление.
        /// </summary>
        Red
    }
}
