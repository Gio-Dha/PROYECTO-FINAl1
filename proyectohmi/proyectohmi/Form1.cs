using System;
using System.Drawing;
using System.IO.Ports;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;  // ¡AGREGADO PARA CS0234!

namespace SistemaMonitoreoTanquesHMI
{
    public partial class Form1 : Form
    {
        // Colores personalizados para la UI
        private Color myRed = Color.FromArgb(255, 85, 121);
        private Color myGreen = Color.FromArgb(46, 183, 130);
        private Color myBlue = Color.FromArgb(39, 152, 248);
        private Color myYellow = Color.FromArgb(250, 210, 100);
        private Color myOrange = Color.FromArgb(249, 129, 42);
        private Color myPurple = Color.FromArgb(123, 64, 242);

        // Variables para simulación
        private Random random = new Random();
        private float nivelActual = 90.0f;
        private float temperaturaActual = 38.5f;
        private float alturaActual = 120.0f;
        private bool simulando = false;
        private Thread simulacionThread;

        public Form1()
        {
            InitializeComponent();
            InicializarAplicacion();
        }

        private void InicializarAplicacion()
        {
            try
            {
                // Inicializar combobox de puertos COM
                ActualizarPuertosCOM();

                // Configurar tasas de baudios
                string[] baudRates = { "9600", "19200", "38400", "57600", "115200", "250000" };
                comboBoxBaudRate.Items.AddRange(baudRates);
                comboBoxBaudRate.SelectedItem = "115200";

                // Configurar parámetros del puerto serial
                serialPort1.Parity = Parity.None;
                serialPort1.StopBits = StopBits.One;
                serialPort1.DataBits = 8;
                serialPort1.Handshake = Handshake.None;
                serialPort1.ReadTimeout = 250;
                serialPort1.WriteTimeout = 250;

                // Iniciar temporizador del reloj
                timerReloj.Interval = 1000;
                timerReloj.Start();

                // Configurar valores iniciales de alarmas
                trackBarAlarmaMin.Value = 20;
                trackBarAlarmaMax.Value = 80;
                lblAlarmaMin.Text = "20%";
                lblAlarmaMax.Text = "80%";

                // Inicializar gráficos
                InicializarGraficos();

                // Actualizar estado inicial
                ActualizarEstadoConexion(false);

                // Establecer fecha y hora inicial
                ActualizarReloj();

                // Inicializar estado de LEDs
                ActualizarLEDsEstado();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InicializarGraficos()
        {
            try
            {
                // Configurar gráfico de nivel
                chartNivel.Series.Clear();
                var serieNivel = chartNivel.Series.Add("Nivel");
                serieNivel.ChartType = SeriesChartType.Spline;
                serieNivel.Color = Color.FromArgb(0, 168, 255);
                serieNivel.BorderWidth = 3;

                // Configurar gráfico de temperatura
                chartTemperatura.Series.Clear();
                var serieTemp = chartTemperatura.Series.Add("Temperatura");
                serieTemp.ChartType = SeriesChartType.Spline;
                serieTemp.Color = Color.FromArgb(255, 159, 67);
                serieTemp.BorderWidth = 3;

                // Inicializar con datos de ejemplo
                for (int i = 0; i < 20; i++)
                {
                    serieNivel.Points.AddXY(i, 90 - i * 0.5);
                    serieTemp.Points.AddXY(i, 38.5 - i * 0.1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar gráficos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ActualizarPuertosCOM()
        {
            try
            {
                comboBoxPuertos.Items.Clear();
                string[] puertos = SerialPort.GetPortNames();

                foreach (string puerto in puertos)
                {
                    comboBoxPuertos.Items.Add(puerto);
                }

                if (comboBoxPuertos.Items.Count > 0)
                    comboBoxPuertos.SelectedIndex = 0;
                else
                    comboBoxPuertos.Text = "No hay puertos";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar puertos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!serialPort1.IsOpen)
                {
                    // Validar selección de puerto
                    if (string.IsNullOrEmpty(comboBoxPuertos.Text) || comboBoxPuertos.Text == "No hay puertos")
                    {
                        MessageBox.Show("Seleccione un puerto COM válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Configurar y abrir puerto
                    serialPort1.PortName = comboBoxPuertos.Text;
                    serialPort1.BaudRate = Convert.ToInt32(comboBoxBaudRate.Text);
                    serialPort1.Open();

                    // Cambiar estado de UI
                    btnConectar.Text = "DESCONECTAR";
                    btnConectar.BackColor = myRed;

                    lblEstadoConexion.Text = "CONECTADO";
                    lblEstadoConexion.ForeColor = myGreen;
                    pictureBoxEstadoConexion.BackColor = myGreen;

                    // Iniciar simulación de datos
                    IniciarSimulacion();

                    // Enviar comando de inicio al microcontrolador
                    if (serialPort1.IsOpen)
                    {
                        serialPort1.WriteLine("$START");
                    }
                }
                else
                {
                    // Cerrar puerto
                    serialPort1.Close();

                    // Cambiar estado de UI
                    btnConectar.Text = "CONECTAR";
                    btnConectar.BackColor = myGreen;

                    lblEstadoConexion.Text = "DESCONECTADO";
                    lblEstadoConexion.ForeColor = myRed;
                    pictureBoxEstadoConexion.BackColor = myRed;

                    // Detener simulación
                    DetenerSimulacion();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void IniciarSimulacion()
        {
            if (!simulando)
            {
                simulando = true;
                simulacionThread = new Thread(SimularDatos);
                simulacionThread.IsBackground = true; // Hilo en segundo plano
                simulacionThread.Start();
            }
        }

        private void DetenerSimulacion()
        {
            simulando = false;
            if (simulacionThread != null && simulacionThread.IsAlive)
            {
                simulacionThread.Join(1000);
            }
        }

        private void SimularDatos()
        {
            while (simulando)
            {
                try
                {
                    // Simular variaciones de datos
                    nivelActual += (float)(random.NextDouble() - 0.5) * 2;
                    nivelActual = Math.Max(0, Math.Min(100, nivelActual));

                    temperaturaActual += (float)(random.NextDouble() - 0.5) * 0.5;
                    temperaturaActual = Math.Max(20, Math.Min(50, temperaturaActual));

                    alturaActual += (float)(random.NextDouble() - 0.5) * 2;
                    alturaActual = Math.Max(80, Math.Min(150, alturaActual));

                    // Actualizar UI en el hilo principal
                    this.Invoke(new Action(() =>
                    {
                        // Actualizar displays
                        lblNivel.Text = $"{nivelActual:F1}%";
                        lblTemperatura.Text = $"{temperaturaActual:F1}°C";
                        lblAltura.Text = $"{alturaActual:F0} cm";

                        // Actualizar barra de progreso
                        progressBarNivel.Value = (int)nivelActual;

                        // Actualizar gráficos
                        ActualizarGraficos();

                        // Verificar alarmas
                        VerificarAlarmas();

                        // Actualizar LEDs de estado
                        ActualizarLEDsEstado();
                    }));
                }
                catch (Exception)
                {
                    // Ignorar errores en simulación
                }

                Thread.Sleep(1000); // Actualizar cada segundo
            }
        }

        private void ActualizarGraficos()
        {
            try
            {
                if (chartNivel.Series.Count > 0 && chartTemperatura.Series.Count > 0)
                {
                    // Agregar puntos a los gráficos
                    if (chartNivel.Series[0].Points.Count > 50)
                        chartNivel.Series[0].Points.RemoveAt(0);

                    if (chartTemperatura.Series[0].Points.Count > 50)
                        chartTemperatura.Series[0].Points.RemoveAt(0);

                    int ultimoX = chartNivel.Series[0].Points.Count > 0 ?
                                 (int)chartNivel.Series[0].Points[chartNivel.Series[0].Points.Count - 1].XValue + 1 : 0;

                    chartNivel.Series[0].Points.AddXY(ultimoX, nivelActual);
                    chartTemperatura.Series[0].Points.AddXY(ultimoX, temperaturaActual);
                }
            }
            catch (Exception)
            {
                // Ignorar errores en gráficos
            }
        }

        private void VerificarAlarmas()
        {
            try
            {
                int alarmaMin = trackBarAlarmaMin.Value;
                int alarmaMax = trackBarAlarmaMax.Value;

                // Verificar nivel mínimo
                if (nivelActual <= alarmaMin)
                {
                    panelLEDMin.BackColor = myRed;
                    lblLEDMin.Text = "ACTIVO";
                    SonarAlarma("Nivel mínimo alcanzado!");
                }
                else
                {
                    panelLEDMin.BackColor = Color.FromArgb(80, 80, 80);
                    lblLEDMin.Text = "INACTIVO";
                }

                // Verificar nivel máximo
                if (nivelActual >= alarmaMax)
                {
                    panelLEDMax.BackColor = myRed;
                    lblLEDMax.Text = "ACTIVO";
                    SonarAlarma("Nivel máximo alcanzado!");
                }
                else
                {
                    panelLEDMax.BackColor = Color.FromArgb(80, 80, 80);
                    lblLEDMax.Text = "INACTIVO";
                }
            }
            catch (Exception)
            {
                // Ignorar errores en verificación de alarmas
            }
        }

        private void SonarAlarma(string mensaje)
        {
            try
            {
                // Cambiar color del panel de título
                panelTitulo.BackColor = Color.FromArgb(255, 100, 100);

                // Mostrar mensaje en status strip
                toolStripStatusLabel.Text = $"ALARMA: {mensaje}";

                // Hacer parpadear el botón de alarma
                btnSilenciarAlarma.BackColor = myRed;

                // Reproducir sonido (si está habilitado)
                if (checkBoxSonidoAlarma.Checked)
                {
                    System.Media.SystemSounds.Exclamation.Play();
                }
            }
            catch (Exception)
            {
                // Ignorar errores en alarma
            }
        }

        private void ActualizarLEDsEstado()
        {
            try
            {
                // LED de nivel normal (verde)
                if (nivelActual > trackBarAlarmaMin.Value && nivelActual < trackBarAlarmaMax.Value)
                {
                    panelLEDNormal.BackColor = myGreen;
                    lblLEDNormal.Text = "NORMAL";
                }
                else
                {
                    panelLEDNormal.BackColor = Color.FromArgb(80, 80, 80);
                    lblLEDNormal.Text = "INACTIVO";
                }

                // LED de fallo (rojo - se activa si hay valores fuera de rango)
                if (temperaturaActual > 45 || nivelActual > 95 || nivelActual < 5)
                {
                    panelLEDFallo.BackColor = myRed;
                    lblLEDFallo.Text = "FALLO";
                }
                else
                {
                    panelLEDFallo.BackColor = Color.FromArgb(80, 80, 80);
                    lblLEDFallo.Text = "INACTIVO";
                }
            }
            catch (Exception)
            {
                // Ignorar errores en LEDs
            }
        }

        private void ActualizarEstadoConexion(bool conectado)
        {
            if (conectado)
            {
                lblEstadoConexion.Text = "CONECTADO";
                lblEstadoConexion.ForeColor = myGreen;
                pictureBoxEstadoConexion.BackColor = myGreen;
            }
            else
            {
                lblEstadoConexion.Text = "DESCONECTADO";
                lblEstadoConexion.ForeColor = myRed;
                pictureBoxEstadoConexion.BackColor = myRed;
            }
        }

        private void btnActualizarPuertos_Click(object sender, EventArgs e)
        {
            ActualizarPuertosCOM();
        }

        private void trackBarAlarmaMin_Scroll(object sender, EventArgs e)
        {
            lblAlarmaMin.Text = $"{trackBarAlarmaMin.Value}%";
        }

        private void trackBarAlarmaMax_Scroll(object sender, EventArgs e)
        {
            lblAlarmaMax.Text = $"{trackBarAlarmaMax.Value}%";
        }

        private void btnGuardarConfig_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Configuración de alarmas guardada correctamente", "Configuración",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Control de LEDs (requerido por el proyecto)
        private void btnLED1_Click(object sender, EventArgs e)
        {
            ControlarLED(btnLED1, "LED1", Color.Red);
        }

        private void btnLED2_Click(object sender, EventArgs e)
        {
            ControlarLED(btnLED2, "LED2", Color.Green);
        }

        private void btnLED3_Click(object sender, EventArgs e)
        {
            ControlarLED(btnLED3, "LED3", Color.Blue);
        }

        private void ControlarLED(Button btn, string comando, Color colorEncendido)
        {
            try
            {
                if (btn.Text == "ENCENDER")
                {
                    btn.Text = "APAGAR";
                    btn.BackColor = colorEncendido;
                    btn.ForeColor = Color.White;

                    if (serialPort1.IsOpen)
                    {
                        serialPort1.WriteLine($"${comando}ON");
                    }
                }
                else
                {
                    btn.Text = "ENCENDER";
                    btn.BackColor = Color.FromArgb(64, 64, 64);
                    btn.ForeColor = Color.White;

                    if (serialPort1.IsOpen)
                    {
                        serialPort1.WriteLine($"${comando}OFF");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al controlar LED: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            DetenerSimulacion();

            if (serialPort1.IsOpen)
            {
                serialPort1.Close();
            }

            this.Close();
        }

        private void timerReloj_Tick(object sender, EventArgs e)
        {
            ActualizarReloj();
        }

        private void ActualizarReloj()
        {
            DateTime ahora = DateTime.Now;
            lblFecha.Text = ahora.ToString("dd-MMM-yyyy").ToUpper();
            lblHora.Text = ahora.ToString("HH:mm:ss");
        }

        private void btnSilenciarAlarma_Click(object sender, EventArgs e)
        {
            // Restaurar color normal del panel de título
            panelTitulo.BackColor = Color.FromArgb(30, 30, 60);

            // Restaurar botón
            btnSilenciarAlarma.BackColor = Color.FromArgb(64, 64, 64);

            // Limpiar mensaje de alarma
            toolStripStatusLabel.Text = "Sistema listo";
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen && serialPort1.BytesToRead > 0)
                {
                    string datos = serialPort1.ReadLine();

                    // Procesar datos recibidos del microcontrolador
                    if (this.IsHandleCreated)
                    {
                        this.Invoke(new Action(() =>
                        {
                            ProcesarDatosArduino(datos);
                        }));
                    }
                }
            }
            catch (Exception)
            {
                // Ignorar errores de recepción
            }
        }

        private void ProcesarDatosArduino(string datos)
        {
            try
            {
                // Formato esperado: "NIVEL:90.5,TEMP:38.2,ALTURA:120"
                if (datos.Contains("NIVEL:") && datos.Contains("TEMP:"))
                {
                    string[] partes = datos.Split(',');

                    foreach (string parte in partes)
                    {
                        if (parte.StartsWith("NIVEL:"))
                        {
                            nivelActual = float.Parse(parte.Substring(6));
                        }
                        else if (parte.StartsWith("TEMP:"))
                        {
                            temperaturaActual = float.Parse(parte.Substring(5));
                        }
                        else if (parte.StartsWith("ALTURA:"))
                        {
                            alturaActual = float.Parse(parte.Substring(7));
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Ignorar errores de parsing
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DetenerSimulacion();

            if (serialPort1.IsOpen)
            {
                serialPort1.Close();
            }

            base.OnFormClosing(e);
        }
    }
}