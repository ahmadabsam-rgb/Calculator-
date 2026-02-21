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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public Form2(List<string> cronologia)
        {
            InitializeComponent();
            StringBuilder sb = new StringBuilder();
            for (int i=0; i<cronologia.Count; i++)
            {
                 sb.Append(cronologia[i]+"\n");
            }
            richTextBoxCronologia.Text = sb.ToString();
            sb.Clear();
        }
    }
}
