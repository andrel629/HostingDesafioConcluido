using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CommonClasses.Models
{
    public class Person
    {
        public Person()
        { 
            //construtor 1 generico
        }
        public Person(string? name, string? sobrenome)
        {
            //construtor 2 generico
            Name = name;
            Sobrenome = sobrenome;

        }
        

        public string? Name { get; set; }
        public string? Sobrenome { get; set; }
    }
}