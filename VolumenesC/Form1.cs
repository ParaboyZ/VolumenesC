using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VolumenesC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool EsFlotante(string valor, out double resultado)
        {
            return double.TryParse(valor.Replace(".", ","), out resultado) ||
                   double.TryParse(valor, out resultado);
        }

        private void ValidarTeclaFlotante(KeyPressEventArgs e, string textoActual)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',' &&
                e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
            if ((e.KeyChar == '.' || e.KeyChar == ',') &&
                (textoActual.Contains(".") || textoActual.Contains(",")))
            {
                e.Handled = true;
            }
        }

        private void textCuadri_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidarTeclaFlotante(e, textCuadri.Text);
        }

        private void textCilin_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidarTeclaFlotante(e, textCilin.Text);
        }

        private void textEsfe_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidarTeclaFlotante(e, textEsfe.Text);
        }

        private void textCon_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidarTeclaFlotante(e, textCon.Text);
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!EsFlotante(textCuadri.Text, out double lado) ||
                !EsFlotante(textCilin.Text, out double radioCilin) ||
                !EsFlotante(textEsfe.Text, out double radioEsfe) ||
                !EsFlotante(textCon.Text, out double radioCon))
            {
                MessageBox.Show("Ingresa valores numéricos válidos en todos los campos.",
                                "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double volCuadrilatero = Math.Pow(lado, 3);
            double volCilindro = Math.PI * Math.Pow(radioCilin, 2);
            double volEsfera = (4.0 / 3.0) * Math.PI * Math.Pow(radioEsfe, 3);
            double volCono = (1.0 / 3.0) * Math.PI * Math.Pow(radioCon, 2);

            lblResultCuadri.Text = $"V = {volCuadrilatero:F4}";
            lblResultCilin.Text = $"V = {volCilindro:F4}";
            lblResultEsfe.Text = $"V = {volEsfera:F4}";
            lblResultCono.Text = $"V = {volCono:F4}";

            string msg =
                $"══════════════════════════\n" +
                $"    DATOS INGRESADOS\n" +
                $"══════════════════════════\n" +
                $"  Cuadrilatero (lado) = {lado}\n" +
                $"  Cilindro (radio)    = {radioCilin}\n" +
                $"  Esfera (radio)      = {radioEsfe}\n" +
                $"  Cono (radio)        = {radioCon}\n\n" +
                $"══════════════════════════\n" +
                $"       RESULTADOS\n" +
                $"══════════════════════════\n" +
                $"  V. Cuadrilatero = {volCuadrilatero:F4}\n" +
                $"  V. Cilindro     = {volCilindro:F4}\n" +
                $"  V. Esfera       = {volEsfera:F4}\n" +
                $"  V. Cono         = {volCono:F4}\n";

            MessageBox.Show(msg, "VolumenesC — Resultados",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            textCuadri.Text = "";
            textCilin.Text = "";
            textEsfe.Text = "";
            textCon.Text = "";

            lblResultCuadri.Text = "";
            lblResultCilin.Text = "";
            lblResultEsfe.Text = "";
            lblResultCono.Text = "";
        }
    }
}
