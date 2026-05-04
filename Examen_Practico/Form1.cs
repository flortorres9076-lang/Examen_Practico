using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen_Practico
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbconsulta.Items.Add("Consulta general");
            cmbconsulta.Items.Add("Pediatría");
            cmbconsulta.Items.Add("Odontología");
            cmbconsulta.Items.Add("Laboratorio");
            cmbconsulta.Items.Add("Emergencia");

            dgvpacientes.Columns.Add("paciente", "Paciente");
            dgvpacientes.Columns.Add("edad", "Edad");
            dgvpacientes.Columns.Add("consulta", " Tipo de Consulta");
            dgvpacientes.Columns.Add("base", "Costo");
            dgvpacientes.Columns.Add("descuento", "Descuento");
            dgvpacientes.Columns.Add("total", "Total a pagar");
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            int edad = int.Parse(txtedad.Text);
            string consulta = cmbconsulta.Text;
            double costo = 0;
            double descuento = 0;
            double total = 0;

            if (consulta == "Consulta general")
            {
                costo = 300;
            }
            else if (consulta == "Pediatría")
            {
                costo = 400;
            }
            else if (consulta == "Odontología")
            {
                costo = 500;
            }
            else if (consulta == "Laboratorio")
            {
                costo = 350;
            }
            else if (consulta == "Emergencia")
            {
                costo = 700;
            }

            if (edad < 18)
            {
                descuento = costo * 0.1;
            }
            else if (edad >= 60)
            {
                descuento = costo * 0.15;
            }

            total = costo - descuento;

            txtbase.Text = costo.ToString() + " Lps";
            txtdescu.Text = descuento.ToString() + " Lps";
            txttotal.Text = total.ToString() + " Lps";

        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            dgvpacientes.Rows.Add(txtnombre.Text, txtedad.Text, cmbconsulta.Text, txtbase.Text, txtdescu.Text, txttotal.Text);
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtnombre.Text = "";
            txtedad.Text = "";
            cmbconsulta.SelectedItem = null;
            txtbase.Text = "";
            txtdescu.Text = "";
            txttotal.Text = "";
            txtnombre.Focus();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Desea salir del programa?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
