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
using System.Windows.Shapes;

namespace CustomWPF
{
    /// <summary>
    /// Lógica de interacción para Registro.xaml
    /// </summary>
    public partial class Registro : Window
    {
        public Registro()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, RoutedEventArgs e)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese su nombre.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Por favor, ingrese un nombre de usuario.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Por favor, ingrese su email.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }

            // 🔸 Validar que el email termine en "@gmail.com"
            if (!txtEmail.Text.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Tienes que poner un correo.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContrasena.Password))
            {
                MessageBox.Show("Por favor, ingrese una contraseña.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtContrasena.Focus();
                return;
            }

            // Verificar si aceptó los términos
            if (chkTerminos.IsChecked == false)
            {
                MessageBox.Show("Debe aceptar los términos y condiciones para continuar.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Verificar si el usuario ya existe
            if (UsuariosData.ListaUsuarios.Any(u => u.UsuarioNombre == txtUsuario.Text))
            {
                MessageBox.Show("El nombre de usuario ya existe. Elija otro.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Crear nuevo usuario
            Usuario nuevoUsuario = new Usuario
            {
                Nombre = txtNombre.Text,
                UsuarioNombre = txtUsuario.Text,
                Email = txtEmail.Text,
                Contrasena = txtContrasena.Password
            };

            // Guardar usuario en la lista
            UsuariosData.ListaUsuarios.Add(nuevoUsuario);

            MessageBox.Show("Cuenta creada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

            // Volver al login
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }


        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, RoutedEventArgs e)
        {

        }

        private void chkTerminos_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void btnVolverLogin_Click(object sender, RoutedEventArgs e)
        {
            // Crear una nueva instancia del login (MainWindow)
            MainWindow loginWindow = new MainWindow();

            // Mostrar la ventana de login
            loginWindow.Show();

            // Cerrar la ventana actual (Bienvenida)
            this.Close();
        }


        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtNombre.Text = "";
            txtUsuario.Text = "";
            txtEmail.Text = "";
            txtContrasena.Password = "";
            chkTerminos.IsChecked = false;
        }
        private void txtUsername_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
