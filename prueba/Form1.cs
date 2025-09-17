namespace prueba
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cboCargo.Items.Add("Administrador");
            cboCargo.Items.Add("Empleado");
        }
        private List<ClsEmpleados> lista = new List<ClsEmpleados>();
        public void IniciarForms()
        {
            txtNombre.Clear();
            txtSalarioBase.Clear();
            txtPorcentaje.Clear();
            txtHorasExtras.Clear();
            txtDocumento.Clear();
            txtBusqueda.Clear();
            txtNombre.Focus();
            cboCargo.SelectedIndex = -1;

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            bool encontrado = false;
            if (txtBusqueda.Text != null)
            {
                foreach (ClsEmpleados emp in lista)
                {
                    if (emp.Documento == int.Parse(txtBusqueda.Text))
                    {
                        MessageBox.Show("Empleado encontrado", "Atencion!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        encontrado = true;
                        lstNomina.Items.Clear();
                        lstNomina.Items.Add(emp.ToString());
                        break;
                    }

                }
                if (!encontrado)
                {
                    MessageBox.Show("Empleado no encontrado en la base de datos", "Atencion!!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }

            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {

            var nombre = txtNombre.Text ?? "";

            if (!int.TryParse(txtDocumento.Text, out int documento))
            {
                MessageBox.Show("El documento debe ser un valor numerico", "Atencion!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (int.TryParse(txtNombre.Text, out _))
            {
                MessageBox.Show("El nombre no debe ser un valor numerico", "Atencion!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            if (cboCargo.SelectedItem == null)
            {
                MessageBox.Show("El cargo no debe estar vacio.", "Atencion!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            ClsEmpleados empleados = new ClsEmpleados(documento, nombre, cboCargo.Text, double.Parse(txtSalarioBase.Text), int.Parse(txtHorasExtras.Text), double.Parse(txtPorcentaje.Text));
            if (!empleados.Validar())
            {
                return;
            };

            if (lista.Any(x => x.Documento == documento))
            {
                MessageBox.Show("El docuemento ya esta registrado.", "Atencion!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                lista.Add(empleados);

                lstNomina.Items.Add(empleados);
            }
            IniciarForms();



        }

       

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                
                e.Handled = true;
            }
        }
    }
}
