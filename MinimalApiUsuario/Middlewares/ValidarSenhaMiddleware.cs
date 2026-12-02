using System.Text.Json;

namespace MinimalApiUsuario.Middlewares
{
    public sealed class ValidarSenhaMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Method.Equals(HttpMethods.Post, StringComparison.OrdinalIgnoreCase) &&
                context.Request.Path.Equals("/usuarios", StringComparison.OrdinalIgnoreCase))
            {
                context.Request.EnableBuffering();

                using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;

                try
                {
                    using var json = JsonDocument.Parse(body);
                    var senha = json.RootElement.TryGetProperty("senha", out var senhaProperty)
                        ? senhaProperty.GetString()
                        : null;

                    if (string.IsNullOrWhiteSpace(senha) || senha.Length < 6)
                    {
                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        await context.Response.WriteAsJsonAsync(new
                        {
                            erro = "A senha é obrigatória e deve conter pelo menos 6 caracteres."
                        });
                        return;
                    }
                }
                catch (JsonException)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        erro = "O corpo da requisição deve ser um JSON válido."
                    });
                    return;
                }
            }

            await next(context);
        }
    }
}
