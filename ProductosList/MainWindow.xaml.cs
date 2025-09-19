using ProductosList.Repositoies;
using ProductosList.Services;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ProductosList
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ProductoService _productoService;
        public MainWindow()
        {
            InitializeComponent();

            IProductoRepository repo = new ProductoRepository();
            _productoService = new ProductoService(repo);

            CargarProductos();
        }

        private void CargarProductos()
        {
            IEnumerable<Entities.Producto> productos = _productoService.GetAllProductos();
            dgProductos.ItemsSource = productos;
        }

        private void BtnIrAW2_Click(object sender, RoutedEventArgs e)
        {
            W2 ventana2 = new W2();

            ventana2.Show();

            this.Close();
            
        }
    }
}