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
    /// Lógica de interacción para Actualizar2.xaml
    /// </summary>
    public partial class Actualizar2 : Window
    {

        private Disco discoEditar;


        public Actualizar2()
        {
            InitializeComponent();
        }
        public Actualizar2(Disco disco)
        {
            InitializeComponent();
            discoEditar = disco;

            // Cargar los datos existentes
            txtTitulo.Text = discoEditar.Titulo;
            txtArtista.Text = discoEditar.Artista;
            txtGenero.Text = discoEditar.Genero;
            txtPrecio.Text = discoEditar.Precio.ToString();
            txtAño.Text = discoEditar.Año.ToString();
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
            this.WindowState = WindowState.Minimized;
        }
        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Actualizar los valores del disco
                discoEditar.Titulo = txtTitulo.Text;
                discoEditar.Artista = txtArtista.Text;
                discoEditar.Genero = txtGenero.Text;
                discoEditar.Precio = decimal.Parse(txtPrecio.Text);
                discoEditar.Año = int.Parse(txtAño.Text);

                MessageBox.Show("✅ Disco actualizado correctamente.", "Actualización", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
