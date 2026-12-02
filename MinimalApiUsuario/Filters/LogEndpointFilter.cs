namespace MinimalApiUsuario.Filters
{
    public class LogEndpointFilter : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var endpoint = context.HttpContext.GetEndpoint()?.DisplayName;

            // os argumentos já passaram pelo binding: id da rota, DTO do body, serviços...
            Console.WriteLine($"[Filtro] Antes: {endpoint} | argumentos: {string.Join(", ", context.Arguments)}");

            var resultado = await next(context);

            Console.WriteLine($"[Filtro] Depois: {endpoint} | resultado: {resultado?.GetType().Name}");

            return resultado;
        }
    }
 
}
