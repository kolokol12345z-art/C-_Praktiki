using FitnessTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FitnessTracker.Filters
{
    /// <summary>
    /// Преобразует нарушение бизнес-правила в ответ 400 Bad Request.
    /// </summary>
    public class BusinessRuleExceptionFilter : IExceptionFilter
    {
        /// <inheritdoc />
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is not BusinessRuleException exception)
            {
                return;
            }

            var problem = new ProblemDetails
            {
                Title = "Нарушено бизнес-правило",
                Detail = exception.Message,
                Status = StatusCodes.Status400BadRequest
            };

            context.Result = new BadRequestObjectResult(problem);
            context.ExceptionHandled = true;
        }
    }
}
