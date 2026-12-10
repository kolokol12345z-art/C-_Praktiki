using FitnessTracker.Data;
using FitnessTracker.Dtos;
using FitnessTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Controllers
{
    /// <summary>
    /// Управление упражнениями.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ExercisesController : ControllerBase
    {
        /// <summary>
        /// Контекст базы данных.
        /// </summary>
        private readonly FitnessContext _context;

        /// <summary>
        /// Создает контроллер.
        /// </summary>
        /// <param name="context">Контекст базы данных.</param>
        public ExercisesController(FitnessContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Возвращает список упражнений.
        /// </summary>
        /// <param name="programId">Фильтр по программе (необязательно).</param>
        /// <param name="isActive">Фильтр по признаку активности (необязательно).</param>
        /// <returns>Список упражнений.</returns>
        /// <response code="200">Список упражнений.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ExerciseResponse>>> GetAll(
            [FromQuery] int? programId,
            [FromQuery] bool? isActive)
        {
            IQueryable<Exercise> query = _context.Exercises
                .AsNoTracking()
                .Include(exercise => exercise.TrainingProgram);

            if (programId.HasValue)
            {
                query = query.Where(exercise => exercise.TrainingProgramId == programId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(exercise => exercise.IsActive == isActive.Value);
            }

            var exercises = await query.OrderBy(exercise => exercise.Name).ToListAsync();
            var responses = exercises.Select(ToResponse).ToList();

            return Ok(responses);
        }

        /// <summary>
        /// Возвращает упражнение по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор упражнения.</param>
        /// <returns>Упражнение.</returns>
        /// <response code="200">Упражнение найдено.</response>
        /// <response code="404">Упражнение не найдено.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExerciseResponse>> GetById(int id)
        {
            var exercise = await _context.Exercises
                .AsNoTracking()
                .Include(item => item.TrainingProgram)
                .FirstOrDefaultAsync(item => item.Id == id);

            if (exercise == null)
            {
                return NotFound();
            }

            return Ok(ToResponse(exercise));
        }

        /// <summary>
        /// Создает упражнение.
        /// </summary>
        /// <param name="request">Данные упражнения.</param>
        /// <returns>Созданное упражнение.</returns>
        /// <response code="201">Упражнение создано.</response>
        /// <response code="400">Данные некорректны или программа не найдена.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ExerciseResponse>> Create(ExerciseRequest request)
        {
            var program = await _context.TrainingPrograms
                .FirstOrDefaultAsync(item => item.Id == request.TrainingProgramId);

            if (program == null)
            {
                return ProgramNotFound(request.TrainingProgramId);
            }

            var exercise = new Exercise
            {
                Name = request.Name,
                TrainingProgramId = program.Id,
                TrainingProgram = program,
                IsActive = request.IsActive
            };

            _context.Exercises.Add(exercise);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = exercise.Id }, ToResponse(exercise));
        }

        /// <summary>
        /// Изменяет упражнение.
        /// </summary>
        /// <param name="id">Идентификатор упражнения.</param>
        /// <param name="request">Новые данные упражнения.</param>
        /// <returns>Измененное упражнение.</returns>
        /// <response code="200">Упражнение изменено.</response>
        /// <response code="400">Данные некорректны или программа не найдена.</response>
        /// <response code="404">Упражнение не найдено.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExerciseResponse>> Update(int id, ExerciseRequest request)
        {
            var exercise = await _context.Exercises.FirstOrDefaultAsync(item => item.Id == id);

            if (exercise == null)
            {
                return NotFound();
            }

            var program = await _context.TrainingPrograms
                .FirstOrDefaultAsync(item => item.Id == request.TrainingProgramId);

            if (program == null)
            {
                return ProgramNotFound(request.TrainingProgramId);
            }

            exercise.Name = request.Name;
            exercise.TrainingProgramId = program.Id;
            exercise.TrainingProgram = program;
            exercise.IsActive = request.IsActive;

            await _context.SaveChangesAsync();

            return Ok(ToResponse(exercise));
        }

        /// <summary>
        /// Удаляет упражнение.
        /// </summary>
        /// <param name="id">Идентификатор упражнения.</param>
        /// <returns>Пустой ответ.</returns>
        /// <response code="204">Упражнение удалено.</response>
        /// <response code="404">Упражнение не найдено.</response>
        /// <response code="409">По упражнению есть активности, удалить его нельзя.</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id)
        {
            var exercise = await _context.Exercises.FirstOrDefaultAsync(item => item.Id == id);

            if (exercise == null)
            {
                return NotFound();
            }

            var hasActivities = await _context.Activities
                .AnyAsync(activity => activity.ExerciseId == id);

            if (hasActivities)
            {
                return Problem(
                    title: "Упражнение нельзя удалить",
                    detail: "По упражнению есть активности. Сначала удалите их.",
                    statusCode: StatusCodes.Status409Conflict);
            }

            _context.Exercises.Remove(exercise);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Формирует ответ 400, если программа не найдена.
        /// </summary>
        private ObjectResult ProgramNotFound(int programId)
        {
            return Problem(
                title: "Ошибка проверки",
                detail: $"Тренировочная программа {programId} не найдена.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        /// <summary>
        /// Преобразует упражнение в ответ API.
        /// </summary>
        private static ExerciseResponse ToResponse(Exercise exercise)
        {
            return new ExerciseResponse
            {
                Id = exercise.Id,
                Name = exercise.Name,
                TrainingProgramId = exercise.TrainingProgramId,
                TrainingProgramName = exercise.TrainingProgram?.Name ?? string.Empty,
                IsActive = exercise.IsActive
            };
        }
    }
}
