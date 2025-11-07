using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomWPF
{
    public class Disco
    {
        // 🟣 Propiedades del disco
        public string Titulo { get; set; }
        public string Artista { get; set; }
        public string Genero { get; set; }
        public decimal Precio { get; set; }
        public int Año { get; set; }

        // 🟣 Lista estática con todos los discos
        public static List<Disco> ListaDiscos = new List<Disco>();

        // 🟣 Método auxiliar para mostrar en controles como ListBox
        public override string ToString()
        {
            return $"{Titulo} - {Artista} ({Año})";
        }
    }
}