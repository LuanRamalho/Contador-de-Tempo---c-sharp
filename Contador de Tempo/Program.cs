using System;
using System.Drawing;
using System.Windows.Forms;

namespace ContadorInfinito
{
    public class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ContadorForm());
        }
    }

    public class ContadorForm : Form
    {
        private Label lblTitulos;
        private Label lblCronometro;
        private Button btnIniciar;
        private System.Windows.Forms.Timer timerContador;
        
        private int totalSegundos = 0;

        public ContadorForm()
        {
            ConfigurarInterface();
        }

        private void ConfigurarInterface()
        {
            // Configurações da Janela Principal
            this.Text = "Cronômetro Progressivo Infinito";
            this.Size = new Size(450, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 30); // Fundo Grafite Escuro
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Label dos Títulos (Hora | Minuto | Segundo)
            lblTitulos = new Label();
            lblTitulos.Text = "HORA   |   MINUTO   |   SEGUNDO";
            lblTitulos.Bounds = new Rectangle(0, 40, 450, 30);
            lblTitulos.ForeColor = Color.Cyan;
            lblTitulos.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitulos.TextAlign = ContentAlignment.MiddleCenter;

            // Label do Cronômetro (00:00:00)
            lblCronometro = new Label();
            lblCronometro.Text = "00:00:00";
            lblCronometro.Bounds = new Rectangle(0, 70, 450, 80);
            lblCronometro.ForeColor = Color.Chartreuse; // Verde limão vibrante
            lblCronometro.Font = new Font("Consolas", 48, FontStyle.Bold);
            lblCronometro.TextAlign = ContentAlignment.MiddleCenter;

            // Botão Iniciar
            btnIniciar = new Button();
            btnIniciar.Text = "INICIAR CONTAGEM";
            btnIniciar.Bounds = new Rectangle(125, 170, 200, 50);
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.BackColor = Color.DeepPink;
            btnIniciar.ForeColor = Color.White;
            btnIniciar.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnIniciar.Cursor = Cursors.Hand;
            btnIniciar.FlatAppearance.BorderSize = 0;
            btnIniciar.Click += BtnIniciar_Click;

            // Configuração do Timer
            timerContador = new System.Windows.Forms.Timer();
            timerContador.Interval = 1000; // 1 segundo
            timerContador.Tick += TimerContador_Tick;

            // Adicionando controles ao formulário
            this.Controls.Add(lblTitulos);
            this.Controls.Add(lblCronometro);
            this.Controls.Add(btnIniciar);
        }

        private void BtnIniciar_Click(object sender, EventArgs e)
        {
            if (!timerContador.Enabled)
            {
                timerContador.Start();
                btnIniciar.Text = "CONTANDO...";
                btnIniciar.Enabled = false; // Desabilita para manter o foco na contagem
                btnIniciar.BackColor = Color.Gray;
            }
        }

        private void TimerContador_Tick(object sender, EventArgs e)
        {
            totalSegundos++;

            // Cálculos de tempo
            TimeSpan tempo = TimeSpan.FromSeconds(totalSegundos);
            
            // Formatação: horas podem crescer infinitamente (ex: 100:30:15)
            string tempoFormatado = string.Format("{0:D2}:{1:D2}:{2:D2}", 
                (int)tempo.TotalHours, 
                tempo.Minutes, 
                tempo.Seconds);

            lblCronometro.Text = tempoFormatado;

            // Efeito visual: muda a cor do texto a cada segundo para ficar "bem colorido"
            Random rnd = new Random();
            lblTitulos.ForeColor = Color.FromArgb(rnd.Next(150, 255), rnd.Next(150, 255), rnd.Next(150, 255));
        }
    }
}