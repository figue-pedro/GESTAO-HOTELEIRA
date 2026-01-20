using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_hotel
{
        // 4. Classe derivada (Herança e Polimorfismo)
      public class QuartoSimples : Quarto
        {
            public QuartoSimples(int numero, decimal precoPorNoite)
                : base(numero, precoPorNoite)
            {
            }

            // Sobrescrita do método para cálculo do preço
            public override decimal CalcularCusto(int numeroDeNoites)
            {
                // Quarto simples: preço fixo por noite
                return PrecoPorNoite * numeroDeNoites;
            }

            // Sobrescrita do método para obter tipo do quarto
            public override string GetTipo()
            {
                return "Simples";
            }

            // Sobrescrita do método ToString
            public override string ToString()
            {
                return "Quarto Simples " + Numero + " - kz " +
                       PrecoPorNoite.ToString("F2") + "/noite - " +
                       (Disponivel ? "Disponível" : "Ocupado");
            }
        }

}
