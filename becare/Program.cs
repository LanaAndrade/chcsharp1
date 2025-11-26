using System;
using System.Globalization;

/// Tipos de atividades suportadas na aplicação.
enum ActivityType
{
    Exercicios = 1,
    Agua = 2,
    Sono = 3
}

/// Registro simples de atividade de saúde, armazenado em memória (array).
struct ActivityRecord
{
    public ActivityType Type;
    public DateTime Date;
    public double Value;
}

class Program
{
    // Array interno para armazenar os registros.
    // Em um caso real, poderíamos usar List<T>, mas o enunciado pede arrays.
    private static ActivityRecord[] _registros = new ActivityRecord[1000];
    private static int _quantidadeRegistros = 0;

    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Health Activity Tracker (Arrays) ===");
            Console.WriteLine("1 - Adicionar registro");
            Console.WriteLine("2 - Listar registros");
            Console.WriteLine("3 - Exibir estatísticas");
            Console.WriteLine("0 - Sair");
            Console.Write("Opção: ");

            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    AdicionarRegistro();
                    break;
                case "2":
                    ListarRegistros();
                    break;
                case "3":
                    ExibirEstatisticas();
                    break;
                case "0":
                    Console.WriteLine("Encerrando o programa...");
                    return;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    Pausar();
                    break;
            }
        }
    }

    /// Pausa a tela até o usuário pressionar ENTER.
    private static void Pausar()
    {
        Console.WriteLine();
        Console.Write("Pressione ENTER para continuar...");
        Console.ReadLine();
    }

    /// Lê do usuário um tipo de atividade válido.
    private static ActivityType LerTipoAtividade()
    {
        while (true)
        {
            Console.WriteLine("Tipos de atividade:");
            Console.WriteLine("1 - Exercícios (minutos)");
            Console.WriteLine("2 - Água (litros)");
            Console.WriteLine("3 - Sono (horas)");
            Console.Write("Escolha o tipo (1-3): ");

            var input = Console.ReadLine();

            if (int.TryParse(input, out var num) &&
                Enum.IsDefined(typeof(ActivityType), num))
            {
                return (ActivityType)num;
            }

            Console.WriteLine("Tipo inválido. Tente novamente.");
        }
    }

    /// Lê uma data válida no formato dd/MM/yyyy.
    private static DateTime LerData()
    {
        while (true)
        {
            Console.Write("Informe a data (dd/MM/yyyy): ");
            var input = Console.ReadLine();

            if (DateTime.TryParseExact(
                    input,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var data))
            {
                return data;
            }

            Console.WriteLine("Data inválida. Use o formato dd/MM/yyyy.");
        }
    }

    /// Lê um valor numérico double maior ou igual a zero.
    private static double LerValorNaoNegativo(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            var input = Console.ReadLine();

            if (!double.TryParse(
                    input,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var valor))
            {
                Console.WriteLine("Valor inválido. Digite um número.");
                continue;
            }

            if (valor < 0)
            {
                Console.WriteLine("Valor não pode ser negativo.");
                continue;
            }

            return valor;
        }
    }

    /// Adiciona um novo registro de atividade ao array interno.
    private static void AdicionarRegistro()
    {
        Console.Clear();
        Console.WriteLine("=== Adicionar registro ===");

        if (_quantidadeRegistros >= _registros.Length)
        {
            Console.WriteLine("Limite máximo de registros atingido.");
            Pausar();
            return;
        }

        var tipo = LerTipoAtividade();
        var data = LerData();

        string unidade = tipo switch
        {
            ActivityType.Exercicios => "minutos de exercício: ",
            ActivityType.Agua => "litros de água: ",
            ActivityType.Sono => "horas de sono: ",
            _ => "valor: "
        };

        var valor = LerValorNaoNegativo($"Informe o valor em {unidade}");

        _registros[_quantidadeRegistros] = new ActivityRecord
        {
            Type = tipo,
            Date = data,
            Value = valor
        };
        _quantidadeRegistros++;

        Console.WriteLine("Registro adicionado com sucesso!");
        Pausar();
    }

    /// Lista todos os registros cadastrados de forma organizada.
    private static void ListarRegistros()
    {
        Console.Clear();
        Console.WriteLine("=== Lista de registros ===");

        if (_quantidadeRegistros == 0)
        {
            Console.WriteLine("Nenhum registro cadastrado.");
            Pausar();
            return;
        }

        for (int i = 0; i < _quantidadeRegistros; i++)
        {
            var r = _registros[i];
            string unidade = r.Type switch
            {
                ActivityType.Exercicios => "min",
                ActivityType.Agua => "L",
                ActivityType.Sono => "h",
                _ => ""
            };

            Console.WriteLine(
                $"{i + 1:000} | {r.Date:dd/MM/yyyy} | {r.Type} | {r.Value} {unidade}");
        }

        Pausar();
    }

    /// Calcula e exibe soma e média de valores por tipo de atividade.
    private static void ExibirEstatisticas()
    {
        Console.Clear();
        Console.WriteLine("=== Estatísticas ===");

        if (_quantidadeRegistros == 0)
        {
            Console.WriteLine("Nenhum registro para calcular estatísticas.");
            Pausar();
            return;
        }

        // Para cada tipo de atividade, calculamos soma e média.
        foreach (ActivityType tipo in Enum.GetValues(typeof(ActivityType)))
        {
            double soma = 0;
            int cont = 0;

            for (int i = 0; i < _quantidadeRegistros; i++)
            {
                if (_registros[i].Type == tipo)
                {
                    soma += _registros[i].Value;
                    cont++;
                }
            }

            if (cont == 0)
            {
                Console.WriteLine($"{tipo}: nenhum registro.");
            }
            else
            {
                double media = soma / cont;
                Console.WriteLine(
                    $"{tipo}: soma = {soma:F2}, média = {media:F2}");
            }
        }

        Pausar();
    }
}
