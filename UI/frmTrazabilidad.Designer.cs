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
            this.components = new System.ComponentModel.Container();
            this.tlpPrincipal = new TableLayoutPanel();
            this.pnlEncabezado = new Panel();
            this.lblEquipo = new Label();
            this.lblTitulo = new Label();
            this.tlpContenido = new TableLayoutPanel();
            this.pnlFormulario = new Panel();
            this.tlpFormulario = new TableLayoutPanel();
            this.lblCodigo = new Label();
            this.txtCodigoGuia = new TextBox();
            this.lblFecha = new Label();
            this.dtpMarcaTiempo = new DateTimePicker();
            this.lblUbicacion = new Label();
            this.txtUbicacion = new TextBox();
            this.lblTipo = new Label();
            this.cmbTipoEvento = new ComboBox();
            this.flpBotones = new FlowLayoutPanel();
            this.btnAgregar = new Button();
            this.btnBuscarUbicacion = new Button();
            this.btnBuscarFecha = new Button();
            this.btnAnular = new Button();
            this.btnVerTodos = new Button();
            this.btnBenchmark = new Button();
            this.pnlRuta = new Panel();
            this.tlpRuta = new TableLayoutPanel();
            this.lblRuta = new Label();
            this.tlpLineaTiempo = new TableLayoutPanel();
            this.pnlLinea = new Panel();
            this.lstRuta = new ListBox();
            this.lblResultados = new Label();
            this.txtResultados = new TextBox();
            this.statusStrip1 = new StatusStrip();
            this.lblEstado = new ToolStripStatusLabel();
            this.lblTotal = new ToolStripStatusLabel();
            this.errorProvider1 = new ErrorProvider(this.components);
            this.tlpPrincipal.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.tlpContenido.SuspendLayout();
            this.pnlFormulario.SuspendLayout();
            this.tlpFormulario.SuspendLayout();
            this.flpBotones.SuspendLayout();
            this.pnlRuta.SuspendLayout();
            this.tlpRuta.SuspendLayout();
            this.tlpLineaTiempo.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 1;
            this.tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpPrincipal.Controls.Add(this.pnlEncabezado, 0, 0);
            this.tlpPrincipal.Controls.Add(this.tlpContenido, 0, 1);
            this.tlpPrincipal.Controls.Add(this.statusStrip1, 0, 2);
            this.tlpPrincipal.Dock = DockStyle.Fill;
            this.tlpPrincipal.Location = new Point(0, 0);
            this.tlpPrincipal.Margin = new Padding(0);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.RowCount = 3;
            this.tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            this.tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            this.tlpPrincipal.Size = new Size(960, 600);
            this.tlpPrincipal.TabIndex = 0;
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.pnlEncabezado.Controls.Add(this.lblEquipo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = DockStyle.Fill;
            this.pnlEncabezado.Location = new Point(0, 0);
            this.pnlEncabezado.Margin = new Padding(0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new Size(960, 64);
            this.pnlEncabezado.TabIndex = 0;
            // 
            // lblEquipo
            // 
            this.lblEquipo.AutoSize = true;
            this.lblEquipo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblEquipo.ForeColor = Color.White;
            this.lblEquipo.Location = new Point(16, 36);
            this.lblEquipo.Name = "lblEquipo";
            this.lblEquipo.Size = new Size(430, 15);
            this.lblEquipo.TabIndex = 1;
            this.lblEquipo.Text = "Equipo: Joselyn Paola  •  Sebastián Chautla  •  Fernando Hernández  |  Grupo 501";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblTitulo.ForeColor = Color.White;
            this.lblTitulo.Location = new Point(16, 8);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(340, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Trazabilidad de Envíos Logísticos";
            // 
            // tlpContenido
            // 
            this.tlpContenido.ColumnCount = 2;
            this.tlpContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340F));
            this.tlpContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpContenido.Controls.Add(this.pnlFormulario, 0, 0);
            this.tlpContenido.Controls.Add(this.pnlRuta, 1, 0);
            this.tlpContenido.Dock = DockStyle.Fill;
            this.tlpContenido.Location = new Point(0, 64);
            this.tlpContenido.Margin = new Padding(0);
            this.tlpContenido.Name = "tlpContenido";
            this.tlpContenido.Padding = new Padding(12);
            this.tlpContenido.RowCount = 1;
            this.tlpContenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpContenido.Size = new Size(960, 508);
            this.tlpContenido.TabIndex = 1;
            // 
            // pnlFormulario
            // 
            this.pnlFormulario.BackColor = Color.White;
            this.pnlFormulario.Controls.Add(this.tlpFormulario);
            this.pnlFormulario.Dock = DockStyle.Fill;
            this.pnlFormulario.Location = new Point(12, 12);
            this.pnlFormulario.Margin = new Padding(0);
            this.pnlFormulario.Name = "pnlFormulario";
            this.pnlFormulario.Size = new Size(328, 484);
            this.pnlFormulario.TabIndex = 0;
            // 
            // tlpFormulario
            // 
            this.tlpFormulario.ColumnCount = 1;
            this.tlpFormulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpFormulario.Controls.Add(this.lblCodigo, 0, 0);
            this.tlpFormulario.Controls.Add(this.txtCodigoGuia, 0, 1);
            this.tlpFormulario.Controls.Add(this.lblFecha, 0, 2);
            this.tlpFormulario.Controls.Add(this.dtpMarcaTiempo, 0, 3);
            this.tlpFormulario.Controls.Add(this.lblUbicacion, 0, 4);
            this.tlpFormulario.Controls.Add(this.txtUbicacion, 0, 5);
            this.tlpFormulario.Controls.Add(this.lblTipo, 0, 6);
            this.tlpFormulario.Controls.Add(this.cmbTipoEvento, 0, 7);
            this.tlpFormulario.Controls.Add(this.flpBotones, 0, 8);
            this.tlpFormulario.Dock = DockStyle.Fill;
            this.tlpFormulario.Location = new Point(0, 0);
            this.tlpFormulario.Margin = new Padding(0);
            this.tlpFormulario.Name = "tlpFormulario";
            this.tlpFormulario.RowCount = 9;
            this.tlpFormulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            this.tlpFormulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.tlpFormulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            this.tlpFormulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.tlpFormulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            this.tlpFormulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.tlpFormulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            this.tlpFormulario.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.tlpFormulario.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpFormulario.Size = new Size(328, 484);
            this.tlpFormulario.TabIndex = 0;
            // 
            // lblCodigo
            // 
            this.lblCodigo.Anchor = AnchorStyles.Left;
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblCodigo.ForeColor = Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCodigo.Location = new Point(3, 3);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new Size(100, 15);
            this.lblCodigo.TabIndex = 0;
            this.lblCodigo.Text = "Código de guía";
            // 
            // txtCodigoGuia
            // 
            this.txtCodigoGuia.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) | AnchorStyles.Right)));
            this.txtCodigoGuia.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.txtCodigoGuia.Location = new Point(3, 25);
            this.txtCodigoGuia.Name = "txtCodigoGuia";
            this.txtCodigoGuia.Size = new Size(322, 23);
            this.txtCodigoGuia.TabIndex = 1;
            // 
            // lblFecha
            // 
            this.lblFecha.Anchor = AnchorStyles.Left;
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblFecha.ForeColor = Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblFecha.Location = new Point(3, 55);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new Size(79, 15);
            this.lblFecha.TabIndex = 2;
            this.lblFecha.Text = "Fecha y hora";
            // 
            // dtpMarcaTiempo
            // 
            this.dtpMarcaTiempo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.dtpMarcaTiempo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.dtpMarcaTiempo.Location = new Point(3, 77);
            this.dtpMarcaTiempo.Name = "dtpMarcaTiempo";
            this.dtpMarcaTiempo.Size = new Size(200, 23);
            this.dtpMarcaTiempo.TabIndex = 3;
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.Anchor = AnchorStyles.Left;
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblUbicacion.ForeColor = Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblUbicacion.Location = new Point(3, 107);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new Size(64, 15);
            this.lblUbicacion.TabIndex = 4;
            this.lblUbicacion.Text = "Ubicación";
            // 
            // txtUbicacion
            // 
            this.txtUbicacion.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) | AnchorStyles.Right)));
            this.txtUbicacion.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.txtUbicacion.Location = new Point(3, 129);
            this.txtUbicacion.Name = "txtUbicacion";
            this.txtUbicacion.Size = new Size(322, 23);
            this.txtUbicacion.TabIndex = 5;
            // 
            // lblTipo
            // 
            this.lblTipo.Anchor = AnchorStyles.Left;
            this.lblTipo.AutoSize = true;
            this.lblTipo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblTipo.ForeColor = Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTipo.Location = new Point(3, 159);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new Size(96, 15);
            this.lblTipo.TabIndex = 6;
            this.lblTipo.Text = "Tipo de evento";
            // 
            // cmbTipoEvento
            // 
            this.cmbTipoEvento.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.cmbTipoEvento.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTipoEvento.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.cmbTipoEvento.FormattingEnabled = true;
            this.cmbTipoEvento.Items.AddRange(new object[] {
            "Recepcion",
            "Transito",
            "Aduana",
            "Entrega"});
            this.cmbTipoEvento.Location = new Point(3, 181);
            this.cmbTipoEvento.Name = "cmbTipoEvento";
            this.cmbTipoEvento.Size = new Size(180, 23);
            this.cmbTipoEvento.TabIndex = 7;
            // 
            // flpBotones
            // 
            this.flpBotones.Controls.Add(this.btnAgregar);
            this.flpBotones.Controls.Add(this.btnBuscarUbicacion);
            this.flpBotones.Controls.Add(this.btnBuscarFecha);
            this.flpBotones.Controls.Add(this.btnAnular);
            this.flpBotones.Controls.Add(this.btnVerTodos);
            this.flpBotones.Controls.Add(this.btnBenchmark);
            this.flpBotones.Dock = DockStyle.Fill;
            this.flpBotones.Location = new Point(0, 208);
            this.flpBotones.Margin = new Padding(0, 8, 0, 0);
            this.flpBotones.Name = "flpBotones";
            this.flpBotones.Size = new Size(328, 276);
            this.flpBotones.TabIndex = 8;
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnAgregar.FlatAppearance.BorderSize = 0;
            this.btnAgregar.FlatStyle = FlatStyle.Flat;
            this.btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnAgregar.ForeColor = Color.White;
            this.btnAgregar.Location = new Point(3, 3);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new Size(140, 32);
            this.btnAgregar.TabIndex = 0;
            this.btnAgregar.Text = "Agregar evento";
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new EventHandler(this.btnAgregar_Click);
            // 
            // btnBuscarUbicacion
            // 
            this.btnBuscarUbicacion.BackColor = Color.White;
            this.btnBuscarUbicacion.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.btnBuscarUbicacion.FlatAppearance.BorderSize = 1;
            this.btnBuscarUbicacion.FlatStyle = FlatStyle.Flat;
            this.btnBuscarUbicacion.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnBuscarUbicacion.ForeColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.btnBuscarUbicacion.Location = new Point(149, 3);
            this.btnBuscarUbicacion.Name = "btnBuscarUbicacion";
            this.btnBuscarUbicacion.Size = new Size(160, 32);
            this.btnBuscarUbicacion.TabIndex = 1;
            this.btnBuscarUbicacion.Text = "Buscar por ubicación";
            this.btnBuscarUbicacion.UseVisualStyleBackColor = false;
            this.btnBuscarUbicacion.Click += new EventHandler(this.btnBuscarUbicacion_Click);
            // 
            // btnBuscarFecha
            // 
            this.btnBuscarFecha.BackColor = Color.White;
            this.btnBuscarFecha.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.btnBuscarFecha.FlatAppearance.BorderSize = 1;
            this.btnBuscarFecha.FlatStyle = FlatStyle.Flat;
            this.btnBuscarFecha.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnBuscarFecha.ForeColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.btnBuscarFecha.Location = new Point(3, 41);
            this.btnBuscarFecha.Name = "btnBuscarFecha";
            this.btnBuscarFecha.Size = new Size(140, 32);
            this.btnBuscarFecha.TabIndex = 2;
            this.btnBuscarFecha.Text = "Buscar por fecha";
            this.btnBuscarFecha.UseVisualStyleBackColor = false;
            this.btnBuscarFecha.Click += new EventHandler(this.btnBuscarFecha_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.BackColor = Color.White;
            this.btnAnular.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.btnAnular.FlatAppearance.BorderSize = 1;
            this.btnAnular.FlatStyle = FlatStyle.Flat;
            this.btnAnular.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnAnular.ForeColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.btnAnular.Location = new Point(189, 41);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new Size(120, 32);
            this.btnAnular.TabIndex = 3;
            this.btnAnular.Text = "Anular evento";
            this.btnAnular.UseVisualStyleBackColor = false;
            this.btnAnular.Click += new EventHandler(this.btnAnular_Click);
            // 
            // btnVerTodos
            // 
            this.btnVerTodos.BackColor = Color.White;
            this.btnVerTodos.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.btnVerTodos.FlatAppearance.BorderSize = 1;
            this.btnVerTodos.FlatStyle = FlatStyle.Flat;
            this.btnVerTodos.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnVerTodos.ForeColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.btnVerTodos.Location = new Point(3, 79);
            this.btnVerTodos.Name = "btnVerTodos";
            this.btnVerTodos.Size = new Size(100, 32);
            this.btnVerTodos.TabIndex = 4;
            this.btnVerTodos.Text = "Ver todos";
            this.btnVerTodos.UseVisualStyleBackColor = false;
            this.btnVerTodos.Click += new EventHandler(this.btnVerTodos_Click);
            // 
            // btnBenchmark
            // 
            this.btnBenchmark.BackColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.btnBenchmark.FlatAppearance.BorderSize = 0;
            this.btnBenchmark.FlatStyle = FlatStyle.Flat;
            this.btnBenchmark.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnBenchmark.ForeColor = Color.White;
            this.btnBenchmark.Location = new Point(109, 79);
            this.btnBenchmark.Name = "btnBenchmark";
            this.btnBenchmark.Size = new Size(170, 32);
            this.btnBenchmark.TabIndex = 5;
            this.btnBenchmark.Text = "Ejecutar benchmark";
            this.btnBenchmark.UseVisualStyleBackColor = false;
            this.btnBenchmark.Click += new EventHandler(this.btnBenchmark_Click);
            // 
            // pnlRuta
            // 
            this.pnlRuta.BackColor = Color.White;
            this.pnlRuta.Controls.Add(this.tlpRuta);
            this.pnlRuta.Dock = DockStyle.Fill;
            this.pnlRuta.Location = new Point(364, 12);
            this.pnlRuta.Margin = new Padding(0);
            this.pnlRuta.Name = "pnlRuta";
            this.pnlRuta.Size = new Size(584, 484);
            this.pnlRuta.TabIndex = 1;
            // 
            // tlpRuta
            // 
            this.tlpRuta.ColumnCount = 1;
            this.tlpRuta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpRuta.Controls.Add(this.lblRuta, 0, 0);
            this.tlpRuta.Controls.Add(this.tlpLineaTiempo, 0, 1);
            this.tlpRuta.Controls.Add(this.lblResultados, 0, 2);
            this.tlpRuta.Controls.Add(this.txtResultados, 0, 3);
            this.tlpRuta.Dock = DockStyle.Fill;
            this.tlpRuta.Location = new Point(0, 0);
            this.tlpRuta.Margin = new Padding(0);
            this.tlpRuta.Name = "tlpRuta";
            this.tlpRuta.RowCount = 4;
            this.tlpRuta.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            this.tlpRuta.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            this.tlpRuta.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            this.tlpRuta.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            this.tlpRuta.Size = new Size(584, 484);
            this.tlpRuta.TabIndex = 0;
            // 
            // lblRuta
            // 
            this.lblRuta.Anchor = AnchorStyles.Left;
            this.lblRuta.AutoSize = true;
            this.lblRuta.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblRuta.ForeColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.lblRuta.Location = new Point(3, 4);
            this.lblRuta.Name = "lblRuta";
            this.lblRuta.Size = new Size(122, 19);
            this.lblRuta.TabIndex = 0;
            this.lblRuta.Text = "Línea de tiempo";
            // 
            // tlpLineaTiempo
            // 
            this.tlpLineaTiempo.ColumnCount = 2;
            this.tlpLineaTiempo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 4F));
            this.tlpLineaTiempo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpLineaTiempo.Controls.Add(this.pnlLinea, 0, 0);
            this.tlpLineaTiempo.Controls.Add(this.lstRuta, 1, 0);
            this.tlpLineaTiempo.Dock = DockStyle.Fill;
            this.tlpLineaTiempo.Location = new Point(3, 31);
            this.tlpLineaTiempo.Margin = new Padding(0);
            this.tlpLineaTiempo.Name = "tlpLineaTiempo";
            this.tlpLineaTiempo.RowCount = 1;
            this.tlpLineaTiempo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpLineaTiempo.Size = new Size(578, 230);
            this.tlpLineaTiempo.TabIndex = 1;
            // 
            // pnlLinea
            // 
            this.pnlLinea.BackColor = Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.pnlLinea.Dock = DockStyle.Fill;
            this.pnlLinea.Location = new Point(0, 0);
            this.pnlLinea.Margin = new Padding(0);
            this.pnlLinea.Name = "pnlLinea";
            this.pnlLinea.Size = new Size(4, 230);
            this.pnlLinea.TabIndex = 0;
            // 
            // lstRuta
            // 
            this.lstRuta.Dock = DockStyle.Fill;
            this.lstRuta.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lstRuta.FormattingEnabled = true;
            this.lstRuta.IntegralHeight = false;
            this.lstRuta.ItemHeight = 15;
            this.lstRuta.Location = new Point(4, 0);
            this.lstRuta.Margin = new Padding(0);
            this.lstRuta.Name = "lstRuta";
            this.lstRuta.Size = new Size(574, 230);
            this.lstRuta.TabIndex = 1;
            // 
            // lblResultados
            // 
            this.lblResultados.Anchor = AnchorStyles.Left;
            this.lblResultados.AutoSize = true;
            this.lblResultados.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblResultados.ForeColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.lblResultados.Location = new Point(3, 268);
            this.lblResultados.Name = "lblResultados";
            this.lblResultados.Size = new Size(183, 19);
            this.lblResultados.TabIndex = 2;
            this.lblResultados.Text = "Resultados del benchmark";
            // 
            // txtResultados
            // 
            this.txtResultados.BackColor = Color.White;
            this.txtResultados.Dock = DockStyle.Fill;
            this.txtResultados.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.txtResultados.ForeColor = Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtResultados.Location = new Point(3, 293);
            this.txtResultados.Multiline = true;
            this.txtResultados.Name = "txtResultados";
            this.txtResultados.ReadOnly = true;
            this.txtResultados.ScrollBars = ScrollBars.Vertical;
            this.txtResultados.Size = new Size(578, 188);
            this.txtResultados.TabIndex = 3;
            this.txtResultados.Text = "Aquí aparecerán los resultados del benchmark.";
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(43)))), ((int)(((byte)(70)))));
            this.statusStrip1.Dock = DockStyle.Fill;
            this.statusStrip1.GripStyle = ToolStripGripStyle.Hidden;
            this.statusStrip1.Items.AddRange(new ToolStripItem[] {
            this.lblEstado,
            this.lblTotal});
            this.statusStrip1.Location = new Point(0, 572);
            this.statusStrip1.Margin = new Padding(0);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new Size(960, 28);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 2;
            // 
            // lblEstado
            // 
            this.lblEstado.ForeColor = Color.White;
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new Size(46, 17);
            this.lblEstado.Spring = true;
            this.lblEstado.Text = "Listo.";
            this.lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotal
            // 
            this.lblTotal.ForeColor = Color.White;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new Size(70, 17);
            this.lblTotal.Text = "Eventos: 0";
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // frmTrazabilidad
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(960, 600);
            this.Controls.Add(this.tlpPrincipal);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.MinimumSize = new Size(900, 560);
            this.Name = "frmTrazabilidad";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Trazabilidad de Envíos Logísticos";
            this.tlpPrincipal.ResumeLayout(false);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.tlpContenido.ResumeLayout(false);
            this.pnlFormulario.ResumeLayout(false);
            this.tlpFormulario.ResumeLayout(false);
            this.tlpFormulario.PerformLayout();
            this.flpBotones.ResumeLayout(false);
            this.pnlRuta.ResumeLayout(false);
            this.tlpRuta.ResumeLayout(false);
            this.tlpRuta.PerformLayout();
            this.tlpLineaTiempo.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TableLayoutPanel tlpPrincipal;
        private Panel pnlEncabezado;
        private Label lblEquipo;
        private Label lblTitulo;
        private TableLayoutPanel tlpContenido;
        private Panel pnlFormulario;
        private TableLayoutPanel tlpFormulario;
        private Label lblCodigo;
        private TextBox txtCodigoGuia;
        private Label lblFecha;
        private DateTimePicker dtpMarcaTiempo;
        private Label lblUbicacion;
        private TextBox txtUbicacion;
        private Label lblTipo;
        private ComboBox cmbTipoEvento;
        private FlowLayoutPanel flpBotones;
        private Button btnAgregar;
        private Button btnBuscarUbicacion;
        private Button btnBuscarFecha;
        private Button btnAnular;
        private Button btnVerTodos;
        private Button btnBenchmark;
        private Panel pnlRuta;
        private TableLayoutPanel tlpRuta;
        private Label lblRuta;
        private TableLayoutPanel tlpLineaTiempo;
        private Panel pnlLinea;
        private ListBox lstRuta;
        private Label lblResultados;
        private TextBox txtResultados;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblEstado;
        private ToolStripStatusLabel lblTotal;
        private ErrorProvider errorProvider1;
    }
}
