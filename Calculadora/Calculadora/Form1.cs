using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double num1, num2, resultado;
        string operacion;

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void b1_Click(object sender, EventArgs e)
        {
            tbNumeros.Text = tbNumeros.Text + "1";
        }

        private void b2_Click(object sender, EventArgs e)
        {
            tbNumeros.Text = tbNumeros.Text + "2";
        }

        private void b3_Click(object sender, EventArgs e)
        {
            tbNumeros.Text = tbNumeros.Text + "3";
        }

        private void b4_Click(object sender, EventArgs e)
        {
            tbNumeros.Text = tbNumeros.Text + "4";
        }

        private void b5_Click(object sender, EventArgs e)
        {
            tbNumeros.Text = tbNumeros.Text + "5";
        }

        private void b6_Click(object sender, EventArgs e)
        {
            tbNumeros.Text = tbNumeros.Text + "6";
        }

        private void b7_Click(object sender, EventArgs e)
        {
            tbNumeros.Text = tbNumeros.Text + "7";
        }

        private void b8_Click(object sender, EventArgs e)
        {
            tbNumeros.Text = tbNumeros.Text + "8";
        }

        private void b9_Click(object sender, EventArgs e)
        {
            tbNumeros.Text = tbNumeros.Text + "9";
        }

        private void bPunto_Click(object sender, EventArgs e)
        {
            tbNumeros.Text = tbNumeros.Text + ".";
        }

        private void b0_Click(object sender, EventArgs e)
        {
            tbNumeros.Text = tbNumeros.Text + "0";
        }

        private void bIgual_Click(object sender, EventArgs e)
        {
            num2 = double.Parse(tbNumeros.Text);

            switch (operacion)
            {
                case "+":
                    resultado = num1 + num2;
                    tbNumeros.Text = resultado.ToString();
                    break;

                case "-":
                    resultado = num1 - num2;
                    tbNumeros.Text = resultado.ToString();
                    break;

                case "*":
                    resultado = num1 * num2;
                    tbNumeros.Text = resultado.ToString();
                    break;

                case "/":
                    if (num2 == 0) { 
                       MessageBox.Show("No se puede dividir entre cero.");
                        tbNumeros.Clear();
                    }
                    else
                    {
                        resultado = num1 / num2;
                        tbNumeros.Text = resultado.ToString();
                    }
                    break;
            }
        }

        private void bMas_Click(object sender, EventArgs e)
        {
            operacion = "+";
            num1 = double.Parse(tbNumeros.Text);
            tbNumeros.Clear();


        }

        private void bMenos_Click(object sender, EventArgs e)
        {

            operacion = "-";
            num1 = double.Parse(tbNumeros.Text);
            tbNumeros.Clear();

        }

        private void bMulti_Click(object sender, EventArgs e)
        {
            operacion = "*";
            num1 = double.Parse(tbNumeros.Text);
            tbNumeros.Clear();
        }

        private void bDiv_Click(object sender, EventArgs e)
        {
            operacion = "/";
            num1 = double.Parse(tbNumeros.Text);
            tbNumeros.Clear();
        }

        private void tbNumeros_TextChanged(object sender, EventArgs e)
        {

        }

        private void bBorrar_Click(object sender, EventArgs e)
        {
            num2 = 0;
            resultado = 0;
            num1 = 0;
            tbNumeros.Clear();
        }

        private void bBorNum_Click(object sender, EventArgs e)
        {
            tbNumeros.Text = tbNumeros.Text.Remove(tbNumeros.Text.Length - 1);
        }

          
    }
}
