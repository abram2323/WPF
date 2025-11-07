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
    /// Lógica de interacción para Añadir.xaml
    /// </summary>
    public partial class Añadir : Window
    {
        private string usuarioActual;
        public Añadir(string usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
        }
        public Añadir()
        {
            InitializeComponent();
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
            this.Close();
        }
        private void btnCrear_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Disco nuevoDisco = new Disco
                {
                    Titulo = txtTitulo.Text,
                    Artista = txtArtista.Text,
                    Genero = txtGenero.Text,
                    Precio = decimal.Parse(txtPrecio.Text),
                    Año = int.Parse(txtAño.Text)
                };

                Disco.ListaDiscos.Add(nuevoDisco);

                MessageBox.Show("🎶 Disco añadido correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                // ⬇️ Reenviamos el nombre de usuario
                Bienvenida ventanaBienvenida = new Bienvenida(usuarioActual);
                ventanaBienvenida.Show();

                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("⚠️ Verifica que los campos 'Precio' y 'Año' sean numéricos.", "Error de formato", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear el disco: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtTitulo.Text = "";
            txtArtista.Text = "";
            txtGenero.Text = "";
            txtPrecio.Text = "";
            txtAño.Text = "";
        }
    }
}
