using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RepoDb;

namespace InventarioApp
{
    public partial class frmRegistrarProducto : Form
    {
        public frmRegistrarProducto()
        {
            InitializeComponent();
        }

        private void frmRegistrarProducto_Load(object sender, EventArgs e)
        {
            LimpiarControles();
            CargarProductosEnGrid();
            ConfigurarEventosKeyPress();
            ConfigurarPlaceholders();
        }

        private void LimpiarControles()
        {
            txtNombre.Text = "";
            txtCodigo.Text = "";
            txtCategoria.Text = "";
            txtPrecioUnitario.Text = "";
            txtCantidad.Text = "";
            txtStockMinimo.Text = "";

            ConfigurarPlaceholders();
        }

        private void CargarProductosEnGrid()
        {
            using (var conn = DbHelper.GetOpenConnection())
            {
                var productos = conn.ExecuteQuery<Producto>("sp_ListarProductos").ToList();
                dgvRegistro.DataSource = productos;
            }

            AplicarColorFilas();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarEntradaProducto())
                return;

            string nombre = ObtenerTextoReal(txtNombre);
            string codigo = ObtenerTextoReal(txtCodigo);
            string categoria = ObtenerTextoReal(txtCategoria);
            decimal precio = decimal.Parse(ObtenerTextoReal(txtPrecioUnitario));
            int cantidad = int.Parse(ObtenerTextoReal(txtCantidad));
            int stockMinimo = int.Parse(ObtenerTextoReal(txtStockMinimo));

            try
            {
                using (var conn = DbHelper.GetOpenConnection())
                using (var cmd = new SqlCommand(@"
                    INSERT INTO Productos
                        (Nombre, Codigo, Categoria, PrecioUnitario, Cantidad, StockMinimo, EstaActivo)
                    VALUES
                        (@Nombre, @Codigo, @Categoria, @PrecioUnitario, @Cantidad, @StockMinimo, 1);", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Codigo", codigo);
                    cmd.Parameters.AddWithValue("@Categoria", categoria);
                    cmd.Parameters.AddWithValue("@PrecioUnitario", precio);
                    cmd.Parameters.AddWithValue("@Cantidad", cantidad);
                    cmd.Parameters.AddWithValue("@StockMinimo", stockMinimo);

                    cmd.ExecuteNonQuery();
                }

                LimpiarControles();
                CargarProductosEnGrid();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al insertar el producto:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarEntradaProducto()
        {
            string nombre = ObtenerTextoReal(txtNombre);
            string codigo = ObtenerTextoReal(txtCodigo);
            string categoria = ObtenerTextoReal(txtCategoria);
            string precio = ObtenerTextoReal(txtPrecioUnitario);
            string cantidad = ObtenerTextoReal(txtCantidad);
            string stockMinimo = ObtenerTextoReal(txtStockMinimo);

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(codigo) ||
                string.IsNullOrWhiteSpace(categoria) ||
                string.IsNullOrWhiteSpace(precio) ||
                string.IsNullOrWhiteSpace(cantidad) ||
                string.IsNullOrWhiteSpace(stockMinimo))
            {
                MessageBox.Show("Complete todos los campos.");
                return false;
            }

            if (!decimal.TryParse(precio, out _) ||
                !int.TryParse(cantidad, out _) ||
                !int.TryParse(stockMinimo, out _))
            {
                MessageBox.Show("Revise los valores numéricos (precio, cantidad y stock mínimo).");
                return false;
            }

            return true;
        }

        private void dgvRegistro_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dgvRegistro.Rows[e.RowIndex];

            if (fila.DataBoundItem is Producto producto)
            {
                using (var frm = new frmRegistrarProductoCmd(producto.Id))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        CargarProductosEnGrid();
                    }
                }
            }
        }

        private void AplicarColorFilas()
        {
            foreach (DataGridViewRow fila in dgvRegistro.Rows)
            {
                if (fila.DataBoundItem is Producto p)
                {
                    if (p.Cantidad < p.StockMinimo)
                        fila.DefaultCellStyle.BackColor = Color.LightCoral;
                    else
                        fila.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

        private void ConfigurarEventosKeyPress()
        {
            txtCantidad.KeyPress += TxtSoloEnteros;
            txtStockMinimo.KeyPress += TxtSoloEnteros;
            txtPrecioUnitario.KeyPress += TxtDecimales;
        }

        private void TxtSoloEnteros(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void TxtDecimales(object sender, KeyPressEventArgs e)
        {
            var txt = sender as TextBox;

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (e.KeyChar == '.' && txt.Text.Contains("."))
                e.Handled = true;
        }

        // =====================================================
        // ================ PLACEHOLDERS SIMPLES ===============
        // =====================================================

        private void ConfigurarPlaceholders()
        {
            ConfigurarPlaceholder(txtNombre, "Nombre del producto");
            ConfigurarPlaceholder(txtCodigo, "Código");
            ConfigurarPlaceholder(txtCategoria, "Categoría");
            ConfigurarPlaceholder(txtPrecioUnitario, "Precio unitario");
            ConfigurarPlaceholder(txtCantidad, "Cantidad");
            ConfigurarPlaceholder(txtStockMinimo, "Stock mínimo");
        }

        private void ConfigurarPlaceholder(TextBox txt, string placeholder)
        {
            txt.Tag = placeholder;

            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Text = placeholder;
                txt.ForeColor = Color.Gray;
            }

            txt.Enter -= QuitarPlaceholder;
            txt.Leave -= PonerPlaceholder;

            txt.Enter += QuitarPlaceholder;
            txt.Leave += PonerPlaceholder;
        }

        private void QuitarPlaceholder(object sender, EventArgs e)
        {
            var txt = sender as TextBox;
            string placeholder = txt.Tag.ToString();

            if (txt.Text == placeholder && txt.ForeColor == Color.Gray)
            {
                txt.Text = "";
                txt.ForeColor = Color.Black;
            }
        }

        private void PonerPlaceholder(object sender, EventArgs e)
        {
            var txt = sender as TextBox;
            string placeholder = txt.Tag.ToString();

            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Text = placeholder;
                txt.ForeColor = Color.Gray;
            }
        }

        private string ObtenerTextoReal(TextBox txt)
        {
            string placeholder = txt.Tag?.ToString() ?? "";

            if (txt.ForeColor == Color.Gray && txt.Text == placeholder)
                return "";

            return txt.Text.Trim();
        }
    }
}
