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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        #region Variables importantes
        bool Encontrado = true; //Variable para saber si se encontro el usuario
        //this is for where you want to pass your date URL
        public string post_url = "http://hectormanzo.com/seidud/webservices/login.php";
        HttpConections httpconections = new HttpConections();
        #endregion

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))  //Si la tecla presionada es enter
                buscarDirectivos();  //Llama el metodo buscar directivos
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            buscarDirectivos();  //Llama el metodo buscar directivos
        }

        public void buscarDirectivos()
        {
            try
            {
                string POST_DATA = "username=" + txtUser.Text + "&password=" + txtPassword.Text + "&nivel=1";
                //sent data to remote server
                string responseString = httpconections.DataRequestToServer(POST_DATA, post_url);//get responce message from remote server
                //MessageBox.Show(responseString);
                if (responseString == "1")
                {
                    frmMenuPrincipal frm = new frmMenuPrincipal();  //Se establece objeto del tipo formulario
                    this.Hide();  //Este se esconde
                    frm.ShowDialog();  //Se muestra formulario sin poder regresar al anterior
                    Encontrado = true;  //Se establece bool a true
                    this.Close();
                }
                else  //Si no
                    Encontrado = false; //Se establece bool a false
                if (Encontrado == false)  //Si no se encontro usuario
                    MessageBox.Show("Usuario o contraseña incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);  //Muestra error
                txtUser.Clear();  //Se limpia textbox usuario
                txtUser.Select();  //Se pone el cursos sobre el textbox usuario
                txtPassword.Clear();  //Se limpia textbox password
            }
            catch (Exception e)  //Si hay algun error
            {
                MessageBox.Show(e.Message.ToString(), "Error de conexion", MessageBoxButtons.OK, MessageBoxIcon.Error);  //Se muestra el error
            }
        }
    }
}
