using Gestion_tienda.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_tienda
{
    public partial class FrmProveedores : Form
    {
        private Gestion_tiendaEntities _context;
        public FrmProveedores()
        {
            InitializeComponent();
            _context = new Gestion_tiendaEntities();
        }

        private void FrmProveedores_Load(object sender, EventArgs e)
        {
            cargarDatos();
        }
        private void cargarDatos()
        {
            var listaProveedores = _context.Proveedores
                .Select(p => new
                {
                    ID = p.ProveedorID,
                    Nombre = p.NombreProveedor,
                    Telefono = p.Telefono,
                    Correo = p.CorreoElectronico
                }).ToList();

            dgProveedores.DataSource = listaProveedores;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreProveedor.Text))
            {
                MessageBox.Show("El nombre del proveedor está vacío o incorrecto.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("El teléfono está vacío o incorrecto.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCorreoElectronico.Text))
            {
                MessageBox.Show("El correo electrónico está vacío o incorrecto.");
                return;
            }
            Proveedores proveedor = new Proveedores()
            {
                NombreProveedor = txtNombreProveedor.Text,
                Telefono = txtTelefono.Text,
                CorreoElectronico = txtCorreoElectronico.Text
            };

            _context.Proveedores.Add(proveedor);
            int rowsAffected = _context.SaveChanges();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Proveedor agregado correctamente.");
                cargarDatos();
                LimpiarCampos();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEliminar.Text))
            {
                MessageBox.Show("Debe introducir un ID válido.");
                return;
            }

            int proveedorID = Convert.ToInt32(txtEliminar.Text);
            var proveedor = _context.Proveedores.FirstOrDefault(p => p.ProveedorID == proveedorID);

            if (proveedor == null)
            {
                MessageBox.Show("El proveedor no existe.");
                return;
            }

            _context.Proveedores.Remove(proveedor);
            int rowsAffected = _context.SaveChanges();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Proveedor eliminado correctamente.");
                cargarDatos();
                LimpiarCampos();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textProveedorIDActualizar.Text))
            {
                MessageBox.Show("Debe introducir un ID válido.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProveedorActualizar.Text) ||
                string.IsNullOrWhiteSpace(txtTelefonoActualizar.Text) ||
                string.IsNullOrWhiteSpace(txtCorreoElectronicoActualizar.Text))
            {
                MessageBox.Show("Todos los campos deben estar completos.");
                return;
            }
            int proveedorID = Convert.ToInt32(textProveedorIDActualizar.Text);
            var proveedor = _context.Proveedores.FirstOrDefault(p => p.ProveedorID == proveedorID);

            if (proveedor == null)
            {
                MessageBox.Show("El proveedor no existe.");
                return;
            }

            proveedor.NombreProveedor = txtProveedorActualizar.Text;
            proveedor.Telefono = txtTelefonoActualizar.Text;
            proveedor.CorreoElectronico = txtCorreoElectronicoActualizar.Text;

            int rowsAffected = _context.SaveChanges();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Proveedor actualizado correctamente.");
                cargarDatos();
                LimpiarCampos();
            }
        }
        private void LimpiarCampos()
        {
            txtNombreProveedor.Clear();
            txtTelefono.Clear();
            txtCorreoElectronico.Clear();
            txtEliminar.Clear();
            textProveedorIDActualizar.Clear();
            txtProveedorActualizar.Clear();
            txtTelefonoActualizar.Clear();
            txtCorreoElectronicoActualizar.Clear();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            cargarDatos();
        }
    }
}
