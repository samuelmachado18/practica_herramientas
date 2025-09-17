using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prueba
{
    public class ClsEmpleados
    {

        public int Documento { get; set; }
        public string Nombre { get; set; }
        public string Cargo { get; set; }
        public double SalarioBase { get; set; }
        public int HorasExtra { get; set; }
        public double PorcentajeDeducciones { get; set; }

        public ClsEmpleados(int documento, string nombre, string cargo, double salariobase, int horasextra, double porcentajededucciones)
        {
            Documento = documento;
            Nombre = nombre;
            Cargo = cargo;
            SalarioBase = salariobase;
            HorasExtra = horasextra;
            PorcentajeDeducciones = porcentajededucciones;
        }

        public bool Validar()
        {
            if (Documento.ToString().Length < 5)
            {
                MessageBox.Show("El documento debe tener al menos 5 digitos", "Atencion!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (Nombre.Length < 3)
            {
                MessageBox.Show("El nombre debe tener al menos 3 caracteres", "Atencion!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (SalarioBase < 0 || SalarioBase > 100000000)
            {
                MessageBox.Show("El salario no esta dentro del rango permitido", "Atencion!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (HorasExtra < 0 || HorasExtra > 100)
            {
                MessageBox.Show("Las horas extra deben estar en el rango de 0 a 100", "Atencion!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (PorcentajeDeducciones < 0 || PorcentajeDeducciones > 100)
            {
                MessageBox.Show("El porcentaje de deducciones debe estar en el rango de 0 a 100");
                return false;
            }

            else
            {
                return true;
            }
        }

        public double CalculoSaLario()
        {
            double valorhora = SalarioBase / 160;
            double valorhorasextra = valorhora * 1.5 * HorasExtra;
            double totaldeducciones = SalarioBase * (PorcentajeDeducciones / 100);
            double salarioneto = SalarioBase + valorhorasextra - totaldeducciones;

            return salarioneto;
        }

        public override string ToString()
        {
            return $"NOMBRE: {Nombre} - DOCUMENTO: {Documento} - CARGO: {Cargo} - SALARIO NETO: {CalculoSaLario()}";
        }
    }
}
