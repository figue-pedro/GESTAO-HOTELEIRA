using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_hotel
{

    // 7. Classe Hotel
    public class Hotel
    {
        // Listas para gerenciamento
        private List<Quarto> quartos;
        private List<Reserva> reservas;
        private string nomeHotel;

        // Construtor
        public Hotel(string nomeHotel)
        {
            this.nomeHotel = nomeHotel;
            quartos = new List<Quarto>();
            reservas = new List<Reserva>();
            //InicializarQuartos();
        }


        // 8. Métodos de gerenciamento
        // Método para cadastrar novo quarto via Console.ReadLine
        public void CadastrarNovoQuarto()
        {
            Console.Clear();
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("CADASTRAR NOVO QUARTO");
            Console.WriteLine(new string('=', 60));

            Console.WriteLine("\nTipos de quarto disponíveis:");
            Console.WriteLine("1. Quarto Simples");
            Console.WriteLine("2. Quarto Duplo");
            Console.WriteLine("3. Suíte");
            Console.WriteLine("0. Cancelar");

            Console.Write("\nSelecione o tipo de quarto: ");
            string tipoQuarto = Console.ReadLine();

            if (tipoQuarto == "0")
            {
                Console.WriteLine("\nCadastro cancelado.");
                Console.ReadKey();
                return;
            }

            // Ler número do quarto
            int numeroQuarto;
            while (true)
            {
                Console.Write("\nDigite o número do quarto: ");
                if (int.TryParse(Console.ReadLine(), out numeroQuarto))
                {
                    // Verificar se o número já existe
                    if (quartos.Any(q => q.Numero == numeroQuarto))
                    {
                        Console.WriteLine("Já existe um quarto com este número! Digite outro.");
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Número inválido! Digite um número inteiro.");
                }
            }

            // Ler preço por noite
            decimal precoNoite;
            while (true)
            {
                Console.Write("Digite o preço por noite (kz): ");
                if (decimal.TryParse(Console.ReadLine(), out precoNoite))
                {
                    if (precoNoite > 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("O preço deve ser maior que zero!");
                    }
                }
                else
                    Console.WriteLine("Preço inválido! Digite um valor numérico.");
            }

            // Criar o quarto conforme o tipo selecionado
            Quarto novoQuarto = null;

            switch (tipoQuarto)
            {
                case "1":
                    novoQuarto = new QuartoSimples(numeroQuarto, precoNoite);
                    break;

                case "2":
                    novoQuarto = new QuartoDuplo(numeroQuarto, precoNoite);
                    break;

                case "3":
                    novoQuarto = new Suite(numeroQuarto, precoNoite);
                    break;

                default:
                    Console.WriteLine("\nTipo de quarto inválido! Cadastro cancelado.");
                    Console.ReadKey();
                    return;
            }

            // Adicionar o quarto à lista
            AdicionarQuarto(novoQuarto);

            Console.WriteLine("\nQuarto cadastrado com sucesso!");
            Console.WriteLine("Tipo: " + novoQuarto.GetTipo());
            Console.WriteLine("Número: " + novoQuarto.Numero);
            Console.WriteLine("Preço por noite: kz " + novoQuarto.PrecoPorNoite.ToString("F2"));
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        // Adicionar quartos
        public void AdicionarQuarto(Quarto quarto)
        {
            quartos.Add(quarto);
        }

        // Efetuar reserva
        public bool EfetuarReserva(string nomeCliente, DateTime entrada, DateTime saida, int numeroQuarto)
        {
            // Encontrar o quarto
            Quarto quarto = quartos.FirstOrDefault(q => q.Numero == numeroQuarto);

            if (quarto == null)
            {
                Console.WriteLine("\nQuarto " + numeroQuarto + " não encontrado.");
                Console.ReadKey();
                return false;
            }

            // 9. Verificar disponibilidade
            if (!quarto.Disponivel)
            {
                Console.WriteLine("\nQuarto " + numeroQuarto + " não está disponível.");
                Console.ReadKey();
                return false;
            }

            try
            {
                // Criar reserva
                Reserva novaReserva = new Reserva(nomeCliente, entrada, saida, quarto);

                // Atualizar estado do quarto
                quarto.OcuparQuarto();

                // Adicionar à lista de reservas
                reservas.Add(novaReserva);

                Console.WriteLine("\nReserva #" + novaReserva.IdReserva + " confirmada para " + nomeCliente);
                Console.WriteLine("   Quarto: " + numeroQuarto + " (" + quarto.GetTipo() + ")");
                Console.WriteLine("   Período: " + entrada.ToString("dd/MM/yyyy") + " a " + saida.ToString("dd/MM/yyyy"));
                Console.WriteLine("   Noites: " + novaReserva.CalcularNumeroDeNoites());
                Console.WriteLine("   Valor total: kz " + novaReserva.CalcularCustoTotal().ToString("F2"));
                Console.ReadKey();
                return true;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("\nErro ao efetuar reserva: " + ex.Message);
                Console.ReadKey();
                return false;
            }
        }

        // Cancelar reserva
        public bool CancelarReserva(int idReserva)
        {
            // Encontrar reserva
            Reserva reserva = reservas.FirstOrDefault(r => r.IdReserva == idReserva);

            if (reserva == null)
            {
                Console.WriteLine("\nReserva #" + idReserva + " não encontrada.");
                Console.ReadKey();
                return false;
            }

            if (!reserva.EstaAtiva())
            {
                Console.WriteLine("\nReserva #" + idReserva + " já está concluída e não pode ser cancelada.");
                Console.ReadKey();
                return false;
            }

            // Liberar o quarto
            reserva.QuartoReservado.LiberarQuarto();

            // Remover a reserva
            reservas.Remove(reserva);

            Console.WriteLine("\nReserva #" + idReserva + " cancelada com sucesso.");
            Console.WriteLine("   Quarto " + reserva.QuartoReservado.Numero + " liberado.");
            Console.ReadKey();
            return true;
        }

        // Listar quartos disponíveis
        public void ListarQuartosDisponiveis()
        {
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("QUARTOS DISPONÍVEIS");
            Console.WriteLine(new string('=', 60));

            var quartosDisponiveis = quartos.Where(q => q.Disponivel).OrderBy(q => q.Numero);

            if (!quartosDisponiveis.Any())
            {
                Console.WriteLine("Nenhum quarto disponível no momento.");
            }
            else
            {
                Console.WriteLine("Nº\tTipo\t\tPreço/Noite\tStatus");
                Console.WriteLine(new string('-', 60));

                foreach (var quarto in quartosDisponiveis)
                {
                    Console.WriteLine(quarto.Numero + "\t" + quarto.GetTipo() + "\t\tkz " +
                                        quarto.PrecoPorNoite.ToString("F2") + "\t\tDisponível");
                }
            }

            Console.WriteLine(new string('=', 60));
            Console.WriteLine("Total: " + quartosDisponiveis.Count() + " quarto(s) disponível(eis)");
        }

        // Listar todos os quartos
        public void ListarTodosQuartos()
        {
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("TODOS OS QUARTOS");
            Console.WriteLine(new string('=', 60));

            var quartosOrdenados = quartos.OrderBy(q => q.Numero);

            Console.WriteLine("Nº\tTipo\t\tPreço/Noite\tStatus");
            Console.WriteLine(new string('-', 60));

            foreach (var quarto in quartosOrdenados)
            {
                string status = quarto.Disponivel ? "Disponível" : "Ocupado";
                Console.WriteLine(quarto.Numero + "\t" + quarto.GetTipo() + "\t\t kz " +
                                    quarto.PrecoPorNoite.ToString("F2") + "\t\t" + status);
            }
        }

        // Listar reservas ativas
        public void ListarReservasAtivas()
        {
            Console.WriteLine("\n" + new string('=', 100));
            Console.WriteLine("RESERVAS ATIVAS");
            Console.WriteLine(new string('=', 100));

            var reservasAtivas = reservas.Where(r => r.EstaAtiva()).OrderBy(r => r.DataEntrada);

            if (!reservasAtivas.Any())
            {
                Console.WriteLine("Não há reservas ativas no momento.");
            }
            else
            {
                foreach (var reserva in reservasAtivas)
                {
                    Console.WriteLine(reserva.ToString());
                }
            }

            Console.WriteLine(new string('=', 100));
            Console.WriteLine("Total: " + reservasAtivas.Count() + " reserva(s) ativa(s)");
        }

        // Listar todas as reservas
        public void ListarTodasReservas()
        {
            Console.WriteLine("\n" + new string('=', 100));
            Console.WriteLine("TODAS AS RESERVAS");
            Console.WriteLine(new string('=', 100));

            var reservasOrdenadas = reservas.OrderByDescending(r => r.DataEntrada);

            if (!reservasOrdenadas.Any())
            {
                Console.WriteLine("Não há reservas registradas.");
            }
            else
            {
                foreach (var reserva in reservasOrdenadas)
                {
                    Console.WriteLine(reserva.ToString());
                }
            }
        }

        // Consultar disponibilidade de um quarto específico
        public void ConsultarDisponibilidadeQuarto(int numeroQuarto)
        {
            Quarto quarto = quartos.FirstOrDefault(q => q.Numero == numeroQuarto);

            if (quarto == null)
            {
                Console.WriteLine("\nQuarto " + numeroQuarto + " não encontrado.");
                return;
            }

            Console.WriteLine("\nINFORMAÇÕES DO QUARTO " + numeroQuarto);
            Console.WriteLine(new string('-', 40));
            Console.WriteLine("Tipo: " + quarto.GetTipo());
            Console.WriteLine("Preço por noite: kz" + quarto.PrecoPorNoite.ToString("F2"));
            Console.WriteLine("Status: " + (quarto.Disponivel ? "Disponível" : "Ocupado"));

            if (!quarto.Disponivel)
            {
                var reservaAtiva = reservas.FirstOrDefault(r =>
                    r.QuartoReservado.Numero == numeroQuarto &&
                    r.EstaAtiva());

                if (reservaAtiva != null)
                {
                    Console.WriteLine("Reservado para: " + reservaAtiva.NomeDoCliente);
                    Console.WriteLine("Período: " + reservaAtiva.DataEntrada.ToString("dd/MM/yyyy") +
                                        " a " + reservaAtiva.DataSaida.ToString("dd/MM/yyyy"));
                }
            }
        }

        // Calcular preço para um quarto
        public void CalcularPrecoEstadia(int numeroQuarto, int numeroNoites)
        {
            Quarto quarto = quartos.FirstOrDefault(q => q.Numero == numeroQuarto);

            if (quarto == null)
            {
                Console.WriteLine("\nQuarto " + numeroQuarto + " não encontrado.");
                return;
            }

            decimal custo = quarto.CalcularCusto(numeroNoites);
            Console.WriteLine("\nCÁLCULO PARA QUARTO " + numeroQuarto);
            Console.WriteLine(new string('-', 40));
            Console.WriteLine("Tipo: " + quarto.GetTipo());
            Console.WriteLine("Preço base por noite: kz" + quarto.PrecoPorNoite.ToString("F2"));
            Console.WriteLine("Número de noites: " + numeroNoites);
            Console.WriteLine("Valor total: kz" + custo.ToString("F2"));

            // Detalhes específicos por tipo
            if (quarto is QuartoDuplo && numeroNoites > 5)
            {
                Console.WriteLine("(Inclui 10% de desconto para estadias longas)");
            }
            else if (quarto is Suite)
            {
                Console.WriteLine("(Inclui taxa de serviço de kz 50,00)");
            }
        }

        // Método para obter quarto por número
        public Quarto ObterQuarto(int numero)
        {
            return quartos.FirstOrDefault(q => q.Numero == numero);
        }

        // Método para obter nome do hotel
        public string GetNomeHotel()
        {
            return nomeHotel;
        }

        // Método para obter estatísticas
        public void MostrarEstatisticas()
        {
            int totalQuartos = quartos.Count;
            int quartosDisponiveis = quartos.Count(q => q.Disponivel);
            int quartosOcupados = totalQuartos - quartosDisponiveis;
            int totalReservas = reservas.Count;
            int reservasAtivas = reservas.Count(r => r.EstaAtiva());
            int reservasConcluidas = totalReservas - reservasAtivas;

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("ESTATÍSTICAS DO HOTEL");
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("Total de quartos: " + totalQuartos);
            Console.WriteLine("Quartos Simples: " + quartos.Count(q => q is QuartoSimples));
            Console.WriteLine("Quartos Duplos: " + quartos.Count(q => q is QuartoDuplo));
            Console.WriteLine("Suítes: " + quartos.Count(q => q is Suite));
            Console.WriteLine("Quartos disponíveis: " + quartosDisponiveis);
            Console.WriteLine("Quartos ocupados: " + quartosOcupados);
            Console.WriteLine("Total de reservas: " + totalReservas);
            Console.WriteLine("Reservas ativas: " + reservasAtivas);
            Console.WriteLine("Reservas concluídas: " + reservasConcluidas);
            Console.WriteLine(new string('=', 60));
        }
    }

}
