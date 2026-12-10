using FitnessTracker.Data;
using FitnessTracker.Dtos;
using FitnessTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Controllers
{
    /// <summary>
    /// Управление тренировочными программами.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ProgramsController : ControllerBase
    {
        /// <summary>
        /// Контекст базы данных.
        /// </summary>
        private readonly FitnessContext _context;

        /// <summary>
        /// Создает контроллер.
        /// </summary>
        /// <param name="context">Контекст базы данных.</param>
        public ProgramsController(FitnessContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Возвращает список тренировочных программ.
        /// </summary>
        /// <param name="isActive">Фильтр по признаку активности (необязательно).</param>
        /// <returns>Список программ.</returns>
        /// <response code="200">Список программ.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TrainingProgramResponse>>> GetAll([FromQuery] bool? isActive)
        {
            IQueryable<TrainingProgram> query = _context.TrainingPrograms.AsNoTracking();

            if (isActive.HasValue)
            {
                query = query.Where(program => program.IsActive == isActive.Value);
            }

            var programs = await query.OrderBy(program => program.Name).ToListAsync();
            var responses = programs.Select(ToResponse).ToList();

            return Ok(responses);
        }

        /// <summary>
        /// Возвращает программу по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор программы.</param>
        /// <returns>Программа.</returns>
        /// <response code="200">Программа найдена.</response>
        /// <response code="404">Программа не найдена.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TrainingProgramResponse>> GetById(int id)
        {
            var program = await _context.TrainingPrograms
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == id);

            if (program == null)
            {
                return NotFound();
            }

            return Ok(ToResponse(program));
        }

        /// <summary>
        /// Создает тренировочную программу.
        /// </summary>
        /// <param name="request">Данные программы.</param>
        /// <returns>Созданная программа.</returns>
        /// <response code="201">Программа создана.</response>
        /// <response code="400">Данные некорректны.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TrainingProgramResponse>> Create(TrainingProgramRequest request)
        {
            var program = new TrainingProgram
            {
                Name = request.Name,
                Type = request.Type,
                IsActive = request.IsActive
            };

            _context.TrainingPrograms.Add(program);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = program.Id }, ToResponse(program));
        }

        /// <summary>
        /// Изменяет тренировочную программу.
        /// </summary>
        /// <param name="id">Идентификатор программы.</param>
        /// <param name="request">Новые данные программы.</param>
        /// <returns>Измененная программа.</returns>
        /// <response code="200">Программа изменена.</response>
        /// <response code="400">Данные некорректны.</response>
        /// <response code="404">Программа не найдена.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TrainingProgramResponse>> Update(int id, TrainingProgramRequest request)
        {
            var program = await _context.TrainingPrograms.FirstOrDefaultAsync(item => item.Id == id);

            if (program == null)
            {
                return NotFound();
            }

            program.Name = request.Name;
            program.Type = request.Type;
            program.IsActive = request.IsActive;

            await _context.SaveChangesAsync();

            return Ok(ToResponse(program));
        }

        /// <summary>
        /// Удаляет тренировочную программу.
        /// </summary>
        /// <param name="id">Идентификатор программы.</param>
        /// <returns>Пустой ответ.</returns>
        /// <response code="204">Программа удалена.</response>
        /// <response code="404">Программа не найдена.</response>
        /// <response code="409">У программы есть упражнения, удалить ее нельзя.</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id)
        {
            var program = await _context.TrainingPrograms.FirstOrDefaultAsync(item => item.Id == id);

            if (program == null)
            {
                return NotFound();
            }

            var hasExercises = await _context.Exercises
                .AnyAsync(exercise => exercise.TrainingProgramId == id);

            if (hasExercises)
            {
                return Problem(
                    title: "Программу нельзя удалить",
                    detail: "У программы есть упражнения. Сначала удалите их.",
                    statusCode: StatusCodes.Status409Conflict);
            }

            _context.TrainingPrograms.Remove(program);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Преобразует программу в ответ API.
        /// </summary>
        private static TrainingProgramResponse ToResponse(TrainingProgram program)
        {
            return new TrainingProgramResponse
            {
                Id = program.Id,
                Name = program.Name,
                Type = program.Type,
                IsActive = program.IsActive
            };
        }
    }
}
