namespace JuegoPOO
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblJugador = new Label();
            lblVidaJugador = new Label();
            lblVidaEnemigo = new Label();
            cmbPersonaje = new ComboBox();
            btnCrear = new Button();
            btnAtacar = new Button();
            btnEspecial = new Button();
            pvVidaJugador = new ProgressBar();
            pbVidaEnemigo = new ProgressBar();
            txtLog = new TextBox();
            picEnemigo = new PictureBox();
            picJugador = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picEnemigo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picJugador).BeginInit();
            SuspendLayout();
            // 
            // lblJugador
            // 
            lblJugador.AutoSize = true;
            lblJugador.Font = new Font("Dubai", 8.999999F, FontStyle.Bold | FontStyle.Italic);
            lblJugador.ForeColor = SystemColors.ActiveCaptionText;
            lblJugador.Location = new Point(492, 19);
            lblJugador.Name = "lblJugador";
            lblJugador.Size = new Size(66, 21);
            lblJugador.TabIndex = 0;
            lblJugador.Text = "lblJugador";
            // 
            // lblVidaJugador
            // 
            lblVidaJugador.AutoSize = true;
            lblVidaJugador.Font = new Font("Dubai", 8.999999F, FontStyle.Bold | FontStyle.Italic);
            lblVidaJugador.ForeColor = SystemColors.ActiveCaptionText;
            lblVidaJugador.Location = new Point(215, 19);
            lblVidaJugador.Name = "lblVidaJugador";
            lblVidaJugador.Size = new Size(90, 21);
            lblVidaJugador.TabIndex = 1;
            lblVidaJugador.Text = "lblVidaJugador";
            // 
            // lblVidaEnemigo
            // 
            lblVidaEnemigo.AutoSize = true;
            lblVidaEnemigo.Font = new Font("Dubai", 8.999999F, FontStyle.Bold | FontStyle.Italic);
            lblVidaEnemigo.ForeColor = SystemColors.ActiveCaptionText;
            lblVidaEnemigo.Location = new Point(715, 19);
            lblVidaEnemigo.Name = "lblVidaEnemigo";
            lblVidaEnemigo.Size = new Size(93, 21);
            lblVidaEnemigo.TabIndex = 2;
            lblVidaEnemigo.Text = "lblVidaEnemigo";
            // 
            // cmbPersonaje
            // 
            cmbPersonaje.Font = new Font("Dubai", 8.999999F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            cmbPersonaje.FormattingEnabled = true;
            cmbPersonaje.Location = new Point(736, 514);
            cmbPersonaje.Name = "cmbPersonaje";
            cmbPersonaje.Size = new Size(285, 29);
            cmbPersonaje.TabIndex = 3;
            cmbPersonaje.SelectedIndexChanged += cmbPersonaje_SelectedIndexChanged;
            // 
            // btnCrear
            // 
            btnCrear.Font = new Font("Dubai", 8.999999F, FontStyle.Bold | FontStyle.Italic);
            btnCrear.Location = new Point(736, 576);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(75, 37);
            btnCrear.TabIndex = 4;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = true;
            // 
            // btnAtacar
            // 
            btnAtacar.Font = new Font("Dubai", 8.999999F, FontStyle.Bold | FontStyle.Italic);
            btnAtacar.Location = new Point(843, 576);
            btnAtacar.Name = "btnAtacar";
            btnAtacar.Size = new Size(75, 37);
            btnAtacar.TabIndex = 5;
            btnAtacar.Text = "Atacar";
            btnAtacar.UseVisualStyleBackColor = true;
            // 
            // btnEspecial
            // 
            btnEspecial.Font = new Font("Dubai", 8.999999F, FontStyle.Bold | FontStyle.Italic);
            btnEspecial.Location = new Point(946, 576);
            btnEspecial.Name = "btnEspecial";
            btnEspecial.Size = new Size(75, 37);
            btnEspecial.TabIndex = 6;
            btnEspecial.Text = "Especial";
            btnEspecial.UseVisualStyleBackColor = true;
            btnEspecial.Click += btnEspecial_Click;
            // 
            // pvVidaJugador
            // 
            pvVidaJugador.Location = new Point(27, 458);
            pvVidaJugador.Name = "pvVidaJugador";
            pvVidaJugador.Size = new Size(262, 23);
            pvVidaJugador.TabIndex = 7;
            // 
            // pbVidaEnemigo
            // 
            pbVidaEnemigo.Location = new Point(736, 458);
            pbVidaEnemigo.Name = "pbVidaEnemigo";
            pbVidaEnemigo.Size = new Size(285, 23);
            pbVidaEnemigo.TabIndex = 8;
            // 
            // txtLog
            // 
            txtLog.Font = new Font("Dubai", 8.999999F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txtLog.Location = new Point(27, 514);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(633, 99);
            txtLog.TabIndex = 9;
            txtLog.TextChanged += txtLog_TextChanged;
            // 
            // picEnemigo
            // 
            picEnemigo.Image = Properties.Resources.EnemigonNoBackGorund;
            picEnemigo.Location = new Point(798, 92);
            picEnemigo.Name = "picEnemigo";
            picEnemigo.Size = new Size(200, 300);
            picEnemigo.SizeMode = PictureBoxSizeMode.Zoom;
            picEnemigo.TabIndex = 1;
            picEnemigo.TabStop = false;
            // 
            // picJugador
            // 
            picJugador.Location = new Point(59, 92);
            picJugador.Name = "picJugador";
            picJugador.Size = new Size(200, 300);
            picJugador.SizeMode = PictureBoxSizeMode.Zoom;
            picJugador.TabIndex = 0;
            picJugador.TabStop = false;
            // 
            // Form1
            // 
            AccessibleName = "";
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1060, 645);
            Controls.Add(picJugador);
            Controls.Add(picEnemigo);
            Controls.Add(txtLog);
            Controls.Add(pbVidaEnemigo);
            Controls.Add(pvVidaJugador);
            Controls.Add(btnEspecial);
            Controls.Add(btnAtacar);
            Controls.Add(btnCrear);
            Controls.Add(cmbPersonaje);
            Controls.Add(lblVidaEnemigo);
            Controls.Add(lblVidaJugador);
            Controls.Add(lblJugador);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "JuegoPOO";
            ((System.ComponentModel.ISupportInitialize)picEnemigo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picJugador).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Label lblJugador;
        private Label lblVidaJugador;
        private Label lblVidaEnemigo;
        private ComboBox cmbPersonaje;
        private Button btnCrear;
        private Button btnAtacar;
        private Button btnEspecial;
        private ProgressBar pvVidaJugador;
        private ProgressBar pbVidaEnemigo;
        private TextBox txtLog;
        private PictureBox picEnemigo;
        private PictureBox picJugador;
    }
}
