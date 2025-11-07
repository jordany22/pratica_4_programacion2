using Gestion_tienda.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_tienda
{
    public partial class FrmProductos : Form
    {
        private Gestion_tiendaEntities _context;
        public FrmProductos()
        {
            InitializeComponent();
            _context = new Gestion_tiendaEntities();
        }
        private void FrmProductos_Load(object sender, EventArgs e)
        {
            cargarCmbCategorias();
            cargarDatos();
            MessageBox.Show($"Categorías encontradas: {_context.Categorias.Count()}");

        }



        public class CategoriaCombo
        {
            public int ID { get; set; }
            public string Nombre { get; set; }
        }



        private void cargarDatos()
        {
            var listaProductos = _context.Productos
                   .Select(p => new {
                       ID = p.ProductoID,
                       Nombre = p.NombreProducto,
                       Descripcion = p.Descripcion,
                       Precio = p.Precio,
                       Stock = p.Stock,
                       Categoria = p.Categorias.NombreCategoria
                   }).ToList();

            dgProductos.DataSource = listaProductos;
        }
        private void cargarCmbCategorias()
        {

            var categorias = _context.Categorias
                .Select(c => new CategoriaCombo
                {
                    ID = c.CategoriaID,
                    Nombre = c.NombreCategoria
                }).ToList();

            categorias.Insert(0, new CategoriaCombo { ID = 0, Nombre = "-- Seleccione una categoría --" });

            cmbCategoria.DataSource = categorias;
            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "ID";
            cmbCategoria.SelectedIndex = 0;

            cmbCategoriaActualizado.DataSource = categorias;
            cmbCategoriaActualizado.DisplayMember = "Nombre";
            cmbCategoriaActualizado.ValueMember = "ID";
            cmbCategoriaActualizado.SelectedIndex = 0;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
               string.IsNullOrWhiteSpace(txtDescripcion.Text) ||
               !int.TryParse(txtStock.Text, out int stock) ||
               !decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("Todos los campos deben estar completos y válidos.");
                return;
            }
            if (cmbCategoria.SelectedValue == null || !int.TryParse(cmbCategoria.SelectedValue.ToString(), out int categoriaID) || categoriaID == 0)
            {
                MessageBox.Show("Debe seleccionar una categoría válida.");
                return;
            }

            Productos producto = new Productos()
            {
                NombreProducto = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                Stock = stock,
                CategoriaID = categoriaID,
                Precio = precio
            };

            _context.Productos.Add(producto);
            int rowsAffected = _context.SaveChanges();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Producto agregado correctamente.");
                cargarDatos();
                LimpiarCampos();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int productoID))
            {
                MessageBox.Show("Debe introducir un ID válido.");
                return;
            }

            var producto = _context.Productos.FirstOrDefault(p => p.ProductoID == productoID);
            if (producto == null)
            {
                MessageBox.Show("El producto no existe.");
                return;
            }

            _context.Productos.Remove(producto);
            int rowsAffected = _context.SaveChanges();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Producto eliminado correctamente.");
                cargarDatos();
                LimpiarCampos();
            }
        }


        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIDActualizar.Text, out int productoID) ||
                string.IsNullOrWhiteSpace(txtNombreActualizado.Text) ||
                string.IsNullOrWhiteSpace(txtDescripcionActualizado.Text) ||
                !int.TryParse(txtStockActualizado.Text, out int stock) ||
                !decimal.TryParse(txtPrecioActualizado.Text, out decimal precio))
            {
                MessageBox.Show("Todos los campos deben estar completos y válidos.");
                return;
            }

            if (cmbCategoriaActualizado.SelectedValue == null || !int.TryParse(cmbCategoriaActualizado.SelectedValue.ToString(), out int categoriaID) || categoriaID == 0)
            {
                MessageBox.Show("Debe seleccionar una categoría válida.");
                return;
            }


            var producto = _context.Productos.FirstOrDefault(p => p.ProductoID == productoID);
            if (producto == null)
            {
                MessageBox.Show("El producto no existe.");
                return;
            }

            producto.NombreProducto = txtNombreActualizado.Text;
            producto.Descripcion = txtDescripcionActualizado.Text;
            producto.Stock = stock;
            producto.CategoriaID = categoriaID;
            producto.Precio = precio;

            int rowsAffected = _context.SaveChanges();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Producto actualizado correctamente.");
                cargarDatos();
                LimpiarCampos();
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            cargarDatos();
        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtStock.Clear();
            txtPrecio.Clear();
            txtID.Clear();

            txtIDActualizar.Clear();
            txtNombreActualizado.Clear();
            txtDescripcionActualizado.Clear();
            txtStockActualizado.Clear();
            txtPrecioActualizado.Clear();

            cmbCategoria.SelectedIndex = 0;
            cmbCategoriaActualizado.SelectedIndex = 0;
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {

            var categorias = _context.Categorias
                .Select(c => new CategoriaCombo
                {
                    ID = c.CategoriaID,
                    Nombre = c.NombreCategoria
                }).ToList();

            categorias.Insert(0, new CategoriaCombo { ID = 0, Nombre = "-- Seleccione una categoría --" });

            cmbCategoria.DataSource = categorias;
            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "ID";
            cmbCategoria.SelectedIndex = 0;

            cmbCategoriaActualizado.DataSource = categorias;
            cmbCategoriaActualizado.DisplayMember = "Nombre";
            cmbCategoriaActualizado.ValueMember = "ID";
            cmbCategoriaActualizado.SelectedIndex = 0;
        }
    }

}



