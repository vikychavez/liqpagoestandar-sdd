using System.Net;
using FluentAssertions;
using LiqPagoEstandar.Api.Tests.Infrastructure;
using Xunit;

namespace LiqPagoEstandar.Api.Tests;

public class AuthGuardTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AuthGuardTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Acceder_a_un_endpoint_protegido_sin_token_retorna_401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/ping");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
