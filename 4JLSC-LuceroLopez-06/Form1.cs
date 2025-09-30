using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4JLSC_LuceroLopez_06
{

public partial class Form1 : Form

    {
        public Form1()
        {
            InitializeComponent();

        }


        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btntransporte_Click(object sender, EventArgs e)
        {
            if (rbterrestre.Checked)
            {
                int ruedas = 0;
                int capacidad = 0;
                string modelo = "";
                string marca = "";
                string combustible = "";
                if (!string.IsNullOrEmpty(textBox6.Text))
                {
                    if (int.TryParse(textBox6.Text, out int valor) && valor > 0)
                    {
                        ruedas = valor;
                    }
                    else
                    {
                        MessageBox.Show("Debes ingresar un valor positivo entero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }


                }
                else
                {
                    MessageBox.Show("El texbox6 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (string.IsNullOrEmpty(textBox7.Text))
                {
                    MessageBox.Show("El texbox7 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    combustible = textBox7.Text;
                }
                if (string.IsNullOrEmpty(textBox8.Text))
                {
                    MessageBox.Show("El texbox8 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    marca = textBox8.Text;
                }
                if (string.IsNullOrEmpty(textBox9.Text))
                {
                    MessageBox.Show("El texbox9 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    modelo = textBox9.Text;
                }
                if (!string.IsNullOrEmpty(textBox10.Text))
                {
                    if (int.TryParse(textBox10.Text, out int valor2) && valor2 > 0)
                    {
                        capacidad = valor2;
                    }
                    else
                    {
                        MessageBox.Show("Debes ingresar un valor positivo entero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }


                }
                else
                {
                    MessageBox.Show("El texbox10 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Terrestre terrestre = new Terrestre(ruedas, combustible, marca, modelo, capacidad);
                label6.Text = terrestre.Descripcion();
                label7.Text = terrestre.MedioTransporte();

            }
            else if (rbacuatico.Checked)
            {
                string propulsion = "";
                string material = "";
                string modelo = "";
                string marca = "";
                int capacidad = 0;
                if (string.IsNullOrEmpty(textBox6.Text))
                {
                    MessageBox.Show("El textbox6 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    propulsion = textBox6.Text;
                }
                if (string.IsNullOrEmpty(textBox7.Text))
                {
                    MessageBox.Show("El texbox7 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    material = textBox7.Text;
                }
                if (string.IsNullOrEmpty(textBox8.Text))
                {
                    MessageBox.Show("El texbox8 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    marca = textBox8.Text;
                }
                if (string.IsNullOrEmpty(textBox9.Text))
                {
                    MessageBox.Show("El texbox9 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    modelo = textBox9.Text;
                }
                if (!string.IsNullOrEmpty(textBox10.Text))
                {
                    if (int.TryParse(textBox10.Text, out int valor2) && valor2 > 0)
                    {
                        capacidad = valor2;
                    }
                    else
                    {
                        MessageBox.Show("Debes ingresar un valor positivo entero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }


                }
                else
                {
                    MessageBox.Show("El texbox10 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Acuatico acuatico = new Acuatico(propulsion, material, marca, modelo, capacidad);
                label6.Text = acuatico.Descripcion();
                label7.Text = acuatico.MedioTransporte();

            }
            else if (rbaereo.Checked)
            {
                double envergadura = 0;
                int capacidad = 0;
                double altitud = 0;
                string modelo = "";
                string marca = "";

                if (!string.IsNullOrEmpty(textBox6.Text))
                {
                    if (int.TryParse(textBox6.Text, out int valor) && valor > 0)
                    {
                        envergadura = valor;
                    }
                    else
                    {
                        MessageBox.Show("Debes ingresar un valor positivo entero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }


                }
                else
                {
                    MessageBox.Show("El texbox6 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!string.IsNullOrEmpty(textBox7.Text))
                {
                    if (double.TryParse(textBox7.Text, out double valor2) && valor2 > 0)
                    {
                        altitud = valor2;
                    }
                    else
                    {
                        MessageBox.Show("Debes imgresar un valor positivo entero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;

                    }
                }
                else
                {
                    MessageBox.Show("El texbox7 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;

                }
                if (string.IsNullOrEmpty(textBox8.Text))
                {
                    MessageBox.Show("El texbox8 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    marca = textBox8.Text;
                }
                if (string.IsNullOrEmpty(textBox9.Text))
                {
                    MessageBox.Show("El texbox9 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    modelo = textBox4.Text;
                }
                if (!string.IsNullOrEmpty(textBox10.Text))
                {
                    if (int.TryParse(textBox10.Text, out int valor3) && valor3 > 0)
                    {
                        capacidad = valor3;
                    }
                    else
                    {
                        MessageBox.Show("Debes ingresar un valor positivo entero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }


                }
                else
                {
                    MessageBox.Show("El texbox10 no puede estar vacio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Areo areo = new Areo(envergadura, altitud, marca, modelo, capacidad);
                label6.Text = areo.Descripcion();
                label7.Text = areo.MedioTransporte();

            }
            else
            {
                MessageBox.Show("Debes elegir una opcion antes", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            label6.Text = "Descripcion";
            label7.Text = "Medio Transporte";

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
