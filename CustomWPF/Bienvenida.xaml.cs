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
    /// Lógica de interacción para Bienvenida.xaml
    /// </summary>
    public partial class Bienvenida : Window
    {
        private string nombreUsuario;
        public Bienvenida()
        {
            InitializeComponent();
        }
        public Bienvenida(string usuario)
        {
            InitializeComponent();
            nombreUsuario = usuario;
            txtBienvenida.Text = $"Bienvenido, {nombreUsuario}!";
        }
        private void TitleBar_MouseLeftButtonDown(object sender, RoutedEventArgs e)
        {

        }
        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void btnNuevo_Click(object sender, RoutedEventArgs e)
        {
            Añadir ventanaAñadir = new Añadir(nombreUsuario);
            ventanaAñadir.Show();
            this.Hide(); // en vez de this.Close()

        }
        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            Actualizar ventanaActualizar = new Actualizar();

            // Mostrarla
            ventanaActualizar.Show();
        }
        private void btnBorrar_Click(object sender, RoutedEventArgs e)
        {

        }
        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
             Application.Current.Shutdown();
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
    }
}
