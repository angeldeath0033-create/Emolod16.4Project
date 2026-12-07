using Project.Pages;
using System;
using Project.Entities;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project
{
    public partial class Form1 : Form
    {
        Player currentPlayer = new Player();
        UserControl1 userControl1;
        ShopPage shopPage;
        public Form1()
        {
            InitializeComponent();
            userControl1 = new UserControl1(currentPlayer);
            shopPage = new ShopPage();
        }

        public UserControl1 UserControl1 { get => userControl1; set => userControl1 = value; }
        public ShopPage ShopPage { get => shopPage; set => shopPage = value; }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            this.panel2.Controls.Add(UserControl1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            this.panel2.Controls.Add(ShopPage);
        }

        
    }
}
