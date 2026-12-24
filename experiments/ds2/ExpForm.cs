using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ExpValue
{
    public partial class ExpForm : Form
    {
        ExpressClass obj = new ExpressClass();

        public ExpForm()
        {
            InitializeComponent();
        }

        private void ExpForm_Load(object sender, EventArgs e)
        {
            ExpBox.Text = "(56-20)/(4+2)";
        }

        private void PostexpBtn_Click(object sender, EventArgs e)
        {
            obj.exp = ExpBox.Text;
            InfoBox.Text = obj.Trans1();
            PostexpBox.Text = obj.Disppostexp();
        }

        private void ValueBtn_Click(object sender, EventArgs e)
        {
            double v = 0;
            string msg = "";
            if (obj.GetValue1(ref v, ref msg))
            {
                ValueBox.Text = v.ToString();
                InfoBox.Text = msg;
            }
        }
    }
}
