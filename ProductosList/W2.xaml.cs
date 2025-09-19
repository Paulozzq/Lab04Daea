using ProductosList.Repositoies;
using ProductosList.Services;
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

namespace ProductosList
{
    /// <summary>
    /// Lógica de interacción para W2.xaml
    /// </summary>
    public partial class W2 : Window
    {
        private readonly ProveedorService _proveedorService;

        public W2()
        {
            InitializeComponent();

            IProveedorRepository repo = new ProveedorRepository();
            _proveedorService = new ProveedorService(repo);
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            string ciudad = txtCiudad.Text.Trim();
            string nombreContacto = txtNombreContacto.Text.Trim();

            IEnumerable<Entities.Proveedor> proveedores =
                _proveedorService.GetProveedoresByNombreContactoAndCiudad(nombreContacto, ciudad);

            dgProveedores.ItemsSource = proveedores;
        }

        private void BtnRegresar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}
