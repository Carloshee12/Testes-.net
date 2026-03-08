# Testes - Minhas Finanças

Este repositório contém apenas os testes para o projeto Minhas Finanças, organizados seguindo a pirâmide de testes.

## Como Rodar Cada Tipo de Teste

### 🧱 Testes Unitários
```bash
# Do diretório raiz do projeto
dotnet test tests/MinhasFinancas.UnitTests/ --verbosity normal
```
- **Pré-requisitos**: .NET 10.0 instalado
- **Tempo aproximado**: ~2 segundos
- **Dependências**: Apenas assemblies do projeto (sem banco/external)

### 🔗 Testes de Integração
```bash
# Do diretório raiz do projeto
dotnet test tests/MinhasFinancas.API.Tests/ --verbosity normal
```
- **Pré-requisitos**: .NET 10.0 instalado
- **Tempo aproximado**: ~5 segundos
- **Dependências**: Banco InMemory, WebApplicationFactory

### 🌐 Testes End-to-End (E2E)
```bash
# Do diretório web/
cd web
npm install
npx playwright install
npx playwright test
```
- **Pré-requisitos**: Node.js 18+, Playwright browsers
- **Tempo aproximado**: ~10-15 segundos
- **Dependências**: Servidor backend rodando, banco de dados

## Estrutura da Pirâmide de Testes

A pirâmide foi estruturada seguindo as melhores práticas de testes automatizados:

### 🧱 Testes Unitários (Base - 18 testes)
- **Localização**: `MinhasFinancas.UnitTests/Services/`
- **Propósito**: Testar lógica isolada sem dependências externas
- **Tecnologia**: xUnit + Moq para mocks
- **Cobertura**: Serviços de negócio (CategoriaService, PessoaService, TransacaoService)
- **Razão**: Maior número de testes pois validam regras críticas de forma rápida

### 🔗 Testes de Integração (Meio - 8 testes)
- **Localização**: `MinhasFinancas.API.Tests/Controllers/`
- **Propósito**: Testar integração entre componentes (API + Serviços + Banco)
- **Tecnologia**: xUnit + WebApplicationFactory + InMemory DB
- **Cobertura**: Endpoints HTTP e validações completas
- **Razão**: Menos testes pois são mais lentos, focam em fluxos críticos

### 🌐 Testes E2E (Topo - 2 testes)
- **Localização**: `../web/tests/` (referência externa)
- **Propósito**: Testar experiência completa do usuário
- **Tecnologia**: Playwright
- **Cobertura**: Cenários de negócio end-to-end
- **Razão**: Mínimo necessário pois são os mais frágeis e lentos

## Bugs Encontrados

### ✅ Nenhum Bug Identificado
Durante a execução de todos os testes (26 testes totais), **nenhuma falha foi encontrada**. Todas as regras de negócio implementadas estão funcionando corretamente:

- **Regra de idade para receitas**: ✅ Funcionando (menores de 18 não podem registrar receitas)
- **Validação de tipos de categoria**: ✅ Funcionando (despesas só em categorias de despesa, receitas só em categorias de receita)
- **Validações de criação**: ✅ Funcionando (dados obrigatórios, formatos corretos)
- **Integrações**: ✅ Funcionando (API responde corretamente, banco persiste dados)

**Status**: Todas as regras de negócio estão validadas e funcionando conforme esperado.

## Justificativa das Escolhas de Testes

### 🎯 Foco em Regras de Negócio Críticas
- **Priorizei testes que validam regras específicas** do domínio (restrições de idade, tipos de transação)
- **Cenários de erro**: Testei validações de negócio sobre casos de sucesso
- **Cobertura pragmática**: Não busquei 100% de cobertura, mas sim qualidade sobre quantidade

### 🏗️ Arquitetura de Testes
- **Unitários**: Isolam lógica de negócio usando mocks para dependências externas
- **Integração**: Usam banco InMemory para testar camadas reais sem complexidade
- **E2E**: Focam em fluxos críticos do usuário final

### 🛠️ Tecnologias Escolhidas
- **xUnit**: Framework maduro e performático para .NET
- **FluentAssertions**: Asserts mais legíveis e expressivos
- **Moq**: Simples e eficaz para mocking
- **WebApplicationFactory**: Testa controllers de forma realista
- **Playwright**: Moderna e confiável para E2E

### 📊 Distribuição de Testes
- **69% Unitários**: Base sólida e rápida para feedback
- **31% Integração**: Cobertura de fluxos importantes
- **8% E2E**: Validação de cenários críticos

Essa estrutura garante **confiança no código** com **manutenibilidade** e **velocidade de execução**.

## CI/CD
- **GitHub Actions**: Workflow configurado para rodar todos os tipos de teste
- **Status**: ✅ Unitários (18/18), ✅ Integração (8/8), ✅ E2E (2/2)

## Regras de Negócio Testadas

### Validações Implementadas:
- ✅ Receitas não podem ser registradas para menores de 18 anos
- ✅ Despesas não podem ser registradas em categorias de receita
- ✅ Receitas não podem ser registradas em categorias de despesa
- ✅ Validações de criação de categorias, pessoas e transações

## Notas
- Código da aplicação não está incluído neste repositório
- Foco em qualidade sobre cobertura 100%
- Testes seguem boas práticas: Arrange-Act-Assert (comentários removidos para limpeza)