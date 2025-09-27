using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CommonClasses.Models
{
    public class Reservation
    {
        public List<Person>? Hospedes { get; set; }
        public Suite? Suites { get; set; }

        private int _diasReservados;
        public int DiasReservados
        {
            get { return _diasReservados; }
            set
            {
                _diasReservados = value >= 0 ? value : 1;
            }
        }

        public void CadastrarHospedes(List<Person> Hospedes)
        {
            Suites =new Suite(default);

            Console.WriteLine("Digite o numero de Hospedes:");
            int Qtd = Convert.ToInt32(Console.ReadLine());
            if (1 <= Qtd && Qtd <= 2)
            {
                Console.WriteLine("Digite o Tipo de suite : \n 1)Pop \n 2)Common \n 3)Lux");
                Suites.TipoSuite = Console.ReadLine();

                for (int x = 0; x < Qtd; x++)
                {

                    Console.WriteLine("Digite o Nome :");
                    string? nome = Console.ReadLine();
                    Console.WriteLine("Digite o sobrenome :");
                    string? sobrenome = Console.ReadLine();
                    Person p0 = new Person(nome, sobrenome);
                    Hospedes.Add(p0);

                }
                ;
                Console.WriteLine("Quantos Dias pretende ficar?");
                try { this.DiasReservados = Convert.ToInt32(Console.ReadLine()); }
                catch (Exception? er)
                {
                    Console.WriteLine($"Devido ao erro:{er} a suite sera reservada para 2 dias .");
                    this.DiasReservados = 2;
                }

                Console.WriteLine($"A reserva numa suite {Suites.TipoSuite} foi realizada para {DiasReservados} Dias \n O valor a ser recebido é de {CalcularValorDaReserva(Qtd,Suites.ValorDia)}:");

            }
            else if (1 <= Qtd && Qtd <= 4)
            {
                Console.WriteLine("Digite o Tipo de suite : \n 1)Common \n 2)Lux");
                Suites.TipoSuite = Convert.ToString(Convert.ToInt32(Console.ReadLine())+1);
                for (int x = 0; x < Qtd; x++)
                {


                    Console.WriteLine("Digite o Nome :");
                    string? nome = Console.ReadLine();
                    Console.WriteLine("Digite o sobrenome :");
                    string? sobrenome = Console.ReadLine();
                    Person p0 = new Person(nome, sobrenome);
                    Hospedes.Add(p0);

                }
                ;
                Console.WriteLine("Quantos Dias pretende ficar?");
                try { this.DiasReservados = Convert.ToInt32(Console.ReadLine()); }
                catch (Exception? er)
                {
                    Console.WriteLine($"Devido ao erro:{er} a suite sera reservada para 2 dias .");
                    this.DiasReservados = 2;
                }

                Console.WriteLine($"A reserva numa suite {Suites.TipoSuite} foi realizada para {DiasReservados} Dias  \n O valor a ser recebido é de {CalcularValorDaReserva(Qtd,Suites.ValorDia)}:");

            }
            else if (1 <= Qtd && Qtd <= 8)
            {
                Console.WriteLine("Digite o Tipo de suite : \n 1)Lux");
                Suites.TipoSuite = Convert.ToString(Convert.ToInt32(Console.ReadLine())+2);
                for (int x = 0; x < Qtd; x++)
                {


                    Console.WriteLine("Digite o Nome :");
                    string? nome = Console.ReadLine();
                    Console.WriteLine("Digite o sobrenome :");
                    string? sobrenome = Console.ReadLine();
                    Person p0 = new Person(nome, sobrenome);
                    Hospedes.Add(p0);

                }
                ;
                Console.WriteLine("Quantos Dias pretende ficar?");
                try { this.DiasReservados = Convert.ToInt32(Console.ReadLine()); }
                catch (Exception? er)
                {
                    Console.WriteLine($"Devido ao erro:{er} a suite sera reservada para 2 dias .");
                    this.DiasReservados = 2;
                }

                Console.WriteLine($"A reserva numa suite {Suites.TipoSuite} foi realizada para {DiasReservados} Dias  \n O valor a ser recebido é de {CalcularValorDaReserva(Qtd,Suites.ValorDia)}:");

            }
            else
            {
                Console.WriteLine("Não temos Suites nesses padrões nossas suites são feitas para acomodar de 1 a 8 pessoas!");
            }
        }
        public void CadastrarSuite(Suite suite)
        {
            //fiz na Menu create suite
        }
        public int ObterQuantidadeDeHospedes(List<Person>? Hospedes)
        {
            return Hospedes != null ? Hospedes.Count() : 0;
        }
        public Decimal CalcularValorDaReserva(int Qtd,decimal Suites)
        {

            if (Qtd > 10)
            {

                return Suites * 0.9M * Qtd;

            }
            else
            { 
                return Suites * Qtd;
            }

        }



    }
}