namespace bingo_musical
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitulo = new Label();
            btnCarpeta = new Button();
            btnReiniciar = new Button();
            panelReproductor = new Panel();
            lblCancion = new Label();
            lblActual = new Label();
            lblTiempo = new Label();
            barraProgreso = new TrackBar();
            btnPausa = new Button();
            btnSacar = new Button();
            lblHistorial = new Label();
            lblPendientes = new Label();
            lstHistorial = new ListBox();
            relojProgreso = new System.Windows.Forms.Timer(components);
            panelReproductor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)barraProgreso).BeginInit();
            SuspendLayout();

            lblTitulo.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(255, 245, 239);
            lblTitulo.Location = new Point(28, 23);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(286, 52);
            lblTitulo.Text = "Bingo musical";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;

            btnCarpeta.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCarpeta.BackColor = Color.FromArgb(58, 48, 77);
            btnCarpeta.FlatAppearance.BorderSize = 0;
            btnCarpeta.FlatAppearance.MouseOverBackColor = Color.FromArgb(73, 60, 96);
            btnCarpeta.FlatStyle = FlatStyle.Flat;
            btnCarpeta.ForeColor = Color.FromArgb(255, 245, 239);
            btnCarpeta.Location = new Point(540, 32);
            btnCarpeta.Name = "btnCarpeta";
            btnCarpeta.Size = new Size(150, 38);
            btnCarpeta.TabIndex = 0;
            btnCarpeta.Text = "Elegir carpeta";
            btnCarpeta.UseVisualStyleBackColor = false;

            btnReiniciar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReiniciar.BackColor = Color.FromArgb(58, 48, 77);
            btnReiniciar.FlatAppearance.BorderSize = 0;
            btnReiniciar.FlatAppearance.MouseOverBackColor = Color.FromArgb(73, 60, 96);
            btnReiniciar.FlatStyle = FlatStyle.Flat;
            btnReiniciar.ForeColor = Color.FromArgb(255, 245, 239);
            btnReiniciar.Location = new Point(702, 32);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(130, 38);
            btnReiniciar.TabIndex = 1;
            btnReiniciar.Text = "Reiniciar ronda";
            btnReiniciar.UseVisualStyleBackColor = false;

            panelReproductor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelReproductor.BackColor = Color.FromArgb(39, 33, 57);
            panelReproductor.Controls.Add(lblCancion);
            panelReproductor.Controls.Add(lblActual);
            panelReproductor.Controls.Add(lblTiempo);
            panelReproductor.Controls.Add(barraProgreso);
            panelReproductor.Controls.Add(btnPausa);
            panelReproductor.Controls.Add(btnSacar);
            panelReproductor.Location = new Point(28, 96);
            panelReproductor.Name = "panelReproductor";
            panelReproductor.Size = new Size(804, 214);
            panelReproductor.TabIndex = 2;

            lblCancion.AutoSize = true;
            lblCancion.ForeColor = Color.FromArgb(210, 195, 231);
            lblCancion.Location = new Point(24, 22);
            lblCancion.Name = "lblCancion";
            lblCancion.Text = "Canción actual";

            lblActual.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblActual.AutoEllipsis = true;
            lblActual.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblActual.ForeColor = Color.FromArgb(255, 245, 239);
            lblActual.Location = new Point(22, 47);
            lblActual.Name = "lblActual";
            lblActual.Size = new Size(598, 42);
            lblActual.Text = "Sin canción seleccionada";
            lblActual.TextAlign = ContentAlignment.MiddleLeft;

            lblTiempo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTiempo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTiempo.ForeColor = Color.FromArgb(210, 195, 231);
            lblTiempo.Location = new Point(630, 54);
            lblTiempo.Name = "lblTiempo";
            lblTiempo.Size = new Size(150, 30);
            lblTiempo.Text = "0:00 / 0:00";
            lblTiempo.TextAlign = ContentAlignment.MiddleRight;

            barraProgreso.AccessibleName = "Posición de la canción";
            barraProgreso.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            barraProgreso.AutoSize = false;
            barraProgreso.BackColor = Color.FromArgb(39, 33, 57);
            barraProgreso.LargeChange = 50;
            barraProgreso.Location = new Point(16, 98);
            barraProgreso.Maximum = 1000;
            barraProgreso.Name = "barraProgreso";
            barraProgreso.Size = new Size(772, 38);
            barraProgreso.SmallChange = 5;
            barraProgreso.TabIndex = 0;
            barraProgreso.TickStyle = TickStyle.None;

            btnPausa.BackColor = Color.FromArgb(70, 57, 93);
            btnPausa.FlatAppearance.BorderSize = 0;
            btnPausa.FlatAppearance.MouseOverBackColor = Color.FromArgb(85, 70, 111);
            btnPausa.FlatStyle = FlatStyle.Flat;
            btnPausa.ForeColor = Color.FromArgb(255, 245, 239);
            btnPausa.Location = new Point(194, 151);
            btnPausa.Name = "btnPausa";
            btnPausa.Size = new Size(172, 40);
            btnPausa.TabIndex = 2;
            btnPausa.Text = "Reproducir";
            btnPausa.UseVisualStyleBackColor = false;

            btnSacar.BackColor = Color.FromArgb(255, 173, 147);
            btnSacar.FlatAppearance.BorderSize = 0;
            btnSacar.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 194, 174);
            btnSacar.FlatStyle = FlatStyle.Flat;
            btnSacar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSacar.ForeColor = Color.FromArgb(44, 25, 40);
            btnSacar.Location = new Point(24, 151);
            btnSacar.Name = "btnSacar";
            btnSacar.Size = new Size(158, 40);
            btnSacar.TabIndex = 1;
            btnSacar.Text = "Sacar canción";
            btnSacar.UseVisualStyleBackColor = false;

            lblHistorial.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHistorial.ForeColor = Color.FromArgb(255, 245, 239);
            lblHistorial.Location = new Point(28, 331);
            lblHistorial.Name = "lblHistorial";
            lblHistorial.Size = new Size(292, 35);
            lblHistorial.Text = "Canciones que salieron";
            lblHistorial.TextAlign = ContentAlignment.MiddleLeft;

            lblPendientes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPendientes.ForeColor = Color.FromArgb(210, 195, 231);
            lblPendientes.Location = new Point(667, 333);
            lblPendientes.Name = "lblPendientes";
            lblPendientes.Size = new Size(165, 32);
            lblPendientes.Text = "Pendientes: 0";
            lblPendientes.TextAlign = ContentAlignment.MiddleRight;

            lstHistorial.AccessibleName = "Canciones que salieron";
            lstHistorial.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstHistorial.BackColor = Color.FromArgb(39, 33, 57);
            lstHistorial.BorderStyle = BorderStyle.None;
            lstHistorial.Font = new Font("Segoe UI", 11F);
            lstHistorial.ForeColor = Color.FromArgb(255, 245, 239);
            lstHistorial.FormattingEnabled = true;
            lstHistorial.HorizontalScrollbar = true;
            lstHistorial.IntegralHeight = false;
            lstHistorial.Location = new Point(28, 379);
            lstHistorial.Name = "lstHistorial";
            lstHistorial.Size = new Size(804, 184);
            lstHistorial.TabIndex = 3;

            relojProgreso.Interval = 150;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(23, 20, 38);
            ClientSize = new Size(860, 591);
            Controls.Add(lstHistorial);
            Controls.Add(lblPendientes);
            Controls.Add(lblHistorial);
            Controls.Add(panelReproductor);
            Controls.Add(btnReiniciar);
            Controls.Add(btnCarpeta);
            Controls.Add(lblTitulo);
            MinimumSize = new Size(660, 510);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bingo musical";
            panelReproductor.ResumeLayout(false);
            panelReproductor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)barraProgreso).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private Button btnCarpeta;
        private Button btnReiniciar;
        private Panel panelReproductor;
        private Label lblCancion;
        private Label lblActual;
        private Label lblTiempo;
        private TrackBar barraProgreso;
        private Button btnPausa;
        private Button btnSacar;
        private Label lblHistorial;
        private Label lblPendientes;
        private ListBox lstHistorial;
        private System.Windows.Forms.Timer relojProgreso;
    }
}
