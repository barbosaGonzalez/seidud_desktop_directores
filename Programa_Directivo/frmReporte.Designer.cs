namespace Programa_Directivo
{
    partial class frmReporte
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReporte));
            this.btnGuardarExcel = new System.Windows.Forms.Button();
            this.dgvMostrar = new System.Windows.Forms.DataGridView();
            this.btnGuardarWord = new System.Windows.Forms.Button();
            this.btnGuardarPdf = new System.Windows.Forms.Button();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Localidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Municipio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Estado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Jurisdiccion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Fecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Morbilidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Croquis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Densisdad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Infraestructura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tipo_fenomeno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Caracteristicas_fenomeno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Mortalidad1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Mortalidad1_cuantos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Mortalidad1_comentarios = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.morbilidadEnSalud = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.morbilidad_cuantos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.morbilidad_comentarios = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tipo_infraestructura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sin_Daños = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Funciona = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Destruida = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.A_medica_daños = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.A_medica_lesione = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.A_medica_defunciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.A_enfermeria_daños = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.A_enfermeria_lesiones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.A_enfermeria_defunciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.A_personal_daños = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.A_personal_lesiones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.A_personal_defunciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.agua = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.alcantarilla = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.energia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.comunicacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Higiene_vivienda = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.viviendas_afectadas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Recomendaciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.evaluador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.autoridad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ueyd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMostrar)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGuardarExcel
            // 
            this.btnGuardarExcel.Image = global::Programa_Directivo.Properties.Resources.Encounter_Icon_115;
            this.btnGuardarExcel.Location = new System.Drawing.Point(411, 631);
            this.btnGuardarExcel.Name = "btnGuardarExcel";
            this.btnGuardarExcel.Size = new System.Drawing.Size(131, 45);
            this.btnGuardarExcel.TabIndex = 15;
            this.btnGuardarExcel.Text = "Exportar a &Excel";
            this.btnGuardarExcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGuardarExcel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGuardarExcel.UseVisualStyleBackColor = true;
            this.btnGuardarExcel.Click += new System.EventHandler(this.btnGuardarExcel_Click);
            // 
            // dgvMostrar
            // 
            this.dgvMostrar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMostrar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.Localidad,
            this.Municipio,
            this.Estado,
            this.Jurisdiccion,
            this.Fecha,
            this.Morbilidad,
            this.Croquis,
            this.Densisdad,
            this.Infraestructura,
            this.Tipo_fenomeno,
            this.Caracteristicas_fenomeno,
            this.Mortalidad1,
            this.Mortalidad1_cuantos,
            this.Mortalidad1_comentarios,
            this.morbilidadEnSalud,
            this.morbilidad_cuantos,
            this.morbilidad_comentarios,
            this.Tipo_infraestructura,
            this.Sin_Daños,
            this.Funciona,
            this.Destruida,
            this.A_medica_daños,
            this.A_medica_lesione,
            this.A_medica_defunciones,
            this.A_enfermeria_daños,
            this.A_enfermeria_lesiones,
            this.A_enfermeria_defunciones,
            this.A_personal_daños,
            this.A_personal_lesiones,
            this.A_personal_defunciones,
            this.agua,
            this.alcantarilla,
            this.energia,
            this.comunicacion,
            this.Higiene_vivienda,
            this.viviendas_afectadas,
            this.Recomendaciones,
            this.evaluador,
            this.autoridad,
            this.ueyd});
            this.dgvMostrar.Location = new System.Drawing.Point(12, 10);
            this.dgvMostrar.Name = "dgvMostrar";
            this.dgvMostrar.Size = new System.Drawing.Size(1316, 615);
            this.dgvMostrar.TabIndex = 12;
            // 
            // btnGuardarWord
            // 
            this.btnGuardarWord.Image = global::Programa_Directivo.Properties.Resources.Encounter_Icon_113;
            this.btnGuardarWord.Location = new System.Drawing.Point(274, 631);
            this.btnGuardarWord.Name = "btnGuardarWord";
            this.btnGuardarWord.Size = new System.Drawing.Size(131, 45);
            this.btnGuardarWord.TabIndex = 14;
            this.btnGuardarWord.Text = "Exportar a &Word";
            this.btnGuardarWord.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGuardarWord.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGuardarWord.UseVisualStyleBackColor = true;
            this.btnGuardarWord.Click += new System.EventHandler(this.btnGuardarWord_Click);
            // 
            // btnGuardarPdf
            // 
            this.btnGuardarPdf.Image = global::Programa_Directivo.Properties.Resources.Encounter_Icon_78;
            this.btnGuardarPdf.Location = new System.Drawing.Point(140, 631);
            this.btnGuardarPdf.Name = "btnGuardarPdf";
            this.btnGuardarPdf.Size = new System.Drawing.Size(128, 45);
            this.btnGuardarPdf.TabIndex = 13;
            this.btnGuardarPdf.Text = "Exportar a &PDF";
            this.btnGuardarPdf.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGuardarPdf.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGuardarPdf.UseVisualStyleBackColor = true;
            this.btnGuardarPdf.Click += new System.EventHandler(this.btnGuardarPdf_Click);
            // 
            // Id
            // 
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            // 
            // Localidad
            // 
            this.Localidad.HeaderText = "Localidad";
            this.Localidad.Name = "Localidad";
            // 
            // Municipio
            // 
            this.Municipio.HeaderText = "Municipio";
            this.Municipio.Name = "Municipio";
            // 
            // Estado
            // 
            this.Estado.HeaderText = "Estado";
            this.Estado.Name = "Estado";
            // 
            // Jurisdiccion
            // 
            this.Jurisdiccion.HeaderText = "Jurisdiccion";
            this.Jurisdiccion.Name = "Jurisdiccion";
            // 
            // Fecha
            // 
            this.Fecha.HeaderText = "Fecha";
            this.Fecha.Name = "Fecha";
            // 
            // Morbilidad
            // 
            this.Morbilidad.HeaderText = "Morbilidad";
            this.Morbilidad.Name = "Morbilidad";
            // 
            // Croquis
            // 
            this.Croquis.HeaderText = "Croquis";
            this.Croquis.Name = "Croquis";
            // 
            // Densisdad
            // 
            this.Densisdad.HeaderText = "Densidad";
            this.Densisdad.Name = "Densisdad";
            // 
            // Infraestructura
            // 
            this.Infraestructura.HeaderText = "Infraestructura";
            this.Infraestructura.Name = "Infraestructura";
            // 
            // Tipo_fenomeno
            // 
            this.Tipo_fenomeno.HeaderText = "Tipo de fenomeno";
            this.Tipo_fenomeno.Name = "Tipo_fenomeno";
            // 
            // Caracteristicas_fenomeno
            // 
            this.Caracteristicas_fenomeno.HeaderText = "Carascteristicas del fenomeno";
            this.Caracteristicas_fenomeno.Name = "Caracteristicas_fenomeno";
            // 
            // Mortalidad1
            // 
            this.Mortalidad1.HeaderText = "Mortalidad en salud";
            this.Mortalidad1.Name = "Mortalidad1";
            // 
            // Mortalidad1_cuantos
            // 
            this.Mortalidad1_cuantos.HeaderText = "Cuantos en Mortalidad";
            this.Mortalidad1_cuantos.Name = "Mortalidad1_cuantos";
            // 
            // Mortalidad1_comentarios
            // 
            this.Mortalidad1_comentarios.HeaderText = "Comentarios en mortalidad";
            this.Mortalidad1_comentarios.Name = "Mortalidad1_comentarios";
            // 
            // morbilidadEnSalud
            // 
            this.morbilidadEnSalud.HeaderText = "Morbilidad en salud";
            this.morbilidadEnSalud.Name = "morbilidadEnSalud";
            // 
            // morbilidad_cuantos
            // 
            this.morbilidad_cuantos.HeaderText = "Cuantos en morbilidad";
            this.morbilidad_cuantos.Name = "morbilidad_cuantos";
            // 
            // morbilidad_comentarios
            // 
            this.morbilidad_comentarios.HeaderText = "Comentarios en morbilidad";
            this.morbilidad_comentarios.Name = "morbilidad_comentarios";
            // 
            // Tipo_infraestructura
            // 
            this.Tipo_infraestructura.HeaderText = "Tipo de infraestructura";
            this.Tipo_infraestructura.Name = "Tipo_infraestructura";
            // 
            // Sin_Daños
            // 
            this.Sin_Daños.HeaderText = "Sin daños";
            this.Sin_Daños.Name = "Sin_Daños";
            // 
            // Funciona
            // 
            this.Funciona.HeaderText = "Funciona";
            this.Funciona.Name = "Funciona";
            // 
            // Destruida
            // 
            this.Destruida.HeaderText = "Destruida";
            this.Destruida.Name = "Destruida";
            // 
            // A_medica_daños
            // 
            this.A_medica_daños.HeaderText = "Daños en A. medica";
            this.A_medica_daños.Name = "A_medica_daños";
            // 
            // A_medica_lesione
            // 
            this.A_medica_lesione.HeaderText = "Lesiones en A. Medica";
            this.A_medica_lesione.Name = "A_medica_lesione";
            // 
            // A_medica_defunciones
            // 
            this.A_medica_defunciones.HeaderText = "Defunciones en A. medica";
            this.A_medica_defunciones.Name = "A_medica_defunciones";
            // 
            // A_enfermeria_daños
            // 
            this.A_enfermeria_daños.HeaderText = "Daños en A. enfermeria";
            this.A_enfermeria_daños.Name = "A_enfermeria_daños";
            // 
            // A_enfermeria_lesiones
            // 
            this.A_enfermeria_lesiones.HeaderText = "Lesiones en A. enfermeria";
            this.A_enfermeria_lesiones.Name = "A_enfermeria_lesiones";
            // 
            // A_enfermeria_defunciones
            // 
            this.A_enfermeria_defunciones.HeaderText = "Defunciones en A. enfermeria";
            this.A_enfermeria_defunciones.Name = "A_enfermeria_defunciones";
            // 
            // A_personal_daños
            // 
            this.A_personal_daños.HeaderText = "Daños en A. personal";
            this.A_personal_daños.Name = "A_personal_daños";
            // 
            // A_personal_lesiones
            // 
            this.A_personal_lesiones.HeaderText = "Lesiones en A. peronal";
            this.A_personal_lesiones.Name = "A_personal_lesiones";
            // 
            // A_personal_defunciones
            // 
            this.A_personal_defunciones.HeaderText = "Defunciones en A. personal";
            this.A_personal_defunciones.Name = "A_personal_defunciones";
            // 
            // agua
            // 
            this.agua.HeaderText = "Agua";
            this.agua.Name = "agua";
            // 
            // alcantarilla
            // 
            this.alcantarilla.HeaderText = "Alcantarrilla";
            this.alcantarilla.Name = "alcantarilla";
            // 
            // energia
            // 
            this.energia.HeaderText = "Energia";
            this.energia.Name = "energia";
            // 
            // comunicacion
            // 
            this.comunicacion.HeaderText = "Comunicacion";
            this.comunicacion.Name = "comunicacion";
            // 
            // Higiene_vivienda
            // 
            this.Higiene_vivienda.HeaderText = "Higiene en vivienda";
            this.Higiene_vivienda.Name = "Higiene_vivienda";
            // 
            // viviendas_afectadas
            // 
            this.viviendas_afectadas.HeaderText = "Viviendas afectadas";
            this.viviendas_afectadas.Name = "viviendas_afectadas";
            // 
            // Recomendaciones
            // 
            this.Recomendaciones.HeaderText = "Recomendaciones";
            this.Recomendaciones.Name = "Recomendaciones";
            // 
            // evaluador
            // 
            this.evaluador.HeaderText = "Evaluador";
            this.evaluador.Name = "evaluador";
            // 
            // autoridad
            // 
            this.autoridad.HeaderText = "Autoridad";
            this.autoridad.Name = "autoridad";
            // 
            // ueyd
            // 
            this.ueyd.HeaderText = "UEYD";
            this.ueyd.Name = "ueyd";
            // 
            // frmReporte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1341, 687);
            this.Controls.Add(this.btnGuardarExcel);
            this.Controls.Add(this.btnGuardarWord);
            this.Controls.Add(this.btnGuardarPdf);
            this.Controls.Add(this.dgvMostrar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmReporte";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte";
            this.Load += new System.EventHandler(this.frmReporte_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMostrar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnGuardarExcel;
        private System.Windows.Forms.Button btnGuardarWord;
        private System.Windows.Forms.Button btnGuardarPdf;
        private System.Windows.Forms.DataGridView dgvMostrar;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Localidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Municipio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Estado;
        private System.Windows.Forms.DataGridViewTextBoxColumn Jurisdiccion;
        private System.Windows.Forms.DataGridViewTextBoxColumn Fecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn Morbilidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Croquis;
        private System.Windows.Forms.DataGridViewTextBoxColumn Densisdad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Infraestructura;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tipo_fenomeno;
        private System.Windows.Forms.DataGridViewTextBoxColumn Caracteristicas_fenomeno;
        private System.Windows.Forms.DataGridViewTextBoxColumn Mortalidad1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Mortalidad1_cuantos;
        private System.Windows.Forms.DataGridViewTextBoxColumn Mortalidad1_comentarios;
        private System.Windows.Forms.DataGridViewTextBoxColumn morbilidadEnSalud;
        private System.Windows.Forms.DataGridViewTextBoxColumn morbilidad_cuantos;
        private System.Windows.Forms.DataGridViewTextBoxColumn morbilidad_comentarios;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tipo_infraestructura;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sin_Daños;
        private System.Windows.Forms.DataGridViewTextBoxColumn Funciona;
        private System.Windows.Forms.DataGridViewTextBoxColumn Destruida;
        private System.Windows.Forms.DataGridViewTextBoxColumn A_medica_daños;
        private System.Windows.Forms.DataGridViewTextBoxColumn A_medica_lesione;
        private System.Windows.Forms.DataGridViewTextBoxColumn A_medica_defunciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn A_enfermeria_daños;
        private System.Windows.Forms.DataGridViewTextBoxColumn A_enfermeria_lesiones;
        private System.Windows.Forms.DataGridViewTextBoxColumn A_enfermeria_defunciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn A_personal_daños;
        private System.Windows.Forms.DataGridViewTextBoxColumn A_personal_lesiones;
        private System.Windows.Forms.DataGridViewTextBoxColumn A_personal_defunciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn agua;
        private System.Windows.Forms.DataGridViewTextBoxColumn alcantarilla;
        private System.Windows.Forms.DataGridViewTextBoxColumn energia;
        private System.Windows.Forms.DataGridViewTextBoxColumn comunicacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn Higiene_vivienda;
        private System.Windows.Forms.DataGridViewTextBoxColumn viviendas_afectadas;
        private System.Windows.Forms.DataGridViewTextBoxColumn Recomendaciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn evaluador;
        private System.Windows.Forms.DataGridViewTextBoxColumn autoridad;
        private System.Windows.Forms.DataGridViewTextBoxColumn ueyd;
    }
}