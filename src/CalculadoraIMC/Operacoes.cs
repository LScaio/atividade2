namespace CalculadoraIMC;

/// <summary>
/// Operações da calculadora de IMC (Índice de Massa Corporal).
/// Classificação conforme a tabela da Abeso:
///
///   IMC (kg/m²)        Classificação      Grau de obesidade
///   menor que 18,5     Magreza            0
///   18,5 a 24,9        Normal             0
///   25,0 a 29,9        Sobrepeso          I
///   30,0 a 39,9        Obesidade          II
///   40,0 ou mais       Obesidade Grave    III
/// </summary>
public class Operacoes
{
    /// <summary>Altura máxima aceita, em metros. Acima disso a altura provavelmente foi digitada em centímetros.</summary>
    public const double AlturaMaximaEmMetros = 3.0;

    /// <summary>Calcula o IMC: peso / altura². Resultado arredondado em 2 casas decimais.</summary>
    /// <param name="peso">Peso em quilogramas (maior que zero).</param>
    /// <param name="altura">Altura em metros (maior que zero e até 3 m).</param>
    /// <exception cref="ArgumentOutOfRangeException">Peso ou altura inválidos.</exception>
    public double CalcularIMC(double peso, double altura)
    {
        // Correção 2: valida as entradas em vez de devolver um resultado sem sentido.
        if (!double.IsFinite(peso) || peso <= 0)
            throw new ArgumentOutOfRangeException(nameof(peso), peso,
                "O peso deve ser maior que zero (em kg).");

        if (!double.IsFinite(altura) || altura <= 0 || altura > AlturaMaximaEmMetros)
            throw new ArgumentOutOfRangeException(nameof(altura), altura,
                $"A altura deve ser informada em metros, maior que 0 e até {AlturaMaximaEmMetros} m (ex.: 1.75).");

        // Correção 1: parênteses. "peso / altura * altura" é calculado como (peso / altura) * altura = peso.
        double imc = peso / (altura * altura);
        return Math.Round(imc, 2);
    }

    /// <summary>Classifica o IMC conforme a tabela da Abeso.</summary>
    /// <exception cref="ArgumentOutOfRangeException">IMC zero, negativo ou não numérico.</exception>
    public string ClassificarIMC(double imc)
    {
        ValidarIMC(imc);

        // Correção 3: faixas contínuas (limite superior exclusivo). Com "<= 24.9" e ">= 25",
        // valores como 24,95 não caíam em nenhuma faixa, e 40,0 também ficava de fora ("> 40").
        if (imc < 18.5)
            return "Magreza";
        if (imc < 25.0)
            return "Normal";
        if (imc < 30.0)
            return "Sobrepeso";
        if (imc < 40.0)
            return "Obesidade";

        return "Obesidade Grave";
    }

    /// <summary>Retorna o grau de obesidade (0, I, II ou III) conforme a tabela da Abeso.</summary>
    /// <exception cref="ArgumentOutOfRangeException">IMC zero, negativo ou não numérico.</exception>
    public string ObterGrauObesidade(double imc)
    {
        ValidarIMC(imc);

        if (imc < 25.0)
            return "0";
        if (imc < 30.0)
            return "I";
        if (imc < 40.0)
            return "II";

        return "III";
    }

    // Correção 4: IMC zero, negativo ou NaN não é classificado silenciosamente.
    private static void ValidarIMC(double imc)
    {
        if (!double.IsFinite(imc) || imc <= 0)
            throw new ArgumentOutOfRangeException(nameof(imc), imc,
                "O IMC deve ser um número maior que zero.");
    }
}
