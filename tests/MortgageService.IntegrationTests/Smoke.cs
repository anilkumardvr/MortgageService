using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Threading.Tasks;
using Xunit;

public class Smoke : IClassFixture<WebApplicationFactory<MortgageService.WebApi.Program>>
{
    private readonly WebApplicationFactory<MortgageService.WebApi.Program> _factory;
    public Smoke(WebApplicationFactory<MortgageService.WebApi.Program> factory) => _factory = factory;

    [Fact]
    public async Task Swagger_Should_Load()
    {
        var c = _factory.CreateClient();
        var res = await c.GetAsync("/swagger/v1/swagger.json");
        res.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
