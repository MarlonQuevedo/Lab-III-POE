using System;
using System.Linq;
using System.Windows.Forms;
using RepoDb;

namespace InventarioApp
{
    public partial class frmRegistrarProductoCmd : Form
    {
        private readonly int _productoId;
        private Producto _producto;

        public frmRegistrarProductoCmd(int productoId)
        {
            InitializeComponent();
            _productoId = productoId;
        }

        private void frmRegistrarProductoCmd_Load(object sender, EventArgs e)
        {
            CargarProducto();
            ConfigurarEventosKeyPress();
        }

        private void CargarProducto()
        {
            using (var conn = DbHelper.GetOpenConnection())
            {
                // Query may return an enumerable; take the first matching product by id
                _producto = conn.Query<Producto>(_productoId).FirstOrDefault();
            }

            if (_producto == null)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }

            txtNombre.Text = _producto.Nombre;
            txtCodigo.Text = _producto.Codigo;
            txtCategoria.Text = _producto.Categoria;
            txtPrecioUnitario.Text = _producto.PrecioUnitario.ToString();
            txtCantidad.Text = _producto.Cantidad.ToString();
            txtStockMinimo.Text = _producto.StockMinimo.ToString();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarEntradaProducto()) return;

            _producto.Nombre = txtNombre.Text.Trim();
            _producto.Codigo = txtCodigo.Text.Trim();
            _producto.Categoria = txtCategoria.Text.Trim();
            _producto.PrecioUnitario = decimal.Parse(txtPrecioUnitario.Text.Trim());
            _producto.Cantidad = int.Parse(txtCantidad.Text.Trim());
            _producto.StockMinimo = int.Parse(txtStockMinimo.Text.Trim());

            using (var conn = DbHelper.GetOpenConnection())
            {
                conn.Update(_producto);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool ValidarEntradaProducto()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtCategoria.Text) ||
                string.IsNullOrWhiteSpace(txtPrecioUnitario.Text) ||
                string.IsNullOrWhiteSpace(txtCantidad.Text) ||
                string.IsNullOrWhiteSpace(txtStockMinimo.Text))
                return false;

            if (!decimal.TryParse(txtPrecioUnitario.Text.Trim(), out _) ||
                !int.TryParse(txtCantidad.Text.Trim(), out _) ||
                !int.TryParse(txtStockMinimo.Text.Trim(), out _))
                return false;

            return true;
        }

        private void ConfigurarEventosKeyPress()
        {
            txtCantidad.KeyPress += TxtEntero_KeyPress;
            txtStockMinimo.KeyPress += TxtEntero_KeyPress;
            txtPrecioUnitario.KeyPress += TxtDecimal_KeyPress;
        }

        private void TxtEntero_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void TxtDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') e.Handled = true;
            if (e.KeyChar == '.' && txt.Text.Contains(".")) e.Handled = true;
        }
    }
}