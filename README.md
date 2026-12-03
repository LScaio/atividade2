# Calculadora de IMC: testes de unidade com xUnit e MSTest

Calculadora de IMC (Índice de Massa Corporal) com classificação conforme a tabela da **Abeso**, testada com dois frameworks de teste de unidade: **xUnit** e **MSTest**.

| IMC (kg/m²) | Classificação | Grau |
|---|---|---|
| menor que 18,5 | Magreza | 0 |
| 18,5 a 24,9 | Normal | 0 |
| 25,0 a 29,9 | Sobrepeso | I |
| 30,0 a 39,9 | Obesidade | II |
| 40,0 ou mais | Obesidade Grave | III |

## Estrutura

```
src/CalculadoraIMC/                  classe Operacoes (CalcularIMC, ClassificarIMC, ObterGrauObesidade)
tests/CalculadoraIMC.Tests.xUnit/    42 testes em xUnit
tests/CalculadoraIMC.Tests.MSTest/   os mesmos 42 testes em MSTest
docs/                                saída dos testes antes e depois da correção
RELATORIO_TESTES.md                  relatório de resumo dos testes
```

## Como executar

Requer o [.NET SDK 10](https://dotnet.microsoft.com/download).

```powershell
dotnet test
```

Para rodar só um dos frameworks:

```powershell
dotnet test tests/CalculadoraIMC.Tests.xUnit
dotnet test tests/CalculadoraIMC.Tests.MSTest
```

No Visual Studio: abra `CalculadoraIMC.sln` e use **Teste > Gerenciador de Testes > Executar Todos**.

## Resultado

| Execução | xUnit | MSTest |
|---|---|---|
| 1ª (versão com defeitos) | 18 aprovados, 24 falhas | 18 aprovados, 24 falhas |
| 2ª (após correção) | 42 aprovados | 42 aprovados |

Os defeitos encontrados e as correções aplicadas estão em [RELATORIO_TESTES.md](RELATORIO_TESTES.md).
