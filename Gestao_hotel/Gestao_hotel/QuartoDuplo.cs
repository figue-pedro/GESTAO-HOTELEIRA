using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_hotel
{
        // 4. Classe derivada (Herança e Polimorfismo)
    public class QuartoDuplo : Quarto
        {
            public QuartoDuplo(int numero, decimal precoPorNoite)
                : base(numero, precoPorNoite)
            {
            }

            // Sobrescrita do método para cálculo do preço
            public override decimal CalcularCusto(int numeroDeNoites)
            {
                // Quarto duplo: desconto para estadias longas
                decimal custo = PrecoPorNoite * numeroDeNoites;
                if (numeroDeNoites > 5)
                {
                    custo *= 0.9m; // 10% de desconto
                }
                return custo;
            }

            // Sobrescrita do método para obter tipo do quarto
            public override string GetTipo()
            {
                return "Duplo";
            }

            // Sobrescrita do método ToString
            public override string ToString()
            {
                return "Quarto Duplo " + Numero + " - kz " +
                       PrecoPorNoite.ToString("F2") + "/noite - " +
                       (Disponivel ? "Disponível" : "Ocupado");
            }
        }
}
