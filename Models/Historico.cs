using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Desafio_POO.Models
{
    public class Historico
    {
        private string caminhoArquivo;

        public Historico()
        {
            caminhoArquivo =
                "Dados/historico.txt";

            CriarArquivo();
        }

        private void CriarArquivo()
        {
            string pasta =
                "Dados";

            if (!Directory.Exists(
                pasta))
            {
                Directory.CreateDirectory(
                    pasta);
            }

            if (!File.Exists(
                caminhoArquivo))
            {
                File.Create(
                    caminhoArquivo)
                    .Close();
            }
        }

        public void Salvar(
            string texto)
        {
            File.AppendAllText(
                caminhoArquivo,
                texto + "\n");
        }

        public void Mostrar()
        {
            Console.WriteLine(
                "\n===== HISTÓRICO =====");

            string[] linhas =
                File.ReadAllLines(
                    caminhoArquivo);

            foreach (string linha
                in linhas)
            {
                Console.WriteLine(
                    linha);
            }
        }
    }
}