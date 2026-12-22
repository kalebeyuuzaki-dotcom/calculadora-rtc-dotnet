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
}