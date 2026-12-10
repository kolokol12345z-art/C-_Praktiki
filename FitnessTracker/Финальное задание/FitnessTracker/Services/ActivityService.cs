using FitnessTracker.Data;
using FitnessTracker.Dtos;
using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Services
{
    /// <summary>
    /// Бизнес-логика работы с активностями.
    /// </summary>
    public class ActivityService
    {
        /// <summary>
        /// Минимальное количество минут в одной активности.
        /// </summary>
        private const int MinMinutes = 1;

        /// <summary>
        /// Максимальное количество минут за один день (24 часа).
        /// </summary>
        private const int MaxMinutesPerDay = 1440;

        /// <summary>
        /// Граница низкой активности: меньше этого значения стикер желтый.
        /// </summary>
        private const int LowActivityLimit = 30;

        /// <summary>
        /// Граница нормальной активности: больше этого значения стикер красный.
        /// </summary>
        private const int NormalActivityLimit = 90;

        /// <summary>
        /// Минимальный допустимый год для выборки по месяцу.
        /// </summary>
        private const int MinYear = 1900;

        /// <summary>
        /// Максимальный допустимый год для выборки по месяцу.
        /// </summary>
        private const int MaxYear = 2100;

        /// <summary>
        /// Контекст базы данных.
        /// </summary>
        private readonly FitnessContext _context;

        /// <summary>
        /// Создает сервис.
        /// </summary>
        /// <param name="context">Контекст базы данных.</param>
        public ActivityService(FitnessContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Возвращает активности за все время, за день или за месяц.
        /// </summary>
        /// <param name="date">День (необязательно).</param>
        /// <param name="year">Год для выборки по месяцу (необязательно).</param>
        /// <param name="month">Месяц для выборки по месяцу (необязательно).</param>
        /// <returns>Список активностей.</returns>
        /// <exception cref="BusinessRuleException">
        /// Возникает, если параметры периода указаны неверно.
        /// </exception>
        public async Task<List<ActivityResponse>> GetListAsync(DateOnly? date, int? year, int? month)
        {
            ValidatePeriod(date, year, month);

            IQueryable<Activity> query = _context.Activities
                .AsNoTracking()
                .Include(activity => activity.Exercise);

            if (date.HasValue)
            {
                query = query.Where(activity => activity.Date == date.Value);
            }
            else if (year.HasValue && month.HasValue)
            {
                var firstDay = new DateOnly(year.Value, month.Value, 1);
                var nextMonthFirstDay = firstDay.AddMonths(1);

                query = query.Where(activity =>
                    (activity.Date >= firstDay) && (activity.Date < nextMonthFirstDay));
            }

            var activities = await query
                .OrderBy(activity => activity.Date)
                .ThenBy(activity => activity.Id)
                .ToListAsync();

            return activities.Select(ToResponse).ToList();
        }

        /// <summary>
        /// Возвращает активность по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор активности.</param>
        /// <returns>Активность или null, если она не найдена.</returns>
        public async Task<ActivityResponse?> GetByIdAsync(int id)
        {
            var activity = await _context.Activities
                .AsNoTracking()
                .Include(item => item.Exercise)
                .FirstOrDefaultAsync(item => item.Id == id);

            return activity == null ? null : ToResponse(activity);
        }

        /// <summary>
        /// Возвращает сумму минут за день и цвет стикера.
        /// </summary>
        /// <param name="date">День.</param>
        /// <returns>Итог за день.</returns>
        public async Task<DaySummaryResponse> GetDaySummaryAsync(DateOnly date)
        {
            var totalMinutes = await _context.Activities
                .Where(activity => activity.Date == date)
                .SumAsync(activity => activity.Minutes);

            var sticker = GetSticker(totalMinutes);

            return new DaySummaryResponse
            {
                Date = date,
                TotalMinutes = totalMinutes,
                Sticker = sticker,
                Message = GetStickerMessage(sticker)
            };
        }

        /// <summary>
        /// Создает активность.
        /// </summary>
        /// <param name="request">Данные активности.</param>
        /// <returns>Созданная активность.</returns>
        /// <exception cref="BusinessRuleException">
        /// Возникает, если упражнение не найдено или неактивно
        /// либо превышен лимит минут за день.
        /// </exception>
        public async Task<ActivityResponse> CreateAsync(ActivityRequest request)
        {
            ValidateValues(request);

            var exercise = await FindActiveExerciseAsync(request.ExerciseId);

            await EnsureDailyLimitAsync(request.Date, request.Minutes, null);

            var activity = new Activity
            {
                ExerciseId = exercise.Id,
                Exercise = exercise,
                Date = request.Date,
                Minutes = request.Minutes,
                Notes = request.Notes ?? string.Empty
            };

            _context.Activities.Add(activity);
            await _context.SaveChangesAsync();

            return ToResponse(activity);
        }

        /// <summary>
        /// Изменяет активность.
        /// </summary>
        /// <param name="id">Идентификатор активности.</param>
        /// <param name="request">Новые данные активности.</param>
        /// <returns>Измененная активность или null, если она не найдена.</returns>
        /// <exception cref="BusinessRuleException">
        /// Возникает, если нарушено бизнес-правило, в том числе при попытке
        /// заменить упражнение, которое стало неактивным.
        /// </exception>
        public async Task<ActivityResponse?> UpdateAsync(int id, ActivityRequest request)
        {
            ValidateValues(request);

            var activity = await _context.Activities
                .Include(item => item.Exercise)
                .FirstOrDefaultAsync(item => item.Id == id);

            if (activity == null)
            {
                return null;
            }

            if (request.ExerciseId != activity.ExerciseId)
            {
                await ChangeExerciseAsync(activity, request.ExerciseId);
            }

            await EnsureDailyLimitAsync(request.Date, request.Minutes, activity.Id);

            activity.Date = request.Date;
            activity.Minutes = request.Minutes;
            activity.Notes = request.Notes ?? string.Empty;

            await _context.SaveChangesAsync();

            return ToResponse(activity);
        }

        /// <summary>
        /// Удаляет активность.
        /// </summary>
        /// <param name="id">Идентификатор активности.</param>
        /// <returns>true, если активность найдена и удалена.</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            var activity = await _context.Activities.FirstOrDefaultAsync(item => item.Id == id);

            if (activity == null)
            {
                return false;
            }

            _context.Activities.Remove(activity);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Заменяет упражнение у активности, если это разрешено правилами.
        /// </summary>
        private async Task ChangeExerciseAsync(Activity activity, int newExerciseId)
        {
            if ((activity.Exercise != null) && !activity.Exercise.IsActive)
            {
                throw new BusinessRuleException(
                    "Нельзя изменить упражнение: текущее упражнение стало неактивным.");
            }

            var newExercise = await FindActiveExerciseAsync(newExerciseId);

            activity.ExerciseId = newExercise.Id;
            activity.Exercise = newExercise;
        }

        /// <summary>
        /// Ищет упражнение и проверяет, что оно активно.
        /// </summary>
        private async Task<Exercise> FindActiveExerciseAsync(int exerciseId)
        {
            var exercise = await _context.Exercises
                .FirstOrDefaultAsync(item => item.Id == exerciseId);

            if (exercise == null)
            {
                throw new BusinessRuleException($"Упражнение {exerciseId} не найдено.");
            }

            if (!exercise.IsActive)
            {
                throw new BusinessRuleException(
                    $"Упражнение \"{exercise.Name}\" неактивно, его нельзя выбрать.");
            }

            return exercise;
        }

        /// <summary>
        /// Проверяет, что сумма минут за день не превысит 1440.
        /// </summary>
        private async Task EnsureDailyLimitAsync(DateOnly date, int minutes, int? excludedActivityId)
        {
            var query = _context.Activities.Where(activity => activity.Date == date);

            if (excludedActivityId.HasValue)
            {
                query = query.Where(activity => activity.Id != excludedActivityId.Value);
            }

            var existingMinutes = await query.SumAsync(activity => activity.Minutes);

            if ((existingMinutes + minutes) > MaxMinutesPerDay)
            {
                throw new BusinessRuleException(
                    $"За {date:yyyy-MM-dd} нельзя внести больше {MaxMinutesPerDay} минут. "
                    + $"Уже внесено: {existingMinutes}.");
            }
        }

        /// <summary>
        /// Проверяет значения запроса.
        /// </summary>
        private static void ValidateValues(ActivityRequest request)
        {
            if (request.Date == default)
            {
                throw new BusinessRuleException("Укажите дату активности.");
            }

            if ((request.Minutes < MinMinutes) || (request.Minutes > MaxMinutesPerDay))
            {
                throw new BusinessRuleException(
                    $"Количество минут должно быть от {MinMinutes} до {MaxMinutesPerDay}.");
            }
        }

        /// <summary>
        /// Проверяет параметры выборки по периоду.
        /// </summary>
        private static void ValidatePeriod(DateOnly? date, int? year, int? month)
        {
            if (year.HasValue != month.HasValue)
            {
                throw new BusinessRuleException("Год и месяц нужно указывать вместе.");
            }

            if (date.HasValue && year.HasValue)
            {
                throw new BusinessRuleException("Укажите либо день, либо год и месяц.");
            }

            if (year.HasValue && ((year.Value < MinYear) || (year.Value > MaxYear)))
            {
                throw new BusinessRuleException($"Год должен быть от {MinYear} до {MaxYear}.");
            }

            if (month.HasValue && ((month.Value < 1) || (month.Value > 12)))
            {
                throw new BusinessRuleException("Месяц должен быть от 1 до 12.");
            }
        }

        /// <summary>
        /// Определяет цвет стикера по сумме минут за день.
        /// </summary>
        private static StickerColor GetSticker(int totalMinutes)
        {
            if (totalMinutes < LowActivityLimit)
            {
                return StickerColor.Yellow;
            }

            if (totalMinutes <= NormalActivityLimit)
            {
                return StickerColor.Green;
            }

            return StickerColor.Red;
        }

        /// <summary>
        /// Возвращает пояснение к цвету стикера.
        /// </summary>
        private static string GetStickerMessage(StickerColor sticker)
        {
            return sticker switch
            {
                StickerColor.Yellow => "Активность низкая.",
                StickerColor.Green => "Активность в норме.",
                _ => "Активность высокая, возможно переутомление."
            };
        }

        /// <summary>
        /// Преобразует активность в ответ API.
        /// </summary>
        private static ActivityResponse ToResponse(Activity activity)
        {
            var exerciseIsActive = (activity.Exercise != null) && activity.Exercise.IsActive;

            return new ActivityResponse
            {
                Id = activity.Id,
                ExerciseId = activity.ExerciseId,
                ExerciseName = activity.Exercise?.Name ?? string.Empty,
                Date = activity.Date,
                Minutes = activity.Minutes,
                Notes = activity.Notes,
                IsExerciseEditable = exerciseIsActive
            };
        }
    }
}
