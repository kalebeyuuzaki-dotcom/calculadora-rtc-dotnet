# Calculadora RTC - .NET

> **Status do Projeto:** Em desenvolvimento (MVP)

Motor de cálculo tributário desenvolvido em **C# e .NET**, inspirado nas regras de negócio da **Calculadora da Reforma Tributária do Consumo (RTC)** da Receita Federal do Brasil.

## Objetivo do Projeto

O objetivo principal deste repositório é traduzir regras tributárias reais e complexas — envolvendo o **Imposto Seletivo (IS)**, a **Contribuição sobre Bens e Serviços (CBS)** e o **Imposto sobre Bens e Serviços (IBS)** — para o ecossistema .NET moderno.

Nesta fase inicial (MVP), o foco está na precisão matemática (`decimal`), no isolamento das regras de cálculo puro em memória e na validação rigorosa por meio de testes unitários, sem acoplamento com banco de dados.

## Arquitetura da Solução

A solução foi estruturada para separar completamente a lógica matemática tributária da camada de exposição HTTP:

```text
CalculadoraRtc/
├── src/
│   ├── CalculadoraRtc.Core/     # Regras de negócio puras, fórmulas de cálculo e modelos
│   └── CalculadoraRtc.Api/      # Endpoints REST em ASP.NET Core
└── tests/
    └── CalculadoraRtc.Core.Tests/    # Testes unitários com xUnit para validação das fórmulas
```

## Tecnologias Utilizadas

- **C# / .NET: versão 10**
- **ASP.NET Core Web API**
- **xUnit** (Testes Unitários)

## Roadmap do MVP

- [x] Estruturação inicial da solução (`.slnx`), projetos e referências
- [x] Pipeline de CI com GitHub Actions
- [x] Cálculo da base de incidência do Imposto Seletivo (IS)
- [x] Cálculo da base de incidência do CBS e IBS (CIBS)
- [x] Regras de transição nas bases de cálculo (marcos de 2026, 2027 e 2033)
- [ ] Aplicação das alíquotas de IS, CBS e IBS conforme anos de transição
- [ ] Cálculo reverso (formação de preço a partir do valor líquido)
- [ ] Exposição dos endpoints na Web API

## Como Executar

Clone o repositório e execute os comandos na raiz da solução:

```bash
# Clone o repositório
git clone https://github.com/kalebeyuuzaki-dotcom/calculadora-rtc-dotnet.git

# Restaurar dependências e compilar a solução
dotnet build

# Executar a suíte de testes
dotnet test

# Iniciar a API
dotnet run --project src/CalculadoraRtc.Api
```

## 📄 Licença

Este projeto está sob a licença **MIT**. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.
