using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ghushchyan7rkis
{
    public partial class CaptchForm: Form
    {
        string captch = "";   
        Random rnd = new Random();

        public CaptchForm()
        {
            InitializeComponent();
        }

        void CreateCaptch()
        {
            string symbols = "QWERTYUPASDFGHJKLZXCVBNM1234567890";
            captch = "";

            for (int i = 0; i < 5; i++)
            {
                captch += symbols[rnd.Next(symbols.Length)];
            }

            labelCaptch.Text = captch;

            textBoxCaptch.Text = "";       
            textBoxCaptch.Focus();         
        }

        private void CaptchForm_Load(object sender, EventArgs e)
        {
            CreateCaptch();
            timer1.Start();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void textBoxCaptch_TextChanged(object sender, EventArgs e)
        {
            if (textBoxCaptch.Text == captch)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
