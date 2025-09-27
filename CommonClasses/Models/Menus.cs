using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CommonClasses.Models
{
    public class Menus
    {
        public int Option { get; set; }



        public void CreacteMenuPrincipal(Reservation R,List<Person> Hospedes)
        {

            Console.WriteLine(
                $"1)Adicionar Suite: \n" +
                $"2)Adicionar Hospedes: \n" +
                $"3)Hospedes: \n" +
                $"4)Exite \n"

            );
            
            Option = Convert.ToInt32(Console.ReadLine());

            switch (Option)
            {
                case 1:
                    {
                        CreateSuite(R);
                        CreacteMenuPrincipal(R,Hospedes);
                        break;
                    }
                case 2:
                    {
                        R.CadastrarHospedes(Hospedes);
                        CreacteMenuPrincipal(R,Hospedes);
                        break;
                    }
                case 3:
                    {
                        CreateMenuHospedes(R,Hospedes);
                        CreacteMenuPrincipal(R,Hospedes);
                        break;
                    }

                case 4:
                    {
                        Environment.Exit(0);
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Opção invalida!");
                        break;
                    }
            }

        }
        public void CreateSuite(Reservation R)
        {
            Console.WriteLine(
                $"Tipo de Suite \n" +
                $"1)Pop :: Conforta ate 2 pessoas e seu valor e R$:80,00:" +
                $"\n2)Common :: Conforta ate 4 pessoas e seu valor e R$:160,00:" +
                $"\n3)Lux :: Conforta ate 2 pessoas e seu valor e R$:280,00:" +
                $"\n4)Voltar"

            );
            Option = Convert.ToInt32(Console.ReadLine());

            if (Option == 4)
            {
                
            }
            else
            {
                Suite sui = new Suite(Option.ToString());

                Console.WriteLine($"Parabens! você criou uma suite do tipo {sui.TipoSuite}:");
                
            }
        }
        public void CreateMenuHospedes(Reservation R,List<Person> H)
        {
            Console.WriteLine(
                
                $"1)Obter Quantidade de hospedes:" +
                $"\n2)Exite"

            );
            Option = Convert.ToInt32(Console.ReadLine());
            switch (Option)
            {
                case 1:
                {
                    Console.WriteLine($"Temos um total de : {R.ObterQuantidadeDeHospedes(H)} Hospedes");
                    CreacteMenuPrincipal(R,H);
                    break;
                }
                case 2:
                {
                    CreacteMenuPrincipal(R,H);
                    break;
                }
                default:
                { break; }
            }

        }
       
    }
}