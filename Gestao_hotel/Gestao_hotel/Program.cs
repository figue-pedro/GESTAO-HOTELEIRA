using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestao_hotel
{

    class Program
    {
        static Hotel hotel = new Hotel("Hotel Paradise");

        static void Main(string[] args)
        {
            Console.Title = "Sistema de Reservas - Hotel Paradise";
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                ExibirMenuPrincipal();

                Console.Write("\nEscolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        MenuQuartos();
                        break;
                    case "2":
                        MenuReservas();
                        break;
                    case "3":
                        MenuRelatorios();
                        break;
                    case "4":
                        MenuCalculos();
                        break;
                    case "5":
                        hotel.MostrarEstatisticas();
                        Console.WriteLine("\nPressione qualquer tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "0":
                        continuar = false;
                        Console.WriteLine("\nObrigado por usar o sistema! Até logo!");
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("\nOpção inválida! Tente novamente.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ExibirMenuPrincipal()
        {
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("SISTEMA DE RESERVAS - " + hotel.GetNomeHotel().ToUpper());
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("\nMENU PRINCIPAL");
            Console.WriteLine(new string('-', 60));
            Console.WriteLine("1.- Gerenciar Quartos");
            Console.WriteLine("2.- Gerenciar Reservas");
            Console.WriteLine("3.- Relatórios e Consultas");
            Console.WriteLine("4.- Cálculos e Simulações");
            Console.WriteLine("5.- Estatísticas do Hotel");
            Console.WriteLine("0.- Sair do Sistema");
            Console.WriteLine(new string('-', 60));
        }

        static void MenuQuartos()
        {
            bool voltar = false;

            while (!voltar)
            {
                Console.Clear();
                Console.WriteLine(new string('=', 60));
                Console.WriteLine("MENU DE QUARTOS");
                Console.WriteLine(new string('=', 60));
                Console.WriteLine("\n1.- Adicionar novo quarto");
                Console.WriteLine("2.- Listar todos os quartos");
                Console.WriteLine("3.- Listar quartos disponíveis");
                Console.WriteLine("4.- Consultar disponibilidade de um quarto");
                Console.WriteLine("5.- Voltar ao menu principal");
                Console.WriteLine(new string('-', 60));

                Console.Write("\nEscolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        hotel.CadastrarNovoQuarto();
                        //Console.WriteLine("\nPressione qualquer tecla para continuar...");
                        //Console.ReadKey();
                        break;
                    case "2":
                        hotel.ListarTodosQuartos();
                        Console.WriteLine("\nPressione qualquer tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "3":
                        hotel.ListarQuartosDisponiveis();
                        Console.WriteLine("\nPressione qualquer tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.Write("\nDigite o número do quarto: ");
                        int numeroQuarto = int.Parse(Console.ReadLine());
                        if (numeroQuarto > 0)
                        {
                            hotel.ConsultarDisponibilidadeQuarto(numeroQuarto);
                        }
                        else
                        {
                            Console.WriteLine("\nNúmero inválido!");
                        }
                        Console.WriteLine("\nPressione qualquer tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "5":
                        voltar = true;
                        break;
                    default:
                        Console.WriteLine("\nOpção inválida!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void MenuReservas()
        {
            bool voltar = false;

            while (!voltar)
            {
                Console.Clear();
                Console.WriteLine(new string('=', 60));
                Console.WriteLine("MENU DE RESERVAS");
                Console.WriteLine(new string('=', 60));
                Console.WriteLine("\n1.- Nova reserva");
                Console.WriteLine("2.- Cancelar reserva");
                Console.WriteLine("3.- Ver reserva ativa por quarto");
                Console.WriteLine("4.- Voltar ao menu principal");
                Console.WriteLine(new string('-', 60));

                Console.Write("\nEscolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        FazerNovaReserva();
                        break;
                    case "2":
                        CancelarReserva();
                        break;
                    case "3":
                        ConsultarReservaQuarto();
                        break;
                    case "4":
                        voltar = true;
                        break;
                    default:
                        Console.WriteLine("\nOpção inválida!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void MenuRelatorios()
        {
            bool voltar = false;

            while (!voltar)
            {
                Console.Clear();
                Console.WriteLine(new string('=', 60));
                Console.WriteLine("MENU DE RELATÓRIOS");
                Console.WriteLine(new string('=', 60));
                Console.WriteLine("\n1.- Listar todas as reservas");
                Console.WriteLine("2.- Listar reservas ativas");
                Console.WriteLine("3.- Listar por tipo de quarto");
                Console.WriteLine("4.- Voltar ao menu principal");
                Console.WriteLine(new string('-', 60));

                Console.Write("\nEscolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        hotel.ListarTodasReservas();
                        Console.WriteLine("\nPressione qualquer tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "2":
                        hotel.ListarReservasAtivas();
                        Console.WriteLine("\nPressione qualquer tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "3":
                        ListarPorTipoQuarto();
                        break;
                    case "4":
                        voltar = true;
                        break;
                    default:
                        Console.WriteLine("\nOpção inválida!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void MenuCalculos()
        {
            bool voltar = false;

            while (!voltar)
            {
                Console.Clear();
                Console.WriteLine(new string('=', 60));
                Console.WriteLine("MENU DE CÁLCULOS");
                Console.WriteLine(new string('=', 60));
                Console.WriteLine("\n1.- Calcular preço da estadia");
                Console.WriteLine("2.- Comparar preços por tipo");
                Console.WriteLine("3.- Voltar ao menu principal");
                Console.WriteLine(new string('-', 60));

                Console.Write("\nEscolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Console.Write("\nDigite o número do quarto: ");
                        int numeroQuarto = int.Parse(Console.ReadLine());
                        if (numeroQuarto > 0)
                        {
                            Console.Write("Digite o número de noites: ");
                            int numeroNoites = int.Parse(Console.ReadLine());
                            if (numeroNoites > 0)
                            {
                                hotel.CalcularPrecoEstadia(numeroQuarto, numeroNoites);
                            }
                            else
                            {
                                Console.WriteLine("\nNúmero de noites inválido!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nNúmero do quarto inválido!");
                        }
                        Console.WriteLine("\nPressione qualquer tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "2":
                        CompararPrecosTipos();
                        break;
                    case "3":
                        voltar = true;
                        break;
                    default:
                        Console.WriteLine("\nOpção inválida!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void FazerNovaReserva()
        {
            Console.Clear();
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("NOVA RESERVA");
            Console.WriteLine(new string('=', 60));

            // Mostrar quartos disponíveis
            hotel.ListarQuartosDisponiveis();

            Console.Write("\nDigite o nome do cliente: ");
            string nomeCliente = Console.ReadLine();

            Console.Write("Digite o número do quarto: ");
            int numeroQuarto = int.Parse(Console.ReadLine());
            if (numeroQuarto < 0)
            {
                Console.WriteLine("\nNúmero do quarto inválido!");
                Console.ReadKey();
                return;
            }

            Console.Write("Digite a data de entrada (dd/mm/aaaa): ");
            DateTime dataEntrada = DateTime.Parse(Console.ReadLine());
            if (dataEntrada.ToShortDateString() == "")
            {
                Console.WriteLine("\nData de entrada inválida!");
                Console.ReadKey();
                return;
            }

            Console.Write("Digite a data de saída (dd/mm/aaaa): ");
            DateTime dataSaida = DateTime.Parse(Console.ReadLine());
            if (dataSaida.ToShortDateString() == "")
            {
                Console.WriteLine("\nData de saída inválida!");
                Console.ReadKey();
                return;
            }

            hotel.EfetuarReserva(nomeCliente, dataEntrada, dataSaida, numeroQuarto);
        }

        static void CancelarReserva()
        {
            Console.Clear();
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("CANCELAR RESERVA");
            Console.WriteLine(new string('=', 60));

            // Mostrar reservas ativas
            hotel.ListarReservasAtivas();

            Console.Write("\nDigite o ID da reserva a cancelar: ");
            int idReserva = int.Parse(Console.ReadLine());
            if (idReserva > 0)
            {
                hotel.CancelarReserva(idReserva);
            }
            else
            {
                Console.WriteLine("\nID inválido!");
                Console.ReadKey();
            }
        }

        static void ConsultarReservaQuarto()
        {
            Console.Write("\nDigite o número do quarto: ");
            int numeroQuarto = int.Parse(Console.ReadLine());
            if (numeroQuarto > 0)
            {
                hotel.ConsultarDisponibilidadeQuarto(numeroQuarto);
            }
            else
            {
                Console.WriteLine("\nNúmero inválido!");
            }
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        static void ListarPorTipoQuarto()
        {
            Console.WriteLine("\nSelecione o tipo de quarto:");
            Console.WriteLine("1. Quartos Simples");
            Console.WriteLine("2. Quartos Duplos");
            Console.WriteLine("3. Suítes");
            Console.WriteLine("4. Todos");

            Console.Write("\nEscolha: ");
            string tipo = Console.ReadLine();

            Console.Clear();
            Console.WriteLine(new string('=', 60));

            switch (tipo)
            {
                case "1":
                    Console.WriteLine("QUARTOS SIMPLES");
                    break;
                case "2":
                    Console.WriteLine("QUARTOS DUPLOS");
                    break;
                case "3":
                    Console.WriteLine("SUÍTES");
                    break;
                default:
                    Console.WriteLine("TODOS OS QUARTOS");
                    break;
            }

            Console.WriteLine(new string('=', 60));
            hotel.ListarTodosQuartos();
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        static void CompararPrecosTipos()
        {
            Console.Write("\nDigite o número de noites para comparação: ");
            int numeroNoites = int.Parse(Console.ReadLine());
            if (numeroNoites > 0)
            {
                Console.WriteLine("\n" + new string('=', 60));
                Console.WriteLine("COMPARAÇÃO DE PREÇOS");
                Console.WriteLine(new string('=', 60));
                Console.WriteLine("Para " + numeroNoites + " noites:");
                Console.WriteLine(new string('-', 60));

                // Exemplo de polimorfismo
                List<Quarto> exemplos = new List<Quarto>
            {
                new QuartoSimples(0, 150.00m),
                new QuartoDuplo(0, 250.00m),
                new Suite(0, 500.00m)
            };

                foreach (var quarto in exemplos)
                {
                    decimal custo = quarto.CalcularCusto(numeroNoites);
                    string detalhe = "";

                    if (quarto is QuartoDuplo && numeroNoites > 5)
                        detalhe = " (com 10% desc.)";
                    else if (quarto is Suite)
                        detalhe = " (com taxa serviço)";

                    Console.WriteLine(string.Format("{0,-10}: R${1,8:F2}{2}",
                        quarto.GetTipo(), custo, detalhe));
                }

                Console.WriteLine(new string('=', 60));
            }
            else
            {
                Console.WriteLine("\nNúmero de noites inválido!");
            }
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }

}
