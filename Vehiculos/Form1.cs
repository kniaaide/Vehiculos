using System;
using System.Windows.Forms;

namespace Vehiculos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ── Botón Agregar ─────────────────────────────────────────
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string marca = txtMarca.Text.Trim();
                string modelo = txtModelo.Text.Trim();

                if (string.IsNullOrWhiteSpace(marca) || string.IsNullOrWhiteSpace(modelo))
                {
                    MessageBox.Show("Ingresa marca y modelo.", "Campo vacío",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtAnio.Text, out int anio) || anio < 1900 || anio > 2100)
                {
                    MessageBox.Show("Ingresa un año válido.", "Dato inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(txtPrecio.Text, out double precio) || precio <= 0)
                {
                    MessageBox.Show("Ingresa un precio válido.", "Dato inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // POLIMORFISMO con interfaz:
                // IVehiculo puede apuntar a Carro, Moto o Camion
                // y llamar a los mismos métodos con diferente comportamiento
                IVehiculo vehiculo = CrearVehiculo(marca, modelo, anio, precio);
                if (vehiculo == null) return;

                lstReporte.Items.Add(vehiculo.ObtenerInfo());
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Crea el objeto según el tipo seleccionado
        private IVehiculo CrearVehiculo(string marca, string modelo, int anio, double precio)
        {
            switch (cmbTipo.SelectedIndex)
            {
                case 0: // Carro
                    if (!int.TryParse(txtExtra.Text, out int puertas) || puertas <= 0)
                    {
                        MessageBox.Show("Ingresa número de puertas válido.", "Dato inválido",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return null;
                    }
                    return new Carro(marca, modelo, anio, precio, puertas);

                case 1: // Moto
                    string cilindrada = txtExtra.Text.Trim();
                    if (string.IsNullOrWhiteSpace(cilindrada))
                    {
                        MessageBox.Show("Ingresa la cilindrada.", "Campo vacío",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return null;
                    }
                    return new Moto(marca, modelo, anio, precio, cilindrada);

                case 2: // Camión
                    if (!double.TryParse(txtExtra.Text, out double toneladas) || toneladas <= 0)
                    {
                        MessageBox.Show("Ingresa toneladas válidas.", "Dato inválido",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return null;
                    }
                    return new Camion(marca, modelo, anio, precio, toneladas);

                default:
                    return null;
            }
        }

        // ── Botón Limpiar ─────────────────────────────────────────
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            lstReporte.Items.Clear();
            LimpiarCampos();
        }

        // ── Cambio de tipo ────────────────────────────────────────
        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbTipo.SelectedIndex)
            {
                case 0: lblExtra.Text = "Puertas:"; break;
                case 1: lblExtra.Text = "Cilindrada:"; break;
                case 2: lblExtra.Text = "Toneladas:"; break;
            }
            txtExtra.Clear();
        }

        private void LimpiarCampos()
        {
            txtMarca.Clear();
            txtModelo.Clear();
            txtAnio.Clear();
            txtPrecio.Clear();
            txtExtra.Clear();
            txtMarca.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}