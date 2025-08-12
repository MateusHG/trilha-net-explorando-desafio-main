namespace DesafioProjetoHospedagem.Models
{
    public class Reserva
    {
        public List<Pessoa> Hospedes { get; set; }
        public Suite Suite { get; set; }
        public int DiasReservados { get; set; }

        public Reserva() { }

        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }

        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
                int capacidade = Suite.Capacidade;
                int totalHospedesRecebidos = hospedes.Count;

                if (capacidade >= totalHospedesRecebidos)
                {
                    Hospedes = hospedes;
                }
                else
                {
                    throw new Exception("Capacidade da suite não comporta o número de hóspedes");
                }
            }

        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }

        public int ObterQuantidadeHospedes()
        {
            return Hospedes.Count;
        }

        public decimal CalcularValorDiaria()
        {
            decimal valorDiaria = Suite.ValorDiaria;
            int diasReservados = DiasReservados;

            decimal valorDaHospedagem = valorDiaria * diasReservados;
 
            if (diasReservados >= 10)
            {
                valorDaHospedagem = valorDaHospedagem - (valorDaHospedagem * 10 / 100);
            }

            return valorDaHospedagem;
        }
    }
}