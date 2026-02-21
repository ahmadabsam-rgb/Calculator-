using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calcolatrice2
{
    public partial class Form1 : Form
    {
        private List<double> num = new List<double>();
        private List<int> operazioni = new List<int>();
        private List<string> cronologia = new List<string>();
        public double n;
        public double nFake;
        public double nV;
        public Boolean virgola;
        public int conta;
        public int conta2;
        public int contaNum;
        public string stringaTot;
        public int prova;
        public Boolean verificaSegno;
        public Boolean verificaSeno;
        public Boolean verificaRadice;
        public Boolean verifica1;
        public Boolean verifica2;

        public Form1()
        {
            this.n = 0;
            this.nV = 0;
            this.virgola = false;
            this.conta = 0;
            this.conta2 = 0;
            this.contaNum = -1;
            this.stringaTot = "";
            this.prova = 1;
            this.verificaSegno = true;
            this.verificaSeno = false;
            this.verificaRadice = true;
            this.verifica1 = true;
            this.verifica2 = true;
            InitializeComponent();
        }

        private void roundedButton1_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            verificaSegno = true;
            conta2 = 0;
            if (this.virgola == true)
            {
                this.nV = (0.1 * Math.Pow(0.1, conta)) + this.nV;
                conta++;
            }
            else
            {
                if (this.n >= 1)
                {
                    this.n = (this.n * 10) + 1;
                }
                else
                {
                    this.n = 1;
                }
            }
            this.nFake = this.n + this.nV;
            textBox1.Text = stringaTot + this.nFake.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void roundedButton2_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            verificaSegno = true;
            conta2 = 0;
            if (this.virgola == true)
            {
                this.nV = (0.2 * Math.Pow(0.1, conta)) + this.nV;
                conta++;

            }
            else
            {
                if (this.n >= 1)
                {
                    this.n = (this.n * 10) + 2;
                }
                else
                {
                    this.n = 2;
                }
            }
            this.nFake = this.n + this.nV;
            textBox1.Text = stringaTot + this.nFake.ToString();
        }

        private void roundedButton3_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            verificaSegno = true;
            conta2 = 0;
            if (this.virgola == true)
            {
                this.nV = (0.3 * Math.Pow(0.1, conta)) + this.nV;
                conta++;

            }
            else
            {
                if (this.n >= 1)
                {
                    this.n = (this.n * 10) + 3;
                }
                else
                {
                    this.n = 3;
                }
            }
            this.nFake = this.n + this.nV;
            textBox1.Text = stringaTot + this.nFake.ToString();
        }

        private void roundedButton4_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            verificaSegno = true;
            conta2 = 0;
            if (this.virgola == true)
            {
                this.nV = (0.4 * Math.Pow(0.1, conta)) + this.nV;
                conta++;

            }
            else
            {
                if (this.n >= 1)
                {
                    this.n = (this.n * 10) + 4;
                }
                else
                {
                    this.n = 4;
                }
            }
            this.nFake = this.n + this.nV;
            textBox1.Text = stringaTot + this.nFake.ToString();
        }

        private void roundedButton5_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            verificaSegno = true;
            conta2 = 0;
            if (this.virgola == true)
            {
                this.nV = (0.5 * Math.Pow(0.1, conta)) + this.nV;
                conta++;

            }
            else
            {
                if (this.n >= 1)
                {
                    this.n = (this.n * 10) + 5;
                }
                else
                {
                    this.n = 5;
                }
            }
            this.nFake = this.n + this.nV;
            textBox1.Text = stringaTot + this.nFake.ToString();
        }

        private void roundedButton6_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            verificaSegno = true;
            conta2 = 0;
            if (this.virgola == true)
            {
                this.nV = (0.6 * Math.Pow(0.1, conta)) + this.nV;
                conta++;
            }
            else
            {
                if (this.n >= 1)
                {
                    this.n = (this.n * 10) + 6;
                }
                else
                {
                    this.n = 6;
                }
            }
            this.nFake = this.n + this.nV;
            textBox1.Text = stringaTot + this.nFake.ToString();
        }

        private void roundedButton7_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            verificaSegno = true;
            conta2 = 0;
            if (this.virgola == true)
            {
                this.nV = (0.7 * Math.Pow(0.1, conta)) + this.nV;
                conta++;
            }
            else
            {
                if (this.n >= 1)
                {
                    this.n = (this.n * 10) + 7;
                }
                else
                {
                    this.n = 7;
                }
            }
            this.nFake = this.n + this.nV;
            textBox1.Text = stringaTot + this.nFake.ToString();
        }

        private void roundedButton8_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            verificaSegno = true;
            conta2 = 0;
            if (this.virgola == true)
            {
                this.nV = (0.8 * Math.Pow(0.1, conta)) + this.nV;
                conta++;
            }
            else
            {
                if (this.n >= 1)
                {
                    this.n = (this.n * 10) + 8;
                }
                else
                {
                    this.n = 8;
                }
            }
            this.nFake = this.n + this.nV;
            textBox1.Text = stringaTot + this.nFake.ToString();
        }

        private void roundedButton9_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            verificaSegno = true;
            conta2 = 0;
            if (this.virgola == true)
            {
                this.nV = (0.9 * Math.Pow(0.1, conta)) + this.nV;
                conta++;
            }
            else
            {
                if (this.n >= 1)
                {
                    this.n = (this.n * 10) + 9;
                }
                else
                {
                    this.n = 9;
                }
            }
            this.nFake = this.n + this.nV;
            textBox1.Text = stringaTot + this.nFake.ToString();
        }

        private void roundedButton0_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            verificaSegno = true;
            string StringaZero = "";
            if (this.virgola == true)
            {
                this.nV = (0 * Math.Pow(0.1, conta)) + this.nV;
                conta++;
                conta2++;
                this.nFake = this.n + this.nV;
                for (int i = 0; i < conta2; i++)
                {
                    StringaZero += "0";
                }
                if (this.nV == 0)
                {
                    textBox1.Text = stringaTot + this.nFake.ToString() + "," + StringaZero;
                }
                else
                {
                    textBox1.Text = stringaTot + this.nFake.ToString() + StringaZero;
                }

            }
            else
            {
                this.n = (this.n * 10);
                this.nFake = this.n;
                textBox1.Text = stringaTot + this.nFake.ToString();
            }
        }

        private void roundedButtonVirgola_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            if (this.virgola == false)
            {
                this.virgola = true;
                this.nFake = this.n;
                textBox1.Text = stringaTot + this.nFake.ToString() + ",";
            }
        }

        private void roundedButtonSomma_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            if (verificaSegno == true)
            {
                this.num.Add(this.nFake);
                contaNum++;
                int nOperazioni = operazioni.Count();
                if (this.verificaSeno == true)
                {
                    if (operazioni[nOperazioni - 1] == 6)
                    {
                        this.stringaTot = textBox1.Text + "°)";
                    }
                    else if (operazioni[nOperazioni - 1] == 7)
                    {
                        this.stringaTot = textBox1.Text + " rad)";
                    }
                    this.verificaSeno = false;
                    textBox1.Text = stringaTot;
                }
                this.stringaTot = textBox1.Text + "+";
                this.operazioni.Add(1);
                textBox1.Text = stringaTot;
                this.n = 0;
                this.nV = 0;
                this.virgola = false;
                this.conta = 0;
                verificaSegno = false;
                this.nFake = 0;
                verifica2 = true;
                verifica1 = true;
                this.verificaRadice = false;
            }
        }

        private void roundedButtonSottrazione_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            if (verificaSegno == true)
            {
                if (this.stringaTot != "" || this.nFake != 0)
                {
                    int nOperazioni = operazioni.Count();
                    if (this.verificaSeno == true)
                    {
                        if (operazioni[nOperazioni - 1] == 6)
                        {
                            this.stringaTot = textBox1.Text + "°)";
                        }
                        else if (operazioni[nOperazioni - 1] == 7)
                        {
                            this.stringaTot = textBox1.Text + " rad)";
                        }
                        this.verificaSeno = false;
                        textBox1.Text = stringaTot;
                    }
                    this.stringaTot = textBox1.Text + "-";
                }
                else
                {
                    this.stringaTot = "-";
                }
                this.num.Add(this.nFake);
                contaNum++;
                this.operazioni.Add(2);
                textBox1.Text = stringaTot;
                this.n = 0;
                this.nV = 0;
                this.virgola = false;
                this.conta = 0;
                verificaSegno = false;
                this.nFake = 0;
                verifica2 = true;
                verifica1 = true;
                this.verificaRadice = false;
            }
        }

        private void roundedButtonMoltiplicazione_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            if (verificaSegno == true)
            {
                this.num.Add(this.nFake);
                contaNum++;
                int nOperazioni = operazioni.Count();
                if (this.verificaSeno == true)
                {
                    if (operazioni[nOperazioni - 1] == 6)
                    {
                        this.stringaTot = textBox1.Text + "°)";
                    }
                    else if (operazioni[nOperazioni - 1] == 7)
                    {
                        this.stringaTot = textBox1.Text + " rad)";
                    }
                    this.verificaSeno = false;
                    textBox1.Text = stringaTot;
                }
                this.stringaTot = textBox1.Text + "×";
                this.operazioni.Add(3);
                textBox1.Text = stringaTot;
                this.n = 0;
                this.nV = 0;
                this.virgola = false;
                this.conta = 0;
                verificaSegno = false;
                this.nFake = 0;
                verifica2 = true;
                verifica1 = true;
                this.verificaRadice = false;
            }
        }

        private void roundedButtonDivisione_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            if (verificaSegno == true)
            {
                this.num.Add(this.nFake);
                contaNum++;
                int nOperazioni = operazioni.Count();
                if (this.verificaSeno == true)
                {
                    this.stringaTot = textBox1.Text + "÷";
                    if (operazioni[nOperazioni - 1] == 6)
                    {
                        this.stringaTot = textBox1.Text + "°)";
                    }
                    else if (operazioni[nOperazioni - 1] == 7)
                    {
                        this.stringaTot = textBox1.Text + " rad)";
                    }
                    this.verificaSeno = false;
                    textBox1.Text = stringaTot;
                }
                this.stringaTot = textBox1.Text + "÷";
                this.operazioni.Add(4);
                textBox1.Text = stringaTot;
                this.n = 0;
                this.nV = 0;
                this.virgola = false;
                this.conta = 0;
                verificaSegno = false;
                this.nFake = 0;
                verifica2 = true;
                verifica1 = true;
                this.verificaRadice = false;
            }
        }

        private void roundedButtonUguale_Click(object sender, EventArgs e)
        {
            if (verificaSegno == true)
            {
                int nOperazioni = operazioni.Count();
                if (this.verificaSeno == true)
                {
                    if (operazioni[nOperazioni - 1] == 6)
                    {
                        this.stringaTot = textBox1.Text + "°)";
                    }
                    else if (operazioni[nOperazioni - 1] == 7)
                    {
                        this.stringaTot = textBox1.Text + " rad)";
                    }
                    this.verificaSeno = false;
                    textBox1.Text = stringaTot;
                }
                else if (this.verificaRadice == true)
                {
                    textBox1.Text = stringaTot;
                }
                else{
                    textBox1.Text = stringaTot + this.nFake;
                }
                Boolean verifica = true;
                this.num.Add(this.nFake);
                textBox2.Text = textBox1.Text;
                int i = 0;
                while (i < operazioni.Count)
                {
                    if (operazioni[i] == 5 || operazioni[i] == 6 || operazioni[i] == 7)
                    {
                        double risultatoParziale = 0;
                        if (operazioni[i] == 5)
                        {
                            risultatoParziale = Math.Sqrt(num[i]);
                        }
                        else if (operazioni[i] == 6)
                        {
                            double radianti = num[i] * (Math.PI / 180.0);
                            risultatoParziale = Math.Sin(radianti);
                        }
                        else if (operazioni[i] == 7)
                        {
                            risultatoParziale = Math.Sin(num[i]);
                        }
                        num[i] = risultatoParziale;
                        operazioni.RemoveAt(i);
                    }
                    else
                    {
                        i++;
                    }
                }
                i = 0;
                while (i < operazioni.Count)
                {
                    if (operazioni[i] == 3 || operazioni[i] == 4)
                    {
                        double risultatoParziale = 0;
                        if (operazioni[i] == 3)
                        {
                            risultatoParziale = num[i] * num[i + 1];
                        }
                        else
                        {
                            if (num[i + 1] == 0)
                            {
                                textBox1.Text = "error";
                                verifica = false;
                            }
                            else
                            {
                                risultatoParziale = num[i] / num[i + 1];
                            }
                        }
                        num[i] = risultatoParziale;
                        num.RemoveAt(i + 1);
                        operazioni.RemoveAt(i);
                    }
                    else
                    {
                        i++;
                    }
                }
                double risultato = num[0];
                for (int j = 0; j < operazioni.Count; j++)
                {
                    if (operazioni[j] == 1)
                    {
                        risultato = risultato + num[j + 1];
                    }
                    else if (operazioni[j] == 2)
                    {
                        risultato = risultato - num[j + 1];
                    }
                }
                if (verifica == true)
                {
                    textBox1.Text = risultato.ToString();
                }
                else
                {
                    textBox1.Text = "error";
                }
                this.stringaTot = textBox2.Text + "=" + textBox1.Text;
                this.cronologia.Add(stringaTot);
                this.stringaTot = "";
                conta = 0;
                conta2 = 0;
                operazioni.Clear();
                num.Clear();
                this.n = 0;
                this.nV = 0;
                this.virgola = false;
                this.nFake = risultato;
            }
        }  

        private void roundedButtonRadice_Click(object sender, EventArgs e)
        {
            if (verifica2 == true)
            {
                if (this.nFake != 0)
                {
                    if (this.operazioni.Count == 0)
                    {
                        this.stringaTot = "√" + textBox1.Text;
                        this.verificaRadice = true;
                    }
                    else
                    {
                        string temp = this.nFake.ToString();
                        this.stringaTot = textBox1.Text.Remove(this.stringaTot.Count(), temp.Count()) + "√" + this.nFake;
                        this.verificaRadice = true;
                    }

                }
                else if (this.stringaTot == "")
                {
                    this.stringaTot = "√";
                    verificaSegno = false;
                }
                else
                {
                    this.stringaTot = textBox1.Text + "√";
                    verificaSegno = false;
                }
                textBox1.Text = stringaTot;
                this.operazioni.Add(5);
                this.n = 0;
                this.nV = 0;
                this.virgola = false;
                this.conta = 0;
                verifica1 = false;   
            }
            
        }

        private void roundedButtonClear_Click(object sender, EventArgs e)
        {
            this.n = 0;
            this.nFake = 0;
            this.nV = 0;
            textBox1.Text = this.n.ToString();
            this.virgola = false;
            conta = 0;
            conta2 = 0;
            num.Clear();
            textBox2.Text = "";
            this.stringaTot = "";
            operazioni.Clear();
            verifica2 = true;
            verifica1 = true;
        }

        private void roundedButtonCronologia_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2(this.cronologia);
            f2.ShowDialog();
        }

        private void roundedButtonSeno_Click(object sender, EventArgs e)
        {
            if (verifica1 == true)
            {
                if (radioButtonGradi.Checked)
                {
                    this.operazioni.Add(6);
                    if (this.nFake != 0)
                    {
                        if (this.operazioni.Count == 0)
                        {
                            this.stringaTot = "Sin(" + this.nFake + "°)";
                        }
                        else
                        {
                            string temp = this.nFake.ToString();
                            this.stringaTot = textBox1.Text.Remove(this.stringaTot.Count(), temp.Count()) + "Sin(" + this.nFake + "°)";
                        }
                    }
                    else if (this.stringaTot == "")
                    {
                        this.stringaTot = "Sin(";
                        this.verificaSeno = true;
                        verificaSegno = false;
                    }
                    else
                    {
                        this.stringaTot = textBox1.Text + "Sin(";
                        this.verificaSeno = true;
                        verificaSegno = false;
                    }
                }
                else
                {
                    this.operazioni.Add(7);
                    if (this.nFake != 0)
                    {
                        if (this.operazioni.Count == 0)
                        {
                            this.stringaTot = "Sin(" + this.nFake + " rad)";
                        }
                        else
                        {
                            string temp = this.nFake.ToString();
                            this.stringaTot = textBox1.Text.Remove(this.stringaTot.Count(), temp.Count()) + "Sin(" + this.nFake + " rad)";
                        }
                    }
                    else if (this.stringaTot == "")
                    {
                        this.stringaTot = "Sin(";
                        this.verificaSeno = true;
                        verificaSegno = false;
                    }
                    else
                    {
                        this.stringaTot = textBox1.Text + "Sin(";
                        this.verificaSeno = true;
                        verificaSegno = false;
                    }
                }
                textBox1.Text = stringaTot;
                this.n = 0;
                this.nV = 0;
                this.virgola = false;
                this.conta = 0;
                verifica2 = false;
                verifica1 = false;
            }
        }
    }
}
