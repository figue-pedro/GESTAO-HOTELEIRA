using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_hotel
{

    // 4. Classe derivada (Herança e Polimorfismo)
    public class Suite : Quarto
    {
        public Suite(int numero, decimal precoPorNoite)
            : base(numero, precoPorNoite)
        {
        }

        // Sobrescrita do método para cálculo do preço
        public override decimal CalcularCusto(int numeroDeNoites)
        {
            // Suite: taxa de serviço fixa
            decimal taxaServico = 50.00m;
            return (PrecoPorNoite * numeroDeNoites) + taxaServico;
        }

        // Sobrescrita do método para obter tipo do quarto
        public override string GetTipo()
        {
            return "Suíte";
        }

        // Sobrescrita do método ToString
        public override string ToString()
        {
            return "Suíte " + Numero + " - kz " +
                    PrecoPorNoite.ToString("F2") + "/noite - " +
                    (Disponivel ? "Disponível" : "Ocupado");
        }
    }

}
