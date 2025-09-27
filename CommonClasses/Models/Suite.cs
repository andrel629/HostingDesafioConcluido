using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CommonClasses.Models
{
    public class Suite
    {
        
        public Suite(string? tipoSuite)
        {
            TipoSuite = tipoSuite;
        }


        private string? _tipoSuite;
        public string? TipoSuite {
            get { return _tipoSuite; }
            set
            {
                switch (value)
                {
                    case "1":
                        {
                            _tipoSuite = "Pop";
                            _capacidade = 2;
                            _valorDia = 80.0M;
                            break;
                        }
                    case "2":
                        {
                            _tipoSuite = "Common";
                            _capacidade = 4;
                            _valorDia = 160.0M;
                            break;
                        }
                    case "3":
                        {
                            _tipoSuite = "Lux";
                            _capacidade = 8;
                            _valorDia = 280.0M;
                            break;
                        }
                    default:
                        {
                            _tipoSuite = "Pop";
                            _capacidade = 2;
                            _valorDia = 80.0M;
                            break;
                         }
                }
            }
             }

        private int _capacidade;
        public int Capacidade
        {
            get { return _capacidade; }
            set { }
        }


        private decimal _valorDia;
        public decimal ValorDia
        {
            get {return _valorDia;}
            set { }
        }
    }
}