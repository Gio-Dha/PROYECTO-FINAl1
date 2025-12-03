namespace SistemaMonitoreoTanquesHMI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTitulo;
        private System.Windows.Forms.Label labelTitulo;
        private System.Windows.Forms.Button btnMinimizar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Panel panelEquipo;
        private System.Windows.Forms.Label labelEquipo;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Panel panelConexion;
        private System.Windows.Forms.Label labelPuertoCOM;
        private System.Windows.Forms.ComboBox comboBoxPuertos;
        private System.Windows.Forms.Label labelBaudRate;
        private System.Windows.Forms.ComboBox comboBoxBaudRate;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Button btnActualizarPuertos;
        private System.Windows.Forms.Panel panelMonitoreo;
        private System.Windows.Forms.Label labelNivel;
        private System.Windows.Forms.Label lblNivel;
        private System.Windows.Forms.ProgressBar progressBarNivel;
        private System.Windows.Forms.Label labelTemperatura;
        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.Label labelAltura;
        private System.Windows.Forms.Label lblAltura;
        private System.Windows.Forms.Panel panelAlarmas;
        private System.Windows.Forms.Label labelAlarmas;
        private System.Windows.Forms.TrackBar trackBarAlarmaMin;
        private System.Windows.Forms.Label labelAlarmaMin;
        private System.Windows.Forms.Label lblAlarmaMin;
        private System.Windows.Forms.TrackBar trackBarAlarmaMax;
        private System.Windows.Forms.Label labelAlarmaMax;
        private System.Windows.Forms.Label lblAlarmaMax;
        private System.Windows.Forms.Button btnGuardarConfig;
        private System.Windows.Forms.Panel panelLEDs;
        private System.Windows.Forms.Label labelLEDs;
        private System.Windows.Forms.Button btnLED1;
        private System.Windows.Forms.Button btnLED2;
        private System.Windows.Forms.Button btnLED3;
        private System.Windows.Forms.Panel panelEstado;
        private System.Windows.Forms.Label labelEstado;
        private System.Windows.Forms.Panel panelLEDMin;
        private System.Windows.Forms.Label lblLEDMin;
        private System.Windows.Forms.Panel panelLEDNormal;
        private System.Windows.Forms.Label lblLEDNormal;
        private System.Windows.Forms.Panel panelLEDFallo;
        private System.Windows.Forms.Label lblLEDFallo;
        private System.Windows.Forms.Panel panelLEDMax;
        private System.Windows.Forms.Label lblLEDMax;
        private System.Windows.Forms.Panel panelReloj;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Timer timerReloj;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartNivel;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTemperatura;
        private System.Windows.Forms.Label labelGraficoNivel;
        private System.Windows.Forms.Label labelGraficoTemperatura;
        private System.Windows.Forms.PictureBox pictureBoxEstadoConexion;
        private System.Windows.Forms.Label lblEstadoConexion;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.Button btnSilenciarAlarma;
        private System.Windows.Forms.CheckBox checkBoxSonidoAlarma;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Panel panelIntegrantes;
        private System.Windows.Forms.Label labelIntegrante1;
        private System.Windows.Forms.Label labelIntegrante2;
        private System.Windows.Forms.Label labelIntegrante3;
        private System.Windows.Forms.Label labelIntegrante4;
        private System.Windows.Forms.Label labelIntegrante5;
        private System.Windows.Forms.PictureBox pictureBoxIntegrante1;
        private System.Windows.Forms.PictureBox pictureBoxIntegrante2;
        private System.Windows.Forms.PictureBox pictureBoxIntegrante3;
        private System.Windows.Forms.PictureBox pictureBoxIntegrante4;
        private System.Windows.Forms.PictureBox pictureBoxIntegrante5;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panelTitulo = new System.Windows.Forms.Panel();
            this.labelTitulo = new System.Windows.Forms.Label();
            this.btnMinimizar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.panelEquipo = new System.Windows.Forms.Panel();
            this.labelEquipo = new System.Windows.Forms.Label();
            this.panelIntegrantes = new System.Windows.Forms.Panel();
            this.pictureBoxIntegrante5 = new System.Windows.Forms.PictureBox();
            this.pictureBoxIntegrante4 = new System.Windows.Forms.PictureBox();
            this.pictureBoxIntegrante3 = new System.Windows.Forms.PictureBox();
            this.pictureBoxIntegrante2 = new System.Windows.Forms.PictureBox();
            this.pictureBoxIntegrante1 = new System.Windows.Forms.PictureBox();
            this.labelIntegrante1 = new System.Windows.Forms.Label();
            this.labelIntegrante2 = new System.Windows.Forms.Label();
            this.labelIntegrante3 = new System.Windows.Forms.Label();
            this.labelIntegrante4 = new System.Windows.Forms.Label();
            this.labelIntegrante5 = new System.Windows.Forms.Label();
            this.panelConexion = new System.Windows.Forms.Panel();
            this.pictureBoxEstadoConexion = new System.Windows.Forms.PictureBox();
            this.lblEstadoConexion = new System.Windows.Forms.Label();
            this.btnActualizarPuertos = new System.Windows.Forms.Button();
            this.btnConectar = new System.Windows.Forms.Button();
            this.comboBoxBaudRate = new System.Windows.Forms.ComboBox();
            this.labelBaudRate = new System.Windows.Forms.Label();
            this.comboBoxPuertos = new System.Windows.Forms.ComboBox();
            this.labelPuertoCOM = new System.Windows.Forms.Label();
            this.panelMonitoreo = new System.Windows.Forms.Panel();
            this.labelGraficoTemperatura = new System.Windows.Forms.Label();
            this.labelGraficoNivel = new System.Windows.Forms.Label();
            this.chartTemperatura = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartNivel = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblAltura = new System.Windows.Forms.Label();
            this.labelAltura = new System.Windows.Forms.Label();
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.labelTemperatura = new System.Windows.Forms.Label();
            this.progressBarNivel = new System.Windows.Forms.ProgressBar();
            this.lblNivel = new System.Windows.Forms.Label();
            this.labelNivel = new System.Windows.Forms.Label();
            this.panelAlarmas = new System.Windows.Forms.Panel();
            this.checkBoxSonidoAlarma = new System.Windows.Forms.CheckBox();
            this.btnSilenciarAlarma = new System.Windows.Forms.Button();
            this.btnGuardarConfig = new System.Windows.Forms.Button();
            this.lblAlarmaMax = new System.Windows.Forms.Label();
            this.labelAlarmaMax = new System.Windows.Forms.Label();
            this.trackBarAlarmaMax = new System.Windows.Forms.TrackBar();
            this.lblAlarmaMin = new System.Windows.Forms.Label();
            this.labelAlarmaMin = new System.Windows.Forms.Label();
            this.trackBarAlarmaMin = new System.Windows.Forms.TrackBar();
            this.labelAlarmas = new System.Windows.Forms.Label();
            this.panelLEDs = new System.Windows.Forms.Panel();
            this.btnLED3 = new System.Windows.Forms.Button();
            this.btnLED2 = new System.Windows.Forms.Button();
            this.btnLED1 = new System.Windows.Forms.Button();
            this.labelLEDs = new System.Windows.Forms.Label();
            this.panelEstado = new System.Windows.Forms.Panel();
            this.panelLEDMax = new System.Windows.Forms.Panel();
            this.lblLEDMax = new System.Windows.Forms.Label();
            this.panelLEDFallo = new System.Windows.Forms.Panel();
            this.lblLEDFallo = new System.Windows.Forms.Label();
            this.panelLEDNormal = new System.Windows.Forms.Panel();
            this.lblLEDNormal = new System.Windows.Forms.Label();
            this.panelLEDMin = new System.Windows.Forms.Panel();
            this.lblLEDMin = new System.Windows.Forms.Label();
            this.labelEstado = new System.Windows.Forms.Label();
            this.panelReloj = new System.Windows.Forms.Panel();
            this.lblHora = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.timerReloj = new System.Windows.Forms.Timer(this.components);
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.panelTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.panelEquipo.SuspendLayout();
            this.panelIntegrantes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIntegrante5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIntegrante4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIntegrante3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIntegrante2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIntegrante1)).BeginInit();
            this.panelConexion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEstadoConexion)).BeginInit();
            this.panelMonitoreo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTemperatura)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartNivel)).BeginInit();
            this.panelAlarmas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarAlarmaMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarAlarmaMin)).BeginInit();
            this.panelLEDs.SuspendLayout();
            this.panelEstado.SuspendLayout();
            this.panelLEDMax.SuspendLayout();
            this.panelLEDFallo.SuspendLayout();
            this.panelLEDNormal.SuspendLayout();
            this.panelLEDMin.SuspendLayout();
            this.panelReloj.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTitulo
            // 
            this.panelTitulo.BackColor = System.Drawing.Color.FromArgb(30, 30, 60);
            this.panelTitulo.Controls.Add(this.pictureBoxLogo);
            this.panelTitulo.Controls.Add(this.labelTitulo);
            this.panelTitulo.Controls.Add(this.btnMinimizar);
            this.panelTitulo.Controls.Add(this.btnCerrar);
            this.panelTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitulo.Location = new System.Drawing.Point(0, 0);
            this.panelTitulo.Name = "panelTitulo";
            this.panelTitulo.Size = new System.Drawing.Size(1280, 80);
            this.panelTitulo.TabIndex = 0;
            // 
            // labelTitulo
            // 
            this.labelTitulo.AutoSize = true;
            this.labelTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitulo.ForeColor = System.Drawing.Color.White;
            this.labelTitulo.Location = new System.Drawing.Point(100, 25);
            this.labelTitulo.Name = "labelTitulo";
            this.labelTitulo.Size = new System.Drawing.Size(500, 31);
            this.labelTitulo.TabIndex = 2;
            this.labelTitulo.Text = "Sistema de Monitoreo para Tanques";
            // 
            // btnMinimizar
            // 
            this.btnMinimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimizar.FlatAppearance.BorderSize = 0;
            this.btnMinimizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMinimizar.ForeColor = System.Drawing.Color.White;
            this.btnMinimizar.Location = new System.Drawing.Point(1180, 20);
            this.btnMinimizar.Name = "btnMinimizar";
            this.btnMinimizar.Size = new System.Drawing.Size(40, 40);
            this.btnMinimizar.TabIndex = 1;
            this.btnMinimizar.Text = "_";
            this.btnMinimizar.UseVisualStyleBackColor = true;
            this.btnMinimizar.Click += new System.EventHandler(this.btnMinimizar_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(1230, 20);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(40, 40);
            this.btnCerrar.TabIndex = 0;
            this.btnCerrar.Text = "X";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Image = global::SistemaMonitoreoTanquesHMI.Properties.Resources.logo_placeholder;
            this.pictureBoxLogo.Location = new System.Drawing.Point(20, 15);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(60, 50);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 3;
            this.pictureBoxLogo.TabStop = false;
            // 
            // panelEquipo
            // 
            this.panelEquipo.BackColor = System.Drawing.Color.FromArgb(40, 40, 80);
            this.panelEquipo.Controls.Add(this.panelIntegrantes);
            this.panelEquipo.Controls.Add(this.labelEquipo);
            this.panelEquipo.Location = new System.Drawing.Point(20, 100);
            this.panelEquipo.Name = "panelEquipo";
            this.panelEquipo.Size = new System.Drawing.Size(300, 500);
            this.panelEquipo.TabIndex = 1;
            // 
            // labelEquipo
            // 
            this.labelEquipo.AutoSize = true;
            this.labelEquipo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEquipo.ForeColor = System.Drawing.Color.White;
            this.labelEquipo.Location = new System.Drawing.Point(90, 20);
            this.labelEquipo.Name = "labelEquipo";
            this.labelEquipo.Size = new System.Drawing.Size(120, 24);
            this.labelEquipo.TabIndex = 0;
            this.labelEquipo.Text = "INTEGRANTES";
            // 
            // panelIntegrantes
            // 
            this.panelIntegrantes.AutoScroll = true;
            this.panelIntegrantes.Controls.Add(this.pictureBoxIntegrante5);
            this.panelIntegrantes.Controls.Add(this.pictureBoxIntegrante4);
            this.panelIntegrantes.Controls.Add(this.pictureBoxIntegrante3);
            this.panelIntegrantes.Controls.Add(this.pictureBoxIntegrante2);
            this.panelIntegrantes.Controls.Add(this.pictureBoxIntegrante1);
            this.panelIntegrantes.Controls.Add(this.labelIntegrante1);
            this.panelIntegrantes.Controls.Add(this.labelIntegrante2);
            this.panelIntegrantes.Controls.Add(this.labelIntegrante3);
            this.panelIntegrantes.Controls.Add(this.labelIntegrante4);
            this.panelIntegrantes.Controls.Add(this.labelIntegrante5);
            this.panelIntegrantes.Location = new System.Drawing.Point(10, 60);
            this.panelIntegrantes.Name = "panelIntegrantes";
            this.panelIntegrantes.Size = new System.Drawing.Size(280, 420);
            this.panelIntegrantes.TabIndex = 1;
            // 
            // pictureBoxIntegrante5
            // 
            this.pictureBoxIntegrante5.BackColor = System.Drawing.Color.Gray;
            this.pictureBoxIntegrante5.Location = new System.Drawing.Point(20, 340);
            this.pictureBoxIntegrante5.Name = "pictureBoxIntegrante5";
            this.pictureBoxIntegrante5.Size = new System.Drawing.Size(60, 60);
            this.pictureBoxIntegrante5.TabIndex = 9;
            this.pictureBoxIntegrante5.TabStop = false;
            // 
            // pictureBoxIntegrante4
            // 
            this.pictureBoxIntegrante4.BackColor = System.Drawing.Color.Gray;
            this.pictureBoxIntegrante4.Location = new System.Drawing.Point(20, 260);
            this.pictureBoxIntegrante4.Name = "pictureBoxIntegrante4";
            this.pictureBoxIntegrante4.Size = new System.Drawing.Size(60, 60);
            this.pictureBoxIntegrante4.TabIndex = 8;
            this.pictureBoxIntegrante4.TabStop = false;
            // 
            // pictureBoxIntegrante3
            // 
            this.pictureBoxIntegrante3.BackColor = System.Drawing.Color.Gray;
            this.pictureBoxIntegrante3.Location = new System.Drawing.Point(20, 180);
            this.pictureBoxIntegrante3.Name = "pictureBoxIntegrante3";
            this.pictureBoxIntegrante3.Size = new System.Drawing.Size(60, 60);
            this.pictureBoxIntegrante3.TabIndex = 7;
            this.pictureBoxIntegrante3.TabStop = false;
            // 
            // pictureBoxIntegrante2
            // 
            this.pictureBoxIntegrante2.BackColor = System.Drawing.Color.Gray;
            this.pictureBoxIntegrante2.Location = new System.Drawing.Point(20, 100);
            this.pictureBoxIntegrante2.Name = "pictureBoxIntegrante2";
            this.pictureBoxIntegrante2.Size = new System.Drawing.Size(60, 60);
            this.pictureBoxIntegrante2.TabIndex = 6;
            this.pictureBoxIntegrante2.TabStop = false;
            // 
            // pictureBoxIntegrante1
            // 
            this.pictureBoxIntegrante1.BackColor = System.Drawing.Color.Gray;
            this.pictureBoxIntegrante1.Location = new System.Drawing.Point(20, 20);
            this.pictureBoxIntegrante1.Name = "pictureBoxIntegrante1";
            this.pictureBoxIntegrante1.Size = new System.Drawing.Size(60, 60);
            this.pictureBoxIntegrante1.TabIndex = 5;
            this.pictureBoxIntegrante1.TabStop = false;
            // 
            // labelIntegrante1
            // 
            this.labelIntegrante1.AutoSize = true;
            this.labelIntegrante1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIntegrante1.ForeColor = System.Drawing.Color.White;
            this.labelIntegrante1.Location = new System.Drawing.Point(100, 20);
            this.labelIntegrante1.Name = "labelIntegrante1";
            this.labelIntegrante1.Size = new System.Drawing.Size(160, 34);
            this.labelIntegrante1.TabIndex = 0;
            this.labelIntegrante1.Text = "Gallegos Martínez\r\nJuan Ángel\r\n";
            // 
            // labelIntegrante2
            // 
            this.labelIntegrante2.AutoSize = true;
            this.labelIntegrante2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIntegrante2.ForeColor = System.Drawing.Color.White;
            this.labelIntegrante2.Location = new System.Drawing.Point(100, 100);
            this.labelIntegrante2.Name = "labelIntegrante2";
            this.labelIntegrante2.Size = new System.Drawing.Size(160, 34);
            this.labelIntegrante2.TabIndex = 1;
            this.labelIntegrante2.Text = "Lázaro Hernández\r\nGiovanni\r\n";
            // 
            // labelIntegrante3
            // 
            this.labelIntegrante3.AutoSize = true;
            this.labelIntegrante3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIntegrante3.ForeColor = System.Drawing.Color.White;
            this.labelIntegrante3.Location = new System.Drawing.Point(100, 180);
            this.labelIntegrante3.Name = "labelIntegrante3";
            this.labelIntegrante3.Size = new System.Drawing.Size(160, 34);
            this.labelIntegrante3.TabIndex = 2;
            this.labelIntegrante3.Text = "Sanchez Hernandez\r\nManuel\r\n";
            // 
            // labelIntegrante4
            // 
            this.labelIntegrante4.AutoSize = true;
            this.labelIntegrante4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIntegrante4.ForeColor = System.Drawing.Color.White;
            this.labelIntegrante4.Location = new System.Drawing.Point(100, 260);
            this.labelIntegrante4.Name = "labelIntegrante4";
            this.labelIntegrante4.Size = new System.Drawing.Size(160, 34);
            this.labelIntegrante4.TabIndex = 3;
            this.labelIntegrante4.Text = "Bustamante Vazquez\r\nJavier Osie\r\n";
            // 
            // labelIntegrante5
            // 
            this.labelIntegrante5.AutoSize = true;
            this.labelIntegrante5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIntegrante5.ForeColor = System.Drawing.Color.White;
            this.labelIntegrante5.Location = new System.Drawing.Point(100, 340);
            this.labelIntegrante5.Name = "labelIntegrante5";
            this.labelIntegrante5.Size = new System.Drawing.Size(160, 34);
            this.labelIntegrante5.TabIndex = 4;
            this.labelIntegrante5.Text = "Cruz Andrade\r\nAngel Kalep\r\n";
            // 
            // panelConexion
            // 
            this.panelConexion.BackColor = System.Drawing.Color.FromArgb(40, 40, 80);
            this.panelConexion.Controls.Add(this.pictureBoxEstadoConexion);
            this.panelConexion.Controls.Add(this.lblEstadoConexion);
            this.panelConexion.Controls.Add(this.btnActualizarPuertos);
            this.panelConexion.Controls.Add(this.btnConectar);
            this.panelConexion.Controls.Add(this.comboBoxBaudRate);
            this.panelConexion.Controls.Add(this.labelBaudRate);
            this.panelConexion.Controls.Add(this.comboBoxPuertos);
            this.panelConexion.Controls.Add(this.labelPuertoCOM);
            this.panelConexion.Location = new System.Drawing.Point(340, 100);
            this.panelConexion.Name = "panelConexion";
            this.panelConexion.Size = new System.Drawing.Size(300, 250);
            this.panelConexion.TabIndex = 2;
            // 
            // pictureBoxEstadoConexion
            // 
            this.pictureBoxEstadoConexion.BackColor = System.Drawing.Color.Red;
            this.pictureBoxEstadoConexion.Location = new System.Drawing.Point(230, 200);
            this.pictureBoxEstadoConexion.Name = "pictureBoxEstadoConexion";
            this.pictureBoxEstadoConexion.Size = new System.Drawing.Size(20, 20);
            this.pictureBoxEstadoConexion.TabIndex = 7;
            this.pictureBoxEstadoConexion.TabStop = false;
            // 
            // lblEstadoConexion
            // 
            this.lblEstadoConexion.AutoSize = true;
            this.lblEstadoConexion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoConexion.ForeColor = System.Drawing.Color.White;
            this.lblEstadoConexion.Location = new System.Drawing.Point(20, 200);
            this.lblEstadoConexion.Name = "lblEstadoConexion";
            this.lblEstadoConexion.Size = new System.Drawing.Size(140, 17);
            this.lblEstadoConexion.TabIndex = 6;
            this.lblEstadoConexion.Text = "Estado: Desconectado";
            // 
            // btnActualizarPuertos
            // 
            this.btnActualizarPuertos.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnActualizarPuertos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizarPuertos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizarPuertos.ForeColor = System.Drawing.Color.White;
            this.btnActualizarPuertos.Location = new System.Drawing.Point(200, 90);
            this.btnActualizarPuertos.Name = "btnActualizarPuertos";
            this.btnActualizarPuertos.Size = new System.Drawing.Size(80, 30);
            this.btnActualizarPuertos.TabIndex = 5;
            this.btnActualizarPuertos.Text = "Actualizar";
            this.btnActualizarPuertos.UseVisualStyleBackColor = false;
            this.btnActualizarPuertos.Click += new System.EventHandler(this.btnActualizarPuertos_Click);
            // 
            // btnConectar
            // 
            this.btnConectar.BackColor = System.Drawing.Color.FromArgb(46, 183, 130);
            this.btnConectar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(46, 183, 130);
            this.btnConectar.FlatAppearance.BorderSize = 2;
            this.btnConectar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConectar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConectar.ForeColor = System.Drawing.Color.White;
            this.btnConectar.Location = new System.Drawing.Point(20, 140);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(260, 40);
            this.btnConectar.TabIndex = 4;
            this.btnConectar.Text = "CONECTAR";
            this.btnConectar.UseVisualStyleBackColor = false;
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            // 
            // comboBoxBaudRate
            // 
            this.comboBoxBaudRate.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.comboBoxBaudRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxBaudRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxBaudRate.ForeColor = System.Drawing.Color.White;
            this.comboBoxBaudRate.FormattingEnabled = true;
            this.comboBoxBaudRate.Location = new System.Drawing.Point(20, 90);
            this.comboBoxBaudRate.Name = "comboBoxBaudRate";
            this.comboBoxBaudRate.Size = new System.Drawing.Size(160, 24);
            this.comboBoxBaudRate.TabIndex = 3;
            // 
            // labelBaudRate
            // 
            this.labelBaudRate.AutoSize = true;
            this.labelBaudRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBaudRate.ForeColor = System.Drawing.Color.White;
            this.labelBaudRate.Location = new System.Drawing.Point(20, 70);
            this.labelBaudRate.Name = "labelBaudRate";
            this.labelBaudRate.Size = new System.Drawing.Size(100, 17);
            this.labelBaudRate.TabIndex = 2;
            this.labelBaudRate.Text = "Tasa Baudios:";
            // 
            // comboBoxPuertos
            // 
            this.comboBoxPuertos.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.comboBoxPuertos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxPuertos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxPuertos.ForeColor = System.Drawing.Color.White;
            this.comboBoxPuertos.FormattingEnabled = true;
            this.comboBoxPuertos.Location = new System.Drawing.Point(20, 30);
            this.comboBoxPuertos.Name = "comboBoxPuertos";
            this.comboBoxPuertos.Size = new System.Drawing.Size(160, 24);
            this.comboBoxPuertos.TabIndex = 1;
            // 
            // labelPuertoCOM
            // 
            this.labelPuertoCOM.AutoSize = true;
            this.labelPuertoCOM.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPuertoCOM.ForeColor = System.Drawing.Color.White;
            this.labelPuertoCOM.Location = new System.Drawing.Point(20, 10);
            this.labelPuertoCOM.Name = "labelPuertoCOM";
            this.labelPuertoCOM.Size = new System.Drawing.Size(85, 17);
            this.labelPuertoCOM.TabIndex = 0;
            this.labelPuertoCOM.Text = "Puerto COM:";
            // 
            // panelMonitoreo
            // 
            this.panelMonitoreo.BackColor = System.Drawing.Color.FromArgb(40, 40, 80);
            this.panelMonitoreo.Controls.Add(this.labelGraficoTemperatura);
            this.panelMonitoreo.Controls.Add(this.labelGraficoNivel);
            this.panelMonitoreo.Controls.Add(this.chartTemperatura);
            this.panelMonitoreo.Controls.Add(this.chartNivel);
            this.panelMonitoreo.Controls.Add(this.lblAltura);
            this.panelMonitoreo.Controls.Add(this.labelAltura);
            this.panelMonitoreo.Controls.Add(this.lblTemperatura);
            this.panelMonitoreo.Controls.Add(this.labelTemperatura);
            this.panelMonitoreo.Controls.Add(this.progressBarNivel);
            this.panelMonitoreo.Controls.Add(this.lblNivel);
            this.panelMonitoreo.Controls.Add(this.labelNivel);
            this.panelMonitoreo.Location = new System.Drawing.Point(660, 100);
            this.panelMonitoreo.Name = "panelMonitoreo";
            this.panelMonitoreo.Size = new System.Drawing.Size(600, 350);
            this.panelMonitoreo.TabIndex = 3;
            // 
            // labelGraficoTemperatura
            // 
            this.labelGraficoTemperatura.AutoSize = true;
            this.labelGraficoTemperatura.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelGraficoTemperatura.ForeColor = System.Drawing.Color.White;
            this.labelGraficoTemperatura.Location = new System.Drawing.Point(310, 170);
            this.labelGraficoTemperatura.Name = "labelGraficoTemperatura";
            this.labelGraficoTemperatura.Size = new System.Drawing.Size(150, 17);
            this.labelGraficoTemperatura.TabIndex = 10;
            this.labelGraficoTemperatura.Text = "Gráfico Temperatura:";
            // 
            // labelGraficoNivel
            // 
            this.labelGraficoNivel.AutoSize = true;
            this.labelGraficoNivel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelGraficoNivel.ForeColor = System.Drawing.Color.White;
            this.labelGraficoNivel.Location = new System.Drawing.Point(20, 170);
            this.labelGraficoNivel.Name = "labelGraficoNivel";
            this.labelGraficoNivel.Size = new System.Drawing.Size(107, 17);
            this.labelGraficoNivel.TabIndex = 9;
            this.labelGraficoNivel.Text = "Gráfico Nivel:";
            // 
            // chartTemperatura
            // 
            chartArea1.Name = "ChartArea1";
            this.chartTemperatura.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartTemperatura.Legends.Add(legend1);
            this.chartTemperatura.Location = new System.Drawing.Point(310, 190);
            this.chartTemperatura.Name = "chartTemperatura";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartTemperatura.Series.Add(series1);
            this.chartTemperatura.Size = new System.Drawing.Size(270, 140);
            this.chartTemperatura.TabIndex = 8;
            this.chartTemperatura.Text = "chart2";
            // 
            // chartNivel
            // 
            chartArea2.Name = "ChartArea1";
            this.chartNivel.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartNivel.Legends.Add(legend2);
            this.chartNivel.Location = new System.Drawing.Point(20, 190);
            this.chartNivel.Name = "chartNivel";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartNivel.Series.Add(series2);
            this.chartNivel.Size = new System.Drawing.Size(270, 140);
            this.chartNivel.TabIndex = 7;
            this.chartNivel.Text = "chart1";
            // 
            // lblAltura
            // 
            this.lblAltura.AutoSize = true;
            this.lblAltura.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAltura.ForeColor = System.Drawing.Color.FromArgb(155, 89, 182);
            this.lblAltura.Location = new System.Drawing.Point(450, 100);
            this.lblAltura.Name = "lblAltura";
            this.lblAltura.Size = new System.Drawing.Size(71, 37);
            this.lblAltura.TabIndex = 6;
            this.lblAltura.Text = "120";
            // 
            // labelAltura
            // 
            this.labelAltura.AutoSize = true;
            this.labelAltura.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAltura.ForeColor = System.Drawing.Color.White;
            this.labelAltura.Location = new System.Drawing.Point(450, 70);
            this.labelAltura.Name = "labelAltura";
            this.labelAltura.Size = new System.Drawing.Size(140, 20);
            this.labelAltura.TabIndex = 5;
            this.labelAltura.Text = "Altura Tanque (cm)";
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.AutoSize = true;
            this.lblTemperatura.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemperatura.ForeColor = System.Drawing.Color.FromArgb(255, 159, 67);
            this.lblTemperatura.Location = new System.Drawing.Point(310, 100);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(84, 37);
            this.lblTemperatura.TabIndex = 4;
            this.lblTemperatura.Text = "38.5";
            // 
            // labelTemperatura
            // 
            this.labelTemperatura.AutoSize = true;
            this.labelTemperatura.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTemperatura.ForeColor = System.Drawing.Color.White;
            this.labelTemperatura.Location = new System.Drawing.Point(310, 70);
            this.labelTemperatura.Name = "labelTemperatura";
            this.labelTemperatura.Size = new System.Drawing.Size(104, 20);
            this.labelTemperatura.TabIndex = 3;
            this.labelTemperatura.Text = "Temperatura:";
            // 
            // progressBarNivel
            // 
            this.progressBarNivel.Location = new System.Drawing.Point(20, 110);
            this.progressBarNivel.Name = "progressBarNivel";
            this.progressBarNivel.Size = new System.Drawing.Size(250, 30);
            this.progressBarNivel.TabIndex = 2;
            this.progressBarNivel.Value = 90;
            // 
            // lblNivel
            // 
            this.lblNivel.AutoSize = true;
            this.lblNivel.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNivel.ForeColor = System.Drawing.Color.FromArgb(0, 168, 255);
            this.lblNivel.Location = new System.Drawing.Point(20, 40);
            this.lblNivel.Name = "lblNivel";
            this.lblNivel.Size = new System.Drawing.Size(71, 37);
            this.lblNivel.TabIndex = 1;
            this.lblNivel.Text = "90%";
            // 
            // labelNivel
            // 
            this.labelNivel.AutoSize = true;
            this.labelNivel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNivel.ForeColor = System.Drawing.Color.White;
            this.labelNivel.Location = new System.Drawing.Point(20, 10);
            this.labelNivel.Name = "labelNivel";
            this.labelNivel.Size = new System.Drawing.Size(47, 20);
            this.labelNivel.TabIndex = 0;
            this.labelNivel.Text = "Nivel:";
            // 
            // panelAlarmas
            // 
            this.panelAlarmas.BackColor = System.Drawing.Color.FromArgb(40, 40, 80);
            this.panelAlarmas.Controls.Add(this.checkBoxSonidoAlarma);
            this.panelAlarmas.Controls.Add(this.btnSilenciarAlarma);
            this.panelAlarmas.Controls.Add(this.btnGuardarConfig);
            this.panelAlarmas.Controls.Add(this.lblAlarmaMax);
            this.panelAlarmas.Controls.Add(this.labelAlarmaMax);
            this.panelAlarmas.Controls.Add(this.trackBarAlarmaMax);
            this.panelAlarmas.Controls.Add(this.lblAlarmaMin);
            this.panelAlarmas.Controls.Add(this.labelAlarmaMin);
            this.panelAlarmas.Controls.Add(this.trackBarAlarmaMin);
            this.panelAlarmas.Controls.Add(this.labelAlarmas);
            this.panelAlarmas.Location = new System.Drawing.Point(660, 470);
            this.panelAlarmas.Name = "panelAlarmas";
            this.panelAlarmas.Size = new System.Drawing.Size(600, 180);
            this.panelAlarmas.TabIndex = 4;
            // 
            // checkBoxSonidoAlarma
            // 
            this.checkBoxSonidoAlarma.AutoSize = true;
            this.checkBoxSonidoAlarma.Checked = true;
            this.checkBoxSonidoAlarma.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxSonidoAlarma.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBoxSonidoAlarma.ForeColor = System.Drawing.Color.White;
            this.checkBoxSonidoAlarma.Location = new System.Drawing.Point(20, 140);
            this.checkBoxSonidoAlarma.Name = "checkBoxSonidoAlarma";
            this.checkBoxSonidoAlarma.Size = new System.Drawing.Size(137, 21);
            this.checkBoxSonidoAlarma.TabIndex = 9;
            this.checkBoxSonidoAlarma.Text = "Sonido de alarma";
            this.checkBoxSonidoAlarma.UseVisualStyleBackColor = true;
            // 
            // btnSilenciarAlarma
            // 
            this.btnSilenciarAlarma.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnSilenciarAlarma.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSilenciarAlarma.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSilenciarAlarma.ForeColor = System.Drawing.Color.White;
            this.btnSilenciarAlarma.Location = new System.Drawing.Point(200, 130);
            this.btnSilenciarAlarma.Name = "btnSilenciarAlarma";
            this.btnSilenciarAlarma.Size = new System.Drawing.Size(120, 40);
            this.btnSilenciarAlarma.TabIndex = 8;
            this.btnSilenciarAlarma.Text = "Silenciar Alarma";
            this.btnSilenciarAlarma.UseVisualStyleBackColor = false;
            this.btnSilenciarAlarma.Click += new System.EventHandler(this.btnSilenciarAlarma_Click);
            // 
            // btnGuardarConfig
            // 
            this.btnGuardarConfig.BackColor = System.Drawing.Color.FromArgb(0, 168, 255);
            this.btnGuardarConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarConfig.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarConfig.ForeColor = System.Drawing.Color.White;
            this.btnGuardarConfig.Location = new System.Drawing.Point(400, 130);
            this.btnGuardarConfig.Name = "btnGuardarConfig";
            this.btnGuardarConfig.Size = new System.Drawing.Size(180, 40);
            this.btnGuardarConfig.TabIndex = 7;
            this.btnGuardarConfig.Text = "GUARDAR CAMBIOS";
            this.btnGuardarConfig.UseVisualStyleBackColor = false;
            this.btnGuardarConfig.Click += new System.EventHandler(this.btnGuardarConfig_Click);
            // 
            // lblAlarmaMax
            // 
            this.lblAlarmaMax.AutoSize = true;
            this.lblAlarmaMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlarmaMax.ForeColor = System.Drawing.Color.White;
            this.lblAlarmaMax.Location = new System.Drawing.Point(520, 90);
            this.lblAlarmaMax.Name = "lblAlarmaMax";
            this.lblAlarmaMax.Size = new System.Drawing.Size(40, 24);
            this.lblAlarmaMax.TabIndex = 6;
            this.lblAlarmaMax.Text = "80%";
            // 
            // labelAlarmaMax
            // 
            this.labelAlarmaMax.AutoSize = true;
            this.labelAlarmaMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAlarmaMax.ForeColor = System.Drawing.Color.White;
            this.labelAlarmaMax.Location = new System.Drawing.Point(400, 70);
            this.labelAlarmaMax.Name = "labelAlarmaMax";
            this.labelAlarmaMax.Size = new System.Drawing.Size(82, 17);
            this.labelAlarmaMax.TabIndex = 5;
            this.labelAlarmaMax.Text = "Máximo %:";
            // 
            // trackBarAlarmaMax
            // 
            this.trackBarAlarmaMax.Location = new System.Drawing.Point(400, 90);
            this.trackBarAlarmaMax.Maximum = 100;
            this.trackBarAlarmaMax.Name = "trackBarAlarmaMax";
            this.trackBarAlarmaMax.Size = new System.Drawing.Size(120, 45);
            this.trackBarAlarmaMax.TabIndex = 4;
            this.trackBarAlarmaMax.Value = 80;
            this.trackBarAlarmaMax.Scroll += new System.EventHandler(this.trackBarAlarmaMax_Scroll);
            // 
            // lblAlarmaMin
            // 
            this.lblAlarmaMin.AutoSize = true;
            this.lblAlarmaMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlarmaMin.ForeColor = System.Drawing.Color.White;
            this.lblAlarmaMin.Location = new System.Drawing.Point(240, 90);
            this.lblAlarmaMin.Name = "lblAlarmaMin";
            this.lblAlarmaMin.Size = new System.Drawing.Size(40, 24);
            this.lblAlarmaMin.TabIndex = 3;
            this.lblAlarmaMin.Text = "20%";
            // 
            // labelAlarmaMin
            // 
            this.labelAlarmaMin.AutoSize = true;
            this.labelAlarmaMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAlarmaMin.ForeColor = System.Drawing.Color.White;
            this.labelAlarmaMin.Location = new System.Drawing.Point(120, 70);
            this.labelAlarmaMin.Name = "labelAlarmaMin";
            this.labelAlarmaMin.Size = new System.Drawing.Size(77, 17);
            this.labelAlarmaMin.TabIndex = 2;
            this.labelAlarmaMin.Text = "Mínimo %:";
            // 
            // trackBarAlarmaMin
            // 
            this.trackBarAlarmaMin.Location = new System.Drawing.Point(120, 90);
            this.trackBarAlarmaMin.Maximum = 100;
            this.trackBarAlarmaMin.Name = "trackBarAlarmaMin";
            this.trackBarAlarmaMin.Size = new System.Drawing.Size(120, 45);
            this.trackBarAlarmaMin.TabIndex = 1;
            this.trackBarAlarmaMin.Value = 20;
            this.trackBarAlarmaMin.Scroll += new System.EventHandler(this.trackBarAlarmaMin_Scroll);
            // 
            // labelAlarmas
            // 
            this.labelAlarmas.AutoSize = true;
            this.labelAlarmas.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAlarmas.ForeColor = System.Drawing.Color.White;
            this.labelAlarmas.Location = new System.Drawing.Point(20, 20);
            this.labelAlarmas.Name = "labelAlarmas";
            this.labelAlarmas.Size = new System.Drawing.Size(200, 24);
            this.labelAlarmas.TabIndex = 0;
            this.labelAlarmas.Text = "CONFIGURACIÓN:";
            // 
            // panelLEDs
            // 
            this.panelLEDs.BackColor = System.Drawing.Color.FromArgb(40, 40, 80);
            this.panelLEDs.Controls.Add(this.btnLED3);
            this.panelLEDs.Controls.Add(this.btnLED2);
            this.panelLEDs.Controls.Add(this.btnLED1);
            this.panelLEDs.Controls.Add(this.labelLEDs);
            this.panelLEDs.Location = new System.Drawing.Point(340, 370);
            this.panelLEDs.Name = "panelLEDs";
            this.panelLEDs.Size = new System.Drawing.Size(300, 150);
            this.panelLEDs.TabIndex = 5;
            // 
            // btnLED3
            // 
            this.btnLED3.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnLED3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLED3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLED3.ForeColor = System.Drawing.Color.White;
            this.btnLED3.Location = new System.Drawing.Point(200, 80);
            this.btnLED3.Name = "btnLED3";
            this.btnLED3.Size = new System.Drawing.Size(80, 40);
            this.btnLED3.TabIndex = 3;
            this.btnLED3.Text = "ENCENDER";
            this.btnLED3.UseVisualStyleBackColor = false;
            this.btnLED3.Click += new System.EventHandler(this.btnLED3_Click);
            // 
            // btnLED2
            // 
            this.btnLED2.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnLED2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLED2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLED2.ForeColor = System.Drawing.Color.White;
            this.btnLED2.Location = new System.Drawing.Point(110, 80);
            this.btnLED2.Name = "btnLED2";
            this.btnLED2.Size = new System.Drawing.Size(80, 40);
            this.btnLED2.TabIndex = 2;
            this.btnLED2.Text = "ENCENDER";
            this.btnLED2.UseVisualStyleBackColor = false;
            this.btnLED2.Click += new System.EventHandler(this.btnLED2_Click);
            // 
            // btnLED1
            // 
            this.btnLED1.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btnLED1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLED1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLED1.ForeColor = System.Drawing.Color.White;
            this.btnLED1.Location = new System.Drawing.Point(20, 80);
            this.btnLED1.Name = "btnLED1";
            this.btnLED1.Size = new System.Drawing.Size(80, 40);
            this.btnLED1.TabIndex = 1;
            this.btnLED1.Text = "ENCENDER";
            this.btnLED1.UseVisualStyleBackColor = false;
            this.btnLED1.Click += new System.EventHandler(this.btnLED1_Click);
            // 
            // labelLEDs
            // 
            this.labelLEDs.AutoSize = true;
            this.labelLEDs.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLEDs.ForeColor = System.Drawing.Color.White;
            this.labelLEDs.Location = new System.Drawing.Point(20, 20);
            this.labelLEDs.Name = "labelLEDs";
            this.labelLEDs.Size = new System.Drawing.Size(155, 24);
            this.labelLEDs.TabIndex = 0;
            this.labelLEDs.Text = "CONTROL LEDS:";
            // 
            // panelEstado
            // 
            this.panelEstado.BackColor = System.Drawing.Color.FromArgb(40, 40, 80);
            this.panelEstado.Controls.Add(this.panelLEDMax);
            this.panelEstado.Controls.Add(this.panelLEDFallo);
            this.panelEstado.Controls.Add(this.panelLEDNormal);
            this.panelEstado.Controls.Add(this.panelLEDMin);
            this.panelEstado.Controls.Add(this.labelEstado);
            this.panelEstado.Location = new System.Drawing.Point(340, 540);
            this.panelEstado.Name = "panelEstado";
            this.panelEstado.Size = new System.Drawing.Size(300, 200);
            this.panelEstado.TabIndex = 6;
            // 
            // panelLEDMax
            // 
            this.panelLEDMax.BackColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.panelLEDMax.Controls.Add(this.lblLEDMax);
            this.panelLEDMax.Location = new System.Drawing.Point(160, 120);
            this.panelLEDMax.Name = "panelLEDMax";
            this.panelLEDMax.Size = new System.Drawing.Size(120, 60);
            this.panelLEDMax.TabIndex = 4;
            // 
            // lblLEDMax
            // 
            this.lblLEDMax.AutoSize = true;
            this.lblLEDMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLEDMax.ForeColor = System.Drawing.Color.White;
            this.lblLEDMax.Location = new System.Drawing.Point(30, 20);
            this.lblLEDMax.Name = "lblLEDMax";
            this.lblLEDMax.Size = new System.Drawing.Size(66, 17);
            this.lblLEDMax.TabIndex = 0;
            this.lblLEDMax.Text = "MÁXIMO";
            // 
            // panelLEDFallo
            // 
            this.panelLEDFallo.BackColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.panelLEDFallo.Controls.Add(this.lblLEDFallo);
            this.panelLEDFallo.Location = new System.Drawing.Point(20, 120);
            this.panelLEDFallo.Name = "panelLEDFallo";
            this.panelLEDFallo.Size = new System.Drawing.Size(120, 60);
            this.panelLEDFallo.TabIndex = 3;
            // 
            // lblLEDFallo
            // 
            this.lblLEDFallo.AutoSize = true;
            this.lblLEDFallo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLEDFallo.ForeColor = System.Drawing.Color.White;
            this.lblLEDFallo.Location = new System.Drawing.Point(40, 20);
            this.lblLEDFallo.Name = "lblLEDFallo";
            this.lblLEDFallo.Size = new System.Drawing.Size(48, 17);
            this.lblLEDFallo.TabIndex = 0;
            this.lblLEDFallo.Text = "FALLO";
            // 
            // panelLEDNormal
            // 
            this.panelLEDNormal.BackColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.panelLEDNormal.Controls.Add(this.lblLEDNormal);
            this.panelLEDNormal.Location = new System.Drawing.Point(160, 50);
            this.panelLEDNormal.Name = "panelLEDNormal";
            this.panelLEDNormal.Size = new System.Drawing.Size(120, 60);
            this.panelLEDNormal.TabIndex = 2;
            // 
            // lblLEDNormal
            // 
            this.lblLEDNormal.AutoSize = true;
            this.lblLEDNormal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLEDNormal.ForeColor = System.Drawing.Color.White;
            this.lblLEDNormal.Location = new System.Drawing.Point(40, 20);
            this.lblLEDNormal.Name = "lblLEDNormal";
            this.lblLEDNormal.Size = new System.Drawing.Size(47, 17);
            this.lblLEDNormal.TabIndex = 0;
            this.lblLEDNormal.Text = "NIVEL";
            // 
            // panelLEDMin
            // 
            this.panelLEDMin.BackColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.panelLEDMin.Controls.Add(this.lblLEDMin);
            this.panelLEDMin.Location = new System.Drawing.Point(20, 50);
            this.panelLEDMin.Name = "panelLEDMin";
            this.panelLEDMin.Size = new System.Drawing.Size(120, 60);
            this.panelLEDMin.TabIndex = 1;
            // 
            // lblLEDMin
            // 
            this.lblLEDMin.AutoSize = true;
            this.lblLEDMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLEDMin.ForeColor = System.Drawing.Color.White;
            this.lblLEDMin.Location = new System.Drawing.Point(40, 20);
            this.lblLEDMin.Name = "lblLEDMin";
            this.lblLEDMin.Size = new System.Drawing.Size(55, 17);
            this.lblLEDMin.TabIndex = 0;
            this.lblLEDMin.Text = "MÍNIMO";
            // 
            // labelEstado
            // 
            this.labelEstado.AutoSize = true;
            this.labelEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEstado.ForeColor = System.Drawing.Color.White;
            this.labelEstado.Location = new System.Drawing.Point(20, 20);
            this.labelEstado.Name = "labelEstado";
            this.labelEstado.Size = new System.Drawing.Size(100, 24);
            this.labelEstado.TabIndex = 0;
            this.labelEstado.Text = "ESTADO:";
            // 
            // panelReloj
            // 
            this.panelReloj.BackColor = System.Drawing.Color.FromArgb(40, 40, 80);
            this.panelReloj.Controls.Add(this.lblHora);
            this.panelReloj.Controls.Add(this.lblFecha);
            this.panelReloj.Location = new System.Drawing.Point(20, 620);
            this.panelReloj.Name = "panelReloj";
            this.panelReloj.Size = new System.Drawing.Size(300, 120);
            this.panelReloj.TabIndex = 7;
            // 
            // lblHora
            // 
            this.lblHora.AutoSize = true;
            this.lblHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.ForeColor = System.Drawing.Color.FromArgb(0, 255, 234);
            this.lblHora.Location = new System.Drawing.Point(20, 60);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(143, 37);
            this.lblHora.TabIndex = 1;
            this.lblHora.Text = "23:41:12";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(76, 223, 255);
            this.lblFecha.Location = new System.Drawing.Point(20, 20);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(220, 29);
            this.lblFecha.TabIndex = 0;
            this.lblFecha.Text = "02-DIC.-2025";
            // 
            // timerReloj
            // 
            this.timerReloj.Interval = 1000;
            this.timerReloj.Tick += new System.EventHandler(this.timerReloj_Tick);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 758);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1280, 22);
            this.statusStrip1.TabIndex = 8;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(95, 17);
            this.toolStripStatusLabel.Text = "Sistema listo";
            // 
            // serialPort1
            // 
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(20, 20, 40);
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panelReloj);
            this.Controls.Add(this.panelEstado);
            this.Controls.Add(this.panelLEDs);
            this.Controls.Add(this.panelAlarmas);
            this.Controls.Add(this.panelMonitoreo);
            this.Controls.Add(this.panelConexion);
            this.Controls.Add(this.panelEquipo);
            this.Controls.Add(this.panelTitulo);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Monitoreo para Tanques - HMI Profesional";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OnFormClosing);
            this.panelTitulo.ResumeLayout(false);
            this.panelTitulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.panelEquipo.ResumeLayout(false);
            this.panelEquipo.PerformLayout();
            this.panelIntegrantes.ResumeLayout(false);
            this.panelIntegrantes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIntegrante5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIntegrante4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIntegrante3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIntegrante2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxIntegrante1)).EndInit();
            this.panelConexion.ResumeLayout(false);
            this.panelConexion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEstadoConexion)).EndInit();
            this.panelMonitoreo.ResumeLayout(false);
            this.panelMonitoreo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTemperatura)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartNivel)).EndInit();
            this.panelAlarmas.ResumeLayout(false);
            this.panelAlarmas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarAlarmaMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarAlarmaMin)).EndInit();
            this.panelLEDs.ResumeLayout(false);
            this.panelLEDs.PerformLayout();
            this.panelEstado.ResumeLayout(false);
            this.panelEstado.PerformLayout();
            this.panelLEDMax.ResumeLayout(false);
            this.panelLEDMax.PerformLayout();
            this.panelLEDFallo.ResumeLayout(false);
            this.panelLEDFallo.PerformLayout();
            this.panelLEDNormal.ResumeLayout(false);
            this.panelLEDNormal.PerformLayout();
            this.panelLEDMin.ResumeLayout(false);
            this.panelLEDMin.PerformLayout();
            this.panelReloj.ResumeLayout(false);
            this.panelReloj.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}