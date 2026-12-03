using System;

namespace BookingSystem
{
    /// <summary>
    /// Хранилище мероприятий и мест.
    /// </summary>
    public interface IEventRepository
    {
        /// <summary>
        /// Проверяет, существует ли мероприятие.
        /// </summary>
        /// <param name="eventId">Идентификатор мероприятия.</param>
        /// <returns>true, если мероприятие существует.</returns>
        bool Exists(int eventId);

        /// <summary>
        /// Возвращает количество свободных мест.
        /// </summary>
        /// <param name="eventId">Идентификатор мероприятия.</param>
        /// <returns>Количество свободных мест.</returns>
        int GetAvailableSeats(int eventId);

        /// <summary>
        /// Резервирует места.
        /// </summary>
        /// <param name="eventId">Идентификатор мероприятия.</param>
        /// <param name="seatsCount">Количество мест.</param>
        void ReserveSeats(int eventId, int seatsCount);

        /// <summary>
        /// Освобождает ранее зарезервированные места.
        /// </summary>
        /// <param name="eventId">Идентификатор мероприятия.</param>
        /// <param name="seatsCount">Количество мест.</param>
        void ReleaseSeats(int eventId, int seatsCount);
    }

    /// <summary>
    /// Хранилище бронирований.
    /// </summary>
    public interface IBookingRepository
    {
        /// <summary>
        /// Сохраняет бронирование.
        /// </summary>
        /// <param name="booking">Бронирование.</param>
        void Save(Booking booking);
    }

    /// <summary>
    /// Платежный сервис.
    /// </summary>
    public interface IPaymentService
    {
        /// <summary>
        /// Списывает оплату.
        /// </summary>
        /// <param name="customerEmail">Email покупателя.</param>
        /// <param name="amount">Сумма списания.</param>
        /// <returns>true, если оплата прошла.</returns>
        bool Charge(string customerEmail, decimal amount);
    }

    /// <summary>
    /// Источник текущего времени.
    /// </summary>
    public interface IClock
    {
        /// <summary>
        /// Текущее время в UTC.
        /// </summary>
        DateTimeOffset UtcNow { get; }
    }

    /// <summary>
    /// Генератор идентификаторов бронирований.
    /// </summary>
    public interface IBookingIdGenerator
    {
        /// <summary>
        /// Создает новый идентификатор.
        /// </summary>
        /// <returns>Новый идентификатор.</returns>
        Guid Create();
    }
}
