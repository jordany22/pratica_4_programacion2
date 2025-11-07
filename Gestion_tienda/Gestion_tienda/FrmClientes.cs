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
    public partial class FrmClientes : Form
    {
        private Gestion_tiendaEntities _context;
        public FrmClientes()
        {
            InitializeComponent();
            _context = new Gestion_tiendaEntities();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            cargarDatos();
        }
        private void cargarDatos()
        {
            var listaClientes = _context.Clientes
                .Select(c => new
                {
                    ID = c.ClienteID,
                    Nombre = c.NombreCompleto,
                    Telefono = c.Telefono,
                    Correo = c.CorreoElectronico,
                    Direccion = c.Direccion
                }).ToList();

            dgClientes.DataSource = listaClientes;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text))
            {
                MessageBox.Show("El nombre está vacío o incorrecto.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("El teléfono está vacío o incorrecto.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCorreoEletronico.Text))
            {
                MessageBox.Show("El correo electrónico está vacío o incorrecto.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                MessageBox.Show("La dirección está vacía o incorrecta.");
                return;
            }

            Clientes cliente = new Clientes()
            {
                NombreCompleto = txtNombreCompleto.Text,
                Telefono = txtTelefono.Text,
                CorreoElectronico = txtCorreoEletronico.Text,
                Direccion = txtDireccion.Text
            };

            _context.Clientes.Add(cliente);
            int rowsAffected = _context.SaveChanges();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Cliente agregado correctamente.");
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

            int clienteID = Convert.ToInt32(txtEliminar.Text);
            var cliente = _context.Clientes.FirstOrDefault(c => c.ClienteID == clienteID);

            if (cliente == null)
            {
                MessageBox.Show("El cliente no existe.");
                return;
            }

            _context.Clientes.Remove(cliente);
            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Cliente eliminado correctamente.");
                cargarDatos();
                LimpiarCampos();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textIDActualizar.Text))
            {
                MessageBox.Show("Debe introducir un ID válido.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombreCompletoActualizar.Text) ||
                string.IsNullOrWhiteSpace(txtTelefonoActualizar.Text) ||
                string.IsNullOrWhiteSpace(txtCorreoelectronicoActualizar.Text) ||
                string.IsNullOrWhiteSpace(txtDireccionActualizar.Text))
            {
                MessageBox.Show("Todos los campos deben estar completos.");
                return;
            }

            int clienteID = Convert.ToInt32(textIDActualizar.Text);
            var cliente = _context.Clientes.FirstOrDefault(c => c.ClienteID == clienteID);
            if (cliente == null)
            {
                MessageBox.Show("El cliente no existe.");
                return;
            }

            cliente.NombreCompleto = txtNombreCompletoActualizar.Text;
            cliente.Telefono = txtTelefonoActualizar.Text;
            cliente.CorreoElectronico = txtCorreoelectronicoActualizar.Text;
            cliente.Direccion = txtDireccionActualizar.Text;

            int rowsAffected = _context.SaveChanges();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Cliente actualizado correctamente.");
                cargarDatos();
                LimpiarCampos();
            }
        }
        private void LimpiarCampos()
        {
            txtNombreCompleto.Clear();
            txtTelefono.Clear();
            txtCorreoEletronico.Clear();
            txtDireccion.Clear();
            txtEliminar.Clear();
            textIDActualizar.Clear();
            txtNombreCompletoActualizar.Clear();
            txtTelefonoActualizar.Clear();
            txtCorreoelectronicoActualizar.Clear();
            txtDireccionActualizar.Clear();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            cargarDatos();
        }
    }
    }

