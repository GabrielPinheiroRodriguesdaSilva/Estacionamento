using System;

namespace Estacionamento
{
    class Program
    {
        static void Main(string[] args)
        {
            Estacionamento estacionamento = new Estacionamento();
            bool rodando = true;

            while (rodando)
            {
                Console.WriteLine("\n=== SISTEMA DE ESTACIONAMENTO ===");
                Console.WriteLine("1 - Registrar entrada");
                Console.WriteLine("2 - Registrar saída");
                Console.WriteLine("3 - Listar veículos estacionados");
                Console.WriteLine("4 - Listar histórico");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Console.Write("Placa: ");
                        string placa = Console.ReadLine();
                        Console.Write("Modelo: ");
                        string modelo = Console.ReadLine();
                        estacionamento.RegistrarEntrada(placa, modelo);
                        break;

                    case "2":
                        Console.Write("Placa: ");
                        string placaSaida = Console.ReadLine();
                        estacionamento.RegistrarSaida(placaSaida);
                        break;

                    case "3":
                        estacionamento.ListarVeiculos();
                        break;

                    case "4":
                        estacionamento.ListarHistorico();
                        break;

                    case "0":
                        rodando = false;
                        break;

                    default:
                        Console.WriteLine("⚠️ Opção inválida.");
                        break;
                }
            }
        }
    }
}