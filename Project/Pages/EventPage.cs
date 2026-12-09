using Project.Entities;
using Project.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Project.Pages
{
    public partial class EventPage : UserControl
    {
        private readonly Player _player;
        private StreetEvent _current;

        private Label lblStats, lblTitle, lblDescription, lblResult;
        private Button btnRisk, btnLeave, btnNext, btnMenu;

        public EventPage()
        {
            InitializeComponent();
        }

        public EventPage(Player player) : this()
        {
            _player = player;
            BuildInterface();
            this.Resize += (s, e) => ArrangeLayout();
            StartNewEvent();
            ArrangeLayout();
        }

        private void BuildInterface()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(30, 30, 35);

            lblStats = new Label { ForeColor = Color.Gold, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            lblTitle = new Label { ForeColor = Color.White, Font = new Font("Segoe UI", 13f, FontStyle.Bold) };
            lblDescription = new Label { ForeColor = Color.LightGray, Font = new Font("Segoe UI", 10.5f) };
            lblResult = new Label { ForeColor = Color.White, BackColor = Color.FromArgb(20, 20, 24), BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Padding = new Padding(10) };

            btnRisk = new Button { BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnRisk.Click += (s, e) => Resolve(true);

            btnLeave = new Button { BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnLeave.Click += (s, e) => Resolve(false);

            btnNext = new Button { Text = "Ще подія", BackColor = Color.DarkOrange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Visible = false };
            btnNext.Click += (s, e) => StartNewEvent();

            btnMenu = new Button { Text = "В меню", BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnMenu.Click += (s, e) =>
            {
                if (this.FindForm() is Form1 mainForm)
                    mainForm.ShowMainMenu();
            };

            this.Controls.AddRange(new Control[] { lblStats, lblTitle, lblDescription, lblResult, btnRisk, btnLeave, btnNext, btnMenu });
        }

        private void ArrangeLayout()
        {
            if (lblStats == null) return;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;
            if (w < 200 || h < 200) return;

            int margin = 20;
            int btnW = 170;
            int btnH = 40;

            lblStats.SetBounds(margin, 14, w - margin * 2 - 140, 24);
            btnMenu.SetBounds(w - margin - 130, 10, 130, 32);

            lblTitle.SetBounds(margin, 52, w - margin * 2, 32);
            lblDescription.SetBounds(margin, 90, w - margin * 2, 70);

            int btnY = 172;
            btnRisk.SetBounds(margin, btnY, btnW, btnH);
            btnLeave.SetBounds(margin + btnW + 12, btnY, btnW, btnH);
            btnNext.SetBounds(margin, btnY, btnW, btnH);

            lblResult.SetBounds(margin, btnY + btnH + 18, w - margin * 2, Math.Max(70, h - (btnY + btnH + 18) - margin));
        }

        public void StartNewEvent()
        {
            _current = EventGenerator.CreateRandom();
            lblTitle.Text = _current.Title;
            lblDescription.Text = _current.Description;
            lblResult.Text = "Обери, що робити.";

            btnRisk.Text = _current.RiskText;
            btnLeave.Text = _current.LeaveText;

            btnRisk.Visible = true;
            btnLeave.Visible = true;
            btnNext.Visible = false;
            UpdateUI();
        }

        private void Resolve(bool risk)
        {
            if (_current == null) return;

            lblResult.Text = risk ? _current.OnRisk(_player) : _current.OnLeave(_player);
            btnRisk.Visible = false;
            btnLeave.Visible = false;
            btnNext.Visible = true;
            UpdateUI();
        }

        public void UpdateUI()
        {
            if (_player == null || lblStats == null) return;
            lblStats.Text = $"{_player.GetName()} | HP: {_player.HP.GetCurrent()}/{_player.HP.GetMax()} | ${_player.GetGold()} | Авторитет: {_player.GetExperience()}/{_player.GetLevelCap()}";
        }
        private void EventPage_Load(object sender, EventArgs e) { }
    }
}
