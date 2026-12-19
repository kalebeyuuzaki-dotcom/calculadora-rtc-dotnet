using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CalculadoraRtc.Core.Models.Input.BaseCalculo;

/// <summary>
/// Entrada para cálculo da base do Imposto Seletivo sobre mercadorias.
/// Consolida os componentes monetários da operação que impactam a formação da
/// base de cálculo no ano informado.
/// </summary>
public sealed class BaseCalculoISMercadoriasInput
{
    private const string ValorMinimo = "0.00";
    private const string ValorMaximo = "9999999999999.99"; // 13 inteiros e 2 decimais

    [Required(ErrorMessage = "O ano do fato gerador é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "O ano do fato gerador deve ser maior que zero.")]
    [Display(Name = "Ano do Fato Gerador")]
    public int AnoFatoGerador { get; set; }

    // --- Integra Base de Cálculo ---

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "O valor do bem deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Valor do bem (antes dos descontos/ajustes)")]
    public decimal ValorBem { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "O ajuste de acréscimos deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Ajuste decorrente de acréscimos")]
    public decimal AjusteAcrescimos { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "Os juros devem ser maiores ou iguais a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Juros")]
    public decimal Juros { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "As multas devem ser maiores ou iguais a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Multas")]
    public decimal Multas { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "Os encargos devem ser maiores ou iguais a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Encargos")]
    public decimal Encargos { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "O frete cobrado deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Frete cobrado como parte do valor da operação")]
    public decimal FreteCobrado { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "Outros tributos devem ser maiores ou iguais a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Tributos (exceto CBS, IBS e o próprio IS) e preços públicos, inclusive tarifas")]
    public decimal OutrosTributos { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "Demais importâncias devem ser maiores ou iguais a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Demais importâncias cobradas ou recebidas como parte do valor da operação, inclusive seguros e taxas")]
    public decimal DemaisImportancias { get; set; } = 0.00m;

    // --- Não integra Base de Cálculo ---

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "O ICMS deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "ICMS")]
    public decimal Icms { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "O ISS deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "ISS")]
    public decimal Iss { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "A COSIP deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "COSIP")]
    public decimal Cosip { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "O IPI deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "IPI")]
    public decimal Ipi { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "O desconto incondicional deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Desconto Incondicional")]
    public decimal DescontoIncondicional { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "A bonificação deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Bonificações que constem do respectivo documento fiscal e não dependam de evento posterior (§ 2º do Art. 417)")]
    public decimal Bonificacao { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "A devolução de vendas deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Devoluções de bens vendidos nos termos do Art. 418")]
    public decimal DevolucaoVendas { get; set; } = 0.00m;
}
