namespace HireLinkAPI.Middlewares
{
    public class RoleMiddleWare
    {
        private readonly RequestDelegate _next;

        public RoleMiddleWare(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var user = context.User;
            if (user.Identity.IsAuthenticated)
            {
                var role = user.FindFirst(ClaimTypes.Role)?.Value;

                if (role == null)
                {
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsync("Access Denied: No Role Assigned");
                    return;
                }
            }

            await _next(context);
        }
    }

}

