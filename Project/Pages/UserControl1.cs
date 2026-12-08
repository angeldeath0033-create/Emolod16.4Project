using Project.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project.Pages
{
    public partial class UserControl1 : UserControl
    {
        Player player;
        public UserControl1()
        {
            InitializeComponent();
          
          
        }
        public UserControl1(Player player) : this()
        {
            this.player = player;
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

    }
}
