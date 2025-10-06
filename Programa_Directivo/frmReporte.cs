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
using iTextSharp.text;
using iTextSharp.text.html;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.Diagnostics;
using System.Collections;
using System.IO;

namespace Programa_Directivo
{
    public partial class frmReporte : Form
    {
        public frmReporte()
        {
            InitializeComponent();
        }

        #region variables importantes
        char delimiter = '$';
        char delimiter2 = '&';
        public string _queBuscar, _dondeBuscar, _fechaDesde = "", _fechaHasta = "";  //Variables usadas desde otro formulario

        public string fechaHasta  //Metodo para obtener y establecer valores
        {
            get { return _fechaHasta; }
            set { _fechaHasta = value; }
        }

        public string dondeBuscar  //Metodo para obtener y establecer valores
        {
            get { return _dondeBuscar; }
            set { _dondeBuscar = value; }
        }

        public string fechaDesde  //Metodo para obtener y establecer valores
        {
            get { return _fechaDesde; }
            set { _fechaDesde = value; }
        }

        public string queBuscar  //Metodo para obtener y establecer valores
        {
            get { return _queBuscar; }
            set { _queBuscar = value; }
        }
        string ruta = "";  //Donde se guardara el archivo seleccionado
        public string post_url = "http://hectormanzo.com/seidud/webservices/reporte_informe.php";
        HttpConections httpconections = new HttpConections();
        #endregion

        private void frmReporte_Load(object sender, EventArgs e)
        {
            string POST_DATA = "";
            if (fechaDesde.Length != 0 && fechaHasta.Length != 0)  //Busca por fecha
                POST_DATA = "opcion=1&dondeBuscar=" + dondeBuscar + "&queBuscar=No&fechaDesde=" + fechaDesde + "&fechaHasta=" + fechaHasta;
            else  //Busca por cualquier otra cosa
                POST_DATA = "opcion=2&dondeBuscar=" + dondeBuscar + "&queBuscar=" + queBuscar + "&fechaDesde=No&fechaHasta=No";
            string responseString = httpconections.DataRequestToServer(POST_DATA, post_url);//get responce message from remote server
            String[] fila = responseString.Split(delimiter);
            for (int i = 0; i < fila.Length-1; i++)
            {
                String[] columnas = fila[i].Split(delimiter2);
                dgvMostrar.Rows.Add(columnas);
            }
            dgvMostrar.Columns[0].Visible = false; //No se muestra el Id
            alternarColoresDataGrid(dgvMostrar); //Lama el metodo para alternar colores de las filas
        }

        private bool preguntar()
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();  //Objeto del tipo FolderBrowserDialog para buscar donde guardar
            fbd.Description = "Selecciona donde guardar el archivo."; //Descripcion de ayuda en el FolderBrowserDialog
            if (fbd.ShowDialog() == DialogResult.OK)  //Si se presiona Ok
            {
                ruta = fbd.SelectedPath;  //Se establece la ruta donde se guardara
                return true;  //Retornar verdadero
            }
            else  //Si se presiona otra cosa
            {
                MessageBox.Show("Seleeciona donde guardar el archivo", "Problema al guardar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);  //Se muestra el mensaje
                return false;  //Retornar falso
            }
        }

        private void alternarColoresDataGrid(DataGridView dgv)
        {
            dgv.RowsDefaultCellStyle.BackColor = Color.LightBlue;  //Asigna el color por default de filas
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.White;  //Alternadamente pinta de color blanco las filas
        }

        private void btnGuardarWord_Click(object sender, EventArgs e)
        {
            if (preguntar())  //Si se selecciono una ruta
            {
                try
                {
                    ArrayList titulos = new ArrayList();
                    DataTable datosTabla = new DataTable();
                    //Especificar ruta del archivo con extensión de WORD.
                    OtrosFormatos OF = new OtrosFormatos(ruta + @"\ExportarSSa.doc");
                    //obtenemos los titulos del grid y creamos las columnas de la tabla
                    foreach (DataGridViewColumn item in dgvMostrar.Columns)
                    {
                        titulos.Add(item.HeaderText);
                        datosTabla.Columns.Add();
                    }
                    //se crean los renglones de la tabla
                    foreach (DataGridViewRow item in dgvMostrar.Rows)
                    {
                        DataRow rowx = datosTabla.NewRow();
                        datosTabla.Rows.Add(rowx);
                    }
                    //se pasan los datos del dataGridView a la tabla
                    foreach (DataGridViewColumn item in dgvMostrar.Columns)
                        foreach (DataGridViewRow itemx in dgvMostrar.Rows)
                            datosTabla.Rows[itemx.Index][item.Index] = dgvMostrar[item.Index, itemx.Index].Value;
                    OF.Export(titulos, datosTabla);
                    MessageBox.Show("Proceso Completo", "Completado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    Process.Start(OF.xpath);  //Se ejecuta el documento 
                }
                catch (Exception ex)  //Si hay error
                {
                    MessageBox.Show(ex.Message.ToString(), "Error al crear", MessageBoxButtons.OK, MessageBoxIcon.Error);  //Se muestra el error
                }
            }
        }

        private void btnGuardarExcel_Click(object sender, EventArgs e)
        {
            if (preguntar())  //Si se selecciono una ruta
            {
                try
                {
                    ArrayList titulos = new ArrayList();
                    DataTable datosTabla = new DataTable();
                    //Especificar ruta del archivo con extensión de EXCEL.
                    OtrosFormatos OF = new OtrosFormatos(ruta + @"\ExportarSSA.xls");
                    //obtenemos los titulos del grid y creamos las columnas de la tabla
                    foreach (DataGridViewColumn item in dgvMostrar.Columns)
                    {
                        titulos.Add(item.HeaderText);
                        datosTabla.Columns.Add();
                    }
                    //se crean los renglones de la tabla
                    foreach (DataGridViewRow item in dgvMostrar.Rows)
                    {
                        DataRow rowx = datosTabla.NewRow();
                        datosTabla.Rows.Add(rowx);
                    }
                    //se pasan los datos del dataGridView a la tabla
                    foreach (DataGridViewColumn item in dgvMostrar.Columns)
                        foreach (DataGridViewRow itemx in dgvMostrar.Rows)
                            datosTabla.Rows[itemx.Index][item.Index] = dgvMostrar[item.Index, itemx.Index].Value;
                    OF.Export(titulos, datosTabla);
                    MessageBox.Show("Proceso Completo", "Completado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    Process.Start(OF.xpath);  //Se ejecuta el documento
                }
                catch (Exception ex)  //Si hay error
                {
                    MessageBox.Show(ex.Message.ToString(), "Error al crear", MessageBoxButtons.OK, MessageBoxIcon.Error);  //Se muestra el error
                }
            }
        }

        private void btnGuardarPdf_Click(object sender, EventArgs e)
        {
            if (preguntar())  //Si se selecciono una ruta
            {
                try
                {
                    Document doc = new Document(PageSize.LETTER.Rotate(), 10, 10, 10, 10);
                    string filename = Path.Combine(ruta, "ExportarSSA.pdf");
                    FileStream file = new FileStream(filename, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite);
                    PdfWriter.GetInstance(doc, file);
                    doc.Open();
                    GenerarDocumento(doc);
                    doc.Close();
                    MessageBox.Show("Proceso Completo", "Completado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    Process.Start(filename);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString(), "Error al crear", MessageBoxButtons.OK, MessageBoxIcon.Error);  //Se muestra el error
                }
            }
        }

        public void GenerarDocumento(Document document) //Función que genera el documento Pdf
        {
            //se crea un objeto PdfTable con el numero de columnas del 
            //dataGridView
            PdfPTable datatable = new PdfPTable(dgvMostrar.ColumnCount);
            //asignamos algunas propiedades para el diseño del pdf
            datatable.DefaultCell.Padding = 3;
            float[] headerwidths = GetTamañoColumnas(dgvMostrar);
            datatable.SetWidths(headerwidths);
            datatable.WidthPercentage = 100;
            datatable.DefaultCell.BorderWidth = 2;
            datatable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;

            //SE GENERA EL ENCABEZADO DE LA TABLA EN EL PDF
            for (int i = 0; i < dgvMostrar.ColumnCount; i++)
            {
                datatable.AddCell(dgvMostrar.Columns[i].HeaderText);
            }

            datatable.HeaderRows = 1;
            datatable.DefaultCell.BorderWidth = 1;

            //SE GENERA EL CUERPO DEL PDF
            for (int i = 0; i + 1 < dgvMostrar.RowCount; i++)
            {
                for (int j = 0; j < dgvMostrar.ColumnCount; j++)
                {
                    datatable.AddCell(dgvMostrar[j, i].Value.ToString());
                }
                datatable.CompleteRow();
            }

            //SE AGREGAR LA PDFPTABLE AL DOCUMENTO
            document.Add(datatable);
        }

        public float[] GetTamañoColumnas(DataGridView dg)//Función que obtiene los tamaños de las columnas del grid
        {
            float[] values = new float[dg.ColumnCount];
            for (int i = 0; i < dg.ColumnCount; i++)
                values[i] = (float)dg.Columns[i].Width;
            return values;
        }
    }
}
