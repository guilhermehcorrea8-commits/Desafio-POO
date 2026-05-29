using Desafio_POO.Models;

Estacionamento estacionamento =
    new Estacionamento();

Historico historico =
    new Historico();

int opcao = -1;

while (opcao != 0)
{
    try
    {
        Console.WriteLine(
            "\n================================");

        Console.WriteLine(
            " SISTEMA DE ESTACIONAMENTO ");

        Console.WriteLine(
            "================================");

        Console.WriteLine(
            "1 - Entrada de veículo");

        Console.WriteLine(
            "2 - Saída de veículo");

        Console.WriteLine(
            "3 - Listar veículos");

        Console.WriteLine(
            "4 - Mostrar vagas");

        Console.WriteLine(
            "5 - Pesquisar veículo");

        Console.WriteLine(
            "6 - Mostrar histórico");

        Console.WriteLine(
            "7 - Mostrar faturamento");

        Console.WriteLine(
            "0 - Sair");

        Console.WriteLine();

        Console.Write(
            "Escolha: ");

        opcao =
            int.Parse(
                Console.ReadLine()!);

        switch (opcao)
        {
            // =====================
            // ENTRADA
            // =====================
            case 1:

                estacionamento
                    .EntradaVeiculo();

                break;

            // =====================
            // SAÍDA
            // =====================
            case 2:

                estacionamento
                    .SaidaVeiculo(
                        historico);

                break;

            // =====================
            // LISTAR
            // =====================
            case 3:

                estacionamento
                    .ListarVeiculos();

                break;

            // =====================
            // VAGAS
            // =====================
            case 4:

                estacionamento
                    .MostrarVagas();

                break;

            // =====================
            // PESQUISAR
            // =====================
            case 5:

                estacionamento
                    .PesquisarVeiculo();

                break;

            // =====================
            // HISTÓRICO
            // =====================
            case 6:

                historico
                    .Mostrar();

                break;

            // =====================
            // FATURAMENTO
            // =====================
            case 7:

                estacionamento
                    .MostrarFaturamento();

                break;

            // =====================
            // SAIR
            // =====================
            case 0:

                Console.WriteLine(
                    "\nSistema encerrado.");

                break;

            default:

                Console.WriteLine(
                    "Opção inválida.");

                break;
        }
    }
    catch (FormatException)
    {
        Console.WriteLine(
            "Digite apenas números.");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Erro: {ex.Message}");
    }
}