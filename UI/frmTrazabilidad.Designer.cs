namespace SistemaTrazabilidadLogistica.UI
{
    partial class frmTrazabilidad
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
            label1 = new Label();
            txtCodigoGuia = new TextBox();
            label2 = new Label();
            dtpMarcaTiempo = new DateTimePicker();
            label3 = new Label();
            txtUbicacion = new TextBox();
            label4 = new Label();
            cmbTipoEvento = new ComboBox();
            btnAgregar = new Button();
            lstRuta = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 52);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 0;
            label1.Text = "Codigo de Guia";
            // 
            // txtCodigoGuia
            // 
            txtCodigoGuia.Location = new Point(26, 70);
            txtCodigoGuia.Name = "txtCodigoGuia";
            txtCodigoGuia.Size = new Size(314, 23);
            txtCodigoGuia.TabIndex = 1;
            txtCodigoGuia.TextChanged += txtCodigoGuia_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 105);
            label2.Name = "label2";
            label2.Size = new Size(76, 15);
            label2.TabIndex = 2;
            label2.Text = "Fecha y Hora";
            // 
            // dtpMarcaTiempo
            // 
            dtpMarcaTiempo.Location = new Point(26, 123);
            dtpMarcaTiempo.Name = "dtpMarcaTiempo";
            dtpMarcaTiempo.Size = new Size(200, 23);
            dtpMarcaTiempo.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 165);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 4;
            label3.Text = "Ubicacion";
            // 
            // txtUbicacion
            // 
            txtUbicacion.Location = new Point(26, 183);
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.Size = new Size(100, 23);
            txtUbicacion.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 221);
            label4.Name = "label4";
            label4.Size = new Size(86, 15);
            label4.TabIndex = 6;
            label4.Text = "Tipo de Evento";
            label4.Click += label4_Click;
            // 
            // cmbTipoEvento
            // 
            cmbTipoEvento.FormattingEnabled = true;
            cmbTipoEvento.Items.AddRange(new object[] { "Recepcion", "Transito", "Aduana", "Entrega" });
            cmbTipoEvento.Location = new Point(26, 239);
            cmbTipoEvento.Name = "cmbTipoEvento";
            cmbTipoEvento.Size = new Size(121, 23);
            cmbTipoEvento.TabIndex = 7;
            cmbTipoEvento.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(28, 275);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(98, 23);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Agregar Evento";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // lstRuta
            // 
            lstRuta.FormattingEnabled = true;
            lstRuta.Location = new Point(32, 305);
            lstRuta.Name = "lstRuta";
            lstRuta.Size = new Size(120, 94);
            lstRuta.TabIndex = 9;
            // 
            // frmTrazabilidad
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstRuta);
            Controls.Add(btnAgregar);
            Controls.Add(cmbTipoEvento);
            Controls.Add(label4);
            Controls.Add(txtUbicacion);
            Controls.Add(label3);
            Controls.Add(dtpMarcaTiempo);
            Controls.Add(label2);
            Controls.Add(txtCodigoGuia);
            Controls.Add(label1);
            Name = "frmTrazabilidad";
            Text = "frmTrazabilidad";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCodigoGuia;
        private Label label2;
        private DateTimePicker dtpMarcaTiempo;
        private Label label3;
        private TextBox txtUbicacion;
        private Label label4;
        private ComboBox cmbTipoEvento;
        private Button btnAgregar;
        private ListBox lstRuta;
    }
}