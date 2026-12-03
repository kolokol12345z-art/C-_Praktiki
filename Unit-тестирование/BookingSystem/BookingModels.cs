using System;

namespace BookingSystem
{
    /// <summary>
    /// Статус бронирования.
    /// </summary>
    public enum BookingStatus
    {
        /// <summary>
        /// Бронирование подтверждено, оплата прошла.
        /// </summary>
        Confirmed,

        /// <summary>
        /// Оплата не прошла.
        /// </summary>
        PaymentFailed
    }

    /// <summary>
    /// Запрос на бронирование.
    /// </summary>
    /// <param name="EventId">Идентификатор мероприятия.</param>
    /// <param name="CustomerEmail">Email покупателя.</param>
    /// <param name="SeatsCount">Количество мест.</param>
    /// <param name="PricePerSeat">Цена одного места.</param>
    public sealed record BookingRequest(
        int EventId,
        string CustomerEmail,
        int SeatsCount,
        decimal PricePerSeat);

    /// <summary>
    /// Бронирование.
    /// </summary>
    /// <param name="Id">Идентификатор бронирования.</param>
    /// <param name="EventId">Идентификатор мероприятия.</param>
    /// <param name="CustomerEmail">Email покупателя.</param>
    /// <param name="SeatsCount">Количество мест.</param>
    /// <param name="TotalAmount">Итоговая сумма.</param>
    /// <param name="CreatedAt">Время создания.</param>
    /// <param name="Status">Статус бронирования.</param>
    public sealed record Booking(
        Guid Id,
        int EventId,
        string CustomerEmail,
        int SeatsCount,
        decimal TotalAmount,
        DateTimeOffset CreatedAt,
        BookingStatus Status);
}
