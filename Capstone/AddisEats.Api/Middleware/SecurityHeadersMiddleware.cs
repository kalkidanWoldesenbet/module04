namespace AddisEats.Api.Middleware;

public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;
    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        // Add security headers
        context.Response.Headers["X-Content-Type-Options"]= "nosniff";
        context.Response.Headers["X-Frame-Options"]= "DENY";
        //context.Response.Headers["X-XSS-Protection"]= "1; mode=block";
        context.Response.Headers["Referrer-Policy"]= "no-referrer";
        context.Response.Headers["Content-Security-Policy"]= "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self'; font-src 'self'; connect-src 'self'; frame-src 'none';";
        context.Response.Headers.Remove("Server"); // Remove the Server header for security reasons
        await _next(context);
    }
}