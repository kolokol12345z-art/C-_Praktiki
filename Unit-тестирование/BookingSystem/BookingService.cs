using System;

namespace BookingSystem
{
    /// <summary>
    /// Создает бронирования мероприятий.
    /// </summary>
    public sealed class BookingService
    {
        private const int MinSeatsCount = 1;
        private const int MaxSeatsCount = 10;

        private readonly IEventRepository _eventRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IPaymentService _paymentService;
        private readonly IClock _clock;
        private readonly IBookingIdGenerator _idGenerator;

        /// <summary>
        /// Создает сервис бронирования.
        /// </summary>
        /// <param name="eventRepository">Хранилище мероприятий.</param>
        /// <param name="bookingRepository">Хранилище бронирований.</param>
        /// <param name="paymentService">Платежный сервис.</param>
        /// <param name="clock">Источник времени.</param>
        /// <param name="idGenerator">Генератор идентификаторов.</param>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если любая из зависимостей равна null.
        /// </exception>
        public BookingService(
            IEventRepository eventRepository,
            IBookingRepository bookingRepository,
            IPaymentService paymentService,
            IClock clock,
            IBookingIdGenerator idGenerator)
        {
            _eventRepository = eventRepository
                ?? throw new ArgumentNullException(nameof(eventRepository));
            _bookingRepository = bookingRepository
                ?? throw new ArgumentNullException(nameof(bookingRepository));
            _paymentService = paymentService
                ?? throw new ArgumentNullException(nameof(paymentService));
            _clock = clock
                ?? throw new ArgumentNullException(nameof(clock));
            _idGenerator = idGenerator
                ?? throw new ArgumentNullException(nameof(idGenerator));
        }

        /// <summary>
        /// Создает бронирование.
        /// </summary>
        /// <param name="request">Запрос на бронирование.</param>
        /// <returns>
        /// Бронирование со статусом Confirmed или PaymentFailed.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если запрос равен null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возникает, если идентификатор мероприятия, количество мест
        /// или цена места выходят за допустимые границы.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Возникает, если email пустой или не содержит символ @.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Возникает, если мероприятие не найдено или не хватает мест.
        /// </exception>
        public Booking CreateBooking(BookingRequest request)
        {
            ValidateRequest(request);

            if (!_eventRepository.Exists(request.EventId))
            {
                throw new InvalidOperationException(
                    $"Мероприятие {request.EventId} не найдено.");
            }

            var availableSeats = _eventRepository.GetAvailableSeats(request.EventId);

            if (availableSeats < request.SeatsCount)
            {
                throw new InvalidOperationException(
                    $"Недостаточно мест: доступно {availableSeats}, запрошено {request.SeatsCount}.");
            }

            var totalAmount = request.SeatsCount * request.PricePerSeat;
            var bookingId = _idGenerator.Create();
            var createdAt = _clock.UtcNow;

            _eventRepository.ReserveSeats(request.EventId, request.SeatsCount);

            bool isPaid;

            try
            {
                isPaid = _paymentService.Charge(request.CustomerEmail, totalAmount);
            }
            catch (Exception)
            {
                // Освобождаем места и пробрасываем исходное исключение дальше.
                _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);
                throw;
            }

            if (!isPaid)
            {
                _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);
            }

            var status = isPaid ? BookingStatus.Confirmed : BookingStatus.PaymentFailed;

            var booking = new Booking(
                bookingId,
                request.EventId,
                request.CustomerEmail,
                request.SeatsCount,
                totalAmount,
                createdAt,
                status);

            _bookingRepository.Save(booking);

            return booking;
        }

        /// <summary>
        /// Проверяет запрос на бронирование.
        /// </summary>
        /// <param name="request">Запрос на бронирование.</param>
        private static void ValidateRequest(BookingRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (request.EventId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(request),
                    "Идентификатор мероприятия должен быть больше 0.");
            }

            if (string.IsNullOrWhiteSpace(request.CustomerEmail)
                || !request.CustomerEmail.Contains('@'))
            {
                throw new ArgumentException(
                    "Email должен быть не пустым и содержать символ @.",
                    nameof(request));
            }

            if (request.SeatsCount < MinSeatsCount || request.SeatsCount > MaxSeatsCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(request),
                    $"Количество мест должно быть от {MinSeatsCount} до {MaxSeatsCount}.");
            }

            if (request.PricePerSeat <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(request),
                    "Цена места должна быть больше 0.");
            }
        }
    }
}
