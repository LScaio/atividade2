# Relatório de Testes de Unidade — Calculadora de IMC (Abeso)

| | |
|---|---|
| **Atividade** | Testar as unidades de uma calculadora de IMC (cálculo + classificação Abeso) — SA2, Desafio 2 |
| **Aluno(a)** | _preencher_ |
| **Turma** | _preencher_ |
| **Data** | 02/12/2026 |
| **Repositório** | _(https://github.com/LScaio/atividade2)_ |

---

## 1. Objetivo

Aplicar testes automatizados de unidade, com **xUnit** e **MSTest**, à classe `Operacoes` de uma calculadora de IMC, identificar falhas a partir dos resultados e corrigir o código até que todos os testes passem.

## 2. Organização do ambiente de testes

| Item | Versão / valor |
|---|---|
| Plataforma | .NET SDK 10.0.401 (`net10.0`), C# |
| Framework 1 | xUnit 2.9.3 + xunit.runner.visualstudio 3.1.4 + Microsoft.NET.Test.Sdk 17.14.1 |
| Framework 2 | MSTest 4.0.2 |
| Cobertura de código | coverlet.collector 6.0.4 |
| Execução | `dotnet test` (linha de comando) ou Gerenciador de Testes do Visual Studio |

**Estrutura da solução**

```
CalculadoraIMC/
├── CalculadoraIMC.sln
├── src/CalculadoraIMC/                  → biblioteca com a classe Operacoes (unidade sob teste)
├── tests/CalculadoraIMC.Tests.xUnit/    → projeto de testes xUnit
├── tests/CalculadoraIMC.Tests.MSTest/   → projeto de testes MSTest
└── docs/                                → saída das duas execuções dos testes
```

**Instalação e configuração** (comandos usados para montar o ambiente)

```powershell
dotnet new sln -n CalculadoraIMC --format sln
dotnet new classlib -n CalculadoraIMC -o src/CalculadoraIMC
dotnet new xunit  -n CalculadoraIMC.Tests.xUnit  -o tests/CalculadoraIMC.Tests.xUnit
dotnet new mstest -n CalculadoraIMC.Tests.MSTest -o tests/CalculadoraIMC.Tests.MSTest
dotnet sln add src/CalculadoraIMC tests/CalculadoraIMC.Tests.xUnit tests/CalculadoraIMC.Tests.MSTest
dotnet add tests/CalculadoraIMC.Tests.xUnit  reference src/CalculadoraIMC
dotnet add tests/CalculadoraIMC.Tests.MSTest reference src/CalculadoraIMC
dotnet test
```

## 3. Unidade sob teste: classe `Operacoes`

| Método | Responsabilidade |
|---|---|
| `double CalcularIMC(double peso, double altura)` | IMC = peso (kg) / altura² (m), arredondado em 2 casas |
| `string ClassificarIMC(double imc)` | Classificação conforme a tabela Abeso |
| `string ObterGrauObesidade(double imc)` | Grau de obesidade (0, I, II, III) conforme a tabela Abeso |

**Tabela Abeso usada como referência (oráculo dos testes)**

| IMC (kg/m²) | Classificação | Grau |
|---|---|---|
| menor que 18,5 | Magreza | 0 |
| 18,5 a 24,9 | Normal | 0 |
| 25,0 a 29,9 | Sobrepeso | I |
| 30,0 a 39,9 | Obesidade | II |
| 40,0 ou mais | Obesidade Grave | III |

## 4. Práticas de teste estático: review, passeio e inspeção

Além dos testes automatizados, a classe pode ser verificada sem ser executada:

- **Review (revisão):** outra pessoa lê o código e aponta problemas, de forma informal.
- **Passeio (walkthrough):** o autor apresenta o código ao grupo, "executando no papel" um caso real (ex.: 70 kg e 1,75 m) linha a linha.
- **Inspeção:** revisão formal guiada por um checklist, com registro de cada defeito encontrado.

Checklist de inspeção aplicado à versão 1 da classe `Operacoes`:

| # | Item do checklist | v1 | Defeito |
|---|---|---|---|
| 1 | A fórmula respeita a precedência dos operadores? | Não | D1 |
| 2 | As entradas (peso, altura) são validadas? | Não | D2 |
| 3 | Existe proteção contra divisão por zero? | Não | D2 |
| 4 | As faixas de classificação cobrem todos os valores, sem lacunas? | Não | D3 |
| 5 | Os limites das faixas (18,5 / 25 / 30 / 40) estão corretos? | Não (40,0) | D3 |
| 6 | Existe retorno "vazio" ou valor sem significado? | Sim (`""`) | D3 |
| 7 | Valores inválidos de IMC (0, negativo, NaN) são rejeitados? | Não | D4 |

Fazer o "passeio" com 70 kg e 1,75 m já revela o D1: `70 / 1,75 * 1,75` dá 70, e não 22,86.

## 5. Casos de teste

Os **mesmos 42 casos** foram implementados nos dois frameworks, usando **partição de equivalência** (um valor típico de cada faixa) e **análise de valor-limite** (valores exatamente nas bordas das faixas).

| # | Método de teste | Casos | O que verifica |
|---|---|---|---|
| 1 | `CalcularIMC_ValoresValidos_RetornaIMCCorreto` | 5 | 70 kg/1,75 m → 22,86; 50/1,60 → 19,53; 45/1,70 → 15,57; 100/1,80 → 30,86; 130/1,70 → 44,98 |
| 2 | `CalcularIMC_PesoZeroOuNegativo_LancaExcecao` | 2 | peso 0 e −70 → `ArgumentOutOfRangeException` |
| 3 | `CalcularIMC_AlturaZeroOuNegativa_LancaExcecao` | 2 | altura 0 e −1,75 → exceção |
| 4 | `CalcularIMC_AlturaEmCentimetros_LancaExcecao` | 1 | altura 175 (cm digitado no lugar de m) → exceção |
| 5 | `ClassificarIMC_ConformeTabelaAbeso` | 13 | valores típicos e limites: 18,49 / 18,5 / 24,9 / 25,0 / 29,9 / 30,0 / 39,9 / 40,0… |
| 6 | `ClassificarIMC_ValoresEntreFaixas_SaoClassificados` | 3 | 24,95 → Normal; 29,95 → Sobrepeso; 39,95 → Obesidade |
| 7 | `ClassificarIMC_IMCInvalido_LancaExcecao` | 3 | IMC 0, −5 e NaN → exceção |
| 8 | `ObterGrauObesidade_ConformeTabelaAbeso` | 5 | 17 → 0; 22 → 0; 27 → I; 35 → II; 45 → III |
| 9 | `ObterGrauObesidade_IMCInvalido_LancaExcecao` | 3 | IMC 0, −5 e NaN → exceção |
| 10 | `CalcularEClassificar_RetornaClassificacaoCorreta` | 5 | fluxo completo: peso + altura → classificação, uma pessoa por faixa |
| | **Total** | **42** | |

## 6. Resultado da 1ª execução (versão 1, antes da correção)

| Framework | Total | Aprovados | Falhas |
|---|---|---|---|
| xUnit | 42 | 18 | **24** |
| MSTest | 42 | 18 | **24** |

Os dois frameworks apontaram exatamente as mesmas falhas. Saída completa: [`docs/execucao-1-antes-da-correcao.txt`](docs/execucao-1-antes-da-correcao.txt).

**Defeitos identificados**

| ID | Método | Defeito | Sintoma observado nos testes | Falhas |
|---|---|---|---|---|
| D1 | `CalcularIMC` | `peso / altura * altura`: sem parênteses, a conta vira `(peso / altura) * altura` | Retornava o próprio peso: 70 kg e 1,75 m → **70** em vez de 22,86. No fluxo completo, quase todos viravam "Obesidade Grave" | 9 (5 + 4 do fluxo) |
| D2 | `CalcularIMC` | Nenhuma validação de peso e altura | Peso 0 ou negativo, altura 0 ou negativa e altura em centímetros eram aceitos; altura 0 gerava NaN | 5 |
| D3 | `ClassificarIMC` | Faixas copiadas literalmente da tabela (`<= 24.9`, `>= 25`, `> 40`) | IMC 24,95, 29,95 e 39,95 caíam "entre" as faixas e retornavam `""`; IMC 40,0 também retornava `""` | 4 |
| D4 | `ClassificarIMC` e `ObterGrauObesidade` | IMC inválido não era rejeitado | IMC 0 e −5 viravam "Magreza"/grau "0"; NaN virava `""` na classificação e grau "III" | 6 |
| | | | **Total** | **24** |

**Observação:** o caso do fluxo completo com 130 kg e 1,70 m **passou mesmo com o D1**, porque o valor errado (130) também cai em "Obesidade Grave". Um teste aprovado não prova que o código está certo; quem pegou o erro foi o teste de unidade do `CalcularIMC`, que compara o valor do IMC diretamente.

## 7. Correções aplicadas

**D1: precedência dos operadores**
```csharp
// antes
double imc = peso / altura * altura;
// depois
double imc = peso / (altura * altura);
```

**D2: validação das entradas**
```csharp
if (!double.IsFinite(peso) || peso <= 0)
    throw new ArgumentOutOfRangeException(nameof(peso), peso, "O peso deve ser maior que zero (em kg).");

if (!double.IsFinite(altura) || altura <= 0 || altura > AlturaMaximaEmMetros) // 3,0 m
    throw new ArgumentOutOfRangeException(nameof(altura), altura, "A altura deve ser informada em metros...");
```

**D3: faixas contínuas, com limite superior exclusivo**
```csharp
// antes
else if (imc >= 18.5 && imc <= 24.9) return "Normal";
...
else if (imc > 40) return "Obesidade Grave";
return "";

// depois
if (imc < 18.5) return "Magreza";
if (imc < 25.0) return "Normal";
if (imc < 30.0) return "Sobrepeso";
if (imc < 40.0) return "Obesidade";
return "Obesidade Grave";
```

**D4: validação do IMC** (método `ValidarIMC`, chamado por `ClassificarIMC` e `ObterGrauObesidade`)
```csharp
if (!double.IsFinite(imc) || imc <= 0)
    throw new ArgumentOutOfRangeException(nameof(imc), imc, "O IMC deve ser um número maior que zero.");
```

## 8. Resultado da 2ª execução (após a correção)

| Framework | Total | Aprovados | Falhas |
|---|---|---|---|
| xUnit | 42 | **42** | 0 |
| MSTest | 42 | **42** | 0 |

Saída completa: [`docs/execucao-2-apos-correcao.txt`](docs/execucao-2-apos-correcao.txt).

**Cobertura de código** (coverlet, projeto xUnit): **100% das linhas** e **96,4% dos desvios (branches)** da classe `Operacoes`. O desvio não coberto é peso ou altura `NaN`/infinito; fica como sugestão acrescentar esses casos.

O histórico do Git registra as duas versões: o commit *"Projeto inicial"* tem a versão 1 com defeitos, e o commit *"Corrige Operacoes conforme resultados dos testes"* tem a versão corrigida.

## 9. Comparativo xUnit × MSTest

| Recurso | xUnit | MSTest |
|---|---|---|
| Marcar a classe de teste | (não precisa) | `[TestClass]` |
| Teste simples | `[Fact]` | `[TestMethod]` |
| Teste com vários dados | `[Theory]` + `[InlineData(...)]` | `[TestMethod]` + `[DataRow(...)]` |
| Preparação antes de cada teste | construtor / inicialização do campo | `[TestInitialize]` |
| Comparar valores | `Assert.Equal(esperado, real)` | `Assert.AreEqual(esperado, real)` |
| Comparar `double` | `Assert.Equal(esperado, real, 2)` (casas decimais) | `Assert.AreEqual(esperado, real, 0.01)` (tolerância) |
| Verificar exceção | `Assert.Throws<T>(...)` | `Assert.ThrowsExactly<T>(...)` |
| Agrupar testes | `[Trait("Funcao", "...")]` | `[TestCategory("...")]` |

## 10. Conclusão

Os testes de unidade encontraram **4 defeitos** na primeira versão da classe `Operacoes`, que geraram 24 falhas em cada framework. Os defeitos eram um erro de precedência na fórmula, a falta de validação das entradas, lacunas nas faixas da tabela Abeso e IMC inválido sendo classificado como se fosse válido. Depois das correções, os **84 testes (42 xUnit + 42 MSTest) passaram**. Os testes de **valor-limite** (18,5; 25; 30; 40) e de **valores entre faixas** (24,95 etc.) foram os que pegaram os erros de classificação, que não aparecem quando se testa só um valor "do meio" de cada faixa.
