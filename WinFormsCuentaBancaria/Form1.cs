namespace WinFormsCuentaBancaria
{

    public partial class Form1 : Form
    {
        private SistemaBancario sistema;

        public Form1()
        {
            InitializeComponent();
            sistema = new SistemaBancario();
        }

        // =========================
        // AGREGAR CLIENTE
        // =========================
        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            sistema.AgregarCliente(
                txtNombre.Text,
                txtTelefono.Text,
                txtDireccion.Text
            );

            MessageBox.Show("Cliente agregado correctamente.");
            txtNombre.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
        }

        // =========================
        // CREAR CUENTA AHORRO
        // =========================
        private void btnCrearAhorro_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtIdClienteAhorro.Text);
            double tasa = double.Parse(txtTasa.Text);

            if (sistema.CrearCuentaAhorro(id, tasa))
                MessageBox.Show("Cuenta de ahorro creada.");
            else
                MessageBox.Show("Cliente no encontrado.");
        }

        // =========================
        // CREAR CUENTA CORRIENTE
        // =========================
        private void btnCrearCorriente_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtIdClienteCorriente.Text);
            double limite = double.Parse(txtLimite.Text);

            if (sistema.CrearCuentaCorriente(id, limite))
                MessageBox.Show("Cuenta corriente creada.");
            else
                MessageBox.Show("Cliente no encontrado.");
        }

        // =========================
        // DEPOSITAR
        // =========================
        private void btnDepositar_Click(object sender, EventArgs e)
        {
            int numero = int.Parse(txtNumeroCuentaMov.Text);
            double monto = double.Parse(txtMonto.Text);

            var cuenta = sistema.BuscarCuenta(numero);

            if (cuenta != null && cuenta.Depositar(monto))
                MessageBox.Show("Depósito exitoso.");
            else
                MessageBox.Show("Operación inválida.");
        }

        // =========================
        // RETIRAR
        // =========================
        private void btnRetirar_Click(object sender, EventArgs e)
        {
            int numero = int.Parse(txtNumeroCuentaMov.Text);
            double monto = double.Parse(txtMonto.Text);

            var cuenta = sistema.BuscarCuenta(numero);

            if (cuenta != null && cuenta.Retirar(monto))
                MessageBox.Show("Retiro exitoso.");
            else
                MessageBox.Show("Fondos insuficientes o cuenta no encontrada.");
        }

        // =========================
        // CONSULTAR SALDO
        // =========================
        private void btnConsultarSaldo_Click(object sender, EventArgs e)
        {
            int numero = int.Parse(txtNumeroCuentaConsulta.Text);
            var cuenta = sistema.BuscarCuenta(numero);

            if (cuenta != null)
                MessageBox.Show($"Saldo actual: ${cuenta.ConsultarSaldo()}");
            else
                MessageBox.Show("Cuenta no encontrada.");
        }

        // =========================
        // LISTAR CUENTAS
        // =========================
        private void btnListarCuentas_Click(object sender, EventArgs e)
        {
            lstCuentas.Items.Clear();

            foreach (var cuenta in sistema.ObtenerCuentas())
            {
                lstCuentas.Items.Add(
                    $"Cuenta #{cuenta.NumeroCuenta} - {cuenta.Cliente.Nombre} - Saldo: ${cuenta.ConsultarSaldo()}"
                );
            }
        }

    }

}
