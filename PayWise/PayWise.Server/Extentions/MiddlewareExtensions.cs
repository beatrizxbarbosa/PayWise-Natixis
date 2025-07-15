// Em /Extensions/MiddlewareExtensions.cs
namespace PayWise.Server.Extensions;

public static class MiddlewareExtensions
{
    public static WebApplication ConfigureMiddlewarePipeline(this WebApplication app)
    {
        // A ordem do pipeline é importante.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        
        // O CORS deve vir antes dos componentes que o utilizam.
        app.UseCors("AllowAngularApp");

        // Autenticação DEVE vir antes da Autorização.
        app.UseAuthentication();
        app.UseAuthorization();
        
        app.MapControllers();
        app.MapFallbackToFile("/index.html");

        return app;
    }
}