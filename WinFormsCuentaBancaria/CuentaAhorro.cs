using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsCuentaBancaria
{
    public class CuentaAhorro : CuentaBancaria
    {
        private double _tasaInteres;

        public CuentaAhorro(int numeroCuenta, Cliente cliente, double tasaInteres)
            : base(numeroCuenta, cliente)
        {
            _tasaInteres = tasaInteres;
        }

        public override bool Retirar(double monto)
        {
            if (monto > 0 && monto <= _saldo)
            {
                _saldo -= monto;
                return true;
            }
            return false;
        }

        public void AplicarInteres()
        {
            _saldo += _saldo * _tasaInteres;
        }
    }

}
