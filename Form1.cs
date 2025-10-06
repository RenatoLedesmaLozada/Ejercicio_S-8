using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio3_S8
{
    public partial class Form1 : Form
    {
        Cola Cola1 = new Cola();
        Cola Cola2 = new Cola();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvCola1.ColumnCount = 1;
            dgvCola1.Columns[0].Name = "Cola 1";
            dgvCola1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvCola2.ColumnCount = 1;
            dgvCola2.Columns[0].Name = "Cola 2";
            dgvCola2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string valor = txtDato.Text.Trim();

            if (!string.IsNullOrEmpty(valor))
            {
                Cola1.Encolar(valor);
                dgvCola1.Rows.Add(valor); 
                txtDato.Clear();
            }
            else
            {
                MessageBox.Show("Ingrese algún dato por favor.");
            }
        }

        private void btnPasar_Click(object sender, EventArgs e)
        {
            if (!Cola1.Vacia())
            {
                string valor = Cola1.Desencolar();
                Cola2.Encolar(valor);
                dgvCola2.Rows.Add(valor);
                if (dgvCola1.Rows.Count > 0)
                    dgvCola1.Rows.RemoveAt(0);
            }
            else
            {
                MessageBox.Show("La cola 1 está vacía.");
            }
        }
    }
}
