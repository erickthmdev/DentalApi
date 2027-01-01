using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace DentalApi.IntegrationTests;

public class JwtValidationTests
{
    [Theory]
    [InlineData("valido", true)]
    [InlineData("expirado", false)]
    [InlineData("emissor_invalido", false)]
    [InlineData("destinatario_invalido", false)]
    public async Task ValidarToken_DeveRespeitarConfiguracao(
        string cenario, bool esperado)
    {
        using var factory = new TestApiFactory();
        using var scope = factory.Services.CreateScope();

        var config = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        var key = Environment.GetEnvironmentVariable("JWT_KEY")
            ?? config["Jwt:Key"]
            ?? throw new InvalidOperationException("Chave ausente.");

        var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
            ?? config["Jwt:Issuer"];

        var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
            ?? config["Jwt:Audience"];

        var agora = DateTime.UtcNow;

        var token = new JwtSecurityToken(
            issuer: cenario == "emissor_invalido"
                ? "OutroEmissor" : issuer,
            audience: cenario == "destinatario_invalido"
                ? "OutroDestinatario" : audience,
            notBefore: agora.AddMinutes(-10),
            expires: cenario == "expirado"
                ? agora.AddMinutes(-1) : agora.AddMinutes(5),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256)
        );

        var tokenTexto = new JwtSecurityTokenHandler()
            .WriteToken(token);

        var context = new DefaultHttpContext
        {
            RequestServices = scope.ServiceProvider
        };

        context.Request.Headers["Authorization"] =
            $"Bearer {tokenTexto}";

        var authentication = scope.ServiceProvider
            .GetRequiredService<IAuthenticationService>();

        var resultado = await authentication.AuthenticateAsync(
            context, JwtBearerDefaults.AuthenticationScheme);

        Assert.Equal(esperado, resultado.Succeeded);
    }
}