using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_hotel
{
        // 1. Classe base abstrata Quarto (Abstração)
    public abstract class Quarto
        {
            // Atributos privados (Encapsulamento)
            private int numero;
            private decimal precoPorNoite;
            private bool disponivel;

            // Propriedades públicas para acesso controlado
            public int Numero
            {
                get { return numero; }
                set { numero = value; }
            }

            public decimal PrecoPorNoite
            {
                get { return precoPorNoite; }
                set { precoPorNoite = value; }
            }

            public bool Disponivel
            {
                get { return disponivel; }
                set { disponivel = value; }
            }

            // Construtor
            public Quarto(int numero, decimal precoPorNoite)
            {
                this.numero = numero;
                this.precoPorNoite = precoPorNoite;
                this.disponivel = true;
            }

            // 2. Métodos públicos
            public bool ConsultarDisponibilidade()
            {
                return disponivel;
            }

            // Método abstrato para cálculo do custo (será implementado pelas classes derivadas)
            public abstract decimal CalcularCusto(int numeroDeNoites);

            // Método para marcar como disponível
            public void LiberarQuarto()
            {
                disponivel = true;
            }

            // Método para marcar como ocupado
            public void OcuparQuarto()
            {
                disponivel = false;
            }

            // Método para obter tipo do quarto
            public abstract string GetTipo();

            // Método ToString sobrescrito
            public override string ToString()
            {
                return "Quarto " + Numero + " (" + GetTipo() + ") - kz " +
                       PrecoPorNoite.ToString("F2") + "/noite - " +
                       (Disponivel ? "Disponível" : "Ocupado");
            }
        }
}
