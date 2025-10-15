using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Base_de_Datos
{
    public partial class OpcionesForm : Form
    {
        public OpcionesForm()
        {
            InitializeComponent();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void OpcionesForm_Load(object sender, EventArgs e)
        {

        }

        private void IngresarButton_Click(object sender, EventArgs e)
        {
            IngresarForm ingresarForm = new IngresarForm();
            ingresarForm.Show();
            this.Hide();

        }

        private void buttonEliminarRegistro_Click(object sender, EventArgs e)
        {
            EliminarForm eliminarForm = new EliminarForm();
            eliminarForm.Show();
            this.Hide();
        }

        private void butonActualizar_Click(object sender, EventArgs e)
        {
            ActualizarForm actualizarForm = new ActualizarForm();
            actualizarForm.Show();
            this.Hide();
        }

        private void BuscarButton_Click(object sender, EventArgs e)
        {
            BuscarForm buscarForm = new BuscarForm();
            buscarForm.Show();
            this.Hide();
        }
    }
}
