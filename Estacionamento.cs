using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Estacionamento
{
    public class Estacionamento
    {
        private List<Veiculo> veiculos = new List<Veiculo>();
        private List<Veiculo> historico = new List<Veiculo>();
        private decimal precoPorHora = 5.00m;

        // Entrada de veículo
        public void RegistrarEntrada(string placa, string modelo)
        {
            if (veiculos.Any(v => v.Placa == placa && v.HoraSaida == null))
            {
                Console.WriteLine("⚠️ Veículo já está estacionado.");
                return;
            }

            veiculos.Add(new Veiculo (placa, modelo));
            Console.WriteLine($"✅ Veículo {modelo} ({placa}) entrou no estacionamento.");
        }

        // Saída de veículo
        public void RegistrarSaida(string placa)
        {
            var veiculo = veiculos.FirstOrDefault(v => v.Placa == placa && v.HoraSaida == null);

            if (veiculo == null)
            {
                Console.WriteLine("⚠️ Veículo não encontrado ou já saiu.");
                return;
            }

            veiculo.HoraSaida = DateTime.Now;

            TimeSpan tempo = veiculo.HoraSaida.Value - veiculo.HoraEntrada;
            int horas = (int)Math.Ceiling(tempo.TotalHours);

            veiculo.ValorPago = horas * precoPorHora;
            historico.Add(veiculo);

            Console.WriteLine($"🚗 Veículo {veiculo.Placa} saiu. Tempo: {horas}h. Valor a pagar: R$ {veiculo.ValorPago:F2}");
        }

        // Listar veículos no estacionamento
        public void ListarVeiculos()
        {
            if (!veiculos.Any(v => v.HoraSaida == null))
            {
                Console.WriteLine("📭 Nenhum veículo estacionado.");
                return;
            }

            Console.WriteLine("📋 Veículos no estacionamento:");
            foreach (var v in veiculos.Where(v => v.HoraSaida == null))
            {
                Console.WriteLine($"- {v.Modelo} ({v.Placa}) | Entrada: {v.HoraEntrada}");
            }
        }

        // Histórico
        public void ListarHistorico()
        {
            if (!historico.Any())
            {
                Console.WriteLine("📭 Nenhum histórico de saída.");
                return;
            }

            Console.WriteLine("📚 Histórico de veículos:");
            foreach (var v in historico)
            {
                Console.WriteLine($"- {v.Modelo} ({v.Placa}) | Entrada: {v.HoraEntrada} | Saída: {v.HoraSaida} | Valor: R$ {v.ValorPago:F2}");
            }
        }
    }
}
