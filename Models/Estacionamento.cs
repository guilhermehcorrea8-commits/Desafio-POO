using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Desafio_POO.Models
{
    public class Estacionamento
    {
        // encapsulamento
        private List<Veiculo> veiculos;

        private int totalVagas;

        private double faturamentoTotal;

        // construtor
        public Estacionamento()
        {
            veiculos =
                new List<Veiculo>();

            totalVagas = 10;

            faturamentoTotal = 0;
        }

        // =====================
        // ENTRADA VEÍCULO
        // =====================
        public void EntradaVeiculo()
        {
            if (veiculos.Count
                >= totalVagas)
            {
                Console.WriteLine(
                    "Estacionamento lotado!");

                return;
            }

            Console.WriteLine(
                "Digite a placa:");

            string placa =
                Console.ReadLine()!
                .ToUpper();

            foreach (Veiculo v
                in veiculos)
            {
                if (v.Placa ==
                    placa)
                {
                    Console.WriteLine(
                        "Placa já cadastrada!");

                    return;
                }
            }

            Console.WriteLine(
                "Digite modelo:");

            string modelo =
                Console.ReadLine()!;

            Console.WriteLine(
                "Digite hora entrada (0-23):");

            int hora =
                int.Parse(
                    Console.ReadLine()!);

            DateTime entrada =
                DateTime.Today
                .AddHours(hora);

            Veiculo veiculo =
                new Veiculo(
                    placa,
                    modelo,
                    entrada);

            veiculos.Add(
                veiculo);

            Console.WriteLine(
                "Veículo cadastrado!");
        }

        // =====================
        // SAÍDA VEÍCULO
        // =====================
        public void SaidaVeiculo(
            Historico historico)
        {
            Console.WriteLine(
                "Digite placa:");

            string placa =
                Console.ReadLine()!
                .ToUpper();

            Veiculo? veiculo =
                null;

            foreach (Veiculo v
                in veiculos)
            {
                if (v.Placa ==
                    placa)
                {
                    veiculo = v;
                }
            }

            if (veiculo == null)
            {
                Console.WriteLine(
                    "Veículo não encontrado!");

                return;
            }

            TimeSpan tempo =
                DateTime.Now
                - veiculo.HoraEntrada;

            double horas =
                tempo.TotalHours;

            double valor = 0;

            if (horas <= 1)
            {
                valor = 10;
            }
            else if (horas <= 3)
            {
                valor = 20;
            }
            else
            {
                valor = 35;
            }

            faturamentoTotal +=
                valor;

            Console.WriteLine(
                "\n===== TICKET =====");

            Console.WriteLine(
                $"Placa: {veiculo.Placa}");

            Console.WriteLine(
                $"Modelo: {veiculo.Modelo}");

            Console.WriteLine(
                $"Tempo estacionado: {horas:F2} horas");

            Console.WriteLine(
                $"Valor: R$ {valor:F2}");

            historico.Salvar(
                $"Placa: {veiculo.Placa} | Modelo: {veiculo.Modelo} | Valor: R$ {valor:F2}");

            veiculos.Remove(
                veiculo);
        }

        // =====================
        // LISTAR VEÍCULOS
        // =====================
        public void ListarVeiculos()
        {
            Console.WriteLine(
                "\n===== VEÍCULOS =====");

            if (veiculos.Count == 0)
            {
                Console.WriteLine(
                    "Nenhum veículo.");

                return;
            }

            foreach (Veiculo v
                in veiculos)
            {
                v.ExibirDados();

                Console.WriteLine();
            }
        }

        // =====================
        // MOSTRAR VAGAS
        // =====================
        public void MostrarVagas()
        {
            int ocupadas =
                veiculos.Count;

            int livres =
                totalVagas
                - ocupadas;

            Console.WriteLine(
                $"\nTotal: {totalVagas}");

            Console.WriteLine(
                $"Ocupadas: {ocupadas}");

            Console.WriteLine(
                $"Livres: {livres}");
        }

        // =====================
        // PESQUISAR VEÍCULO
        // =====================
        public void PesquisarVeiculo()
        {
            Console.WriteLine(
                "Digite placa:");

            string placa =
                Console.ReadLine()!
                .ToUpper();

            foreach (Veiculo v
                in veiculos)
            {
                if (v.Placa ==
                    placa)
                {
                    v.ExibirDados();
                    return;
                }
            }

            Console.WriteLine(
                "Veículo não encontrado.");
        }

        // =====================
        // FATURAMENTO
        // =====================
        public void MostrarFaturamento()
        {
            Console.WriteLine(
                $"Faturamento: R$ {faturamentoTotal:F2}");
        }
    }
}