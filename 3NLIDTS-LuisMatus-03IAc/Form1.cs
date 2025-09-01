using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_LuisMatus_03IAc
{
   
        public partial class Form1 : Form
        {
            ToolTip toolTip;

            public Form1()
            {
                InitializeComponent();

                comboOrigen.SelectedIndex = 0;
                comboDestino.SelectedIndex = 1;

                // Inicializamos Tooltips
                toolTip = new ToolTip();
                toolTip.SetToolTip(txtValor, "Ingresa el valor de temperatura a convertir");
                toolTip.SetToolTip(comboOrigen, "Selecciona la unidad de origen");
                toolTip.SetToolTip(comboDestino, "Selecciona la unidad de destino");
                toolTip.SetToolTip(btnConvertir, "Presiona para convertir");
                toolTip.SetToolTip(btnLimpiar, "Limpia el valor y resultado");
                toolTip.SetToolTip(btnLimpiarHistorial, "Limpia el historial de conversiones");

                // Fuente elegante
                foreach (Control c in this.Controls)
                {
                    c.Font = new Font("Segoe UI", 10);
                }
            }

            private void btnConvertir_Click(object sender, EventArgs e)
            {
                double valor;
                if (!double.TryParse(txtValor.Text, out valor))
                {
                    MessageBox.Show("Ingresa un numero valido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string origen = comboOrigen.SelectedItem.ToString();
                string destino = comboDestino.SelectedItem.ToString();

                double resultado;
                double c = 0;

                // Convertimos primero a Celsius
                switch (origen)
                {
                    case "Celsius": c = valor; break;
                    case "Fahrenheit": c = (valor - 32) * 5 / 9; break;
                    case "Kelvin": c = valor - 273.15; break;
                    case "Rankine": c = (valor - 491.67) * 5 / 9; break;
                }

                // Convertimos desde Celsius al destino
                switch (destino)
                {
                    case "Celsius": resultado = c; break;
                    case "Fahrenheit": resultado = c * 9 / 5 + 32; break;
                    case "Kelvin": resultado = c + 273.15; break;
                    case "Rankine": resultado = (c + 273.15) * 9 / 5; break;
                    default: resultado = c; break;
                }

                txtResultado.Text = resultado.ToString("F2");
                lstHistorial.Items.Add($"{valor} {origen} -> {resultado:F2} {destino}");

                // Cambios de color dinámicos por temperatura (en Celsius)
                double tempC = c;
                if (tempC <= 0) txtResultado.BackColor = Color.LightBlue;
                else if (tempC > 0 && tempC <= 30) txtResultado.BackColor = Color.LightYellow;
                else txtResultado.BackColor = Color.OrangeRed;
            }

            private void btnLimpiar_Click(object sender, EventArgs e)
            {
                txtValor.Clear();
                txtResultado.Clear();
            }

            private void btnLimpiarHistorial_Click(object sender, EventArgs e)
            {
                lstHistorial.Items.Clear();
            }

            // Pintar fondo degradado
            protected override void OnPaint(PaintEventArgs e)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                    Color.White, Color.LightSkyBlue, 90F))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
                base.OnPaint(e);
            }
        }
    }