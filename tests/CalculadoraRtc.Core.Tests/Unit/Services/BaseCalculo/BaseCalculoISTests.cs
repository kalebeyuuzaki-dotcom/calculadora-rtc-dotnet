using CalculadoraRtc.Core.Models.Input;
using CalculadoraRtc.Core.Services.BaseCalculo;

namespace CalculadoraRtc.Core.Tests.Unit.Services.BaseCalculo;

public class BaseCalculoIsTests
{
    private readonly BaseCalculoService _service = new();

    #region Cálculo de Base e Regras de Negócio

    [Fact]
    public void CalcularBaseIS_QuandoTodosOsCamposPreenchidosNoPeriodoTransicao_DeveCalcularTotaisEBaseCorretamente()
    {
        // Arrange
        var input = new BaseCalculoISMercadoriasInput
        {
            AnoFatoGerador = 2027,
            // Campos que integram (8 campos * 100m = 800m)
            ValorBem = 100m,
            AjusteAcrescimos = 100m,
            Juros = 100m,
            Multas = 100m,
            Encargos = 100m,
            Frete = 100m,
            OutrosTributos = 100m,
            DemaisImportancias = 100m,
            // Campos que não integram (7 campos * 10m = 70m)
            Icms = 10m,
            Iss = 10m,
            Cosip = 10m,
            Ipi = 10m,
            DescontoIncondicional = 10m,
            Bonificacao = 10m,
            DevolucaoVendas = 10m
        };

        // Act
        var output = _service.CalcularBaseIS(input);

        // Assert
        Assert.Equal(2027, output.AnoFatoGerador);
        Assert.Equal(800m, output.TotalAcrescimos);
        Assert.Equal(70m, output.TotalDeducoes);
        Assert.Equal(730m, output.BaseCalculo);
    }

    [Fact]
    public void CalcularBaseIS_QuandoDeducoesMaioresQueAcrescimos_DeveLancarArgumentException()
    {
        // Arrange
        var input = new BaseCalculoISMercadoriasInput
        {
            AnoFatoGerador = 2027,
            ValorBem = 100m,
            DescontoIncondicional = 100.01m
        };

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => _service.CalcularBaseIS(input));
        Assert.Contains("não pode ser negativo", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    #endregion

    #region Vigência Inicial (2027)

    [Fact]
    public void CalcularBaseIS_QuandoAnoFatoGeradorMenorQueInicio_DeveLancarArgumentException()
    {
        // Arrange
        var input = new BaseCalculoISMercadoriasInput { AnoFatoGerador = 2026 };

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => _service.CalcularBaseIS(input));
        Assert.Contains("Para IS", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    #endregion

    #region Vigência ICMS e ISS (Extinção em 2033)

    [Fact]
    public void CalcularBaseIS_QuandoIcmsEIssInformadosAntesDe2033_DeveAbaterDaBaseSemErro()
    {
        // Arrange
        var input = new BaseCalculoISMercadoriasInput
        {
            AnoFatoGerador = 2032,
            ValorBem = 100m,
            Icms = 10m,
            Iss = 5m
        };

        // Act
        var output = _service.CalcularBaseIS(input);

        // Assert
        Assert.Equal(100m, output.TotalAcrescimos);
        Assert.Equal(15m, output.TotalDeducoes);
        Assert.Equal(85m, output.BaseCalculo);
    }

    [Theory]
    [MemberData(nameof(CasosIcmsOuIss))]
    public void CalcularBaseIS_QuandoIcmsOuIssExisteAPartirDe2033_DeveLancarArgumentException(
        int ano,
        decimal icms,
        decimal iss,
        string camposEsperados)
    {
        // Arrange
        var input = new BaseCalculoISMercadoriasInput
        {
            AnoFatoGerador = ano,
            Icms = icms,
            Iss = iss
        };

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => _service.CalcularBaseIS(input));
        Assert.Contains(camposEsperados, ex.Message);
    }

    [Theory]
    [InlineData(2033)]
    [InlineData(2034)]
    public void CalcularBaseIS_QuandoIcmsEIssNaoExistemAPartirDe2033_DeveCalcularBase(int ano)
    {
        // Arrange
        var input = new BaseCalculoISMercadoriasInput { AnoFatoGerador = ano };

        // Act
        var output = _service.CalcularBaseIS(input);

        // Assert
        Assert.Equal(ano, output.AnoFatoGerador);
        Assert.Equal(0m, output.BaseCalculo);
    }

    #endregion

    #region Massas de Dados (TheoryData)

    public static TheoryData<int, decimal, decimal, string> CasosIcmsOuIss => new()
    {
        { 2033, 1.05m, 0m, "ICMS" },
        { 2034, 1.05m, 0m, "ICMS" },
        { 2033, 0m, 1.05m, "ISS" },
        { 2034, 0m, 1.05m, "ISS" },
        { 2033, 1m, 1.05m, "ICMS, ISS" },
        { 2034, 1m, 1.05m, "ICMS, ISS" }
    };

    #endregion
}
