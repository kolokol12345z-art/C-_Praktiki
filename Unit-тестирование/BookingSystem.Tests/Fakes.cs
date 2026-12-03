using System;
using System.Collections.Generic;

namespace BookingSystem.Tests
{
    /// <summary>
    /// Фейковое хранилище мероприятий.
    /// </summary>
    public sealed class FakeEventRepository : IEventRepository
    {
        /// <summary>
        /// Существует ли мероприятие.
        /// </summary>
        public bool EventExists { get; set; } = true;

        /// <summary>
        /// Количество свободных мест.
        /// </summary>
        public int AvailableSeats { get; set; }

        /// <summary>
        /// Количество вызовов Exists.
        /// </summary>
        public int ExistsCallCount { get; private set; }

        /// <summary>
        /// Количество вызовов GetAvailableSeats.
        /// </summary>
        public int GetAvailableSeatsCallCount { get; private set; }

        /// <summary>
        /// Количество вызовов ReserveSeats.
        /// </summary>
        public int ReserveSeatsCallCount { get; private set; }

        /// <summary>
        /// Количество вызовов ReleaseSeats.
        /// </summary>
        public int ReleaseSeatsCallCount { get; private set; }

        /// <summary>
        /// Журнал вызовов резервирования и освобождения в порядке их выполнения.
        /// </summary>
        public List<string> Calls { get; } = new();

        /// <inheritdoc />
        public bool Exists(int eventId)
        {
            ExistsCallCount++;

            return EventExists;
        }

        /// <inheritdoc />
        public int GetAvailableSeats(int eventId)
        {
            GetAvailableSeatsCallCount++;

            return AvailableSeats;
        }

        /// <inheritdoc />
        public void ReserveSeats(int eventId, int seatsCount)
        {
            ReserveSeatsCallCount++;
            Calls.Add($"ReserveSeats({eventId}, {seatsCount})");
        }

        /// <inheritdoc />
        public void ReleaseSeats(int eventId, int seatsCount)
        {
            ReleaseSeatsCallCount++;
            Calls.Add($"ReleaseSeats({eventId}, {seatsCount})");
        }
    }

    /// <summary>
    /// Фейковое хранилище бронирований.
    /// </summary>
    public sealed class FakeBookingRepository : IBookingRepository
    {
        /// <summary>
        /// Сохраненные бронирования.
        /// </summary>
        public List<Booking> SavedBookings { get; } = new();

        /// <inheritdoc />
        public void Save(Booking booking)
        {
            SavedBookings.Add(booking);
        }
    }

    /// <summary>
    /// Фейковый платежный сервис.
    /// </summary>
    public sealed class FakePaymentService : IPaymentService
    {
        /// <summary>
        /// Результат, который вернет Charge.
        /// </summary>
        public bool ResultToReturn { get; set; } = true;

        /// <summary>
        /// Исключение, которое выбросит Charge (если задано).
        /// </summary>
        public Exception? ExceptionToThrow { get; set; }

        /// <summary>
        /// Количество вызовов Charge.
        /// </summary>
        public int ChargeCallCount { get; private set; }

        /// <summary>
        /// Сумма последнего вызова Charge.
        /// </summary>
        public decimal? LastAmount { get; private set; }

        /// <summary>
        /// Email последнего вызова Charge.
        /// </summary>
        public string? LastCustomerEmail { get; private set; }

        /// <inheritdoc />
        public bool Charge(string customerEmail, decimal amount)
        {
            ChargeCallCount++;
            LastCustomerEmail = customerEmail;
            LastAmount = amount;

            if (ExceptionToThrow != null)
            {
                throw ExceptionToThrow;
            }

            return ResultToReturn;
        }
    }

    /// <summary>
    /// Фейковые часы с фиксированным временем.
    /// </summary>
    public sealed class FakeClock : IClock
    {
        private readonly DateTimeOffset _utcNow;

        /// <summary>
        /// Создает часы с фиксированным временем.
        /// </summary>
        /// <param name="utcNow">Время, которое будут возвращать часы.</param>
        public FakeClock(DateTimeOffset utcNow)
        {
            _utcNow = utcNow;
        }

        /// <summary>
        /// Количество обращений к UtcNow.
        /// </summary>
        public int UtcNowCallCount { get; private set; }

        /// <inheritdoc />
        public DateTimeOffset UtcNow
        {
            get
            {
                UtcNowCallCount++;

                return _utcNow;
            }
        }
    }

    /// <summary>
    /// Фейковый генератор идентификаторов с фиксированным значением.
    /// </summary>
    public sealed class FakeBookingIdGenerator : IBookingIdGenerator
    {
        private readonly Guid _id;

        /// <summary>
        /// Создает генератор с фиксированным идентификатором.
        /// </summary>
        /// <param name="id">Идентификатор, который будет возвращаться.</param>
        public FakeBookingIdGenerator(Guid id)
        {
            _id = id;
        }

        /// <summary>
        /// Количество вызовов Create.
        /// </summary>
        public int CreateCallCount { get; private set; }

        /// <inheritdoc />
        public Guid Create()
        {
            CreateCallCount++;

            return _id;
        }
    }
}
