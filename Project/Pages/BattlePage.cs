
using Project.Entities;
using Project.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Project.Pages
{
    public partial class BattlePage : UserControl
    {
        private Player _player;
        private Enemy _currentEnemy;

        private Label lblPlayerInfo, lblEnemyInfo, lblPlayerXP;
        private ProgressBar pbPlayerHP, pbEnemyHP;
        private PictureBox pbPlayerSprite, pbEnemySprite;
        private Button btnAttack, btnFindEnemy, btnHeal, btnExitMenu;

        private Label lblLogHint;
        private RichTextBox rtbBattleLog;

        public BattlePage(Player player)
        {
            InitializeComponent();
            _player = player;
            BuildInterface();
            this.Resize += (s, e) => ArrangeLayout();
            ArrangeLayout();
            UpdateUI();
        }

        private void BuildInterface()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(30, 30, 35);

            // --- ГРАВЕЦЬ ---
            lblPlayerInfo = new Label { ForeColor = Color.White, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            pbPlayerHP = new ProgressBar();
            pbPlayerSprite = new PictureBox { BackColor = Color.SteelBlue, SizeMode = PictureBoxSizeMode.Zoom };
            lblPlayerXP = new Label { ForeColor = Color.Gold, Font = new Font("Segoe UI", 9f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };

            // --- ВОРОГ ---
            lblEnemyInfo = new Label { ForeColor = Color.LightCoral, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), TextAlign = ContentAlignment.TopRight };
            pbEnemyHP = new ProgressBar();
            pbEnemySprite = new PictureBox { BackColor = Color.IndianRed, SizeMode = PictureBoxSizeMode.Zoom };

            // --- КНОПКИ ---
            btnFindEnemy = new Button { Text = "На справу", BackColor = Color.DarkOrange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnFindEnemy.Click += BtnFindEnemy_Click;

            btnAttack = new Button { Text = "Вдарити", BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Enabled = false };
            btnAttack.Click += BtnAttack_Click;

            btnHeal = new Button { Text = "Аптечка ($20)", BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnHeal.Click += BtnHeal_Click;

            btnExitMenu = new Button { Text = "В меню", BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnExitMenu.Click += BtnExitMenu_Click;

            // --- ПІДКАЗКА ТА ІСТОРІЯ БОЮ (В САМОМУ НИЗУ) ---
            lblLogHint = new Label
            {
                ForeColor = Color.Gold,
                BackColor = Color.FromArgb(24, 24, 28),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "[ Натисніть ПРОБІЛ (Space), щоб показати історію бою ]",
                Cursor = Cursors.Hand
            };
            lblLogHint.Click += (s, e) => ToggleBattleLog();

            rtbBattleLog = new RichTextBox
            {
                BackColor = Color.FromArgb(20, 20, 24),
                ForeColor = Color.LightGray,
                Font = new Font("Consolas", 9f),
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            this.Controls.AddRange(new Control[] { lblPlayerInfo, pbPlayerHP, pbPlayerSprite, lblPlayerXP, lblEnemyInfo, pbEnemyHP, pbEnemySprite, btnFindEnemy, btnAttack, btnHeal, btnExitMenu, lblLogHint, rtbBattleLog });

            LoadPlayerSprite();
        }

        private void ArrangeLayout()
        {
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;
            if (w < 200 || h < 200) return;

            int margin = 20;
            int btnWidth = 175;
            int btnHeight = 42;
            int centerX = (w - btnWidth) / 2;

            int sideWidth = Math.Max(160, centerX - margin * 2);
            int spriteSize = 155;

            // --- ЛІВА СТОРОНА (ПАБЛО + ЛІЧИЛЬНИК ДОСВІДУ) ---
            lblPlayerInfo.SetBounds(margin, 12, sideWidth + 70, 42);
            pbPlayerHP.SetBounds(margin, 56, sideWidth, 20);
            pbPlayerSprite.SetBounds(margin + (sideWidth - spriteSize) / 2, 84, spriteSize, spriteSize);
            lblPlayerXP.SetBounds(margin, 245, sideWidth, 22);

            // --- ПРАВА СТОРОНА (ВОРОГ) ---
            int rightX = w - margin - sideWidth;
            lblEnemyInfo.SetBounds(rightX - 70, 12, sideWidth + 70, 42);
            pbEnemyHP.SetBounds(rightX, 56, sideWidth, 20);
            pbEnemySprite.SetBounds(rightX + (sideWidth - spriteSize) / 2, 84, spriteSize, spriteSize);

            // --- ВЕЛИКІ КНОПКИ ПО ЦЕНТРУ ---
            btnFindEnemy.SetBounds(centerX, 56, btnWidth, btnHeight);
            btnAttack.SetBounds(centerX, 106, btnWidth, btnHeight);
            btnHeal.SetBounds(centerX, 156, btnWidth, btnHeight);
            btnExitMenu.SetBounds(centerX, 206, btnWidth, btnHeight);

            // --- ПІДКАЗКА ТА ІСТОРІЯ В САМОМУ НИЗУ ---
            int hintHeight = 28;
            int logHeight = 120;

            if (rtbBattleLog.Visible)
            {
                int logY = h - margin - logHeight;
                int hintY = logY - hintHeight - 4;
                lblLogHint.SetBounds(margin, hintY, w - margin * 2, hintHeight);
                rtbBattleLog.SetBounds(margin, logY, w - margin * 2, logHeight);
            }
            else
            {
                lblLogHint.SetBounds(margin, h - margin - hintHeight, w - margin * 2, hintHeight);
            }
        }

        public void ToggleBattleLog()
        {
            rtbBattleLog.Visible = !rtbBattleLog.Visible;
            lblLogHint.Text = rtbBattleLog.Visible
                ? "[ Натисніть ПРОБІЛ (Space), щоб сховати історію бою ]"
                : "[ Натисніть ПРОБІЛ (Space), щоб показати історію бою ]";

            ArrangeLayout();

            if (rtbBattleLog.Visible)
            {
                rtbBattleLog.ScrollToCaret();
            }
        }
        private void BtnFindEnemy_Click(object sender, EventArgs e)
        {
            if (_player.HP.GetCurrent() <= 0)
            {
                Log("Ви занадто поранені! Спочатку використайте аптечку.");
                return;
            }

            _currentEnemy = EnemyGenerator.GenerateEnemy(_player.GetLevel());
            LoadEnemySprite(_currentEnemy.GetName());

            btnAttack.Enabled = true;
            btnFindEnemy.Enabled = false;

            rtbBattleLog.Clear();
            rtbBattleLog.Visible = false;
            lblLogHint.Text = "[ Натисніть ПРОБІЛ (Space), щоб показати історію бою ]";
            ArrangeLayout();

            Log($"=== НОВИЙ БІЙ ===");
            Log($"На вас вийшов {_currentEnemy.GetName()} (Рівень {_currentEnemy.GetLevel()})!");
            UpdateUI();
        }

        private void BtnAttack_Click(object sender, EventArgs e)
        {
            if (_currentEnemy == null) return;

            int playerDamage = _player.Attack(_currentEnemy);
            Log($"[Ви] Атакували {_currentEnemy.GetName()} і завдали {playerDamage} шкоди!");

            if (_currentEnemy.HP.GetCurrent() <= 0)
            {
                Log($"[ПЕРЕМОГА] Ви забрали ${_currentEnemy.GetRewardGold()} та отримали {_currentEnemy.GetRewardXp()} авторитету!");
                Log($"=== БІЙ ЗАВЕРШЕНО ===");
                btnAttack.Enabled = false;
                btnFindEnemy.Enabled = true;
                UpdateUI();

                if (_currentEnemy.IsBonusReward())
                {
                    MessageBox.Show(
                        $"Підвищена нагорода (x1.7)!\nЗабрали ${_currentEnemy.GetRewardGold()} і {_currentEnemy.GetRewardXp()} авторитету.",
                        "Куш",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                return;
            }

            bool lowHp = _currentEnemy.HP.GetCurrent() * 100 < _currentEnemy.HP.GetMax() * 20;
            if (lowHp && Project.Utils.CustomRandom.GetRandomNumber(1, 10) == 1)
            {
                string escapedName = _currentEnemy.GetName();
                _player.AddExperience(1);
                Log($"[ВТЕЧА] {escapedName} зірвався з перестрілки! +1 авторитет.");
                Log($"=== БІЙ ЗАВЕРШЕНО ===");
                _currentEnemy = null;
                btnAttack.Enabled = false;
                btnFindEnemy.Enabled = true;
                UpdateUI();

                MessageBox.Show(
                    $"{escapedName} втік з бою.\nМоральна компенсація від району в 1 авторитет.",
                    "Втеча",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int enemyDamage = _currentEnemy.Attack(_player);
            Log($"[Ворог] {_currentEnemy.GetName()} б'є у відповідь і завдає вам {enemyDamage} шкоди!");

            if (_player.HP.GetCurrent() <= 0)
            {
                Log($"[ПОРАЗКА] Вас поранили! Використайте аптечку, щоб повернутися в стрій.");
                btnAttack.Enabled = false;
                btnFindEnemy.Enabled = true;
            }

            UpdateUI();
        }

        private void BtnHeal_Click(object sender, EventArgs e)
        {
            if (_player.HP.GetCurrent() >= _player.HP.GetMax())
            {
                Log("Ваше здоров'я вже повне!");
                return;
            }

            if (_player.TrySpendGold(20))
            {
                _player.HP.Increase(150);
                Log("[Аптечка] Ви використали аптечку (-$20) і відновили 150 HP!");
                UpdateUI();
            }
            else if (_player.HP.GetCurrent() <= 0)
            {
                _player.HP.Increase(_player.HP.GetMax() / 2);
                Log("[Допомога] Братва витягла вас з перестрілки безкоштовно (відновлено 50% HP).");
                UpdateUI();
            }
            else
            {
                Log("[Помилка] Недостатньо грошей для аптечки (потрібно $20)!");
            }
        }

        private void BtnExitMenu_Click(object sender, EventArgs e)
        {
            if (_currentEnemy != null && _currentEnemy.HP.GetCurrent() > 0)
            {
                var result = MessageBox.Show(
                    "Ви зараз у бою! Втекти з перестрілки? (Ви втратите 5% грошей, але відновите 100% здоров'я)",
                    "Втеча",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No) return;

                int currentGold = _player.GetGold();
                if (currentGold > 0)
                {
                    int penalty = (int)Math.Ceiling(currentGold * 0.05);
                    _player.TrySpendGold(penalty);
                }

                _player.HP.Increase(_player.HP.GetMax());
                _player.MP.Increase(_player.MP.GetMax());

                _currentEnemy = null;
                btnAttack.Enabled = false;
                btnFindEnemy.Enabled = true;
                rtbBattleLog.Clear();
                rtbBattleLog.Visible = false;
                lblLogHint.Text = "[ Натисніть ПРОБІЛ (Space), щоб показати історію бою ]";
                ArrangeLayout();
                UpdateUI();
            }

            if (this.FindForm() is Form1 mainForm)
            {
                mainForm.ShowMainMenu();
            }
        }

        public void UpdateUI()
        {
            lblPlayerInfo.Text = $"{_player.GetName()} (Рів. {_player.GetLevel()})\nHP: {_player.HP.GetCurrent()}/{_player.HP.GetMax()} | ${_player.GetGold()}";
            pbPlayerHP.Maximum = _player.HP.GetMax();
            pbPlayerHP.Value = _player.HP.GetCurrent();

            lblPlayerXP.Text = $"Авторитет: {_player.GetExperience()} / {_player.GetLevelCap()}";

            if (_currentEnemy != null && _currentEnemy.HP.GetCurrent() > 0)
            {
                lblEnemyInfo.Text = $"{_currentEnemy.GetName()} (Рів. {_currentEnemy.GetLevel()})\nHP: {_currentEnemy.HP.GetCurrent()}/{_currentEnemy.HP.GetMax()}";
                pbEnemyHP.Maximum = _currentEnemy.HP.GetMax();
                pbEnemyHP.Value = _currentEnemy.HP.GetCurrent();
                pbEnemySprite.Visible = true;
            }
            else
            {
                lblEnemyInfo.Text = "Тихо на районі\nНатисніть 'На справу'";
                pbEnemyHP.Value = 0;
                pbEnemySprite.Visible = false;
            }
        }

        private void LoadPlayerSprite()
        {
            if (System.IO.File.Exists("pablo.png"))
                pbPlayerSprite.Image = Image.FromFile("pablo.png");
            else
                pbPlayerSprite.Image = CreatePlaceholderSprite("ПАБЛО", Color.FromArgb(40, 80, 130));
        }

        private void LoadEnemySprite(string enemyName)
        {
            if (enemyName.Contains("коп") || enemyName.Contains("Детектив") || enemyName.Contains("SWAT") || enemyName.Contains("DEA"))
            {
                if (System.IO.File.Exists("police.png"))
                    pbEnemySprite.Image = Image.FromFile("police.png");
                else
                    pbEnemySprite.Image = CreatePlaceholderSprite("ПОЛІЦІЯ", Color.FromArgb(30, 50, 120));
            }
            else
            {
                if (System.IO.File.Exists("bandit.png"))
                    pbEnemySprite.Image = Image.FromFile("bandit.png");
                else
                    pbEnemySprite.Image = CreatePlaceholderSprite("БАНДИТ", Color.FromArgb(130, 40, 40));
            }
        }

        private Bitmap CreatePlaceholderSprite(string title, Color bgColor)
        {
            Bitmap bmp = new Bitmap(155, 155);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(bgColor);
                g.DrawRectangle(new Pen(Color.White, 2), 1, 1, 152, 152);
                using (Font textFont = new Font("Segoe UI", 13.5f, FontStyle.Bold))
                {
                    g.DrawString(title, textFont, Brushes.White, new PointF(32, 64));
                }
            }
            return bmp;
        }

        private void Log(string message)
        {
            rtbBattleLog.AppendText(message + Environment.NewLine);
            if (rtbBattleLog.Visible)
            {
                rtbBattleLog.ScrollToCaret();
            }
        }

        private void BattlePage_Load(object sender, EventArgs e) { }
    }
}
