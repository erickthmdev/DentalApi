using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace DentalApi.IntegrationTests;

public class TestApiFactory : WebApplicationFactory<Program>
{
	protected override IHost CreateHost(IHostBuilder builder)
	{
		builder.UseEnvironment("Testing");

		builder.ConfigureHostConfiguration(config =>
		{
			config.AddInMemoryCollection(
				new Dictionary<string, string?>
				{
					["Jwt:Key"] = "chave-local-de-teste-com-mais-de-32-caracteres",
					["ConnectionStrings:DefaultConnection"] =
						"Host=localhost;Database=test;Username=test;Password=test",
                    ["Jwt:Issuer"] = "DentalApi",
                    ["Jwt:Audience"] = "DentalApiClient"
                });
		});

		return base.CreateHost(builder);
	}
}

public class PatientsEndpointTests
{
	[Fact]
	public async Task BuscarPacientesSemToken_DeveRetornar401()
	{
		using var factory = new TestApiFactory();
		using var client = factory.CreateClient(
			new WebApplicationFactoryClientOptions
			{
				BaseAddress = new Uri("https://localhost"),
				AllowAutoRedirect = false
			});

		var response = await client.GetAsync("/api/patients");

		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}
}