using Modelos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista.Formularios
{
    public partial class frmMantenimientoZapatos : Form
    {
        public frmMantenimientoZapatos()
        {
            InitializeComponent();
        }

        private void frmMantenimientoZapatos_Load(object sender, EventArgs e)
        {
            cargarEspecialidad();
            cargarZapatos();
        }
        private void cargarZapatos()
        {
            dgvAlmacen.DataSource = null;
            dgvAlmacen.DataSource = Zapato.cargarZapatos();
            //cargar datos en el otro datagrid
            dgvEdit.DataSource = null;
            dgvEdit.DataSource = Zapato.cargarZapatos();
        }

        //Crearemos el metodo cargarEspecialidad o categoria
        private void cargarEspecialidad()
        {
            cbCategoria.DataSource = null;
            cbCategoria.DataSource = Categorias.cargarCategoria();
            cbCategoria.DisplayMember = "Nombre";
            cbCategoria.ValueMember = "Id";
            cbCategoria.SelectedIndex = -1;

            //-Tambien para el mismo pero para el form de actualizar
            cbActualizar.DataSource = null;
            cbActualizar.DataSource = Categorias.cargarCategoria();
            cbActualizar.DisplayMember = "Nombre";
            cbActualizar.ValueMember = "Id";
            cbActualizar.SelectedIndex = -1;

        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                Zapato zap = new Zapato();
                zap.Nombre=txtNombreZapato.Text;
                zap.Precio= double.Parse(txtPrecio.Text);
                zap.FechaCreacion = dtpFecha.Value;
                zap.IdCategoria = Convert.ToInt32(cbCategoria.SelectedValue);
                zap.ImagenURL = "";
                zap.insertarZapatos();
                cargarZapatos();
                MessageBox.Show("Excelente datos registrados", "Datos correctos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error"+ex,"Error de informacion", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Zapato zapatoEliminar = new Zapato();
            int id = int.Parse(dgvAlmacen.CurrentRow.Cells[0].Value.ToString());
            string registroAEliminar = dgvAlmacen.CurrentRow.Cells[1].Value.ToString();
            DialogResult respuesta = MessageBox.Show("Quieres eliminar este registro?\n" + registroAEliminar, "Advertencia eliminmaras un registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta==DialogResult.Yes)
            {
                if (zapatoEliminar.eliminarZapato(id)==true)
                {
                    MessageBox.Show("Registro eliminado\n" + registroAEliminar, "Eliminando", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarZapatos();
                    
                }
            }
            else
            {

            }
        }

        private void dgvEdit_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtZapatoActualizar.Text = dgvEdit.CurrentRow.Cells[1].Value.ToString();
            txtPrecioActualizar.Text = dgvEdit.CurrentRow.Cells[2].Value.ToString();
            //cbActualizar.SelectedValue = dgvEdit.CurrentRow.Cells[3].Value.ToString(); 
        }

        private void dgvEdit_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            txtZapatoActualizar.Text = dgvEdit.CurrentRow.Cells[1].Value.ToString();
            txtPrecioActualizar.Text = dgvEdit.CurrentRow.Cells[2].Value.ToString();
            cbActualizar.SelectedValue = dgvEdit.CurrentRow.Cells[3].Value.ToString();
        }
    }
}
