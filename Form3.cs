using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Data.Odbc;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp19;

namespace WindowsFormsApp19
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
        
        
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
        Form form = new Form();
        form.Show();
        Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        OpenFileDialog ofd = new OpenFileDialog();
        ofd.Title="Выберите фото сотрудника";
            ofd.Filter = "Файлы JPG,PNG|*jpg;*png|Все файлы (*.*)|*.*";
        if(ofd.ShowDialog() == DialogResult.OK)
         pictureBox1.Image=Image.FromFile(ofd.FileName);



        }
    }
}
