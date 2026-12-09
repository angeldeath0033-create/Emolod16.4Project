using Project.Entities;
using Project.Items;
using Project.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Project.Pages
{
    public partial class ShopPage : UserControl
    {
        private Player _player;
        private WeaponGenerator _weaponGen = new WeaponGenerator();
        private ArmorGenerator _armorGen = new ArmorGenerator();

        private List<Weapon> _weapons = new List<Weapon>();
        private List<Armor> _armors = new List<Armor>();

        private Label lblHeader, lblEquipped, lblStatus;
        private Button btnReroll, btnBack;
        private readonly List<Panel> _cards = new List<Panel>();
        private readonly List<Label> _cardTitles = new List<Label>();
        private readonly List<Label> _cardStats = new List<Label>();
        private readonly List<Button> _buyButtons = new List<Button>();

        public ShopPage()
        {
            InitializeComponent();
        }

        public ShopPage(Player player) : this()
        {
            _player = player;
            BuildInterface();
            this.Resize += (s, e) => ArrangeLayout();
            RollStock();
            ArrangeLayout();
            UpdateUI();
        }

        private void BuildInterface()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(30, 30, 35);

            lblHeader = new Label { ForeColor = Color.White, Font = new Font("Segoe UI", 11f, FontStyle.Bold) };
            lblEquipped = new Label { ForeColor = Color.Gold, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            lblStatus = new Label { ForeColor = Color.LightGray, Font = new Font("Segoe UI", 9f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };

            btnReroll = new Button { Text = "Новий завіз ($25)", BackColor = Color.DarkOrange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnReroll.Click += BtnReroll_Click;

            btnBack = new Button { Text = "В меню", BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnBack.Click += (s, e) =>
            {
                if (this.FindForm() is Form1 mainForm)
                    mainForm.ShowMainMenu();
            };

            this.Controls.AddRange(new Control[] { lblHeader, lblEquipped, lblStatus, btnReroll, btnBack });

            for (int i = 0; i < 4; i++)
            {
                int index = i;
                Panel card = new Panel { BackColor = Color.FromArgb(40, 42, 50), BorderStyle = BorderStyle.FixedSingle };
                Label title = new Label { ForeColor = Color.White, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
                Label stats = new Label { ForeColor = Color.LightGray, Font = new Font("Segoe UI", 9f) };
                Button buy = new Button { BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
                buy.Click += (s, e) => BuySlot(index);

                card.Controls.AddRange(new Control[] { title, stats, buy });
                this.Controls.Add(card);

                _cards.Add(card);
                _cardTitles.Add(title);
                _cardStats.Add(stats);
                _buyButtons.Add(buy);
            }
        }
        private void ArrangeLayout()
        {
            if (lblHeader == null) return;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;
            if (w < 200 || h < 200) return;

            int margin = 18;
            int btnW = 145;

            lblHeader.SetBounds(margin, 12, w - btnW * 2 - margin * 3, 26);
            lblEquipped.SetBounds(margin, 40, w - margin * 2, 22);

            btnReroll.SetBounds(w - margin - btnW * 2 - 8, 10, btnW, 30);
            btnBack.SetBounds(w - margin - btnW, 10, btnW, 30);

            int topY = 72;
            int statusH = 26;
            int gap = 12;
            int gridH = h - topY - statusH - margin * 2;
            int cardW = (w - margin * 2 - gap) / 2;
            int cardH = Math.Max(95, (gridH - gap) / 2);

            for (int i = 0; i < 4; i++)
            {
                int col = i % 2;
                int row = i / 2;
                int x = margin + col * (cardW + gap);
                int y = topY + row * (cardH + gap);

                _cards[i].SetBounds(x, y, cardW, cardH);
                _cardTitles[i].SetBounds(10, 8, cardW - 20, 24);
                _cardStats[i].SetBounds(10, 34, cardW - 20, 24);
                _buyButtons[i].SetBounds(10, cardH - 40, cardW - 20, 30);
            }

            lblStatus.SetBounds(margin, h - margin - statusH + 4, w - margin * 2, statusH);
        }

        private void RollStock()
        {
            _weapons = _weaponGen.CreateMany(2);
            _armors = _armorGen.CreateMany(2);
            for (int i = 0; i < 4; i++)
                _buyButtons[i].Enabled = true;
        }

        private void BtnReroll_Click(object sender, EventArgs e)
        {
            if (_player.TrySpendGold(25))
            {
                RollStock();
                lblStatus.Text = "Барига привіз новий товар (-$25).";
                UpdateUI();
            }
            else
            {
                lblStatus.Text = "Не вистачає грошей на новий завіз ($25).";
            }
        }

        private void BuySlot(int index)
        {
            if (index < 2)
            {
                Weapon item = _weapons[index];
                if (!_player.TrySpendGold(item.GetPrice()))
                {
                    lblStatus.Text = $"Не вистачає грошей на {item.GetName()} (${item.GetPrice()}).";
                    return;
                }

                _player.AddWeapon(item);
                _buyButtons[index].Enabled = false;
                _buyButtons[index].Text = "Куплено";
                lblStatus.Text = $"Взяв ствол: {item.GetName()} (+{item.GetDamage()} шкоди).";
            }
            else
            {
                Armor item = _armors[index - 2];
                if (!_player.TrySpendGold(item.GetPrice()))
                {
                    lblStatus.Text = $"Не вистачає грошей на {item.GetName()} (${item.GetPrice()}).";
                    return;
                }

                _player.AddArmor(item);
                _buyButtons[index].Enabled = false;
                _buyButtons[index].Text = "Куплено";
                lblStatus.Text = $"Одягнув: {item.GetName()} (+{item.GetDefence()} захисту).";
            }

            UpdateUI();
        }

        public void UpdateUI()
        {
            if (_player == null || lblHeader == null) return;

            lblHeader.Text = $"Чорний ринок | Баланс: ${_player.GetGold()}";

            string weaponText = _player.GetWeapon() != null
                ? $"{_player.GetWeapon().GetName()} (+{_player.GetWeapon().GetDamage()})"
                : "немає";
            string armorText = _player.GetArmor() != null
                ? $"{_player.GetArmor().GetName()} (+{_player.GetArmor().GetDefence()})"
                : "немає";
            lblEquipped.Text = $"Ствол: {weaponText}   |   Броня: {armorText}";

            for (int i = 0; i < 2; i++)
            {
                Weapon w = _weapons[i];
                _cardTitles[i].Text = $"[Зброя] {w.GetName()}";
                _cardStats[i].Text = $"Шкода: +{w.GetDamage()}";
                if (_buyButtons[i].Enabled)
                    _buyButtons[i].Text = $"Купити за ${w.GetPrice()}";
            }

            for (int i = 0; i < 2; i++)
            {
                Armor a = _armors[i];
                int slot = i + 2;
                _cardTitles[slot].Text = $"[Броня] {a.GetName()}";
                _cardStats[slot].Text = $"Захист: +{a.GetDefence()}";
                if (_buyButtons[slot].Enabled)
                    _buyButtons[slot].Text = $"Купити за ${a.GetPrice()}";
            }
        }
    }
}
