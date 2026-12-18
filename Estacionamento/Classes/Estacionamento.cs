using System;
using System;
using System.Collections.Generic;
using System.Text;


namespace Estacionamento.Classes
{
    public class Estacionamento
    {
        public double CobrarClientes(
            double horasestacionado,
            double valorPorhora)
        {
            double resultado = horasestacionado * valorPorhora;

            return resultado;
        }

        public double CobrarClientes(
            double horasestacionado,
            double minutosestacionado,
            double valorPorhora)
        {
            double resultado =
                (horasestacionado + minutosestacionado / 60)
                * valorPorhora;

            return resultado;
        }
    }
}
