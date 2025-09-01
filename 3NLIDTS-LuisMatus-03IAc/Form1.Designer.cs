namespace _3NLIDTS_LuisMatus_03IAc
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtValor;
        private System.Windows.Forms.ComboBox comboOrigen;
        private System.Windows.Forms.ComboBox comboDestino;
        private System.Windows.Forms.TextBox txtResultado;
        private System.Windows.Forms.Button btnConvertir;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnLimpiarHistorial;
        private System.Windows.Forms.ListBox lstHistorial;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.Label lblDe;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Label lblHistorial;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) { components.Dispose(); }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtValor = new System.Windows.Forms.TextBox();
            this.comboOrigen = new System.Windows.Forms.ComboBox();
            this.comboDestino = new System.Windows.Forms.ComboBox();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.btnConvertir = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnLimpiarHistorial = new System.Windows.Forms.Button();
            this.lstHistorial = new System.Windows.Forms.ListBox();
            this.lblValor = new System.Windows.Forms.Label();
            this.lblDe = new System.Windows.Forms.Label();
            this.lblA = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.lblHistorial = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // txtValor
            this.txtValor.Location = new System.Drawing.Point(150, 25);
            this.txtValor.Size = new System.Drawing.Size(160, 25);

            // comboOrigen
            this.comboOrigen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboOrigen.Items.AddRange(new object[] { "Celsius", "Fahrenheit", "Kelvin", "Rankine" });
            this.comboOrigen.Location = new System.Drawing.Point(150, 65);
            this.comboOrigen.Size = new System.Drawing.Size(160, 25);

            // comboDestino
            this.comboDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDestino.Items.AddRange(new object[] { "Celsius", "Fahrenheit", "Kelvin", "Rankine" });
            this.comboDestino.Location = new System.Drawing.Point(150, 105);
            this.comboDestino.Size = new System.Drawing.Size(160, 25);

            // txtResultado
            this.txtResultado.Location = new System.Drawing.Point(150, 145);
            this.txtResultado.ReadOnly = true;
            this.txtResultado.Size = new System.Drawing.Size(160, 25);
            this.txtResultado.BackColor = System.Drawing.Color.LightYellow;

            // btnConvertir
            this.btnConvertir.Location = new System.Drawing.Point(20, 185);
            this.btnConvertir.Size = new System.Drawing.Size(110, 35);
            this.btnConvertir.Text = "Convertir";
            this.btnConvertir.BackColor = System.Drawing.Color.LightGreen;
            this.btnConvertir.Click += new System.EventHandler(this.btnConvertir_Click);

            // btnLimpiar
            this.btnLimpiar.Location = new System.Drawing.Point(140, 185);
            this.btnLimpiar.Size = new System.Drawing.Size(110, 35);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.BackColor = System.Drawing.Color.LightCoral;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            // btnLimpiarHistorial
            this.btnLimpiarHistorial.Location = new System.Drawing.Point(260, 185);
            this.btnLimpiarHistorial.Size = new System.Drawing.Size(120, 35);
            this.btnLimpiarHistorial.Text = "Limpiar Historial";
            this.btnLimpiarHistorial.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnLimpiarHistorial.Click += new System.EventHandler(this.btnLimpiarHistorial_Click);

            // lstHistorial
            this.lstHistorial.Location = new System.Drawing.Point(20, 240);
            this.lstHistorial.Size = new System.Drawing.Size(360, 130);
            this.lstHistorial.BackColor = System.Drawing.Color.WhiteSmoke;

            // Labels
            this.lblValor.Location = new System.Drawing.Point(20, 25);
            this.lblValor.Text = "Valor:";

            this.lblDe.Location = new System.Drawing.Point(20, 65);
            this.lblDe.Text = "De:";

            this.lblA.Location = new System.Drawing.Point(20, 105);
            this.lblA.Text = "A:";

            this.lblResultado.Location = new System.Drawing.Point(20, 145);
            this.lblResultado.Text = "Resultado:";

            this.lblHistorial.Location = new System.Drawing.Point(20, 220);
            this.lblHistorial.Text = "Historial de conversiones:";

            // Form1
            this.ClientSize = new System.Drawing.Size(400, 380);
            this.Controls.Add(this.txtValor);
            this.Controls.Add(this.comboOrigen);
            this.Controls.Add(this.comboDestino);
            this.Controls.Add(this.txtResultado);
            this.Controls.Add(this.btnConvertir);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnLimpiarHistorial);
            this.Controls.Add(this.lstHistorial);
            this.Controls.Add(this.lblValor);
            this.Controls.Add(this.lblDe);
            this.Controls.Add(this.lblA);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.lblHistorial);
            this.Text = "Conversor de Temperatura Pro";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}