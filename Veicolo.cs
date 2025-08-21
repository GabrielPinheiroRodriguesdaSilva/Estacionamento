namespace Estacionamento
{
    public class Veiculo
    {public string Placa { get; set; }
        public string Modelo { get; set; }
        public DateTime HoraEntrada { get; set; }
        public DateTime? HoraSaida { get; set; }
        public decimal ValorPago { get; set; }

        public Veiculo(string placa, string modelo)
        {
            Placa = placa;
            Modelo = modelo;
            HoraEntrada = DateTime.Now;
        }
    }
}