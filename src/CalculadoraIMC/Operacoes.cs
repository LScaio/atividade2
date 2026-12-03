namespace CalculadoraIMC;

/// <summary>
/// Operações da calculadora de IMC (Índice de Massa Corporal).
/// Classificação conforme a tabela da Abeso.
/// </summary>
public class Operacoes
{
    // IMC = peso / altura²
    public double CalcularIMC(double peso, double altura)
    {
        double imc = peso / altura * altura;
        return Math.Round(imc, 2);
    }

    // Tabela Abeso
    public string ClassificarIMC(double imc)
    {
        if (imc < 18.5)
            return "Magreza";
        else if (imc >= 18.5 && imc <= 24.9)
            return "Normal";
        else if (imc >= 25 && imc <= 29.9)
            return "Sobrepeso";
        else if (imc >= 30 && imc <= 39.9)
            return "Obesidade";
        else if (imc > 40)
            return "Obesidade Grave";

        return "";
    }

    public string ObterGrauObesidade(double imc)
    {
        if (imc < 25)
            return "0";
        else if (imc < 30)
            return "I";
        else if (imc < 40)
            return "II";
        else
            return "III";
    }
}
