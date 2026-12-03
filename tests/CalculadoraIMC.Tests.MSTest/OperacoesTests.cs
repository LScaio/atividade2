using CalculadoraIMC;

namespace CalculadoraIMC.Tests.MSTest;

/// <summary>
/// Testes de unidade (MSTest) da classe <see cref="Operacoes"/>.
/// Padrão AAA: Arrange (preparar), Act (executar), Assert (verificar).
/// </summary>
[TestClass]
public class OperacoesTests
{
    private Operacoes _operacoes = null!;

    // Executado antes de CADA teste: cada teste recebe um objeto novo.
    [TestInitialize]
    public void Inicializar()
    {
        _operacoes = new Operacoes();
    }

    // ------------------------------------------------------------------
    // CalcularIMC
    // ------------------------------------------------------------------

    [TestMethod]
    [TestCategory("CalcularIMC")]
    [DataRow(70.0, 1.75, 22.86)]
    [DataRow(50.0, 1.60, 19.53)]
    [DataRow(45.0, 1.70, 15.57)]
    [DataRow(100.0, 1.80, 30.86)]
    [DataRow(130.0, 1.70, 44.98)]
    public void CalcularIMC_ValoresValidos_RetornaIMCCorreto(double peso, double altura, double imcEsperado)
    {
        // Arrange: valores recebidos pelos parâmetros (DataRow)

        // Act
        double imc = _operacoes.CalcularIMC(peso, altura);

        // Assert (tolerância de 0,01)
        Assert.AreEqual(imcEsperado, imc, 0.01);
    }

    [TestMethod]
    [TestCategory("CalcularIMC")]
    [DataRow(0.0)]
    [DataRow(-70.0)]
    public void CalcularIMC_PesoZeroOuNegativo_LancaExcecao(double peso)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _operacoes.CalcularIMC(peso, 1.75));
    }

    [TestMethod]
    [TestCategory("CalcularIMC")]
    [DataRow(0.0)]
    [DataRow(-1.75)]
    public void CalcularIMC_AlturaZeroOuNegativa_LancaExcecao(double altura)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _operacoes.CalcularIMC(70, altura));
    }

    [TestMethod]
    [TestCategory("CalcularIMC")]
    public void CalcularIMC_AlturaEmCentimetros_LancaExcecao()
    {
        // 175 (cm) digitado no lugar de 1,75 (m) daria IMC ≈ 0,0023 e
        // a pessoa seria classificada como "Magreza" sem nenhum aviso.
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _operacoes.CalcularIMC(70, 175));
    }

    // ------------------------------------------------------------------
    // ClassificarIMC (tabela Abeso)
    // ------------------------------------------------------------------

    [TestMethod]
    [TestCategory("ClassificarIMC")]
    [DataRow(16.0, "Magreza")]
    [DataRow(18.49, "Magreza")]
    [DataRow(18.5, "Normal")]          // limite inferior de Normal
    [DataRow(22.0, "Normal")]
    [DataRow(24.9, "Normal")]
    [DataRow(25.0, "Sobrepeso")]       // limite inferior de Sobrepeso
    [DataRow(27.5, "Sobrepeso")]
    [DataRow(29.9, "Sobrepeso")]
    [DataRow(30.0, "Obesidade")]       // limite inferior de Obesidade
    [DataRow(35.0, "Obesidade")]
    [DataRow(39.9, "Obesidade")]
    [DataRow(40.0, "Obesidade Grave")] // limite inferior de Obesidade Grave
    [DataRow(52.3, "Obesidade Grave")]
    public void ClassificarIMC_ConformeTabelaAbeso(double imc, string classificacaoEsperada)
    {
        string classificacao = _operacoes.ClassificarIMC(imc);

        Assert.AreEqual(classificacaoEsperada, classificacao);
    }

    [TestMethod]
    [TestCategory("ClassificarIMC")]
    [DataRow(24.95, "Normal")]
    [DataRow(29.95, "Sobrepeso")]
    [DataRow(39.95, "Obesidade")]
    public void ClassificarIMC_ValoresEntreFaixas_SaoClassificados(double imc, string classificacaoEsperada)
    {
        string classificacao = _operacoes.ClassificarIMC(imc);

        Assert.AreEqual(classificacaoEsperada, classificacao);
    }

    [TestMethod]
    [TestCategory("ClassificarIMC")]
    [DataRow(0.0)]
    [DataRow(-5.0)]
    [DataRow(double.NaN)]
    public void ClassificarIMC_IMCInvalido_LancaExcecao(double imc)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _operacoes.ClassificarIMC(imc));
    }

    // ------------------------------------------------------------------
    // ObterGrauObesidade (tabela Abeso)
    // ------------------------------------------------------------------

    [TestMethod]
    [TestCategory("ObterGrauObesidade")]
    [DataRow(17.0, "0")]
    [DataRow(22.0, "0")]
    [DataRow(27.0, "I")]
    [DataRow(35.0, "II")]
    [DataRow(45.0, "III")]
    public void ObterGrauObesidade_ConformeTabelaAbeso(double imc, string grauEsperado)
    {
        string grau = _operacoes.ObterGrauObesidade(imc);

        Assert.AreEqual(grauEsperado, grau);
    }

    [TestMethod]
    [TestCategory("ObterGrauObesidade")]
    [DataRow(0.0)]
    [DataRow(-5.0)]
    [DataRow(double.NaN)]
    public void ObterGrauObesidade_IMCInvalido_LancaExcecao(double imc)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _operacoes.ObterGrauObesidade(imc));
    }

    // ------------------------------------------------------------------
    // Fluxo completo: calcular o IMC e depois classificar
    // ------------------------------------------------------------------

    [TestMethod]
    [TestCategory("FluxoCompleto")]
    [DataRow(45.0, 1.70, "Magreza")]
    [DataRow(70.0, 1.75, "Normal")]
    [DataRow(85.0, 1.75, "Sobrepeso")]
    [DataRow(100.0, 1.80, "Obesidade")]
    [DataRow(130.0, 1.70, "Obesidade Grave")]
    public void CalcularEClassificar_RetornaClassificacaoCorreta(double peso, double altura, string classificacaoEsperada)
    {
        double imc = _operacoes.CalcularIMC(peso, altura);
        string classificacao = _operacoes.ClassificarIMC(imc);

        Assert.AreEqual(classificacaoEsperada, classificacao);
    }
}
