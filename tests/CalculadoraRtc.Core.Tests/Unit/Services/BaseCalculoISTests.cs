using CalculadoraRtc.Core.Models.Input.BaseCalculo;
using CalculadoraRtc.Core.Services.BaseCalculo;

namespace CalculadoraRtc.Core.Tests.Unit.Services;

public class BaseCalculoIsTests
{
    [Fact]
    public void CalcularBaseIS_QuandoAnoFatoGeradorMenorQueInicio_DeveLancarArgumentException()
    {
        // Arrange
        var service = new BaseCalculoService();

        var input = new BaseCalculoISMercadoriasInput { AnoFatoGerador = 2026 };

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => service.CalcularBaseIS(input));
        Assert.Contains("Para IS", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    public static TheoryData<int, decimal, decimal, string> CasosICMSOuISS => new()
    {
        { 2033, 1.05m, 0m, "ICMS" },
        { 2034, 1.05m, 0m, "ICMS" },
        { 2033, 0m, 1.05m, "ISS" },
        { 2034, 0m, 1.05m, "ISS" },
        { 2033, 1m, 1.05m, "ICMS, ISS" },
        { 2034, 1m, 1.05m, "ICMS, ISS" }
    };

    [Theory]
    [MemberData(nameof(CasosICMSOuISS))]
    public void CalcularBaseIS_QuandoICMSOuISSExisteAPartirDe2033_DeveLancarArgumentException(
        int ano,
        decimal icms,
        decimal iss,
        string camposEsperados)
    {
        // Arrange
        var service = new BaseCalculoService();
        var input = new BaseCalculoISMercadoriasInput
        {
            AnoFatoGerador = ano,
            Icms = icms,
            Iss = iss
        };

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => service.CalcularBaseIS(input));
        Assert.Contains(camposEsperados, ex.Message);
    }

    [Theory]
    [InlineData(2033)]
    [InlineData(2034)]
    public void CalcularBaseIS_QuandoICMSEISSNaoExistemAPartirDe2033_DeveCalcularBase(
    int ano)
    {
        // Arrange
        var service = new BaseCalculoService();
        var input = new BaseCalculoISMercadoriasInput
        {
            AnoFatoGerador = ano
        };

        // Act
        var output = service.CalcularBaseIS(input);

        // Assert
        Assert.Equal(ano, output.AnoFatoGerador);
        Assert.Equal(0m, output.BaseCalculo);
    }
}