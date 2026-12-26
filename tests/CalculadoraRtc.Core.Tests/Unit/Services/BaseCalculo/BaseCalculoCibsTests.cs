using CalculadoraRtc.Core.Models.Input;
using CalculadoraRtc.Core.Services.BaseCalculo;

namespace CalculadoraRtc.Core.Tests.Unit.Services.BaseCalculo;

public class BaseCalculoCibsTests
{
    private readonly BaseCalculoService _service = new();

    #region Cálculo de Base e Regras de Negócio

    [Fact]
    public void CalcularBaseCibs_QuandoTodosOsCamposPreenchidosEm2026_DeveCalcularTotaisEBaseCorretamente()
    {
        // Arrange
        var input = new BaseCalculoCibsInput
        {
            AnoFatoGerador = 2026,
            // Campos que integram (9 campos * 100m = 900m)
            ValorBem = 100m,
            AjusteAcrescimos = 100m,
            Juros = 100m,
            Multas = 100m,
            Encargos = 100m,
            Frete = 100m,
            ImpostoSeletivo = 100m,
            OutrosTributos = 100m,
            DemaisImportancias = 100m,
            // Campos que não integram (9 campos * 10m = 90m)
            Cosip = 10m,
            Ipi = 10m,
            DescontoIncondicional = 10m,
            Pis = 10m,
            PisImportacao = 10m,
            Cofins = 10m,
            CofinsImportacao = 10m,
            Icms = 10m,
            Iss = 10m
        };

        // Act
        var output = _service.CalcularBaseCibs(input);

        // Assert
        Assert.Equal(2026, output.AnoFatoGerador);
        Assert.Equal(900m, output.TotalAcrescimos);
        Assert.Equal(90m, output.TotalDeducoes);
        Assert.Equal(810m, output.BaseCalculo);
    }

    [Fact]
    public void CalcularBaseCibs_QuandoDeducoesMaioresQueAcrescimos_DeveLancarArgumentException()
    {
        // Arrange
        var input = new BaseCalculoCibsInput
        {
            AnoFatoGerador = 2026,
            ValorBem = 100m,
            DescontoIncondicional = 100.01m
        };

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => _service.CalcularBaseCibs(input));
        Assert.Contains("não pode ser negativo", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    #endregion

    #region Vigência Inicial (2026)

    [Fact]
    public void CalcularBaseCibs_QuandoAnoFatoGeradorMenorQueInicio_DeveLancarArgumentException()
    {
        // Arrange
        var input = new BaseCalculoCibsInput { AnoFatoGerador = 2025 };

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => _service.CalcularBaseCibs(input));
        Assert.Contains("Para CBS/IBS", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    #endregion

    #region Vigência PIS e COFINS (Extinção em 2027)

    [Fact]
    public void CalcularBaseCibs_QuandoAnoFor2026EPisOuCofinsExistem_DeveCalcularBase()
    {
        // Arrange
        var input = new BaseCalculoCibsInput
        {
            AnoFatoGerador = 2026,
            ValorBem = 4m,
            Pis = 1m,
            PisImportacao = 1m,
            Cofins = 1m,
            CofinsImportacao = 1m
        };

        // Act
        var output = _service.CalcularBaseCibs(input);

        // Assert
        Assert.Equal(4m, output.TotalAcrescimos);
        Assert.Equal(4m, output.TotalDeducoes);
        Assert.Equal(0m, output.BaseCalculo);
    }

    [Theory]
    [MemberData(nameof(CasosPisCofins))]
    public void CalcularBaseCibs_QuandoPisOuCofinsExisteAPartirDe2027_DeveLancarArgumentException(
        int ano,
        decimal pis,
        decimal pisImportacao,
        decimal cofins,
        decimal cofinsImportacao,
        string camposEsperados)
    {
        // Arrange
        var input = new BaseCalculoCibsInput
        {
            AnoFatoGerador = ano,
            Pis = pis,
            PisImportacao = pisImportacao,
            Cofins = cofins,
            CofinsImportacao = cofinsImportacao
        };

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => _service.CalcularBaseCibs(input));
        Assert.Contains(camposEsperados, ex.Message);
    }

    [Theory]
    [InlineData(2027)]
    [InlineData(2028)]
    public void CalcularBaseCibs_QuandoPisECofinsNaoExistemAPartirDe2027_DeveCalcularBase(int ano)
    {
        // Arrange
        var input = new BaseCalculoCibsInput { AnoFatoGerador = ano };

        // Act
        var output = _service.CalcularBaseCibs(input);

        // Assert
        Assert.Equal(ano, output.AnoFatoGerador);
        Assert.Equal(0m, output.BaseCalculo);
    }

    #endregion

    #region Vigência ICMS e ISS (Extinção em 2033)

    [Fact]
    public void CalcularBaseCibs_QuandoIcmsEIssInformadosAntesDe2033_DeveAbaterDaBaseSemErro()
    {
        // Arrange
        var input = new BaseCalculoCibsInput
        {
            AnoFatoGerador = 2032,
            ValorBem = 100m,
            Icms = 10m,
            Iss = 5m
        };

        // Act
        var output = _service.CalcularBaseCibs(input);

        // Assert
        Assert.Equal(100m, output.TotalAcrescimos);
        Assert.Equal(15m, output.TotalDeducoes);
        Assert.Equal(85m, output.BaseCalculo);
    }

    [Theory]
    [MemberData(nameof(CasosIcmsOuIss))]
    public void CalcularBaseCibs_QuandoIcmsOuIssExisteAPartirDe2033_DeveLancarArgumentException(
        int ano,
        decimal icms,
        decimal iss,
        string camposEsperados)
    {
        // Arrange
        var input = new BaseCalculoCibsInput
        {
            AnoFatoGerador = ano,
            Icms = icms,
            Iss = iss
        };

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => _service.CalcularBaseCibs(input));
        Assert.Contains(camposEsperados, ex.Message);
    }

    [Theory]
    [InlineData(2033)]
    [InlineData(2034)]
    public void CalcularBaseCibs_QuandoIcmsEIssNaoExistemAPartirDe2033_DeveCalcularBase(int ano)
    {
        // Arrange
        var input = new BaseCalculoCibsInput { AnoFatoGerador = ano };

        // Act
        var output = _service.CalcularBaseCibs(input);

        // Assert
        Assert.Equal(ano, output.AnoFatoGerador);
        Assert.Equal(0m, output.BaseCalculo);
    }

    #endregion

    #region Massas de Dados (TheoryData)

    public static TheoryData<int, decimal, decimal, decimal, decimal, string> CasosPisCofins => new()
    {
        { 2027, 1m, 0m, 0m, 0m, "PIS" },
        { 2027, 0m, 1m, 0m, 0m, "PIS Importação" },
        { 2027, 0m, 0m, 1m, 0m, "COFINS" },
        { 2027, 0m, 0m, 0m, 1m, "COFINS Importação" },
        { 2027, 1m, 1m, 0m, 0m, "PIS, PIS Importação" },
        { 2027, 1m, 0m, 1m, 0m, "COFINS, PIS" },
        { 2027, 1m, 0m, 0m, 1m, "COFINS Importação, PIS" },
        { 2027, 0m, 1m, 1m, 0m, "COFINS, PIS Importação" },
        { 2027, 0m, 1m, 0m, 1m, "COFINS Importação, PIS Importação" },
        { 2027, 0m, 0m, 1m, 1m, "COFINS, COFINS Importação" },
        { 2027, 1m, 1m, 1m, 0m, "COFINS, PIS, PIS Importação" },
        { 2027, 1m, 1m, 0m, 1m, "COFINS Importação, PIS, PIS Importação" },
        { 2027, 1m, 0m, 1m, 1m, "COFINS, COFINS Importação, PIS" },
        { 2027, 0m, 1m, 1m, 1m, "COFINS, COFINS Importação, PIS Importação" },
        { 2027, 1m, 1m, 1m, 1m, "COFINS, COFINS Importação, PIS, PIS Importação" },

        { 2028, 1m, 0m, 0m, 0m, "PIS" },
        { 2028, 0m, 1m, 0m, 0m, "PIS Importação" },
        { 2028, 0m, 0m, 1m, 0m, "COFINS" },
        { 2028, 0m, 0m, 0m, 1m, "COFINS Importação" },
        { 2028, 1m, 1m, 0m, 0m, "PIS, PIS Importação" },
        { 2028, 1m, 0m, 1m, 0m, "COFINS, PIS" },
        { 2028, 1m, 0m, 0m, 1m, "COFINS Importação, PIS" },
        { 2028, 0m, 1m, 1m, 0m, "COFINS, PIS Importação" },
        { 2028, 0m, 1m, 0m, 1m, "COFINS Importação, PIS Importação" },
        { 2028, 0m, 0m, 1m, 1m, "COFINS, COFINS Importação" },
        { 2028, 1m, 1m, 1m, 0m, "COFINS, PIS, PIS Importação" },
        { 2028, 1m, 1m, 0m, 1m, "COFINS Importação, PIS, PIS Importação" },
        { 2028, 1m, 0m, 1m, 1m, "COFINS, COFINS Importação, PIS" },
        { 2028, 0m, 1m, 1m, 1m, "COFINS, COFINS Importação, PIS Importação" },
        { 2028, 1m, 1m, 1m, 1m, "COFINS, COFINS Importação, PIS, PIS Importação" }
    };

    public static TheoryData<int, decimal, decimal, string> CasosIcmsOuIss => new()
    {
        { 2033, 1m, 0m, "ICMS" },
        { 2034, 1m, 0m, "ICMS" },
        { 2033, 0m, 1m, "ISS" },
        { 2034, 0m, 1m, "ISS" },
        { 2033, 1m, 1m, "ICMS, ISS" },
        { 2034, 1m, 1m, "ICMS, ISS" }
    };

    #endregion
}
