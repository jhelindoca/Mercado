using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace cadastro_supermercado
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int opcao = 0;
            while (opcao != 5)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine(@"

░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░	██████╗░░█████╗░
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗	██╔══██╗██╔══██╗
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║	██║░░██║██║░░██║
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║	██║░░██║██║░░██║
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝	██████╔╝╚█████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░	╚═════╝░░╚════╝░

░██████╗██╗░░░██╗██████╗░███████╗██████╗░███╗░░░███╗███████╗██████╗░░█████╗░░█████╗░██████╗░░█████╗░
██╔════╝██║░░░██║██╔══██╗██╔════╝██╔══██╗████╗░████║██╔════╝██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔══██╗
╚█████╗░██║░░░██║██████╔╝█████╗░░██████╔╝██╔████╔██║█████╗░░██████╔╝██║░░╚═╝███████║██║░░██║██║░░██║
░╚═══██╗██║░░░██║██╔═══╝░██╔══╝░░██╔══██╗██║╚██╔╝██║██╔══╝░░██╔══██╗██║░░██╗██╔══██║██║░░██║██║░░██║
██████╔╝╚██████╔╝██║░░░░░███████╗██║░░██║██║░╚═╝░██║███████╗██║░░██║╚█████╔╝██║░░██║██████╔╝╚█████╔╝
╚═════╝░░╚═════╝░╚═╝░░░░░╚══════╝╚═╝░░╚═╝╚═╝░░░░░╚═╝╚══════╝╚═╝░░╚═╝░╚════╝░╚═╝░░╚═╝╚═════╝░░╚════╝░ ");


                Console.ResetColor();
                Console.WriteLine("Seja Bem Vindo ao Supermercado");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n 1- produtos  ");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n 2- clientes  ");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n 3- funcionarios  ");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n 4- fornecedor  ");

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n 5- sair");

                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("\n digite a opção escolhida:  ");
                Console.ResetColor();
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        cadastro_Produtos();
                        break;

                    case 2:
                        cadastro_Clientes();
                        break;

                    case 3:
                        CadastroFuncionarios();
                        break;

                    case 4:
                        cadastro_Fornecedor();
                        break;

                    case 5:

                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("volte sempre!");
                        System.Threading.Thread.Sleep(2000);
                        Console.ResetColor();
                        break;
                }

            }
        }


        static void cadastro_Produtos()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine(@"
██████╗░██████╗░░█████╗░██████╗░██╗░░░██╗████████╗░█████╗░░██████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██║░░░██║╚══██╔══╝██╔══██╗██╔════╝
██████╔╝██████╔╝██║░░██║██║░░██║██║░░░██║░░░██║░░░██║░░██║╚█████╗░
██╔═══╝░██╔══██╗██║░░██║██║░░██║██║░░░██║░░░██║░░░██║░░██║░╚═══██╗
██║░░░░░██║░░██║╚█████╔╝██████╔╝╚██████╔╝░░░██║░░░╚█████╔╝██████╔╝
╚═╝░░░░░╚═╝░░╚═╝░╚════╝░╚═════╝░░╚═════╝░░░░╚═╝░░░░╚════╝░╚═════╝░  ");

            Console.WriteLine("\n Qual é o produto?  :  ");
            string produto = Console.ReadLine();
            Console.WriteLine("\n  Qual é o peso do produto:    ");
            int peso = int.Parse(Console.ReadLine());
            Console.WriteLine("\n  Qual o valor do produto:   ");
            int valor = int.Parse(Console.ReadLine());
            Console.WriteLine("\n  Qual é a data de validade:   ");
            string data = Console.ReadLine();
        }

        static void cadastro_Clientes()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine(@"
░█████╗░██╗░░░░░██╗███████╗███╗░░██╗████████╗███████╗░██████╗
██╔══██╗██║░░░░░██║██╔════╝████╗░██║╚══██╔══╝██╔════╝██╔════╝
██║░░╚═╝██║░░░░░██║█████╗░░██╔██╗██║░░░██║░░░█████╗░░╚█████╗░
██║░░██╗██║░░░░░██║██╔══╝░░██║╚████║░░░██║░░░██╔══╝░░░╚═══██╗
╚█████╔╝███████╗██║███████╗██║░╚███║░░░██║░░░███████╗██████╔╝
░╚════╝░╚══════╝╚═╝╚══════╝╚═╝░░╚══╝░░░╚═╝░░░╚══════╝╚═════╝░ ");

            Console.WriteLine("\n Nome completo?  :  ");
            string nomecliente = Console.ReadLine();
            Console.WriteLine("\n  Qual é sua data de nascimento:    ");
            double datacliente = double.Parse(Console.ReadLine());
            Console.WriteLine("\n  Qual é o seu CPF:   ");
            double cpfcliente = double.Parse(Console.ReadLine());
            Console.WriteLine("\nQual é o seu numero de telefone?:  ");
            double numerocliente = double.Parse(Console.ReadLine());

        }

        static void CadastroFuncionarios()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine(@"
███████╗██╗░░░██╗███╗░░██╗░█████╗░██╗░█████╗░███╗░░██╗░█████╗░██████╗░██╗░█████╗░
██╔════╝██║░░░██║████╗░██║██╔══██╗██║██╔══██╗████╗░██║██╔══██╗██╔══██╗██║██╔══██╗
█████╗░░██║░░░██║██╔██╗██║██║░░╚═╝██║██║░░██║██╔██╗██║███████║██████╔╝██║██║░░██║
██╔══╝░░██║░░░██║██║╚████║██║░░██╗██║██║░░██║██║╚████║██╔══██║██╔══██╗██║██║░░██║
██║░░░░░╚██████╔╝██║░╚███║╚█████╔╝██║╚█████╔╝██║░╚███║██║░░██║██║░░██║██║╚█████╔╝
╚═╝░░░░░░╚═════╝░╚═╝░░╚══╝░╚════╝░╚═╝░╚════╝░╚═╝░░╚══╝╚═╝░░╚═╝╚═╝░░╚═╝╚═╝░╚════╝░ ");

            Console.WriteLine("\n Nome completo?  :  ");
            string nomeFuncionario = Console.ReadLine();
            Console.WriteLine("\n  Qual é sua data de nascimento:    ");
            double datafuncionario = double.Parse(Console.ReadLine());
            Console.WriteLine("\n  Qual é o seu CPF:   ");
            double cpffuncionario = double.Parse(Console.ReadLine());
            Console.WriteLine("\nQual é o seu numero de telefone?:  ");
            double numerofuncionario = double.Parse(Console.ReadLine());
            Console.WriteLine("\n qual é seu cargo?    ");
            string cargoFuncionario = Console.ReadLine();
        }

        static void cadastro_Fornecedor()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine(@"
███████╗░█████╗░██████╗░███╗░░██╗███████╗░█████╗░███████╗██████╗░░█████╗░██████╗░
██╔════╝██╔══██╗██╔══██╗████╗░██║██╔════╝██╔══██╗██╔════╝██╔══██╗██╔══██╗██╔══██╗
█████╗░░██║░░██║██████╔╝██╔██╗██║█████╗░░██║░░╚═╝█████╗░░██║░░██║██║░░██║██████╔╝
██╔══╝░░██║░░██║██╔══██╗██║╚████║██╔══╝░░██║░░██╗██╔══╝░░██║░░██║██║░░██║██╔══██╗
██║░░░░░╚█████╔╝██║░░██║██║░╚███║███████╗╚█████╔╝███████╗██████╔╝╚█████╔╝██║░░██║
╚═╝░░░░░░╚════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚══════╝░╚════╝░╚══════╝╚═════╝░░╚════╝░╚═╝░░╚═╝ ");

            Console.WriteLine("\n Nome completo?   ");
            string nomeFornecedor = Console.ReadLine();
            Console.WriteLine("\n  Qual é o CNPJ?    ");
            double cnpj = double.Parse(Console.ReadLine());
            Console.WriteLine("\n  Oque fornece?   ");
            double fornece = double.Parse(Console.ReadLine());

        }

    }
}


