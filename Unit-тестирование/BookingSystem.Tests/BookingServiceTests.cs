using System;
using System.Linq;

namespace BookingSystem.Tests
{
    /// <summary>
    /// Тесты сервиса бронирования.
    /// </summary>
    [TestClass]
    public class BookingServiceTests
    {
        private const int EventId = 5;
        private const string CustomerEmail = "user@example.com";

        private static readonly Guid ExpectedId =
            new("11111111-1111-1111-1111-111111111111");

        private static readonly DateTimeOffset ExpectedTime =
            new(2026, 1, 15, 10, 0, 0, TimeSpan.Zero);

        private FakeEventRepository _eventRepository = null!;
        private FakeBookingRepository _bookingRepository = null!;
        private FakePaymentService _paymentService = null!;
        private FakeClock _clock = null!;
        private FakeBookingIdGenerator _idGenerator = null!;
        private BookingService _bookingService = null!;

        /// <summary>
        /// Создает новые fake-объекты и сервис перед каждым тестом.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            _eventRepository = new FakeEventRepository
            {
                EventExists = true,
                AvailableSeats = 10
            };

            _bookingRepository = new FakeBookingRepository();
            _paymentService = new FakePaymentService { ResultToReturn = true };
            _clock = new FakeClock(ExpectedTime);
            _idGenerator = new FakeBookingIdGenerator(ExpectedId);

            _bookingService = new BookingService(
                _eventRepository,
                _bookingRepository,
                _paymentService,
                _clock,
                _idGenerator);
        }

        // Успешное бронирование.

        [TestMethod]
        public void CreateBooking_ValidRequest_ReturnsConfirmedBooking()
        {
            // Arrange
            var request = CreateRequest(seatsCount: 2, pricePerSeat: 500m);

            var expected = new Booking(
                ExpectedId,
                EventId,
                CustomerEmail,
                2,
                1000m,
                ExpectedTime,
                BookingStatus.Confirmed);

            // Act
            var result = _bookingService.CreateBooking(request);

            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void CreateBooking_ValidRequest_ReservesSeats()
        {
            // Arrange
            var request = CreateRequest(seatsCount: 2);

            // Act
            _bookingService.CreateBooking(request);

            // Assert
            CollectionAssert.AreEqual(
                new[] { $"ReserveSeats({EventId}, 2)" },
                _eventRepository.Calls);
        }

        [TestMethod]
        public void CreateBooking_ValidRequest_ChargesTotalAmount()
        {
            // Arrange
            var request = CreateRequest(seatsCount: 2, pricePerSeat: 500m);

            // Act
            _bookingService.CreateBooking(request);

            // Assert
            Assert.AreEqual((decimal?)1000m, _paymentService.LastAmount);
        }

        [TestMethod]
        public void CreateBooking_ValidRequest_SavesBooking()
        {
            // Arrange
            var request = CreateRequest();

            // Act
            var result = _bookingService.CreateBooking(request);

            // Assert
            CollectionAssert.AreEqual(
                new[] { result },
                _bookingRepository.SavedBookings);
        }

        // Отказ оплаты.

        [TestMethod]
        public void CreateBooking_PaymentFails_ReturnsPaymentFailedStatus()
        {
            // Arrange
            _paymentService.ResultToReturn = false;
            var request = CreateRequest();

            // Act
            var result = _bookingService.CreateBooking(request);

            // Assert
            Assert.AreEqual(BookingStatus.PaymentFailed, result.Status);
        }

        [TestMethod]
        public void CreateBooking_PaymentFails_ReleasesReservedSeats()
        {
            // Arrange
            _paymentService.ResultToReturn = false;
            var request = CreateRequest(seatsCount: 3);

            // Act
            _bookingService.CreateBooking(request);

            // Assert
            CollectionAssert.AreEqual(
                new[] { $"ReserveSeats({EventId}, 3)", $"ReleaseSeats({EventId}, 3)" },
                _eventRepository.Calls);
        }

        [TestMethod]
        public void CreateBooking_PaymentFails_SavesFailedBooking()
        {
            // Arrange
            _paymentService.ResultToReturn = false;
            var request = CreateRequest();

            // Act
            _bookingService.CreateBooking(request);

            // Assert
            Assert.AreEqual(
                BookingStatus.PaymentFailed,
                _bookingRepository.SavedBookings.Single().Status);
        }

        // Исключение платежного сервиса.

        [TestMethod]
        public void CreateBooking_PaymentThrows_RethrowsSameException()
        {
            // Arrange
            var expectedException = new InvalidOperationException("Платежный шлюз недоступен.");
            _paymentService.ExceptionToThrow = expectedException;
            var request = CreateRequest();

            // Act
            var actualException = Assert.ThrowsException<InvalidOperationException>(
                () => _bookingService.CreateBooking(request));

            // Assert
            Assert.AreSame(expectedException, actualException);
        }

        [TestMethod]
        public void CreateBooking_PaymentThrows_ReleasesReservedSeats()
        {
            // Arrange
            _paymentService.ExceptionToThrow = new InvalidOperationException();
            var request = CreateRequest(seatsCount: 4);

            // Act
            Assert.ThrowsException<InvalidOperationException>(
                () => _bookingService.CreateBooking(request));

            // Assert
            CollectionAssert.AreEqual(
                new[] { $"ReserveSeats({EventId}, 4)", $"ReleaseSeats({EventId}, 4)" },
                _eventRepository.Calls);
        }

        [TestMethod]
        public void CreateBooking_PaymentThrows_DoesNotSaveBooking()
        {
            // Arrange
            _paymentService.ExceptionToThrow = new InvalidOperationException();
            var request = CreateRequest();

            // Act
            Assert.ThrowsException<InvalidOperationException>(
                () => _bookingService.CreateBooking(request));

            // Assert
            Assert.AreEqual(0, _bookingRepository.SavedBookings.Count);
        }

        // Валидация.

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        [DataRow(11)]
        [DataRow(100)]
        public void CreateBooking_InvalidSeatsCount_ThrowsArgumentOutOfRangeException(int seatsCount)
        {
            // Arrange
            var request = CreateRequest(seatsCount: seatsCount);

            // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => _bookingService.CreateBooking(request));

            // Assert
            AssertNoExternalActions();
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(-5)]
        public void CreateBooking_InvalidEventId_ThrowsArgumentOutOfRangeException(int eventId)
        {
            // Arrange
            var request = new BookingRequest(eventId, CustomerEmail, 2, 500m);

            // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => _bookingService.CreateBooking(request));

            // Assert
            AssertNoExternalActions();
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(-100)]
        public void CreateBooking_InvalidPrice_ThrowsArgumentOutOfRangeException(int pricePerSeat)
        {
            // Arrange
            var request = CreateRequest(pricePerSeat: pricePerSeat);

            // Act
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => _bookingService.CreateBooking(request));

            // Assert
            AssertNoExternalActions();
        }

        [DataTestMethod]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow("user.example.com")]
        public void CreateBooking_InvalidEmail_ThrowsArgumentException(string email)
        {
            // Arrange
            var request = new BookingRequest(EventId, email, 2, 500m);

            // Act
            Assert.ThrowsException<ArgumentException>(
                () => _bookingService.CreateBooking(request));

            // Assert
            AssertNoExternalActions();
        }

        [TestMethod]
        public void CreateBooking_NullRequest_ThrowsArgumentNullException()
        {
            // Act
            Assert.ThrowsException<ArgumentNullException>(
                () => _bookingService.CreateBooking(null!));

            // Assert
            AssertNoExternalActions();
        }

        // Проверка доступности.

        [TestMethod]
        public void CreateBooking_EventDoesNotExist_ThrowsInvalidOperationException()
        {
            // Arrange
            _eventRepository.EventExists = false;
            var request = CreateRequest();

            // Act
            Assert.ThrowsException<InvalidOperationException>(
                () => _bookingService.CreateBooking(request));

            // Assert
            AssertNothingReservedChargedOrSaved();
        }

        [TestMethod]
        public void CreateBooking_NotEnoughSeats_ThrowsInvalidOperationException()
        {
            // Arrange
            _eventRepository.AvailableSeats = 1;
            var request = CreateRequest(seatsCount: 2);

            // Act
            Assert.ThrowsException<InvalidOperationException>(
                () => _bookingService.CreateBooking(request));

            // Assert
            AssertNothingReservedChargedOrSaved();
        }

        // Расчет суммы.

        [DataTestMethod]
        [DataRow(1, 100, 100)]
        [DataRow(2, 500, 1000)]
        [DataRow(3, 1250, 3750)]
        public void CreateBooking_VariousSeatsAndPrices_CalculatesTotalAmount(
            int seatsCount,
            int pricePerSeat,
            int expectedTotal)
        {
            // Arrange
            var request = CreateRequest(seatsCount, pricePerSeat);

            // Act
            var result = _bookingService.CreateBooking(request);

            // Assert
            Assert.AreEqual((decimal)expectedTotal, result.TotalAmount);
        }

        /// <summary>
        /// Создает корректный запрос на бронирование.
        /// </summary>
        private static BookingRequest CreateRequest(
            int seatsCount = 2,
            decimal pricePerSeat = 500m)
        {
            return new BookingRequest(EventId, CustomerEmail, seatsCount, pricePerSeat);
        }

        /// <summary>
        /// Проверяет, что ни одна внешняя зависимость не вызывалась.
        /// </summary>
        private void AssertNoExternalActions()
        {
            Assert.AreEqual(0, _eventRepository.ExistsCallCount);
            Assert.AreEqual(0, _eventRepository.GetAvailableSeatsCallCount);
            Assert.AreEqual(0, _eventRepository.ReserveSeatsCallCount);
            Assert.AreEqual(0, _eventRepository.ReleaseSeatsCallCount);
            Assert.AreEqual(0, _paymentService.ChargeCallCount);
            Assert.AreEqual(0, _bookingRepository.SavedBookings.Count);
            Assert.AreEqual(0, _clock.UtcNowCallCount);
            Assert.AreEqual(0, _idGenerator.CreateCallCount);
        }

        /// <summary>
        /// Проверяет, что места не резервировались, оплата не проводилась
        /// и бронирование не сохранялось.
        /// </summary>
        private void AssertNothingReservedChargedOrSaved()
        {
            Assert.AreEqual(0, _eventRepository.ReserveSeatsCallCount);
            Assert.AreEqual(0, _paymentService.ChargeCallCount);
            Assert.AreEqual(0, _bookingRepository.SavedBookings.Count);
        }
    }
}
