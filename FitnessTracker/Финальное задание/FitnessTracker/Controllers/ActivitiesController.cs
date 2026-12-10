using FitnessTracker.Dtos;
using FitnessTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Controllers
{
    /// <summary>
    /// Управление выполненными активностями.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ActivitiesController : ControllerBase
    {
        /// <summary>
        /// Сервис с бизнес-логикой активностей.
        /// </summary>
        private readonly ActivityService _activityService;

        /// <summary>
        /// Создает контроллер.
        /// </summary>
        /// <param name="activityService">Сервис активностей.</param>
        public ActivitiesController(ActivityService activityService)
        {
            _activityService = activityService;
        }

        /// <summary>
        /// Возвращает активности за все время, за день или за месяц.
        /// </summary>
        /// <param name="date">День в формате ГГГГ-ММ-ДД (необязательно).</param>
        /// <param name="year">Год для выборки по месяцу (необязательно).</param>
        /// <param name="month">Месяц для выборки по месяцу (необязательно).</param>
        /// <returns>Список активностей.</returns>
        /// <remarks>
        /// Без параметров возвращаются все активности. Параметр date выбирает день,
        /// пара параметров year и month выбирает месяц.
        /// </remarks>
        /// <response code="200">Список активностей.</response>
        /// <response code="400">Параметры периода указаны неверно.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<ActivityResponse>>> GetList(
            [FromQuery] DateOnly? date,
            [FromQuery] int? year,
            [FromQuery] int? month)
        {
            var activities = await _activityService.GetListAsync(date, year, month);

            return Ok(activities);
        }

        /// <summary>
        /// Возвращает сумму минут за день и цвет стикера.
        /// </summary>
        /// <param name="date">День в формате ГГГГ-ММ-ДД.</param>
        /// <returns>Итог за день.</returns>
        /// <remarks>
        /// Меньше 30 минут: желтый стикер. От 30 до 90 минут: зеленый. Больше 90 минут: красный.
        /// </remarks>
        /// <response code="200">Итог за день.</response>
        [HttpGet("summary")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<DaySummaryResponse>> GetDaySummary([FromQuery, Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired] DateOnly date)
        {
            var summary = await _activityService.GetDaySummaryAsync(date);

            return Ok(summary);
        }

        /// <summary>
        /// Возвращает активность по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор активности.</param>
        /// <returns>Активность.</returns>
        /// <response code="200">Активность найдена.</response>
        /// <response code="404">Активность не найдена.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ActivityResponse>> GetById(int id)
        {
            var activity = await _activityService.GetByIdAsync(id);

            if (activity == null)
            {
                return NotFound();
            }

            return Ok(activity);
        }

        /// <summary>
        /// Создает активность.
        /// </summary>
        /// <param name="request">Данные активности.</param>
        /// <returns>Созданная активность.</returns>
        /// <response code="201">Активность создана.</response>
        /// <response code="400">Нарушено правило: неактивное упражнение или превышен лимит 1440 минут за день.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ActivityResponse>> Create(ActivityRequest request)
        {
            var activity = await _activityService.CreateAsync(request);

            return CreatedAtAction(nameof(GetById), new { id = activity.Id }, activity);
        }

        /// <summary>
        /// Изменяет активность.
        /// </summary>
        /// <param name="id">Идентификатор активности.</param>
        /// <param name="request">Новые данные активности.</param>
        /// <returns>Измененная активность.</returns>
        /// <remarks>
        /// Если упражнение стало неактивным, заменить его в активности нельзя.
        /// </remarks>
        /// <response code="200">Активность изменена.</response>
        /// <response code="400">Нарушено бизнес-правило.</response>
        /// <response code="404">Активность не найдена.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ActivityResponse>> Update(int id, ActivityRequest request)
        {
            var activity = await _activityService.UpdateAsync(id, request);

            if (activity == null)
            {
                return NotFound();
            }

            return Ok(activity);
        }

        /// <summary>
        /// Удаляет активность.
        /// </summary>
        /// <param name="id">Идентификатор активности.</param>
        /// <returns>Пустой ответ.</returns>
        /// <response code="204">Активность удалена.</response>
        /// <response code="404">Активность не найдена.</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _activityService.DeleteAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
