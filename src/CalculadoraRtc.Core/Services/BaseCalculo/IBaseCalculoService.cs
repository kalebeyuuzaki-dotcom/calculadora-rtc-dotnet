using CalculadoraRtc.Core.Models.Input;
using CalculadoraRtc.Core.Models.Output;

namespace CalculadoraRtc.Core.Services.BaseCalculo;

/// <summary>
/// Interface responsável por fazer cálculos de base para IS, CBS e IBS.
/// </summary>
public interface IBaseCalculoService
{
    /// <summary>
    /// Método que afere a base de cálculo para IS, considerando campos que 
    /// integram e não integram a base de cálculo.
    /// </summary>
    /// <param name="input">Modelo de entrada esperado para o cálculo.</param>
    /// <returns>Retorna o modelo de saída em caso de sucesso.</returns>
    BaseCalculoISMercadoriasModel CalcularBaseIS(BaseCalculoISMercadoriasInput input);

    /// <summary>
    /// Método que afere a base de cálculo para CBS e IBS, considerando campos que integram
    /// e não integram a base de cálculo.
    /// </summary>
    /// <param name="input">Modelo de entrada esperado para o cálculo.</param>
    /// <returns>Retorna o modelo de saída com o resultado estruturado.</returns>
    BaseCalculoCibsModel CalcularBaseCibs(BaseCalculoCibsInput input);
}