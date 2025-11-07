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
    /// Lógica de interacción para Actualizar.xaml
    /// </summary>
    public partial class Actualizar : Window
    {
        public Actualizar()
        {
            InitializeComponent();
        }
        private void btnBorrar_Click(object sender, RoutedEventArgs e)
        {
            // Verificar si hay un elemento seleccionado
            if (lvDiscos.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecciona un disco para borrar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Obtener el disco seleccionado
            Disco discoSeleccionado = (Disco)lvDiscos.SelectedItem;

            // Confirmar antes de eliminar
            var resultado = MessageBox.Show($"¿Seguro que deseas eliminar '{discoSeleccionado.Titulo}' de {discoSeleccionado.Artista}?",
                                            "Confirmar eliminación",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                // Eliminarlo de la lista estática
                Disco.ListaDiscos.Remove(discoSeleccionado);

                // Actualizar la vista del ListView
                lvDiscos.Items.Refresh();

                MessageBox.Show("Disco eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            // Obtener el disco seleccionado
            Disco discoSeleccionado = (Disco)lvDiscos.SelectedItem;

            if (discoSeleccionado == null)
            {
                MessageBox.Show("Selecciona un disco para actualizar.", "Atención", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Abrir ventana de edición (Actualizar2)
            Actualizar2 ventanaEditar = new Actualizar2(discoSeleccionado);
            ventanaEditar.ShowDialog();

            // Refrescar la lista después de editar
            lvDiscos.ItemsSource = null;
            lvDiscos.ItemsSource = Disco.ListaDiscos;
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
    }
}
