using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programa_Directivo
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        public string post_url = "http://hectormanzo.com/seidud/webservices/resetear.php";
        HttpConections httpconections = new HttpConections();

        private void timer1_Tick(object sender, EventArgs e)
        {
            tssLbl1.Text = DateTime.Now.ToString();  //Cada segundo cambia textBox con la hora y fecha actual
        }

        private void reporteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMenuReporte frm = new frmMenuReporte();  //Se establece objeto del formulario
            this.Hide();  //Este formulario se esconde
            frm.tipoReporte = "Reporte";
            frm.ShowDialog();  //Se muestra segundo formulario sin poder regresar al anterior
            this.Show();  //Se muestra este formulario
        }

        private void informeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMenuReporte frm = new frmMenuReporte();  //Se establece objeto del formulario
            this.Hide();  //Este formulario se esconde
            frm.tipoReporte = "Informe";
            frm.ShowDialog();  //Se muestra segundo formulario sin poder regresar al anterior
            this.Show();  //Se muestra este formulario
        }

        private void cambiarContraseñaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCambiaContra frm = new frmCambiaContra();  //Se establece objeto del formulario
            this.Hide();  //Este formulario se esconde
            frm.ShowDialog();  //Se muestra segundo formulario sin poder regresar al anterior
            this.Show();  //Se muestra este formulario
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDerechos frm = new frmDerechos();  //Se establece objeto del formulario
            this.Hide();  //Este formulario se esconde
            frm.ShowDialog();  //Se muestra segundo formulario sin poder regresar al anterior
            this.Show();  //Se muestra este formulario
        }

        private void resetearRegistrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string POST_DATA = "tabla=registros";
            //sent data to remote server
            string responseString = httpconections.DataRequestToServer(POST_DATA, post_url);//get responce message from remote server
                                                                                            //MessageBox.Show(responseString);
            if (responseString == "1")
                MessageBox.Show("Tabla borrada completamente", "Hecho", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            else
                MessageBox.Show("No se pudo borrar la tabla", "Error al borrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void frmMenuPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("¿Estas seguro de salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult != DialogResult.Yes)  //Si es diferente a si
            {
                e.Cancel = true;  //Se cancela la accion
                this.Show();  //Se muestra el formulario
            }
        }
    }
}
