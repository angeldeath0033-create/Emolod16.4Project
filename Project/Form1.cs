using Project.Pages;
using System;
using Project.Entities;
using System.Windows.Forms;

namespace Project
{
    public partial class Form1 : Form
    {
        Player currentPlayer = new Player("Пабло Эскобар");
        UserControl1 userControl1;
        ShopPage shopPage;
        BattlePage battlePage;

        public Form1()
        {
            InitializeComponent();
            userControl1 = new UserControl1(currentPlayer);
            shopPage = new ShopPage();
            battlePage = new BattlePage(currentPlayer);
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }

        // Кнопка 1: БІЙ
        private void button1_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            battlePage.Dock = DockStyle.Fill;
            battlePage.UpdateUI();
            this.panel2.Controls.Add(battlePage);
        }

        // Кнопка 2: ПРОФІЛЬ
        private void button2_Click(object sender, EventArgs e)
        {
            this.panel2.Controls.Clear();
            userControl1.Dock = DockStyle.Fill;
            this.panel2.Controls.Add(userControl1);
        }

        public void ShowMainMenu()
        {
            this.panel2.Controls.Clear();
        }

        // Перехоплення клавіші ПРОБІЛ (Space) для показу/приховування історії бою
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