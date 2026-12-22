using CalculadoraRtc.Core.Models.Input.BaseCalculo;
using CalculadoraRtc.Core.Models.Output;

namespace CalculadoraRtc.Core.Services.BaseCalculo;

/// <summary>
/// Serviço responsável por calcular as bases de cálculo de IS, CBS e IBS,
/// validando ano de vigência e consistência dos valores informados.
/// </summary>
public class BaseCalculoService : IBaseCalculoService
{
    private const int AnoInicioIs = 2027;
    private const int AnoExtincaoIcmsIss = 2033;

    private static readonly string MensagemErroIs = $"Para IS, o ano do fato gerador deve ser {AnoInicioIs} ou superior";

    public BaseCalculoService() { }

    public BaseCalculoISOutput CalcularBaseIS(BaseCalculoISMercadoriasInput input)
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
            + input.FreteCobrado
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

        return new BaseCalculoISOutput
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
    /// <exception cref="Exception"></exception>
    protected virtual void ValidaInicioTributo(
        int anoFatoGerador,
        int anoInicio,
        string mensagemErro)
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
    /// <exception cref="Exception"></exception>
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
    /// <exception cref="Exception"></exception>
    protected void ValidaValorFinalBaseCalculo(decimal baseCalculo)
    {
        if (baseCalculo < 0)
        {
            throw new Exception(
                "O valor final da base de cálculo não pode ser negativo. Os valores que não integram a base é maior que a soma dos valores que integram a base.");
        }
    }

}