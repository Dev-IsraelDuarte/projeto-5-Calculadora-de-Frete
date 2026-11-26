# CalculadoraFrete

Aplicação de console desenvolvida em C# para calcular o valor do frete com base no peso do produto em quilogramas.

## Objetivo

O projeto permite calcular o valor do frete aplicando uma tarifa fixa de R$ 8,00 acrescida de R$ 2,00 por quilograma informado, garantindo também a validação de entradas inválidas (pesos menores ou iguais a zero).

## Como executar

### Pré-requisito

* Ter o SDK do .NET instalado.

### Executar a aplicação

Abra o terminal na pasta principal do projeto (`CalculadoraFrete`) e execute:

```bash
dotnet run --project .\CalculadoraFrete.App\CalculadoraFrete.App.csproj
```

Informe o peso em kg quando solicitado. O programa apresentará o valor total do frete formatado em moeda.

## Testes automatizados

O projeto utiliza testes unitários com xUnit para verificar o comportamento do cálculo em diferentes cenários:

* Cálculo do frete para pesos válidos.
* Lançamento de exceção (`ArgumentOutOfRangeException`) para pesos inválidos (zero ou valores negativos).

Para executar os testes, use:

```bash
dotnet test .\CalculadoraFrete.sln
```

Para verificar a compilação da solução:

```bash
dotnet build .\CalculadoraFrete.sln
```

## Estrutura do projeto

```text
CalculadoraFrete/
├── CalculadoraFrete.sln
├── CalculadoraFrete.App/
│   ├── Program.cs
│   └── CalculadoraFrete.cs
└── CalculadoraFrete.Tests/
    └── CalculadoraFreteTests.cs
```

## Resultado esperado

A aplicação deve compilar sem erros e apresentar corretamente o valor do frete para o peso informado. Os testes automatizados devem validar tanto os cálculos corretos quanto o tratamento de exceções para pesos inválidos, sendo executados sem falhas.