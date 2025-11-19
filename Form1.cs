using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica8
{
    public partial class Form1 : Form
    {
        List<Empleado> practica8;
        public Form1()
        {
            InitializeComponent();
            practica8 = new List<Empleado>();

        }

        private void djvEmpleados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void bntGuardar_Click(object sender, EventArgs e)
        {
            Empleado emp = new Empleado();
            emp.Nombre = txtNombre.Text;
            emp.Cargo = txtCargo.Text;
            emp.Salario = (double)txtSalario.Value;

            practica8.Add(emp);

            cargarpractica8();
            limpiarcampos();
        }
        private void cargarpractica8()
        {
            djvEmpleados.DataSource = null;
            djvEmpleados.DataSource = practica8;
        }
        private void limpiarcampos()
        {
            txtNombre.Clear();
            txtCargo.Clear();
            txtSalario.Value=0;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {

                int i = djvEmpleados.CurrentCell.RowIndex;
            practica8.RemoveAt(i);
            cargarpractica8(); 
        }
            catch
            {
                MessageBox.Show("Hubo un error", "Error");
            }
}
    }
}