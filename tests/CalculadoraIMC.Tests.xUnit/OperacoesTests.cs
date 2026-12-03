using CalculadoraIMC;

namespace CalculadoraIMC.Tests.xUnit;

/// <summary>
/// Testes de unidade (xUnit) da classe <see cref="Operacoes"/>.
/// Padrão AAA: Arrange (preparar), Act (executar), Assert (verificar).
/// </summary>
public class OperacoesTests
{
    // xUnit cria uma nova instância da classe de teste para cada teste,
    // então cada teste recebe um objeto Operacoes "limpo".
    private readonly Operacoes _operacoes = new();

    // ------------------------------------------------------------------
    // CalcularIMC
    // ------------------------------------------------------------------

    [Theory(DisplayName = "CalcularIMC: peso e altura válidos retornam o IMC correto")]
    [Trait("Funcao", "CalcularIMC")]
    [InlineData(70.0, 1.75, 22.86)]
    [InlineData(50.0, 1.60, 19.53)]
    [InlineData(45.0, 1.70, 15.57)]
    [InlineData(100.0, 1.80, 30.86)]
    [InlineData(130.0, 1.70, 44.98)]
    public void CalcularIMC_ValoresValidos_RetornaIMCCorreto(double peso, double altura, double imcEsperado)
    {
        // Arrange: valores recebidos pelos parâmetros (InlineData)

        // Act
        double imc = _operacoes.CalcularIMC(peso, altura);

        // Assert (compara com 2 casas decimais)
        Assert.Equal(imcEsperado, imc, 2);
    }

    [Theory(DisplayName = "CalcularIMC: peso zero ou negativo lança exceção")]
    [Trait("Funcao", "CalcularIMC")]
    [InlineData(0.0)]
    [InlineData(-70.0)]
    public void CalcularIMC_PesoZeroOuNegativo_LancaExcecao(double peso)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _operacoes.CalcularIMC(peso, 1.75));
    }

    [Theory(DisplayName = "CalcularIMC: altura zero ou negativa lança exceção")]
    [Trait("Funcao", "CalcularIMC")]
    [InlineData(0.0)]
    [InlineData(-1.75)]
    public void CalcularIMC_AlturaZeroOuNegativa_LancaExcecao(double altura)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _operacoes.CalcularIMC(70, altura));
    }

    [Fact(DisplayName = "CalcularIMC: altura informada em centímetros lança exceção")]
    [Trait("Funcao", "CalcularIMC")]
    public void CalcularIMC_AlturaEmCentimetros_LancaExcecao()
    {
        // 175 (cm) digitado no lugar de 1,75 (m) daria IMC ≈ 0,0023 e
        // a pessoa seria classificada como "Magreza" sem nenhum aviso.
        Assert.Throws<ArgumentOutOfRangeException>(() => _operacoes.CalcularIMC(70, 175));
    }

    // ------------------------------------------------------------------
    // ClassificarIMC (tabela Abeso)
    // ------------------------------------------------------------------

    [Theory(DisplayName = "ClassificarIMC: classifica conforme a tabela Abeso")]
    [Trait("Funcao", "ClassificarIMC")]
    [InlineData(16.0, "Magreza")]
    [InlineData(18.49, "Magreza")]
    [InlineData(18.5, "Normal")]      // limite inferior de Normal
    [InlineData(22.0, "Normal")]
    [InlineData(24.9, "Normal")]
    [InlineData(25.0, "Sobrepeso")]   // limite inferior de Sobrepeso
    [InlineData(27.5, "Sobrepeso")]
    [InlineData(29.9, "Sobrepeso")]
    [InlineData(30.0, "Obesidade")]   // limite inferior de Obesidade
    [InlineData(35.0, "Obesidade")]
    [InlineData(39.9, "Obesidade")]
    [InlineData(40.0, "Obesidade Grave")] // limite inferior de Obesidade Grave
    [InlineData(52.3, "Obesidade Grave")]
    public void ClassificarIMC_ConformeTabelaAbeso(double imc, string classificacaoEsperada)
    {
        string classificacao = _operacoes.ClassificarIMC(imc);

        Assert.Equal(classificacaoEsperada, classificacao);
    }

    [Theory(DisplayName = "ClassificarIMC: valores entre as faixas da tabela (ex.: 24,95) também são classificados")]
    [Trait("Funcao", "ClassificarIMC")]
    [InlineData(24.95, "Normal")]
    [InlineData(29.95, "Sobrepeso")]
    [InlineData(39.95, "Obesidade")]
    public void ClassificarIMC_ValoresEntreFaixas_SaoClassificados(double imc, string classificacaoEsperada)
    {
        string classificacao = _operacoes.ClassificarIMC(imc);

        Assert.Equal(classificacaoEsperada, classificacao);
    }

    [Theory(DisplayName = "ClassificarIMC: IMC zero, negativo ou inválido lança exceção")]
    [Trait("Funcao", "ClassificarIMC")]
    [InlineData(0.0)]
    [InlineData(-5.0)]
    [InlineData(double.NaN)]
    public void ClassificarIMC_IMCInvalido_LancaExcecao(double imc)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _operacoes.ClassificarIMC(imc));
    }

    // ------------------------------------------------------------------
    // ObterGrauObesidade (tabela Abeso)
    // ------------------------------------------------------------------

    [Theory(DisplayName = "ObterGrauObesidade: retorna o grau conforme a tabela Abeso")]
    [Trait("Funcao", "ObterGrauObesidade")]
    [InlineData(17.0, "0")]
    [InlineData(22.0, "0")]
    [InlineData(27.0, "I")]
    [InlineData(35.0, "II")]
    [InlineData(45.0, "III")]
    public void ObterGrauObesidade_ConformeTabelaAbeso(double imc, string grauEsperado)
    {
        string grau = _operacoes.ObterGrauObesidade(imc);

        Assert.Equal(grauEsperado, grau);
    }

    [Theory(DisplayName = "ObterGrauObesidade: IMC zero, negativo ou inválido lança exceção")]
    [Trait("Funcao", "ObterGrauObesidade")]
    [InlineData(0.0)]
    [InlineData(-5.0)]
    [InlineData(double.NaN)]
    public void ObterGrauObesidade_IMCInvalido_LancaExcecao(double imc)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _operacoes.ObterGrauObesidade(imc));
    }

    // ------------------------------------------------------------------
    // Fluxo completo: calcular o IMC e depois classificar
    // ------------------------------------------------------------------

    [Theory(DisplayName = "Fluxo completo: peso e altura geram a classificação correta")]
    [Trait("Funcao", "FluxoCompleto")]
    [InlineData(45.0, 1.70, "Magreza")]
    [InlineData(70.0, 1.75, "Normal")]
    [InlineData(85.0, 1.75, "Sobrepeso")]
    [InlineData(100.0, 1.80, "Obesidade")]
    [InlineData(130.0, 1.70, "Obesidade Grave")]
    public void CalcularEClassificar_RetornaClassificacaoCorreta(double peso, double altura, string classificacaoEsperada)
    {
        double imc = _operacoes.CalcularIMC(peso, altura);
        string classificacao = _operacoes.ClassificarIMC(imc);

        Assert.Equal(classificacaoEsperada, classificacao);
    }
}
