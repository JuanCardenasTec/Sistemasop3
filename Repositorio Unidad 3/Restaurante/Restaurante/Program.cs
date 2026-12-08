using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;


namespaces Proyecto2_Restaurante
{
    public class Cliente
{
    public string Nombre { get; set; }
    public int Personas { get; set; }


    public Cliete(string nombre, int personas)
    {
        Nombre = nombre;
        Personas = personas;
    }


    public override string ToString()
    {
        return $("Nombre)-(Personas)personas";
    }
}
}