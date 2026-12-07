using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SegundaApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            lwElementos.Items.Add(txtNombre.Text);
        }
                
        private void Form1_Load(object sender, EventArgs e)
        {
            comboColor.Items.Add("Verde");
            comboColor.Items.Add("Rosa");
            comboColor.Items.Add("Azul");
            comboColor.Items.Add("Violeta");
        }

        private void btnPerfil_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            DateTime fecha = dtpFechaNacimiento.Value;
            string chocolate = cbChocolate.Checked == true ? "Le gusta el chocolate" : "No le gusta el chocolate";
            string tipo;
            if (radioButton1.Checked)
                tipo = "Wizard";
            else if (radioButton2.Checked)
                tipo = "Muggle";
            else
                tipo = "Squibs";
            string colorFavorito = comboColor.SelectedItem.ToString();
            string numeroFavorito = numNumeroFavorito.Value.ToString();
            MessageBox.Show($@"Nombre: {nombre}
            Fecha de Nacimiento: {fecha}
            {chocolate}
            {tipo}
            Color Favorito: {colorFavorito}
            Numero Favorito: {numeroFavorito}");    
        }
    }
}
