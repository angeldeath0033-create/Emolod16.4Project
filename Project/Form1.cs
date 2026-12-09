using Project.Entities;
using Project.Pages;
using System;
using System.Windows.Forms;

namespace Project
{
    public partial class Form1 : Form
    {
        Player currentPlayer = new Player("Пабло Эскобар");
        ShopPage shopPage;
        BattlePage battlePage;
        EventPage eventPage;

        public Form1()
        {
            InitializeComponent();
            shopPage = new ShopPage(currentPlayer);
            battlePage = new BattlePage(currentPlayer);
            eventPage = new EventPage(currentPlayer);
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            battlePage.Dock = DockStyle.Fill;
            battlePage.UpdateUI();
            this.panel2.Controls.Add(battlePage);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            eventPage.Dock = DockStyle.Fill;
            eventPage.StartNewEvent();
            this.panel2.Controls.Add(eventPage);
        }

        private void Shop_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            shopPage.Dock = DockStyle.Fill;
            shopPage.UpdateUI();
            this.panel2.Controls.Add(shopPage);
        }

        public void ShowMainMenu()
        {
            this.panel2.Controls.Clear();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Space)
            {
                if (this.panel2.Controls.Contains(battlePage))
                {
                    battlePage.ToggleBattleLog();
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}