using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CustomWPF
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contrasena = txtContrasena.Password;

            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(usuario))
            {
                MessageBox.Show("Por favor, ingrese un usuario.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Por favor, ingrese una contraseña.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Buscar usuario en la lista
            var user = UsuariosData.ListaUsuarios.FirstOrDefault(u => u.UsuarioNombre == usuario && u.Contrasena == contrasena);

            if (user == null)
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Login exitoso
            MessageBox.Show($"Bienvenido, {user.Nombre}!", "Login Exitoso", MessageBoxButton.OK, MessageBoxImage.Information);

            // Aquí podrías abrir tu página principal
            Bienvenida ventanaPrincipal = new Bienvenida(user.Nombre);
            ventanaPrincipal.Show();
            this.Close();


        }

        private void btnRegistrarse_Click(object sender, RoutedEventArgs e)
        {
            // Crear una instancia de la ventana Registro
            Registro ventanaRegistro = new Registro();

            // Mostrar la ventana de registro
            ventanaRegistro.Show();

            // (Opcional) Cerrar la ventana actual para que no queden dos abiertas
            this.Close();
        }


        // Manejadores de eventos para los botones de ventana
        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void chkTerminos_Checked(object sender, RoutedEventArgs e)
        {

        }
    }
}
