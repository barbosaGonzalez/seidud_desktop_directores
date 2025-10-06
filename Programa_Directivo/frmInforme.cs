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
using System.Drawing.Printing;

namespace Programa_Directivo
{
    public partial class frmInforme : Form
    {
        public frmInforme()
        {
            InitializeComponent();
        }

        #region Variables importantes
        public string queBuscar, dondeBuscar, fechaDesde = "", fechaHasta = "";
        //Declaraciones decla = new Declaraciones();
        int deterioroSi = 0, deterioroNo = 0, afectadaAlgunas = 0, afectadaNinguna = 0, afectadaTodas = 0;
        int totalCentros = 0, mortalidadNoExiste = 0, mortalidadBaja = 0, mortalidadMedia = 0, mortalidadAlta = 0;
        int morbilidadNoExiste = 0, morbilidadBaja = 0, morbilidadMedia = 0, morbilidadAlta = 0, posicionParaGuardar = 0, registroActual = 0;
        int infraSinDaños = 0, infraFunciona = 0, infraDestruida = 0, otrosDaños = 0, otrosLesiones = 0, otrosDefunciones = 0;
        int medicaDaños = 0, medicaLesiones = 0, medicaDefunciones = 0, enfermeriaDaños = 0, enfermeriaLesiones = 0, enfermeriaDefunciones = 0;
        int aguaNo = 0, aguaCon = 0, aguaFun = 0, alcantarillaNo = 0, alcantarillaCon = 0, alcantarillaFun = 0;
        int energiaNo = 0, energiaCon = 0, energiaFun = 0, comunicacionRadio = 0, comunicacionTerrestre = 0, comunicacionAerea = 0;
        string[] localidad, estado, municipio, jurisdiccion, fecha, tipo, caracteristica, mortalidadComentario, morbilidadComentario;
        string[] infraestructuraTipo, recomendaciones, evaludaor, autoridad, ueyd;

        string responseString, POST_DATA;
        String[] fila;
        String[] columnas;
        char delimiter = '$';
        char delimiter2 = '&';
        public string post_url = "http://hectormanzo.com/seidud/webservices/reporte_informe.php";
        HttpConections httpconections = new HttpConections();

        #endregion

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            btnImprimir.Hide();  //Se esconde boton imprimir
            this.BackColor = Color.White;  //Se establece el color del formulario en blanco
            groupBox1.BackColor = Color.WhiteSmoke;  //Se establece el color del group box
            btnSiguiente.Hide();  //Se esconde boton siguiente
            btnAnterior.Hide();  //Se esconde boton anterior
            txtRegistro.Hide();  //Se esconde textbox del registro
            lblRegistro.Hide();  //Se esconde label del registro
            if (printDialog1.ShowDialog() == DialogResult.OK)  //Si se presiona OK
            {
                printForm1.PrintAction = PrintAction.PrintToPreview;  //Se muestra una imagen previa de la impresion
                printForm1.PrinterSettings.DefaultPageSettings.Margins = new System.Drawing.Printing.Margins(1, 1, 180, 180);  //Se establecen margenes del form en la hoja
                Rectangle rectangle = this.printForm1.PrinterSettings.DefaultPageSettings.Bounds;  //Se obtienen los margenes del Form
                if (rectangle.Width < this.Width)  //Si sobrepasa el ancho de una hoja normal
                    this.printForm1.PrinterSettings.DefaultPageSettings.Landscape = true;  //Se pone verticalmente
                this.printForm1.Print(this, Microsoft.VisualBasic.PowerPacks.Printing.PrintForm.PrintOption.Scrollable);  //Se permite imprimir con scroll
                printForm1.PrinterSettings = printDialog1.PrinterSettings;  //Confuguraciones de printForm toma las de printDialog
                printForm1.Print(this, Microsoft.VisualBasic.PowerPacks.Printing.PrintForm.PrintOption.ClientAreaOnly);  //Imprimir Form
            }
            btnSiguiente.Show();  //Se muestra el boton siguiente
            btnImprimir.Show();  //Se muestra el boton imprimir
            btnAnterior.Show();  //Se muestra el bonton anterior
            txtRegistro.Show();  //Se muestra el textbox del registro
            lblRegistro.Show();  //Se muestra label del registro
            this.BackColor = Color.DarkGray; //Se establece el color del formulario en gris obscuro
            groupBox1.BackColor = Color.PaleGoldenrod;  //Se establece el color del gruop box
        }

        private void frmInforme_Load(object sender, EventArgs e)
        {
            POST_DATA = "";
            if (fechaDesde.Length != 0 && fechaHasta.Length != 0)  //Busca por fecha
                POST_DATA = "opcion=1&dondeBuscar=" + dondeBuscar + "&queBuscar=No&fechaDesde=" + fechaDesde + "&fechaHasta=" + fechaHasta;
            else  //Busca por cualquier otra cosa
                POST_DATA = "opcion=2&dondeBuscar=" + dondeBuscar + "&queBuscar=" + queBuscar + "&fechaDesde=No&fechaHasta=No";
            ObtenerTotales();  //Llama el metodo para obtener valores de la base de datos
            LlenarFormulario();  //Llama el metodo para llenar formulario
            if (totalCentros > 0) //Si Id es superior a 1
                LlenarRegistros();  //Llama el metodo para llenar siguientes informes
            LlenarFaltante();  //Llama el metodo para llenar elementos faltantes
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            btnAnterior.Enabled = true;  //Se habilita boton anteriro
            registroActual++;  //Se suma 1 al registro actual
            if (registroActual < totalCentros)  //Si es menor que el total de centros de salud
            {
                mostrarRegistro(registroActual);  //Se muestran los siguiente registros
                txtRegistro.Text = (registroActual + 1).ToString();  //Se pone en el textbox en que registro se esta
                if ((registroActual + 1) == 3)
                    btnSiguiente.Enabled = false;
            }
        }

        private void ObtenerTotales() //Obtiene valores para hacer sumas 
        {
            //obtener filas y columnas
            responseString = httpconections.DataRequestToServer(POST_DATA, post_url);//get responce message from remote server
            fila = responseString.Split(delimiter);
            for (int i = 0; i < fila.Length - 1; i++)
            {
                columnas = fila[i].Split(delimiter2);
                totalCentros++;  //Se sumna uno a Id para conocer total de informes posibles
                //CUANTAS MORTALIDADES HAY
                if (columnas[13].ToString() == "0")
                    mortalidadNoExiste++;
                else if (columnas[13].ToString() == "DE 1 A 4")
                    mortalidadBaja++;
                else if (columnas[13].ToString() == "DE 5 A 19")
                    mortalidadMedia++;
                else if (columnas[13].ToString() == "20 Y MAS")
                    mortalidadAlta++;
                //CUANTAS MORBILIDADES HAY
                if (columnas[16].ToString() == "0")
                    morbilidadNoExiste++;
                else if (columnas[16].ToString() == "DE 1 A 4")
                    morbilidadBaja++;
                else if (columnas[16].ToString() == "DE 5 A 19")
                    morbilidadMedia++;
                else if (columnas[16].ToString() == "20 Y MAS")
                    morbilidadAlta++;
                infraSinDaños += Convert.ToInt32(columnas[19]);  //Total de infraestructuras sin daños
                infraFunciona += Convert.ToInt32(columnas[20]);  //Total de infraestructuras funcionables
                infraDestruida += Convert.ToInt32(columnas[21]);  //Total de infaestructuras destruidas
                if (columnas[22].ToString() == "NO")  //Si existen daños en area medica
                    medicaDaños++;  //Total de no existen daños
                medicaLesiones += Convert.ToInt32(columnas[23]);  //Total de lesiones
                medicaDefunciones += Convert.ToInt32(columnas[24]);  //Total de defunciones
                if (columnas[25].ToString() == "NO")  //Si existen daños en area medica
                    enfermeriaDaños++;  //Total de no existen daños
                enfermeriaLesiones += Convert.ToInt32(columnas[26]);  //Total de lesiones
                enfermeriaDefunciones += Convert.ToInt32(columnas[27]);  //Total de defunciones
                if (columnas[28].ToString() == "NO")  //Si existen daños en otro personal
                    otrosDaños++;  //Total de no existen daños                    
                otrosLesiones += Convert.ToInt32(columnas[29]);  //Total de lesiones
                otrosDefunciones += Convert.ToInt32(columnas[30]);  //Total de defunciones
                //TOTAL DE LINEAS VITALES EN RED DE AGUA
                if (columnas[31].ToString() == "NO FUNCIONA")
                    aguaNo++;
                else if (columnas[31].ToString() == "CON RIESGO")
                    aguaCon++;
                else if (columnas[31].ToString() == "FUNCIONA")
                    aguaFun++;
                //TOTAL DE LINEAS VITALES EN RED DE ALCANTARILLADO
                if (columnas[32].ToString() == "NO FUNCIONA")
                    alcantarillaNo++;
                else if (columnas[32].ToString() == "CON RIESGO")
                    alcantarillaCon++;
                else if (columnas[32].ToString() == "FUNCIONA")
                    alcantarillaFun++;
                //TOTAL DE LINEAS VITALES EN RED DE ENERGIA
                if (columnas[33].ToString() == "NO FUNCIONA")
                    energiaNo++;
                else if (columnas[33].ToString() == "CON RIESGO")
                    energiaCon++;
                else if (columnas[33].ToString() == "FUNCIONA")
                    energiaFun++;
                //TOTAL DE LINEAS VITALES EN RED DE COMUNICACION
                if (columnas[34].ToString() == "RADIO")
                    comunicacionRadio++;
                else if (columnas[34].ToString() == "TERRESTRE")
                    comunicacionTerrestre++;
                else if (columnas[34].ToString() == "AEREA")
                    comunicacionAerea++;
                //TOTAL DE DETERIORO DE HIGIENE
                if (columnas[35].ToString() == "SI")
                    deterioroSi++;
                else if (columnas[35].ToString() == "NO")
                    deterioroNo++;
                //TOTAL DE TIPO DE CASAS AFECTADAS
                if (columnas[36].ToString() == "NINGUNA")
                    afectadaNinguna++;
                else if (columnas[36].ToString() == "ALGUNAS")
                    afectadaAlgunas++;
                else if (columnas[36].ToString() == "TODAS")
                    afectadaTodas++;
            }
            if (totalCentros == 1) //Si Id == 1
                btnSiguiente.Enabled = false;  //Se deshabilita el boton siguiente
        }

        private void LlenarFormulario()  //Establece sumas en textbox´s 
        {
            txtLocalidades.Text = totalCentros.ToString();
            txtMortalidadNoExiste.Text = mortalidadNoExiste.ToString();
            txtMortalidadBaja.Text = mortalidadBaja.ToString();
            txtMortalidadAlta.Text = mortalidadAlta.ToString();
            txtMortalidadMedia.Text = mortalidadMedia.ToString();
            txtMorbilidadNoExiste.Text = morbilidadNoExiste.ToString();
            txtMorbilidadBaja.Text = morbilidadBaja.ToString();
            txtMorbilidadAlta.Text = morbilidadAlta.ToString();
            txtMorbilidadMedia.Text = morbilidadMedia.ToString();
            txtInfraSinDaños.Text = infraSinDaños.ToString();
            txtInfraFunciona.Text = infraFunciona.ToString();
            txtInfraDestruida.Text = infraDestruida.ToString();
            txtAmedicaCon.Text = medicaDaños.ToString();
            txtAmedicaLes.Text = medicaLesiones.ToString();
            txtAmedicaDef.Text = medicaDefunciones.ToString();
            txtAenfermeriaCon.Text = enfermeriaDaños.ToString();
            txtAenfermeriaDef.Text = enfermeriaDefunciones.ToString();
            txtAenfermeriaLes.Text = enfermeriaLesiones.ToString();
            txtAotrosCon.Text = otrosDaños.ToString();
            txtAotrosDef.Text = otrosDefunciones.ToString();
            txtAotrosLes.Text = otrosLesiones.ToString();
            txtAguaNo.Text = aguaNo.ToString();
            txtAguaFun.Text = aguaFun.ToString();
            txtAguaCon.Text = aguaCon.ToString();
            txtAlcantarillaCon.Text = alcantarillaCon.ToString();
            txtAlcantarillaFun.Text = alcantarillaFun.ToString();
            txtAlcantarillaNo.Text = alcantarillaNo.ToString();
            txtEnergiaCon.Text = energiaCon.ToString();
            txtEnergiaFun.Text = energiaFun.ToString();
            txtEnergiaNo.Text = energiaNo.ToString();
            txtComunicacionTerrestre.Text = comunicacionTerrestre.ToString();
            txtComunicacionAerea.Text = comunicacionAerea.ToString();
            txtComunicacionRadio.Text = comunicacionRadio.ToString();
            txtDeterioroSi.Text = deterioroSi.ToString();
            txtDeterioroNo.Text = deterioroNo.ToString();
            txtAfectadaAlgunas.Text = afectadaAlgunas.ToString();
            txtAfectadaNinguna.Text = afectadaNinguna.ToString();
            txtAfectadaTodas.Text = afectadaTodas.ToString();
        }

        private void LlenarFaltante() //Llena valores faltantes de textbox´s 
        {
            mostrarRegistro(registroActual);  //Se muestra el primer registro
            txtRegistro.Text = (registroActual + 1).ToString(); //En que registro se esta
        }

        private void LlenarRegistros() //Agrega valores para boton siguiente
        {
            //SE ESTABLECEN LOS  TAMAÑOS DE LOS VECTORES
            localidad = new string[totalCentros];
            estado = new string[totalCentros];
            municipio = new string[totalCentros];
            jurisdiccion = new string[totalCentros];
            fecha = new string[totalCentros];
            tipo = new string[totalCentros];
            caracteristica = new string[totalCentros];
            mortalidadComentario = new string[totalCentros];
            morbilidadComentario = new string[totalCentros];
            infraestructuraTipo = new string[totalCentros];
            recomendaciones = new string[totalCentros];
            evaludaor = new string[totalCentros];
            autoridad = new string[totalCentros];
            ueyd = new string[totalCentros];

            responseString = httpconections.DataRequestToServer(POST_DATA, post_url);//get responce message from remote server
            fila = responseString.Split(delimiter);
            for (int i = 0; i < fila.Length - 1; i++)
            {
                columnas = fila[i].Split(delimiter2);
                //Se guardan los valores en cada posicion del vector
                localidad[posicionParaGuardar] = columnas[1].ToString();
                estado[posicionParaGuardar] = columnas[3].ToString();
                municipio[posicionParaGuardar] = columnas[2].ToString();
                jurisdiccion[posicionParaGuardar] = columnas[4].ToString();
                fecha[posicionParaGuardar] = columnas[5].ToString();
                tipo[posicionParaGuardar] = columnas[10].ToString();
                caracteristica[posicionParaGuardar] = columnas[11].ToString();
                mortalidadComentario[posicionParaGuardar] = columnas[14].ToString();
                morbilidadComentario[posicionParaGuardar] = columnas[17].ToString();
                infraestructuraTipo[posicionParaGuardar] = columnas[18].ToString();
                recomendaciones[posicionParaGuardar] = columnas[37].ToString();
                evaludaor[posicionParaGuardar] = columnas[38].ToString();
                autoridad[posicionParaGuardar] = columnas[39].ToString();
                ueyd[posicionParaGuardar] = columnas[40].ToString();
                posicionParaGuardar++; //Se suma 1 a posicion para leer
            }
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            btnSiguiente.Enabled = true;  //Se habilita el boton siguiente
            registroActual--;  //Se resta 1 al registro actual
            if (registroActual >= 0)  //Si el registro actual es mayor o igual a 0
            {
                mostrarRegistro(registroActual);  //Se muestran los siguientes registros
                txtRegistro.Text = (registroActual + 1).ToString();  //Se muestra en que registro estamos
                if ((registroActual - 1) == (-1))
                    btnAnterior.Enabled = false;
            }
        }

        private void mostrarRegistro(int j)
        {
            txtLocalidad.Text = localidad[j];
            txtEstado.Text = estado[j];
            txtMunicipio.Text = municipio[j];
            txtJurisdiccion.Text = jurisdiccion[j];
            txtfecha.Text = fecha[j];
            txtTipo.Text = tipo[j];
            txtCaracteristica.Text = caracteristica[j];
            txtMortalidadComentario.Text = mortalidadComentario[j];
            txtMorbilidadComentario.Text = morbilidadComentario[j];
            txtInfraTipo.Text = infraestructuraTipo[j];
            txtRecomendaciones.Text = recomendaciones[j];
            txtEvaluador.Text = evaludaor[j];
            txtAutoridad.Text = autoridad[j];
            txtUEYD.Text = ueyd[j];
        }
    }
}
