using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CalculadoraRtc.Core.Models.Input;

/// <summary>
/// Entrada para cálculo da base de CBS e IBS.
/// Informa os valores que integram e não integram a base de cálculo conforme o
/// ano do fato gerador.
/// </summary>
public sealed class BaseCalculoCibsInput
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
    [Display(Name = "Valor do Bem (antes dos descontos/ajustes)")]
    public decimal ValorBem { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "O ajuste de acréscimos deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Ajuste decorrentes de acréscimos")]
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

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "O frete deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Frete cobrado como parte do valor da operação")]
    public decimal Frete { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "O Imposto Seletivo deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Imposto Seletivo")]
    public decimal ImpostoSeletivo { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "Outros tributos devem ser maiores ou iguais a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "Outros tributos (exceto CBS e IBS) e preços públicos, inclusive tarifas")]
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

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "O PIS deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "PIS")]
    public decimal Pis { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "O PIS Importação deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "PIS Importação")]
    public decimal PisImportacao { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "A COFINS deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "COFINS")]
    public decimal Cofins { get; set; } = 0.00m;

    [Range(typeof(decimal), ValorMinimo, ValorMaximo, ParseLimitsInInvariantCulture = true, ErrorMessage = "A COFINS Importação deve ser maior ou igual a zero.")]
    [DefaultValue(typeof(decimal), "0.00")]
    [Display(Name = "COFINS Importação")]
    public decimal CofinsImportacao { get; set; } = 0.00m;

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
}