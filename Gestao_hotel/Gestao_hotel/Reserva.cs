using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_hotel
{

    // 5. Classe Reserva
    public class Reserva
    {
        // Atributos
        private string nomeDoCliente;
        private DateTime dataEntrada;
        private DateTime dataSaida;
        private Quarto quartoReservado;
        private int idReserva;
        private static int proximoId = 1;

        // Propriedades
        public string NomeDoCliente
        {
            get { return nomeDoCliente; }
            set { nomeDoCliente = value; }
        }

        public DateTime DataEntrada
        {
            get { return dataEntrada; }
            set { dataEntrada = value; }
        }

        public DateTime DataSaida
        {
            get { return dataSaida; }
            set { dataSaida = value; }
        }

        public Quarto QuartoReservado
        {
            get { return quartoReservado; }
            set { quartoReservado = value; }
        }

        public int IdReserva
        {
            get { return idReserva; }
        }

        // Construtor com validação de datas
        public Reserva(string nomeDoCliente, DateTime dataEntrada, DateTime dataSaida, Quarto quarto)
        {
            // 6. Validação das datas
            if (dataEntrada >= dataSaida)
            {
                throw new ArgumentException("Data de entrada deve ser anterior à data de saída.");
            }

            if (dataEntrada < DateTime.Today)
            {
                throw new ArgumentException("Data de entrada não pode ser no passado.");
            }

            this.idReserva = proximoId++;
            this.nomeDoCliente = nomeDoCliente;
            this.dataEntrada = dataEntrada;
            this.dataSaida = dataSaida;
            this.quartoReservado = quarto;
        }

        // Método para calcular número de noites
        public int CalcularNumeroDeNoites()
        {
            TimeSpan duracao = dataSaida - dataEntrada;
            return duracao.Days;
        }

        // Método para calcular custo total
        public decimal CalcularCustoTotal()
        {
            int numeroDeNoites = CalcularNumeroDeNoites();
            return quartoReservado.CalcularCusto(numeroDeNoites);
        }

        // Método para verificar se a reserva está ativa
        public bool EstaAtiva()
        {
            return DataSaida > DateTime.Now;
        }

        // Método ToString sobrescrito
        public override string ToString()
        {
            return "Reserva #" + IdReserva + ": " + NomeDoCliente + " - Quarto " +
                    QuartoReservado.Numero + " (" + QuartoReservado.GetTipo() + ") - " +
                    DataEntrada.ToString("dd/MM/yyyy") + " a " + DataSaida.ToString("dd/MM/yyyy") +
                    " (" + CalcularNumeroDeNoites() + " noites) - kz " +
                    CalcularCustoTotal().ToString("F2") + " - " +
                    (EstaAtiva() ? "Ativa" : "Concluída");
        }
    }

}
