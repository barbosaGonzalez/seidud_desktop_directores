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
    public partial class frmMenuReporte : Form
    {
        public frmMenuReporte()
        {
            InitializeComponent();
        }

        #region Variables importantes
        public string post_url = "http://hectormanzo.com/seidud/webservices/menureporte.php";
        HttpConections httpconections = new HttpConections();
        public string tipoReporte;
        AutoCompleteStringCollection coll = new AutoCompleteStringCollection();  //Variable para hacer el autocompletador
        #endregion

        private void frmMenuReporte_Load(object sender, EventArgs e)
        {
            this.Text = "Menu " + tipoReporte;
            txtBuscar.AutoCompleteMode = AutoCompleteMode.SuggestAppend;  //Se establece el modo de agregar
            txtBuscar.AutoCompleteSource = AutoCompleteSource.CustomSource;  //Se establece el codigo customizado
            cmbBuscar.Select();  //Se selecciona comboBox buscar
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Hide();  //Este formulario se esconde
            if (tipoReporte == "Reporte")
            {
                frmReporte frm = new frmReporte();  //Se establece objeto del siguiente formulario
                if (cmbBuscar.Text == "FECHA")  //Si se selecciona fecha
                {
                    frm.fechaDesde = DTPicker1.Text;  //Se manda lo que tenga el DTPicker1
                    frm.fechaHasta = DTPicker2.Text;  //Se manda lo que tenga el DTPicker2
                }
                else  //Si es cualquier otro
                    frm.queBuscar = txtBuscar.Text;  //Se manda a que buscar
                if (cmbBuscar.Text == "FENOMENO")
                    frm.dondeBuscar = "Tipo_fenomeno";
                else if (cmbBuscar.Text == "CENTRO DE SALUD")
                    frm.dondeBuscar = "Localidad";
                else
                    frm.dondeBuscar = cmbBuscar.Text;  //Se manda donde buscar
                frm.ShowDialog();  //Se muestra segundo formulario sin poder regresar al anterior

            }
            else if (tipoReporte == "Informe")
            {
                frmInforme frm = new frmInforme();
                if (cmbBuscar.Text == "FECHA")  //Si se selecciona fecha
                {
                    frm.fechaDesde = DTPicker1.Text;  //Se manda lo que tenga el DTPicker1
                    frm.fechaHasta = DTPicker2.Text;  //Se manda lo que tenga el DTPicker2
                }
                else  //Si es cualquier otro
                    frm.queBuscar = txtBuscar.Text;  //Se manda a que buscar
                if (cmbBuscar.Text == "FENOMENO")
                    frm.dondeBuscar = "Tipo_fenomeno";
                else if (cmbBuscar.Text == "CENTRO DE SALUD")
                    frm.dondeBuscar = "Localidad";
                else
                    frm.dondeBuscar = cmbBuscar.Text;  //Se manda donde buscar
                frm.ShowDialog();  //Se muestra segundo formulario sin poder regresar al anterior
            }
            this.Close();  //Se cierra este formulario
        }

        private void cmbBuscar_TextChanged(object sender, EventArgs e)
        {
            if (cmbBuscar.Text == "FECHA")  //Si se selecciona fecha
            {
                txtBuscar.Clear();  //Se borra lo que tenga textBox buscar
                txtBuscar.Text = "-------------------";
                txtBuscar.Enabled = false;  //Se deshabilita textBox buscar
                DTPicker1.Enabled = true;  //Se habilita DTpicker1
                DTPicker2.Enabled = true;  //Se habilita DTpicker2
            }
            else if (cmbBuscar.Text == "CENTRO DE SALUD")  //Si se selecciona localidad
            {
                DTPicker1.Enabled = false;  //Se deshabilita DTpicker1
                DTPicker2.Enabled = false;  //Se deshabilita DTpicker2
                txtBuscar.Enabled = true;  //Se habilita textBox buscar
                txtBuscar.Clear();  //Se borra lo que tenga textBox buscar
                autoLlenar("Localidad");  //Se llama el metodo autoLlenar mandando un parametro
                txtBuscar.Select();  //Se selecciona textBox buscar
            }
            else if (cmbBuscar.Text == "MUNICIPIO")  //Si se selecciona municipio
            {
                DTPicker1.Enabled = false;  //Se deshabilita DTpicker1
                DTPicker2.Enabled = false;  //Se deshabilita DTpicker2
                txtBuscar.Enabled = true;  //Se habilita textBox buscar
                txtBuscar.Clear();  //Se borra lo que tenga textBox buscar
                autoLlenar("Municipio");  //Se llama el metodo autoLlenar mandando un parametro
                txtBuscar.Select();  //Se selecciona textBox buscar
            }
            else if (cmbBuscar.Text == "FENOMENO")  //Si se selecciona fenomeno
            {
                DTPicker1.Enabled = false;  //Se deshabilita DTpicker1
                DTPicker2.Enabled = false;  //Se deshabilita DTpicker2
                txtBuscar.Enabled = true;  //Se habilita textBox buscar
                txtBuscar.Clear();  //Se borra lo que tenga textBox buscar
                autoLlenar("Tipo_fenomeno");  //Se llama el metodo autoLlenar mandando un parametro
                txtBuscar.Select();  //Se selecciona textBox buscar
            }
            else if (cmbBuscar.Text == "JURISDICCION")  //Si se selecciona fenomeno
            {
                txtBuscar.Select();  //Se selecciona textBox buscar
            }
        }

        private void autoLlenar(string donde)
        {
            string POST_DATA = "donde=" + donde;
            //sent data to remote server
            string responseString = httpconections.DataRequestToServer(POST_DATA, post_url);//get responce message from remote server
            Char delimiter = ',';
            String[] substrings = responseString.Split(delimiter);
            foreach (var substring in substrings)
                coll.Add(substring);
            txtBuscar.AutoCompleteCustomSource = coll; //Se pasa al textbox la variable autocompletada
        }
    }
}
