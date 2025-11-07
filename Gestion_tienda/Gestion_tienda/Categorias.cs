using Gestion_tienda.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_tienda
{
    public partial class FrmCategorias : Form
    {
        private Gestion_tiendaEntities _context;
        public FrmCategorias()
        {
            InitializeComponent();
            _context = new Gestion_tiendaEntities();
        }
        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            cargarDatos();
        }
        private void cargarDatos()
        {
            var listaCategorias = _context.Categorias
                .Select(c => new
                {
                    ID = c.CategoriaID,
                    Nombre = c.NombreCategoria
                })
                .ToList();

            dgCategorias.DataSource = listaCategorias;
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            cargarDatos();
        }

        private void bntAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombreCategoria.Text))
            {
                MessageBox.Show("Debe ingresar un nombre de categoría.");
                return;
            }

            Categorias nuevaCategoria = new Categorias()
            {
                NombreCategoria = txtNombreCategoria.Text
            };

            _context.Categorias.Add(nuevaCategoria);
            int rowsAffected = _context.SaveChanges();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Categoría agregada correctamente.");
                txtNombreCategoria.Clear();
                cargarDatos();
                LimpiarCampos();

            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtEliminar.Text))
            {
                MessageBox.Show("Debe ingresar un ID válido para eliminar.");
                return;
            }

            int id = Convert.ToInt32(txtEliminar.Text);
            var categoria = _context.Categorias.FirstOrDefault(c => c.CategoriaID == id);

            if (categoria == null)
            {
                MessageBox.Show("No se encontró la categoría con ese ID.");
                return;
            }

            _context.Categorias.Remove(categoria);
            int rowsAffected = _context.SaveChanges();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Categoría eliminada correctamente.");
                txtEliminar.Clear();
                cargarDatos();
                LimpiarCampos();
            }
    }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCategoriaIDActualizar.Text))
            {
                MessageBox.Show("Debe ingresar un ID válido para actualizar.");
                return;
            }

            if (string.IsNullOrEmpty(txtNombreCategoriaActualizar.Text))
            {
                MessageBox.Show("Debe ingresar un nombre de categoría.");
                return;
            }

            int id = Convert.ToInt32(txtCategoriaIDActualizar.Text);
            var categoria = _context.Categorias.FirstOrDefault(c => c.CategoriaID == id);

            if (categoria == null)
            {
                MessageBox.Show("No se encontró la categoría con ese ID.");
                return;
            }

            categoria.NombreCategoria = txtNombreCategoriaActualizar.Text;

            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Categoría actualizada correctamente.");
                txtCategoriaIDActualizar.Clear();
                txtNombreCategoriaActualizar.Clear();
                cargarDatos();
                LimpiarCampos();
            }
        }

        private void LimpiarCampos()
        {
            txtNombreCategoria.Clear();
            txtEliminar.Clear();
            txtCategoriaIDActualizar.Clear();
            txtNombreCategoriaActualizar.Clear();
        }
    }
    }









