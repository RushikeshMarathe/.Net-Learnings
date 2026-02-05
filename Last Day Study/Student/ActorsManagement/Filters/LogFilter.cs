using ActorsManagement.Logger;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ActorsManagement.Filters
{
    public class LogFilter: ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            FileLogger.CurrentLogger().Log(context.HttpContext.Request.Path);
        }


        public override void OnActionExecuted(ActionExecutedContext context)
        {
            FileLogger.CurrentLogger().Log(context.HttpContext.Request.Path);
        }
    }
}
