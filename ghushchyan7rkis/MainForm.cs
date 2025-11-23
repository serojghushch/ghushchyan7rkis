using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ghushchyan7rkis.DB;

namespace ghushchyan7rkis
{
    public partial class MainForm : Form
    {
        Model1 db = new Model1();

        public MainForm()
        {
            InitializeComponent();
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string pass = textBox2.Text;


            var user = db.Users.FirstOrDefault(x => x.Login == login && x.Password == pass);

            if (user != null)
            {
                MessageBox.Show("Успешный вход!");
            }
            else
            {
                using (CaptchForm cf = new CaptchForm())
                {
                    if (cf.ShowDialog() == DialogResult.OK)
                    {
                        MessageBox.Show("Капча пройдена! Доступ разрешён.");
                    }
                    else
                    {
                        MessageBox.Show("Капча не пройдена!");
                    }
                }
            }
        }
    }
}
