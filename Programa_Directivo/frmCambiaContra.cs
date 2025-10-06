using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient; //directiva
using InputKey;

namespace Programa_Directivo
{
    public partial class frmCambiaContra : Form
    {
        public frmCambiaContra()
        {
            InitializeComponent();
        }

        #region Variables importantes
        public string post_url = "http://hectormanzo.com/seidud/webservices/contra.php";
        HttpConections httpconections = new HttpConections();
        AutoCompleteStringCollection coll = new AutoCompleteStringCollection();  //Variable para hacer el autocompletador
        #endregion

        private void frmCambiaContra_Load(object sender, EventArgs e)
        {
            txtUsuario.Select();  //Se selecciona textbox usuario
            txtUsuario.AutoCompleteMode = AutoCompleteMode.SuggestAppend;  //Se establece el modo de agregar
            txtUsuario.AutoCompleteSource = AutoCompleteSource.CustomSource;  //Se establece el codigo customizado
            string POST_DATA = "opcion=1&username=no&password=no";
            //sent data to remote server
            string responseString = httpconections.DataRequestToServer(POST_DATA, post_url);//get responce message from remote server
            Char delimiter = ',';
            String[] substrings = responseString.Split(delimiter);
            foreach (var substring in substrings)
                coll.Add(substring);
            txtUsuario.AutoCompleteCustomSource = coll; //Se pasa al textbox la variable autocompletada
            generarCpatcha();
            //MessageBox.Show((lblCaptcha.Text + label7.Text + label3.Text + label4.Text + label5.Text + label6.Text));
        }

        private void generarCpatcha()
        {
            StringBuilder captcha = new StringBuilder();
            Random random = new Random();
            string combination = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            for (int i = 0; i < 6; i++)
                captcha.Append(combination[random.Next(combination.Length)]);
            lblCaptcha.Text = captcha[0].ToString();
            label7.Text = captcha[1].ToString();
            label3.Text = captcha[2].ToString();
            label4.Text = captcha[3].ToString();
            label5.Text = captcha[4].ToString();
            label6.Text = captcha[5].ToString();
        }

        private void btnVisualizar_Click(object sender, EventArgs e)
        {
            string POST_DATA = "opcion=2&username=" + txtUsuario.Text + "&password=no";
            //sent data to remote server
            string responseString = httpconections.DataRequestToServer(POST_DATA, post_url);//get responce message from remote server
            txtContra.Text = responseString;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            string captcha = InputDialog.mostrar("Ingresa el captcha");
            if ((lblCaptcha.Text + label7.Text + label3.Text + label4.Text + label5.Text + label6.Text) == captcha)
            {
                string POST_DATA = "opcion=3&username=" + txtUsuario.Text + "&password=" + txtContra.Text;
                //sent data to remote server
                string responseString = httpconections.DataRequestToServer(POST_DATA, post_url);//get responce message from remote server
                if (responseString == "1")    //Llama al metodo que ejecuta acciones en la base de datos
                {
                    MessageBox.Show("Se realizo correctamente la actualizacion", "Hecho", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtUsuario.Clear();  //Se borra textbox usuario
                    txtContra.Clear();  //Se borra textbox contraseña
                    txtUsuario.Select();  //Se selecciona textbox usuario
                    generarCpatcha();
                }
            }
            else
                MessageBox.Show("Captcha incorrecta", "Captcha", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void btnCaptcha_Click(object sender, EventArgs e)
        {
            generarCpatcha();  //Llama al metodo generar captcha
        }
    }
}
