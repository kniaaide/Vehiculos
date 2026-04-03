namespace Vehiculos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.GroupBox grpReporte;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.TextBox txtAnio;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.TextBox txtExtra;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.ListBox lstReporte;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.grpReporte = new System.Windows.Forms.GroupBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.lblModelo = new System.Windows.Forms.Label();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.lblAnio = new System.Windows.Forms.Label();
            this.txtAnio = new System.Windows.Forms.TextBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.lblExtra = new System.Windows.Forms.Label();
            this.txtExtra = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lstReporte = new System.Windows.Forms.ListBox();

            this.grpDatos.SuspendLayout();
            this.grpReporte.SuspendLayout();
            this.SuspendLayout();

            // ── lblTipo ───────────────────────────────────────────
            this.lblTipo.AutoSize = false;
            this.lblTipo.Text = "Tipo:";
            this.lblTipo.Location = new System.Drawing.Point(8, 24);
            this.lblTipo.Size = new System.Drawing.Size(85, 22);
            this.lblTipo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // ── cmbTipo ───────────────────────────────────────────
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.Location = new System.Drawing.Point(100, 24);
            this.cmbTipo.Size = new System.Drawing.Size(220, 22);
            this.cmbTipo.Items.AddRange(new object[] { "Carro", "Moto", "Camión" });
            this.cmbTipo.SelectedIndex = 0;
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);

            // ── lblMarca ──────────────────────────────────────────
            this.lblMarca.AutoSize = false;
            this.lblMarca.Text = "Marca:";
            this.lblMarca.Location = new System.Drawing.Point(8, 54);
            this.lblMarca.Size = new System.Drawing.Size(85, 22);
            this.lblMarca.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // ── txtMarca ──────────────────────────────────────────
            this.txtMarca.Location = new System.Drawing.Point(100, 54);
            this.txtMarca.Size = new System.Drawing.Size(220, 22);

            // ── lblModelo ─────────────────────────────────────────
            this.lblModelo.AutoSize = false;
            this.lblModelo.Text = "Modelo:";
            this.lblModelo.Location = new System.Drawing.Point(8, 84);
            this.lblModelo.Size = new System.Drawing.Size(85, 22);
            this.lblModelo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // ── txtModelo ─────────────────────────────────────────
            this.txtModelo.Location = new System.Drawing.Point(100, 84);
            this.txtModelo.Size = new System.Drawing.Size(220, 22);

            // ── lblAnio ───────────────────────────────────────────
            this.lblAnio.AutoSize = false;
            this.lblAnio.Text = "Año:";
            this.lblAnio.Location = new System.Drawing.Point(8, 114);
            this.lblAnio.Size = new System.Drawing.Size(85, 22);
            this.lblAnio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // ── txtAnio ───────────────────────────────────────────
            this.txtAnio.Location = new System.Drawing.Point(100, 114);
            this.txtAnio.Size = new System.Drawing.Size(220, 22);

            // ── lblPrecio ─────────────────────────────────────────
            this.lblPrecio.AutoSize = false;
            this.lblPrecio.Text = "Precio ($):";
            this.lblPrecio.Location = new System.Drawing.Point(8, 144);
            this.lblPrecio.Size = new System.Drawing.Size(85, 22);
            this.lblPrecio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // ── txtPrecio ─────────────────────────────────────────
            this.txtPrecio.Location = new System.Drawing.Point(100, 144);
            this.txtPrecio.Size = new System.Drawing.Size(220, 22);

            // ── lblExtra ──────────────────────────────────────────
            this.lblExtra.AutoSize = false;
            this.lblExtra.Text = "Puertas:";
            this.lblExtra.Location = new System.Drawing.Point(8, 174);
            this.lblExtra.Size = new System.Drawing.Size(85, 22);
            this.lblExtra.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // ── txtExtra ──────────────────────────────────────────
            this.txtExtra.Location = new System.Drawing.Point(100, 174);
            this.txtExtra.Size = new System.Drawing.Size(220, 22);

            // ── btnAgregar ────────────────────────────────────────
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.Location = new System.Drawing.Point(100, 210);
            this.btnAgregar.Size = new System.Drawing.Size(105, 28);
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);

            // ── btnLimpiar ────────────────────────────────────────
            this.btnLimpiar.Text = "Limpiar todo";
            this.btnLimpiar.Location = new System.Drawing.Point(215, 210);
            this.btnLimpiar.Size = new System.Drawing.Size(105, 28);
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            // ── grpDatos ──────────────────────────────────────────
            this.grpDatos.Text = "Datos del vehículo";
            this.grpDatos.Location = new System.Drawing.Point(12, 12);
            this.grpDatos.Size = new System.Drawing.Size(336, 250);
            this.grpDatos.Controls.Add(this.lblTipo);
            this.grpDatos.Controls.Add(this.cmbTipo);
            this.grpDatos.Controls.Add(this.lblMarca);
            this.grpDatos.Controls.Add(this.txtMarca);
            this.grpDatos.Controls.Add(this.lblModelo);
            this.grpDatos.Controls.Add(this.txtModelo);
            this.grpDatos.Controls.Add(this.lblAnio);
            this.grpDatos.Controls.Add(this.txtAnio);
            this.grpDatos.Controls.Add(this.lblPrecio);
            this.grpDatos.Controls.Add(this.txtPrecio);
            this.grpDatos.Controls.Add(this.lblExtra);
            this.grpDatos.Controls.Add(this.txtExtra);
            this.grpDatos.Controls.Add(this.btnAgregar);
            this.grpDatos.Controls.Add(this.btnLimpiar);

            // ── lstReporte ────────────────────────────────────────
            this.lstReporte.Location = new System.Drawing.Point(10, 20);
            this.lstReporte.Size = new System.Drawing.Size(314, 115);
            this.lstReporte.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.lstReporte.HorizontalScrollbar = true;

            // ── grpReporte ────────────────────────────────────────
            this.grpReporte.Text = "Registro de vehículos";
            this.grpReporte.Location = new System.Drawing.Point(12, 272);
            this.grpReporte.Size = new System.Drawing.Size(336, 145);
            this.grpReporte.Controls.Add(this.lstReporte);

            // ── Form1 ─────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(362, 428);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.grpReporte);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Registro de Vehículos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.grpReporte.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}