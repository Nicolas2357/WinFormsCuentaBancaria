namespace WinFormsCuentaBancaria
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
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private TextBox txtDireccion;
        private Button btnAgregarCliente;

        private TextBox txtIdClienteAhorro;
        private TextBox txtTasa;
        private Button btnCrearAhorro;

        private TextBox txtIdClienteCorriente;
        private TextBox txtLimite;
        private Button btnCrearCorriente;

        private TextBox txtNumeroCuentaMov;
        private TextBox txtMonto;
        private Button btnDepositar;
        private Button btnRetirar;

        private TextBox txtNumeroCuentaConsulta;
        private Button btnConsultarSaldo;

        private Button btnListarCuentas;
        private ListBox lstCuentas;

        private void InitializeComponent()
        {
            this.txtNombre = new TextBox();
            this.txtTelefono = new TextBox();
            this.txtDireccion = new TextBox();
            this.btnAgregarCliente = new Button();

            this.txtIdClienteAhorro = new TextBox();
            this.txtTasa = new TextBox();
            this.btnCrearAhorro = new Button();

            this.txtIdClienteCorriente = new TextBox();
            this.txtLimite = new TextBox();
            this.btnCrearCorriente = new Button();

            this.txtNumeroCuentaMov = new TextBox();
            this.txtMonto = new TextBox();
            this.btnDepositar = new Button();
            this.btnRetirar = new Button();

            this.txtNumeroCuentaConsulta = new TextBox();
            this.btnConsultarSaldo = new Button();

            this.btnListarCuentas = new Button();
            this.lstCuentas = new ListBox();

            SuspendLayout();

            // POSICIONES

            txtNombre.Location = new Point(20, 20);
            txtNombre.PlaceholderText = "Nombre";

            txtTelefono.Location = new Point(20, 60);
            txtTelefono.PlaceholderText = "Teléfono";

            txtDireccion.Location = new Point(20, 100);
            txtDireccion.PlaceholderText = "Dirección";

            btnAgregarCliente.Location = new Point(20, 140);
            btnAgregarCliente.Text = "Agregar Cliente";
            btnAgregarCliente.Click += btnAgregarCliente_Click;

            txtIdClienteAhorro.Location = new Point(250, 20);
            txtIdClienteAhorro.PlaceholderText = "ID Cliente";

            txtTasa.Location = new Point(250, 60);
            txtTasa.PlaceholderText = "Tasa";

            btnCrearAhorro.Location = new Point(250, 100);
            btnCrearAhorro.Text = "Crear Ahorro";
            btnCrearAhorro.Click += btnCrearAhorro_Click;

            txtIdClienteCorriente.Location = new Point(450, 20);
            txtIdClienteCorriente.PlaceholderText = "ID Cliente";

            txtLimite.Location = new Point(450, 60);
            txtLimite.PlaceholderText = "Límite";

            btnCrearCorriente.Location = new Point(450, 100);
            btnCrearCorriente.Text = "Crear Corriente";
            btnCrearCorriente.Click += btnCrearCorriente_Click;

            txtNumeroCuentaMov.Location = new Point(20, 200);
            txtNumeroCuentaMov.PlaceholderText = "Número Cuenta";

            txtMonto.Location = new Point(20, 240);
            txtMonto.PlaceholderText = "Monto";

            btnDepositar.Location = new Point(20, 280);
            btnDepositar.Text = "Depositar";
            btnDepositar.Click += btnDepositar_Click;

            btnRetirar.Location = new Point(120, 280);
            btnRetirar.Text = "Retirar";
            btnRetirar.Click += btnRetirar_Click;

            txtNumeroCuentaConsulta.Location = new Point(250, 200);
            txtNumeroCuentaConsulta.PlaceholderText = "Número Cuenta";

            btnConsultarSaldo.Location = new Point(250, 240);
            btnConsultarSaldo.Text = "Consultar Saldo";
            btnConsultarSaldo.Click += btnConsultarSaldo_Click;

            btnListarCuentas.Location = new Point(450, 200);
            btnListarCuentas.Text = "Listar Cuentas";
            btnListarCuentas.Click += btnListarCuentas_Click;

            lstCuentas.Location = new Point(450, 240);
            lstCuentas.Size = new Size(300, 150);

            Controls.AddRange(new Control[]
            {
        txtNombre, txtTelefono, txtDireccion, btnAgregarCliente,
        txtIdClienteAhorro, txtTasa, btnCrearAhorro,
        txtIdClienteCorriente, txtLimite, btnCrearCorriente,
        txtNumeroCuentaMov, txtMonto, btnDepositar, btnRetirar,
        txtNumeroCuentaConsulta, btnConsultarSaldo,
        btnListarCuentas, lstCuentas
            });

            ClientSize = new Size(800, 450);
            Text = "Sistema Bancario";

            ResumeLayout(false);
        }

    }

    #endregion
}

