using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Desafio_POO.Models
{
    public class Veiculo
    {
        // propriedades
        public string Placa
        {
            get;
            set;
        }

        public string Modelo
        {
            get;
            set;
        }

        public DateTime HoraEntrada
        {
            get;
            set;
        }

        // construtor
        public Veiculo(
            string placa,
            string modelo,
            DateTime horaEntrada)
        {
            Placa = placa;
            Modelo = modelo;
            HoraEntrada = horaEntrada;
        }

        // método
        public void ExibirDados()
        {
            Console.WriteLine(
                $"Placa: {Placa}");

            Console.WriteLine(
                $"Modelo: {Modelo}");

            Console.WriteLine(
                $"Entrada: {HoraEntrada}");
        }
    }
}