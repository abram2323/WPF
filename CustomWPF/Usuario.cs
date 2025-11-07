using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomWPF
{
    public class Usuario
    {
        public string Nombre { get; set; }
        public string UsuarioNombre { get; set; }
        public string Email { get; set; }
        public string Contrasena { get; set; }
    }

    public static class UsuariosData
    {
        public static List<Usuario> ListaUsuarios = new List<Usuario>();
    }
}
