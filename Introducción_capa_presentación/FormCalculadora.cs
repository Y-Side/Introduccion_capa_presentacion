using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Introducción_capa_presentación
{
    public partial class FormCalculadora : Form
    {
        private double primerNumero = 0;
        private String operador = "";
        private Boolean esNuevoNumero = true;
        public FormCalculadora()
        {
            InitializeComponent();
        }

        private void btnNumero_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            if (esNuevoNumero)
            {
                txtPantalla.Text = "";
                esNuevoNumero = false;
            }
            if (txtPantalla.Text.Contains(".") && boton.Text == ".")
            {
                return;
            }
        txtPantalla.Text += boton.Text;
        }

        private void btnOperacion_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            primerNumero = Convert.ToDouble(txtPantalla.Text);
            operador = boton.Text;
            esNuevoNumero = true;
        }
    }
}
