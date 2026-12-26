namespace CalculadoraRtc.Core.Models.Output;

/// <summary>
/// Resultado estruturado do cálculo da base do Imposto Seletivo (IS) sobre mercadorias.
/// </summary>
public sealed class BaseCalculoISMercadoriasModel
{
    /// <summary>
    /// Ano do fato gerador considerado na operação.
    /// </summary>
    public int AnoFatoGerador { get; init; }

    /// <summary>
    /// Soma de todos os componentes que integram a base de cálculo
    /// (valor do bem, acréscimos, juros, multas, encargos, frete, outros tributos e demais importâncias).
    /// </summary>
    public decimal TotalAcrescimos { get; init; }

    /// <summary>
    /// Soma de todos os componentes excluídos ou deduzidos da base de cálculo
    /// (tributos não integrantes, descontos incondicionais, bonificações e devoluções).
    /// </summary>
    public decimal TotalDeducoes { get; init; }

    /// <summary>
    /// Valor final apurado da base de cálculo do Imposto Seletivo.
    /// </summary>
    public decimal BaseCalculo { get; init; }
}
