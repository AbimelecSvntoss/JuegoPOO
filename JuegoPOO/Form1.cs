using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace JuegoPOO
{
    public partial class Form1 : Form
    {
        private List<Personaje> personajes;
        private Personaje? jugador;
        private Personaje? enemigo;
        private Random rnd = new Random();

        private System.Windows.Forms.Timer animTimer = new System.Windows.Forms.Timer();
        private int animOffset = 0;
        private bool animSubiendo = false;
        private int posYJugador;  // posición Y original del picJugador
        private int posYEnemigo;  // posición Y original del picEnemigo

        public Form1()
        {
            InitializeComponent();

            // Guardar posiciones originales
            posYJugador = picJugador.Location.Y;
            posYEnemigo = picEnemigo.Location.Y;

            // Configurar animación
            animTimer.Interval = 50; // 50ms = ~20fps
            animTimer.Tick += AnimTimer_Tick;
            animTimer.Start();

            // Inicializar personajes
            personajes = new List<Personaje>
            {
                new Guerrero(),
                new Mago(),
                new Arquero()

            };

            cmbPersonaje.DisplayMember = "Nombre";
            cmbPersonaje.DataSource = personajes;
            if (cmbPersonaje.Items.Count > 0) cmbPersonaje.SelectedIndex = 0;

            // configurar txtLog
            txtLog.Multiline = true;
            txtLog.ScrollBars = ScrollBars.Vertical;

            // eventos
            btnAtacar.Click += btnAtacar_Click;
            btnCrear.Click += btnCrear_Click;
            btnEspecial.Click += btnEspecial_Click;

            btnAtacar.Enabled = false;
            btnEspecial.Enabled = false;
        }
        //animacion para los personajes
        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            if (animOffset >= 8) animSubiendo = true;
            if (animOffset <= 0) animSubiendo = false;

            animOffset += animSubiendo ? -1 : 1;

            picJugador.Location = new Point(picJugador.Location.X, posYJugador + animOffset);
            picEnemigo.Location = new Point(picEnemigo.Location.X, posYEnemigo - animOffset);
        }
        private void cmbPersonaje_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPersonaje.SelectedItem is Personaje p)
            {
                jugador = p;
                lblJugador.Text = p.Nombre;
                lblVidaJugador.Text = $"Vida: {p.Vida}";
                pvVidaJugador.Maximum = Math.Max(1, p.Vida);
                pvVidaJugador.Value = Math.Max(0, Math.Min(pvVidaJugador.Maximum, p.Vida));

                if (File.Exists(p.ImagenRuta))
                {
                    picJugador.Image = Image.FromFile(p.ImagenRuta);
                }
            }
        }

        private void AppendLog(string linea)
        {
            if (string.IsNullOrEmpty(linea)) return;
            txtLog.AppendText(linea + Environment.NewLine);
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
        }

        private void btnCrear_Click(object? sender, EventArgs e)
        {
            if (jugador == null) return;
            jugador.Vida = jugador.VidaMaxima;

            enemigo = new Personaje("Enemigo", 80, 10, "Imagenes\\Enemigo.png");

            //verificar y cargar
            if (File.Exists(enemigo.ImagenRuta))
                picEnemigo.Image = Image.FromFile(enemigo.ImagenRuta);

            pbVidaEnemigo.Maximum = Math.Max(1, enemigo.Vida);
            pbVidaEnemigo.Value = Math.Max(0, Math.Min(pbVidaEnemigo.Maximum, enemigo.Vida));
            lblVidaEnemigo.Text = $"Enemigo: {enemigo.Nombre} - Vida: {enemigo.Vida}";
            AppendLog("Nuevo combate iniciado.");

            if (jugador != null)
            {
                pvVidaJugador.Maximum = Math.Max(1, jugador.Vida);
                pvVidaJugador.Value = Math.Max(0, Math.Min(pvVidaJugador.Maximum, jugador.Vida));
                lblVidaJugador.Text = $"Vida: {jugador.Vida}";
            }

            btnAtacar.Enabled = true;
            btnEspecial.Enabled = true;
            /*
            // crear enemigo y habilitar botones de ataque
            jugador.Vida = 100; // reset vida jugador al iniciar combate
            enemigo = new Personaje("Enemigo", 80, 10);

            if (File.Exists("Imagenes\\Enemigo.png"))
            {
                picEnemigo.Image = Image.FromFile("C:\\Users\\Abimelec Santos\\source\\repos\\JuegoPOO\\JuegoPOO\\bin\\Debug\\net8.0-windows\\Imagenes\\Enemigo.png");
            }

            pbVidaEnemigo.Maximum = Math.Max(1, enemigo.Vida);
            pbVidaEnemigo.Value = Math.Max(0, Math.Min(pbVidaEnemigo.Maximum, enemigo.Vida));
            lblVidaEnemigo.Text = $"Enemigo: {enemigo.Nombre} - Vida: {enemigo.Vida}";
            AppendLog("Nuevo combate iniciado.");
            // asegurar que el jugador seleccionado tenga sus barras actualizadas
            if (jugador != null)
            {
                pvVidaJugador.Maximum = Math.Max(1, jugador.Vida);
                pvVidaJugador.Value = Math.Max(0, Math.Min(pvVidaJugador.Maximum, jugador.Vida));
                lblVidaJugador.Text = $"Vida: {jugador.Vida}";
            }

            btnAtacar.Enabled = jugador != null;
            btnEspecial.Enabled = jugador != null; */
        }

        private void btnAtacar_Click(object? sender, EventArgs e)
        {
            if (jugador == null || enemigo == null) return;
            int baseAtaque = jugador.Atacar();
            int daño = rnd.Next((int)(baseAtaque * 0.7), (int)(baseAtaque * 1.3) + 1);
            enemigo.Vida -= daño;
            AppendLog($"{jugador.Nombre} ataca a {enemigo.Nombre} causando {daño} de daño.");

            pbVidaEnemigo.Value = Math.Max(0, Math.Min(pbVidaEnemigo.Maximum, enemigo.Vida));
            lblVidaEnemigo.Text = $"Enemigo: {enemigo.Nombre} - Vida: {enemigo.Vida}";

            // Si el enemigo murió, terminar combate
            if (enemigo.Vida <= 0)
            {
                MessageBox.Show($"{enemigo.Nombre} ha sido derrotado.", "Victoria", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnAtacar.Enabled = false;
                btnEspecial.Enabled = false;
                return;
            }

            // Turno del enemigo: ataca al jugador (daño aleatorio entre 5 y 20)
            int dañoEnemigo = rnd.Next(5, 21);
            jugador.Vida -= dañoEnemigo;
            AppendLog($"{enemigo.Nombre} ataca a {jugador.Nombre} causando {dañoEnemigo} de daño.");

            pvVidaJugador.Value = Math.Max(0, Math.Min(pvVidaJugador.Maximum, jugador.Vida));
            lblVidaJugador.Text = $"Vida: {jugador.Vida}";

            if (jugador.Vida <= 0)
            {
                AppendLog($"{jugador.Nombre} ha sido derrotado.");
                btnAtacar.Enabled = false;
                btnEspecial.Enabled = false;
            }
        }

        private void btnEspecial_Click(object? sender, EventArgs e)
        {
            if (jugador == null || enemigo == null) return;
            int baseAtaque = jugador.Atacar() + 2;
            int daño = rnd.Next((int)(baseAtaque * 0.3), (int)(baseAtaque * 0.6) + 1);
            enemigo.Vida -= daño;
            AppendLog($"{jugador.Nombre} usa habilidad especial contra {enemigo.Nombre} causando {daño} de daño.");


            pbVidaEnemigo.Value = Math.Max(0, Math.Min(pbVidaEnemigo.Maximum, enemigo.Vida));
            lblVidaEnemigo.Text = $"Enemigo: {enemigo.Nombre} - Vida: {enemigo.Vida}";

            if (enemigo.Vida <= 0)
            {
                MessageBox.Show($"{enemigo.Nombre} ha sido derrotado.", "Victoria", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnAtacar.Enabled = false;
                btnEspecial.Enabled = false;
                return;
            }

            // Turno del enemigo tras habilidad especial (daño aleatorio entre 5 y 20)
            int dañoEnemigo = rnd.Next(5, 21);
            jugador.Vida -= dañoEnemigo;
            AppendLog($"{enemigo.Nombre} contraataca y causa {dañoEnemigo} de daño a {jugador.Nombre}.");


            pvVidaJugador.Value = Math.Max(0, Math.Min(pvVidaJugador.Maximum, jugador.Vida));
            lblVidaJugador.Text = $"Vida: {jugador.Vida}";

            if (jugador.Vida <= 0)
            {
                MessageBox.Show($"{jugador.Nombre} ha sido derrotado.", "Derrota", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //AppendLog($"{jugador.Nombre} ha sido derrotado.");
                btnAtacar.Enabled = false;
                btnEspecial.Enabled = false;
            }
        }

        private void txtLog_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
