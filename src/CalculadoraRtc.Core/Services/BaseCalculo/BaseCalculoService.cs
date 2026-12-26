using CalculadoraRtc.Core.Models.Input;
using CalculadoraRtc.Core.Models.Output;

namespace CalculadoraRtc.Core.Services.BaseCalculo;

/// <summary>
/// Serviço responsável por calcular as bases de cálculo de IS, CBS e IBS,
/// validando ano de vigência e consistência dos valores informados.
/// </summary>
public class BaseCalculoService : IBaseCalculoService
{
    private const int AnoInicioCbsIbs = 2026;
    private const int AnoInicioIs = 2027;

    private const int AnoExtincaoPisCofins = 2027;
    private const int AnoExtincaoIcmsIss = 2033;

    private static readonly string MensagemErroIs = $"Para IS, o ano do fato gerador deve ser {AnoInicioIs} ou superior.";
    private static readonly string MensagemErroCbsIbs = $"Para CBS/IBS, o ano do fato gerador deve ser {AnoInicioCbsIbs} ou superior.";

    public BaseCalculoService() { }

    /// <summary>
    /// Afere a base de cálculo para IS, considerando os campos que integram e não integram
    /// a base de cálculo, conforme regras de cada tributo.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public BaseCalculoISMercadoriasModel CalcularBaseIS(BaseCalculoISMercadoriasInput input)
    {
        int anoFatoGerador = input.AnoFatoGerador;
        ValidaInicioTributo(anoFatoGerador, AnoInicioIs, MensagemErroIs);

        ValidaValoresForaLimiteVigenciaPermitido(
            new Dictionary<string, decimal>
            {
                { "ICMS", input.Icms },
                { "ISS", input.Iss }
            },
            anoFatoGerador,
            AnoExtincaoIcmsIss
        );

        decimal integra = input.ValorBem
            + input.AjusteAcrescimos
            + input.Juros
            + input.Multas
            + input.Encargos
            + input.Frete
            + input.OutrosTributos
            + input.DemaisImportancias;

        decimal naoIntegra = input.Icms
            + input.Iss
            + input.Cosip
            + input.Ipi
            + input.DescontoIncondicional
            + input.Bonificacao
            + input.DevolucaoVendas;

        decimal baseCalculo = integra - naoIntegra;

        ValidaValorFinalBaseCalculo(baseCalculo);

        return new BaseCalculoISMercadoriasModel
        {
            AnoFatoGerador = anoFatoGerador,
            TotalAcrescimos = integra,
            TotalDeducoes = naoIntegra,
            BaseCalculo = baseCalculo
        };
    }

    /// <summary>
    /// Afere a base de cálculo para CBS/IBS, considerando os campos que integram e não integram
    /// a base de cálculo, conforme regras de cada tributo.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public BaseCalculoCibsModel CalcularBaseCibs(BaseCalculoCibsInput input)
    {
        int anoFatoGerador = input.AnoFatoGerador;
        ValidaInicioTributo(anoFatoGerador, AnoInicioCbsIbs, MensagemErroCbsIbs);

        ValidaValoresForaLimiteVigenciaPermitido(
            new Dictionary<string, decimal>
            {
                { "PIS", input.Pis },
                { "PIS Importação", input.PisImportacao },
                { "COFINS", input.Cofins },
                { "COFINS Importação", input.CofinsImportacao }
            },
            anoFatoGerador,
            AnoExtincaoPisCofins
        );

        ValidaValoresForaLimiteVigenciaPermitido(
            new Dictionary<string, decimal>
            {
                { "ICMS", input.Icms },
                { "ISS", input.Iss }
            },
            anoFatoGerador,
            AnoExtincaoIcmsIss
        );

        decimal integra = input.ValorBem
            + input.AjusteAcrescimos
            + input.Juros
            + input.Multas
            + input.Encargos
            + input.Frete
            + input.ImpostoSeletivo
            + input.OutrosTributos
            + input.DemaisImportancias;

        decimal naoIntegra = input.Cosip
            + input.Ipi
            + input.DescontoIncondicional
            + input.Pis
            + input.PisImportacao
            + input.Cofins
            + input.CofinsImportacao
            + input.Icms
            + input.Iss;

        decimal baseCalculo = integra - naoIntegra;

        ValidaValorFinalBaseCalculo(baseCalculo);

        return new BaseCalculoCibsModel
        {
            AnoFatoGerador = anoFatoGerador,
            TotalAcrescimos = integra,
            TotalDeducoes = naoIntegra,
            BaseCalculo = baseCalculo
        };
    }

    /// <summary>
    /// Valida se o ano do fato gerador é inferior ao ano de início do tributo.
    /// Nesse caso, lança uma exceção com a mensagem de erro informada.
    /// </summary>
    /// <param name="anoFatoGerador">Ano do fato gerador informado.</param>
    /// <param name="anoInicio">Ano de início do tributo.</param>
    /// <param name="mensagemErro"></param>
    /// <exception cref="ArgumentException"></exception>
    protected virtual void ValidaInicioTributo(int anoFatoGerador, int anoInicio, string mensagemErro)
    {
        if (anoFatoGerador < anoInicio)
        {
            throw new ArgumentException(mensagemErro);
        }
    }

    /// <summary>
    /// Valida se foram enviados valores diferentes de zero para os 
    /// campos, caso o ano fato gerador informado seja igual ou maior 
    /// que o ano de extinção informado.
    /// </summary>
    /// <param name="campos"></param>
    /// <param name="anoFatoGerador"></param>
    /// <param name="anoExtincao"></param>
    /// <exception cref="ArgumentException"></exception>
    protected void ValidaValoresForaLimiteVigenciaPermitido(
        Dictionary<string, decimal> campos,
        int anoFatoGerador,
        int anoExtincao)
    {
        if (anoFatoGerador >= anoExtincao)
        {
            string camposInformados = string.Join(", ", campos
                .Where(entry => entry.Value != 0)
                .Select(entry => entry.Key)
                .OrderBy(key => key));

            if (!string.IsNullOrEmpty(camposInformados))
            {
                throw new ArgumentException(
                    $"Os seguintes campos não podem ser informados a partir de {anoExtincao}: {camposInformados}");
            }
        }
    }

    /// <summary>
    /// Valida se o valor final da base de cálculo é negativa. Caso seja, 
    /// lança exceção com mensagem.
    /// </summary>
    /// <param name="baseCalculo"></param>
    /// <exception cref="ArgumentException"></exception>
    protected void ValidaValorFinalBaseCalculo(decimal baseCalculo)
    {
        if (baseCalculo < 0)
        {
            throw new ArgumentException(
                "O valor final da base de cálculo não pode ser negativo. Os valores que não integram a base é maior que a soma dos valores que integram a base.");
        }
    }
}
