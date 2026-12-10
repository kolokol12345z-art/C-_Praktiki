namespace FitnessTracker.Services
{
    /// <summary>
    /// Исключение, которое возникает при нарушении бизнес-правила.
    /// </summary>
    public class BusinessRuleException : Exception
    {
        /// <summary>
        /// Создает исключение с сообщением.
        /// </summary>
        /// <param name="message">Описание нарушенного правила.</param>
        public BusinessRuleException(string message)
            : base(message)
        {
        }
    }
}
