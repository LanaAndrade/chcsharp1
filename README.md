# BeCare

Aplicação console em C# para registrar e acompanhar atividades de saúde
utilizando apenas arrays em memória (sem banco de dados).

## Integrantes do Grupo

| Nome           | RM       |
|----------------|----------|
| Caio Freitas   | RM553190 |
| Caio Hideki    | RM553630 |
| Jorge Booz     | RM552700 |
| Mateus Tibão   | RM553267 |
| Lana Andrade   | RM552596 |

## Funcionalidades

- **Adicionar registro**
  - Usuário escolhe o tipo de atividade:
    - Exercícios (minutos)
    - Água (litros)
    - Sono (horas)
  - Informa a data (dd/MM/yyyy)
  - Informa o valor (não pode ser negativo)

- **Listar registros**
  - Mostra todos os registros cadastrados de forma organizada:
    - Número
    - Data
    - Tipo
    - Valor e unidade

- **Exibir estatísticas**
  - Calcula, para cada tipo de atividade:
    - Soma total
    - Média dos valores registrados

- **Sair**
  - Encerra o programa.

## Organização do código

- `enum ActivityType`  
  Representa os tipos de atividade: Exercícios, Água e Sono.

- `struct ActivityRecord`  
  Estrutura para armazenar um registro (tipo, data e valor).

- Array interno:  
  `ActivityRecord[] _registros = new ActivityRecord[1000];`  
  `int _quantidadeRegistros = 0;`

- Métodos principais:
  - `AdicionarRegistro()` – lê entrada, valida e adiciona no array
  - `ListarRegistros()` – exibe todos os registros
  - `ExibirEstatisticas()` – calcula soma e média por tipo
  - Métodos auxiliares para leitura e validação:
    - `LerTipoAtividade()`
    - `LerData()`
    - `LerValorNaoNegativo(string mensagem)`

## Validação e tratamento de erros

- Valores numéricos são lidos com `double.TryParse` e não podem ser negativos.
- Datas são lidas com `DateTime.TryParseExact` no formato `dd/MM/yyyy`.
- Opções do menu são verificadas, exibindo mensagem em caso de opção inválida.

## Tecnologias Utilizadas
- C#
- .NET SDK
- Arrays em memória

## Como executar

### Pré-requisitos

- .NET SDK 6.0 ou superior instalado.

### Passos

```bash
# Clonar o repositório
git clone https://github.com/LanaAndrade/chcsharp1
cd becare

# Restaurar (opcional) e executar
dotnet build
dotnet run
