namespace CalculadoraRtc.Core.Models.Output;

/// <summary>
/// Saída com o valor estruturado do cálculo da base de cálculo de CBS e IBS.
/// </summary>
public sealed class BaseCalculoCibsModel
{
    /// <summary>
    /// Ano do fato gerador considerado na operação.
    /// </summary>
    public int AnoFatoGerador { get; init; }

    /// <summary>
    /// Soma de todos os componentes que integram a base de cálculo
    /// (valor do bem, acréscimos, juros, multas, encargos, frete, Imposto Seletivo, outros tributos e demais importâncias).
    /// </summary>
    public decimal TotalAcrescimos { get; init; }

    /// <summary>
    /// Soma de todos os componentes excluídos ou deduzidos da base de cálculo
    /// (tributos não integrantes vigentes no ano da operação e descontos incondicionais).
    /// </summary>
    public decimal TotalDeducoes { get; init; }

    /// <summary>
    /// Valor final apurado da base de cálculo de CBS e IBS.
    /// </summary>
    public decimal BaseCalculo { get; init; }
}
