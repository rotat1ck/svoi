using Svoi.API.Exceptions;

namespace Svoi.API.Middlewares.Exceptions {
    public class FriendMiddleware {
        private readonly RequestDelegate next;

        public FriendMiddleware(RequestDelegate next) {
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context) {
            try {
                await next(context);
            } catch (ObjectExistException ex) {
                await ExceptionHandler.HandleExceptionAsync(context, 400, ex.Message);
            } catch (InvalidActionException ex) {
                await ExceptionHandler.HandleExceptionAsync(context, 400, ex.Message);
            }
        }
    }
}
