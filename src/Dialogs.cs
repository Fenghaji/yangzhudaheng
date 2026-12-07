using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PigTycoon
{
    public class DarkDialog : Form
    {
        protected GameState G;
        protected Action AfterChange;
        protected FlowLayoutPanel Body;
        protected FlowLayoutPanel Foot;
        protected int ContentWidth;

        public DarkDialog(GameState g, Action afterChange, string title, int w, int h)
        {
            G = g;
            AfterChange = afterChange;
            ContentWidth = w - 62;
            Text = title;
            ClientSize = new Size(w, h);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = DashboardPalette.Canvas;
            ForeColor = DashboardPalette.Text;
            Font = new Font("Microsoft YaHei UI", 9.5f);
            DoubleBuffered = true;

            Body = new FlowLayoutPanel();
            Body.Dock = DockStyle.Fill;
            Body.FlowDirection = FlowDirection.TopDown;
            Body.WrapContents = false;
            Body.AutoScroll = true;
            Body.Padding = new Padding(18, 14, 18, 10);
            Body.BackColor = DashboardPalette.Canvas;

            Foot = new FlowLayoutPanel();
            Foot.Dock = DockStyle.Bottom;
            Foot.Height = 56;
            Foot.FlowDirection = FlowDirection.RightToLeft;
            Foot.Padding = new Padding(16, 10, 16, 10);
            Foot.BackColor = Color.FromArgb(24, 30, 26);
            Foot.Paint += new PaintEventHandler(delegate(object s, PaintEventArgs e)
            {
                using (Pen line = new Pen(DashboardPalette.Border))
                    e.Graphics.DrawLine(line, 0, 0, Foot.Width, 0);
            });

            Controls.Add(Body);
            Controls.Add(Foot);
        }

        protected Label Line(string text, float size, Color color, bool bold)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = false;
            l.Width = ContentWidth;
            l.Height = (int)(size * 2.3f) + 8;
            l.ForeColor = color;
            l.Font = new Font("Microsoft YaHei UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
            l.Margin = new Padding(0, 0, 0, 4);
            return l;
        }

        protected Panel Card(int h)
        {
            Panel p = new Panel();
            p.Width = ContentWidth;
            p.Height = h;
            p.BackColor = DashboardPalette.Panel;
            p.Margin = new Padding(0, 0, 0, 8);
            p.Paint += new PaintEventHandler(delegate(object s, PaintEventArgs e)
            {
                using (Pen edge = new Pen(DashboardPalette.Border))
                    e.Graphics.DrawRectangle(edge, new Rectangle(0, 0, p.Width - 1, p.Height - 1));
            });
            return p;
        }

        protected Label Put(Control parent, string text, int x, int y, float size, Color color, bool bold)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.Location = new Point(x, y);
            l.ForeColor = color;
            l.Font = new Font("Microsoft YaHei UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
            parent.Controls.Add(l);
            return l;
        }

        protected Button Button(Control parent, string text, int x, int y, int w, int h, EventHandler onClick, Color back)
        {
            Button b = new Button();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = DashboardPalette.Border;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 64, 54);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(65, 82, 68);
            b.BackColor = back;
            b.ForeColor = Color.FromArgb(230, 238, 226);
            b.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.Click += onClick;
            parent.Controls.Add(b);
            return b;
        }

        protected Button FootButton(string text, EventHandler onClick)
        {
            Button b = new Button();
            b.Text = text;
            b.Width = 96;
            b.Height = 34;
            b.Margin = new Padding(8, 0, 0, 0);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = DashboardPalette.Border;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 64, 54);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(65, 82, 68);
            b.BackColor = DashboardPalette.PanelRaised;
            b.ForeColor = DashboardPalette.Text;
            b.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.Click += onClick;
            Foot.Controls.Add(b);
            return b;
        }

        protected void Changed()
        {
            if (AfterChange != null) AfterChange();
        }

        protected void Warn(string text)
        {
            MessageBox.Show(this, text, "啧", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    public class BuyDialog : DarkDialog
    {
        private Label money;

        public BuyDialog(GameState g, Action after)
            : base(g, after, "买仔猪", 680, 580)
        {
            money = Line("", 9.5f, Color.FromArgb(242, 193, 78), true);
            Body.Controls.Add(money);
            UpdateMoney();

            for (int i = 0; i < Cfg.AllBreeds.Count; i++)
            {
                BreedInfo b = Cfg.AllBreeds[i];
                Panel card = Card(80);

                Panel swatch = new Panel();
                swatch.BackColor = b.Tint;
                swatch.Location = new Point(0, 0);
                swatch.Size = new Size(8, 80);
                card.Controls.Add(swatch);

                Put(card, b.Name, 20, 8, 11f, Color.FromArgb(232, 240, 228), true);
                Put(card, "出栏 " + b.TargetWeight.ToString("0") + "kg   日增重 " + b.GrowthPerDay.ToString("0.0") + "kg   收购 " + Cfg.Money2(b.PricePerKg) + "/kg",
                    20, 32, 8.5f, Color.FromArgb(150, 162, 150), false);
                Put(card, b.Desc, 20, 52, 8.5f, Color.FromArgb(120, 130, 120), false);

                bool locked = G.Reputation < b.UnlockRep;
                string label = locked ? ("需要声誉 " + b.UnlockRep) : ("买入 " + Cfg.Money(Math.Round(b.PigletPrice * G.PigletMul)));
                Button buy = Button(card, label, ContentWidth - 190, 22, 168, 36, delegate { DoBuy(b.Name); }, locked ? Color.FromArgb(40, 44, 42) : Color.FromArgb(46, 92, 52));
                buy.Enabled = !locked;
                if (locked) buy.ForeColor = Color.FromArgb(120, 126, 120);

                Body.Controls.Add(card);
            }

            FootButton("关闭", delegate { Close(); });
        }

        private void DoBuy(string breed)
        {
            string err = G.BuyPig(breed);
            if (err != null)
            {
                Warn(err);
                return;
            }
            UpdateMoney();
            Changed();
        }

        private void UpdateMoney()
        {
            money.Text = "现金 " + Cfg.Money(G.Money) + "     存栏 " + G.Pigs.Count + "/" + G.Capacity + " 头     声誉 " + G.Reputation.ToString("N0");
        }
    }

    public class FeedDialog : DarkDialog
    {
        private Label info;
        private Label mixLine;
        private Label[] ingName = new Label[5];
        private Label[] ingPrice = new Label[5];
        private Label[] ingDesc = new Label[5];
        private Button[] ingBtn = new Button[5];
        private static readonly string[] IngOrder = new string[] { "corn", "soy", "bran", "peanut", "fish" };

        public FeedDialog(GameState g, Action after)
            : base(g, after, "饲料车间 · 配方与行情", 660, 640)
        {
            info = Line("", 10f, Color.FromArgb(242, 193, 78), true);
            Body.Controls.Add(info);
            mixLine = Line("", 8.8f, Color.FromArgb(150, 168, 152), false);
            Body.Controls.Add(mixLine);

            // ---- 配方 ----
            Body.Controls.Add(Line("今日配方", 9.5f, Color.FromArgb(126, 168, 224), true));
            for (int i = 0; i < IngOrder.Length; i++)
            {
                Ingredient ing = Cfg.GetIng(IngOrder[i]);
                Panel row = Card(52);
                ingName[i] = Put(row, "", 16, 8, 10f, Color.FromArgb(232, 240, 228), true);
                ingPrice[i] = Put(row, "", 150, 8, 10f, Color.FromArgb(232, 238, 228), true);
                ingDesc[i] = Put(row, "", 16, 30, 8.3f, Color.FromArgb(136, 150, 138), false);
                int idx = i;
                ingBtn[i] = Button(row, "加入配方", ContentWidth - 118, 11, 100, 30,
                    delegate { ToggleIng(idx); }, Color.FromArgb(40, 64, 46));
                Body.Controls.Add(row);
            }

            // ---- 买料 ----
            Body.Controls.Add(Line("买料", 9.5f, Color.FromArgb(111, 207, 123), true));
            int[] bags = new int[] { 50, 100, 300, 800 };
            Panel bagRow = Card(58);
            for (int i = 0; i < bags.Length; i++)
            {
                int kg = bags[i];
                Button b = Button(bagRow, kg.ToString() + " 公斤\r\n" + Cfg.Money(kg * G.FeedBuyPrice),
                    12 + i * 140, 8, 130, 42, delegate { DoBuy(kg); }, Color.FromArgb(46, 92, 52));
                b.Font = new Font("Microsoft YaHei UI", 8.8f, FontStyle.Bold);
            }
            Body.Controls.Add(bagRow);

            FootButton("关闭", delegate { Close(); });
            Refresh2();
        }

        private void ToggleIng(int idx)
        {
            string id = IngOrder[idx];
            if (id == "corn" || id == "soy") return;   // 主料永远在配方里
            int kind = id == "bran" ? 0 : (id == "peanut" ? 1 : 2);
            if (!G.IngVisible(Cfg.GetIng(id)))
            {
                Warn("这种原料还没解锁：" + Cfg.GetIng(id).Desc);
                return;
            }
            if (!G.CanUseExtra(kind) && !G.IngUsed(Cfg.GetIng(id)))
            {
                Warn("一个配方最多加 " + Cfg.MaxExtraKinds + " 种辅料，先撤掉一种再换。");
                return;
            }
            G.SetRecipe(id == "bran" ? !G.UseBran : G.UseBran,
                id == "peanut" ? !G.UsePeanut : G.UsePeanut,
                id == "fish" ? !G.UseFish : G.UseFish);
            G.AddLog("饲料配方调整为：" + G.RecipeName);
            Refresh2();
            Changed();
        }

        private void DoBuy(int kg)
        {
            string err = G.BuyFeed(kg);
            if (err != null)
            {
                Warn(err);
                return;
            }
            Refresh2();
            Changed();
        }

        public void RefreshVisual()
        {
            Refresh2();
        }

        private void Refresh2()
        {
            info.Text = "现金 " + Cfg.Money(G.Money) + "     存料 " + G.Feed.ToString("N1") + " 公斤     自配料 " + Cfg.Money2(G.MixCost) + "/kg";
            mixLine.Text = "配方：" + G.RecipeName
                + "      料肉比 ×" + G.RecipeFcr.ToString("0.00")
                + "      长势 ×" + G.RecipeGrowth.ToString("0.00")
                + "      买料 " + Cfg.Money2(G.FeedBuyPrice) + "/kg";
            for (int i = 0; i < IngOrder.Length; i++)
            {
                Ingredient ing = Cfg.GetIng(IngOrder[i]);
                bool vis = G.IngVisible(ing);
                bool used = G.IngUsed(ing);
                double w = ing.Id == "corn" ? G.CornW
                    : (ing.Id == "soy" ? G.SoyW
                    : (ing.Id == "bran" ? G.BranW : (ing.Id == "peanut" ? G.PeanutW : G.FishW)));
                if (!vis)
                {
                    ingName[i].Text = "· " + ing.Name + "（未解锁）";
                    ingName[i].ForeColor = Color.FromArgb(110, 122, 112);
                    ingPrice[i].Text = "";
                    ingDesc[i].Text = UnlockHint(ing);
                    ingBtn[i].Visible = false;
                    continue;
                }
                ingBtn[i].Visible = true;
                ingName[i].Text = (used ? "● " : "○ ") + ing.Name + "  " + (w * 100).ToString("0") + "%";
                ingName[i].ForeColor = used ? ing.Tint : Color.FromArgb(150, 162, 150);
                ingPrice[i].Text = Cfg.Money2(G.IngPrice(ing.Id)) + "/kg";
                ingPrice[i].ForeColor = Color.FromArgb(232, 238, 228);
                ingDesc[i].Text = ing.Desc + "  料肉比 ×" + ing.Fcr.ToString("0.00") + " · 长势 ×" + ing.Growth.ToString("0.00");
                if (ing.Id == "corn" || ing.Id == "soy")
                {
                    ingBtn[i].Text = "必备主料";
                    ingBtn[i].Enabled = false;
                    ingBtn[i].BackColor = Color.FromArgb(30, 38, 33);
                }
                else
                {
                    ingBtn[i].Text = used ? "撤下" : "加入配方";
                    ingBtn[i].Enabled = true;
                    ingBtn[i].BackColor = used ? Color.FromArgb(84, 46, 42) : Color.FromArgb(40, 64, 46);
                }
            }
        }

        private string UnlockHint(Ingredient ing)
        {
            if (ing.RepNeed > 0) return "声誉到 " + ing.RepNeed + " 就能进这种料";
            if (ing.UnlockFeedUsed > 0) return "累计用掉 " + ing.UnlockFeedUsed + " 公斤饲料后解锁";
            return "还没解锁";
        }
    }

    public class FacilityDialog : DarkDialog
    {
        private Label info;
        private List<Label> lvs = new List<Label>();
        private List<Button> btns = new List<Button>();

        public FacilityDialog(GameState g, Action after)
            : base(g, after, "设施升级", 640, 584)
        {
            info = Line("", 9.5f, Color.FromArgb(242, 193, 78), true);
            Body.Controls.Add(info);

            string[] descs = new string[]
            {
                "自动投喂，猪不会再饿着（每级提高自动补料目标）",
                "自动清粪，缓解清洁度下滑",
                "提高治病的性价比，并降低发病率",
                "降低被偷猪的概率，满级可完全防住",
                "通风+保温：缓解夏季热应激与冬季冷应激（每级拉回 1/3 惩罚）"
            };

            for (int k = 0; k < 5; k++)
            {
                int kind = k;
                Panel card = Card(76);
                Put(card, GameState.FacilityName(kind), 20, 8, 10.5f, Color.FromArgb(232, 240, 228), true);
                Put(card, descs[kind], 20, 32, 8.5f, Color.FromArgb(140, 150, 140), false);

                Label lv = Put(card, "", 20, 52, 8.5f, Color.FromArgb(111, 207, 123), true);
                lvs.Add(lv);

                Button b = Button(card, "升级", ContentWidth - 170, 20, 150, 36, delegate { DoUpgrade(kind); }, Color.FromArgb(46, 92, 52));
                btns.Add(b);
                Body.Controls.Add(card);
            }

            FootButton("关闭", delegate { Close(); });
            UpdateAll();
        }

        private void DoUpgrade(int kind)
        {
            string err = G.UpgradeFacility(kind);
            if (err != null)
            {
                Warn(err);
                return;
            }
            UpdateAll();
            Changed();
        }

        private void UpdateAll()
        {
            info.Text = "现金 " + Cfg.Money(G.Money);
            for (int k = 0; k < 5; k++)
            {
                int lv = G.GetLevel(k);
                int[] prices = G.PriceTable(k);
                lvs[k].Text = "当前 Lv." + lv + " / " + prices.Length;
                if (lv >= prices.Length)
                {
                    btns[k].Text = "已满级";
                    btns[k].Enabled = false;
                }
                else
                {
                    btns[k].Text = "升级 " + Cfg.Money(prices[lv]);
                    btns[k].Enabled = G.Money >= prices[lv];
                }
            }
        }
    }

    public class ReportDialog : DarkDialog
    {
        public ReportDialog(GameState g, Action after)
            : base(g, after, "经营报表", 560, 520)
        {
            Body.Controls.Add(Line("牧场档案", 12f, Color.FromArgb(111, 207, 123), true));

            Add("经营天数", g.DayNumber + " 天");
            Add("当前存栏", g.Pigs.Count + " 头（上限 " + g.Capacity + "）");
            Add("猪圈等级", "Lv." + g.PenLevel);
            Add("累计出栏", g.TotalSold + " 头");
            Add("累计收入", Cfg.Money(g.TotalEarned));
            Add("最佳日利润", Cfg.Money(g.BestDayProfit));
            Add("累计耗料", g.TotalFeedUsed.ToString("N1") + " 公斤");
            Add("累计出生", g.TotalBorn + " 头");
            Add("累计亡失", g.TotalDied + " 头");
            Add("累计发病", g.TotalSickEver + " 次");
            Add("声誉", g.Reputation.ToString("N0") + " 点");
            Add("自动喂料 / 清粪", "Lv." + g.AutoFeeder + " / Lv." + g.AutoClean);
            Add("兽医站 / 监控", "Lv." + g.Clinic + " / Lv." + g.Security);

            double avg = g.TotalSold > 0 ? g.TotalEarned / g.TotalSold : 0;
            Body.Controls.Add(Line("平均每头出栏收入 " + Cfg.Money(avg), 9.5f, Color.FromArgb(242, 193, 78), true));

            FootButton("关闭", delegate { Close(); });
        }

        private void Add(string k, string v)
        {
            Panel row = new Panel();
            row.Width = ContentWidth;
            row.Height = 30;
            row.Margin = new Padding(0, 0, 0, 2);
            row.BackColor = Color.FromArgb(25, 31, 27);
            Put(row, k, 14, 6, 9f, Color.FromArgb(150, 162, 150), false);
            Label val = Put(row, v, ContentWidth - 200, 6, 9f, Color.FromArgb(226, 234, 222), true);
            val.Width = 186;
            val.TextAlign = ContentAlignment.MiddleRight;
            val.AutoSize = false;
            Body.Controls.Add(row);
        }
    }

    public class HelpDialog : DarkDialog
    {
        public HelpDialog(GameState g, Action after)
            : base(g, after, "玩法说明", 640, 660)
        {
            Body.Controls.Add(Line("养猪大亨 · 挂机经营", 13f, Color.FromArgb(111, 207, 123), true));
            Body.Controls.Add(Line("游戏会自动运行，你关掉窗口也行——下次打开会按真实离线时间结算收益（最多结算 8 小时）。", 9f, Color.FromArgb(160, 170, 160), false));
            Body.Controls.Add(Line("", 3f, Color.Gray, false));

            Add("1  买仔猪", "品种越好单价越高，但收购价也更高。声誉不足时高级品种没解锁。");
            Add("2  喂饲料", "饥饿低于 45 就长得慢，低于 15 会掉健康甚至饿死。没买喂料机时人手只管得过来 10 头猪，而且只喂到半饱。料钱从「购买饲料」里的配方算。");
            Add("3  打扫猪圈", "清洁度越低，猪越容易生病、长得越慢。买「自动清粪机」减缓下滑。");
            Add("4  请兽医", "生病的猪掉健康、几乎不长肉，卖价只剩四成，尽快治疗。兽医站等级越高退烧越快。");
            Add("5  出栏卖猪", "随时可以卖，但长到品种目标的 85% 才算达标，达标卖价多 8%。单头卖或一键全卖。");
            Add("6  扩大规模", "扩建猪圈提高存栏上限；扩到顶要先升阶（散户 10 头、合作社 24 头、规模化 46 头）。");
            Add("7  猪周期", "肉价跟着约 160 天的猪周期走（0.55~1.45）：谷底补栏、高位出栏最赚，高位补栏最容易亏。");
            Add("8  存档", "存档是同目录下的「养猪存档.txt」，纯文本，可以用记事本打开查看。");
            Add("9  繁殖", "栏里有成年公猪时，母猪有概率自己怀孕。也可以点「配种」手动指定一对，花 180 块钱立刻配上，6 天后产下 2-4 头仔猪。");
            Add("10 猪粮比", "「猪粮比」= 猪价 ÷ 料价，是行业看赚不赚钱的老指标。这里 4.6 以上有赚、3.8 以下就亏，低位别硬撑补栏。");
            Add("11 疫情与防疫", "碰上疫情会连着 3~4 天扩散，越脏越容易传染。病猪掉膘、卖价砍半，拖久了会死。点表格上方的「防疫」：买消毒药/疫苗/隔离服/试剂，全场消毒、按头打疫苗、建隔离栏和封场围栏。真查出大病要选上报（按比例扑杀 + 补偿、掉声誉）还是自己压着（赌不被查到）。");
            Add("12 三段生长", "保育期长得慢、生长期最快、育肥后期越来越慢。120kg 的白猪约 20 天出栏；超重 15% 就不长肉，且每超 1kg 掉 1.2% 卖价。");
            Add("13 日报", "点表格上方的「日报」看每天的收入、支出、净利、出栏和产仔数，判断自己到底赚不赚。");
            Add("14 成就", "一共 30 个成就，达成时会飘字提示并记进日志。点表格上方的「成就」查看进度。");
            Add("15 提示音", "卖猪、升阶、解锁成就时会有一声系统提示音（成功高音、失败低音）。在「菜单」里可以开关。");
            Add("16 饲料原料", "猪料由玉米（能量）和豆粕（蛋白）配成，两种主料价格各自波动，行情卡第二行就是它们。玉米看收成、豆粕看进口，跌了就囤料。");
            Add("17 调整配方", "「购买饲料」里可以往配方里加麦麸、花生粕、鱼粉（最多两种）：麦麸便宜但长得慢，花生粕省豆粕钱，鱼粉贵却明显料肉比更好、长势更快。精料省料不省钱，粗料省钱不省时间。");
            Add("18 收猪上门", "每天都会有人上门收猪，点表格上方的「收猪」看报价：散户收得便宜但什么都收，猪贩子价高些要 2 头起，屠宰场出价最高但一次至少 3 头。报价只留 2~3 天，越临近到期越压价，早卖晚卖差得出来。体重不到品种目标 85% 会被压价，最多压 25%。");
            Add("19 合同猪", "声誉到 20 会有合同猪企业上门：价按当天行情打 97 折，但签单后行情再跌也照这个价收——等于上了保险。签完猪被锁住，养到达标才能交货；拖着不交货会毁约，掉 8 点声誉。");
            Add("20 求购仔猪", "小猪、种公猪、后备母猪也会有人上门求购，出价比当初买仔猪还高。想周转现金或者调整种群结构，可以拿它换钱，但卖掉的就再也养不大了。");
            Add("21 突发：封路与行情", "暴雪封路 2~4 天：没有车来收猪、不让买料，猪圈还会脏得更快。节日需求会把肉价顶上去，是该出手的时候；猪价暴跌会砍掉两成多，扛过去又是一轮。");
            Add("22 四季（v2.0）", "一年 160 天分四季各 40 天：夏冬料耗高、长势受压，冬季呼吸道病多。建「环控」设施每级把夏冬惩罚拉回三分之一。冬季腊肉售价 ×1.15。");
            Add("23 金融（v2.0）", "「金融」里可办助农经营贷（年化 6%、按猪圈投入与存栏市值抵押，连欠 30 天利息强平）；生猪期货卖出套保（500kg/手、15% 保证金、20/40 天合约，盯市强平、交割违约要赔）；政策性保险（¥8/头、保额 600、保期 40 天、观察期 3 天）。");
            Add("24 雇工（v2.1）", "「雇工」请饲养员/兽医/场长，各三技能等级：饲养员加照看容量省料，兽医压发病并自动治病，场长谈价省维护提声誉。日薪发不出连欠 3 天就走人。");
            Add("25 深加工与循环（v2.2）", "有屠宰场后可建加工车间做腊肉/香肠/品牌冷鲜肉（得率与倍率不同，品牌肉要声誉）；粪污可做有机肥出售，沼气池还能发电卖钱。");
            Add("26 育种深化（v2.3）", "新增长白猪/杜洛克共 7 品种；跨品种配种记杂交优势（二元长势 ×1.06、三元 ×1.10）；「系谱」查三代血脉、育成品系（售价 ×1.06）、采精出售、拍卖会买家。");
            Add("27 对手与年报（v2.4）", "县里三家对手猪场按行情扩缩栏，影响本地猪价（±8% 封顶）；「对手」里看历年年报与猪王大赛——每年按出栏·净利·声誉评分排名发奖金。");
            Add("28 关系网与剧情（v2.5）", "「关系」里维护猪贩子老周/屠宰场陈老板/兽医站刘站长/村支书的好感：成交 +2、每季送礼 ¥500 +5、10 天不互动 −1，好感 ≥40 生效各自加成。三条三幕剧情链随日子推进，走完解锁成就。");
            Add("29 挑战开局（v2.4）", "菜单「挑战开局（肉鸽）」随机抽 3 个特质（有好有坏），现金归零、无猪无料还欠银行时这一局终局。适合想换个活法的老玩家。");
            Add("30 多存档·铁人·Mod（v2.6）", "菜单可切 3 个存档槽；铁人模式禁手动存档/切槽/回档且一旦开启不可关；exe 旁 mods 目录放「品种.txt」「事件卡.txt」可追加自定义内容（见 mods/README.txt），菜单「重载 Mod」即时生效。");

            FootButton("知道了", delegate { Close(); });
        }

        private void Add(string title, string text)
        {
            Panel card = Card(66);
            Put(card, title, 16, 8, 10f, Color.FromArgb(242, 193, 78), true);
            Label l = Put(card, text, 16, 30, 8.5f, Color.FromArgb(160, 170, 160), false);
            l.Width = ContentWidth - 32;
            l.Height = 32;
            l.AutoSize = false;
            Body.Controls.Add(card);
        }
    }

    public class OfflineDialog : DarkDialog
    {
        public OfflineDialog(GameState g, OfflineResult r, Action after)
            : base(g, after, "离线收益结算", 560, 520)
        {
            Body.Controls.Add(Line("欢迎回来！", 14f, Color.FromArgb(111, 207, 123), true));

            double realMin = r.Minutes / Cfg.GameMinutesPerRealSecond;
            string span = realMin >= 60 ? ((int)(realMin / 60)).ToString() + " 小时 " + ((int)(realMin % 60)).ToString() + " 分钟"
                                        : ((int)realMin).ToString() + " 分钟";
            Body.Controls.Add(Line("离线 " + span + "，游戏内经过 " + r.Days + " 天。", 9.5f, Color.FromArgb(170, 180, 170), false));
            if (r.Capped) Body.Controls.Add(Line("（离线上限 8 小时，超出部分不结算）", 8.5f, Color.FromArgb(200, 160, 90), false));

            Panel money = Card(64);
            double delta = r.MoneyAfter - r.MoneyBefore;
            Put(money, "现金变化", 16, 8, 9f, Color.FromArgb(150, 162, 150), false);
            Put(money, (delta >= 0 ? "+" : "") + Cfg.Money(delta), 16, 28, 15f, delta >= 0 ? Color.FromArgb(111, 207, 123) : Color.FromArgb(229, 83, 75), true);
            Put(money, "现为 " + Cfg.Money(r.MoneyAfter), ContentWidth - 200, 32, 9f, Color.FromArgb(180, 190, 180), false);
            Body.Controls.Add(money);

            Body.Controls.Add(Line("新生 " + r.Born + " 头    亡失 " + r.Died + " 头    发病 " + r.Sick + " 次    清洁度 " + r.CleanAfter.ToString("0") + "%",
                9f, Color.FromArgb(170, 180, 170), false));

            TextBox box = new TextBox();
            box.Multiline = true;
            box.ReadOnly = true;
            box.ScrollBars = ScrollBars.Vertical;
            box.Width = ContentWidth;
            box.Height = 190;
            box.BackColor = Color.FromArgb(16, 19, 17);
            box.ForeColor = Color.FromArgb(168, 178, 168);
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Font = new Font("Consolas", 8.5f);
            box.Margin = new Padding(0, 6, 0, 0);
            if (r.Notes.Count == 0) box.Text = "（这期间牧场很平静）";
            else
            {
                for (int i = 0; i < r.Notes.Count; i++) box.AppendText(r.Notes[i] + "\r\n");
            }
            Body.Controls.Add(box);

            FootButton("继续经营", delegate { Close(); });
        }
    }

    public class PigDialog : DarkDialog
    {
        private Pig P;
        private BarPanel bar;
        private Label body;

        public PigDialog(GameState g, Pig p, Action after)
            : base(g, after, "猪只详情", 480, 440)
        {
            P = p;
            Body.Controls.Add(Line(p.Emoji + " " + p.Name + "（" + p.Breed + "，" + (p.Male ? "公" : "母") + "）", 13f, Color.FromArgb(232, 240, 228), true));

            Panel card = Card(96);
            Put(card, "体重", 16, 10, 9f, Color.FromArgb(150, 162, 150), false);
            Put(card, p.Weight.ToString("0.0") + " kg / 目标 " + p.Info.TargetWeight.ToString("0") + " kg", 16, 28, 12f, Color.FromArgb(242, 193, 78), true);
            bar = new BarPanel();
            bar.Location = new Point(16, 62);
            bar.Width = ContentWidth - 32;
            bar.Height = 12;
            card.Controls.Add(bar);
            Body.Controls.Add(card);

            body = Line("", 9.5f, Color.FromArgb(180, 190, 180), false);
            body.Height = 132;
            Body.Controls.Add(body);

            FootButton("卖出", delegate { DoSell(); });
            FootButton("关闭", delegate { Close(); });
            RefreshInfo();
        }

        private void RefreshInfo()
        {
            bar.Value = P.Progress;
            bar.FillColor = P.IsMature ? Color.FromArgb(111, 207, 123) : Color.FromArgb(242, 193, 78);
            bar.Invalidate();
            string s = "健康 " + P.Health.ToString("0") + "    饥饿 " + P.Hunger.ToString("0") + "    日龄 " + P.AgeDays.ToString("0") + " 天\r\n";
            s += "状态 " + P.StatusText + (P.PregnantDaysLeft > 0 ? "（还有 " + P.PregnantDaysLeft.ToString("0.0") + " 天生产）" : "") + "\r\n";
            s += "性格 " + P.TraitText + "    潜力 " + P.StarText + "\r\n";
            s += "当前估价 " + Cfg.Money(G.SellValue(P));
            body.Text = s;
        }

        private void DoSell()
        {
            double v = G.SellValue(P);
            DialogResult r = MessageBox.Show(this, "按 " + Cfg.Money(v) + " 卖出「" + P.Name + "」？", "确认出栏", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (r != DialogResult.OK) return;
            G.SellPig(P);
            Changed();
            Close();
        }
    }

    public class StageDialog : DarkDialog
    {
        private Button up;

        public StageDialog(GameState g, Action after)
            : base(g, after, "农场阶段", 640, 580)
        {
            BuildCards();
            up = FootButton("申请升阶", delegate { DoUpgrade(); });
            up.Width = 110;
            FootButton("关闭", delegate { Close(); });
            RefreshFoot();
        }

        private void BuildCards()
        {
            Body.Controls.Add(Line("从散户，到规模化猪场", 13f, Color.FromArgb(111, 207, 123), true));
            Body.Controls.Add(Line("升阶是硬门槛：声誉、存栏、现金三项同时达标才能申请。升阶之后猪圈上限放开，维护费打折、卖猪更值钱、声誉涨得更快。", 9f, Color.FromArgb(160, 170, 160), false));
            Body.Controls.Add(Line("", 3f, Color.Gray, false));
            for (int i = 0; i < Cfg.StageName.Length; i++) Body.Controls.Add(StageCard(i));
        }

        private Panel StageCard(int idx)
        {
            bool cur = idx == G.Stage;
            bool done = idx < G.Stage;
            Panel card = Card(126);
            card.BackColor = cur ? Color.FromArgb(33, 46, 35) : Color.FromArgb(29, 36, 32);

            Color nameColor = cur ? Color.FromArgb(242, 193, 78) : (done ? Color.FromArgb(111, 207, 123) : Color.FromArgb(150, 162, 150));
            Put(card, Cfg.StageName[idx], 16, 8, 11.5f, nameColor, true);
            string tag = cur ? "当前阶段" : (done ? "已达成" : "尚未解锁");
            Label t = Put(card, tag, ContentWidth - 120, 12, 9f, nameColor, true);
            t.AutoSize = false;
            t.Width = 100;
            t.Height = 20;
            t.TextAlign = ContentAlignment.MiddleRight;

            Put(card, Cfg.StageDesc[idx], 16, 34, 8.5f, Color.FromArgb(150, 162, 150), false);
            Put(card, "猪圈上限 " + Cfg.PenCapacity[Cfg.StageMaxPen[idx]] + " 头", 16, 56, 8.5f, Color.FromArgb(200, 208, 198), false);
            string bonus = "维护费 ×" + Cfg.StageUpkeepMul[idx].ToString("0.0")
                + "    卖猪价 ×" + Cfg.StageSellMul[idx].ToString("0.00")
                + "    声誉获取 ×" + Cfg.StageRepMul[idx].ToString("0.0");
            Put(card, bonus, 16, 76, 8.5f, Color.FromArgb(126, 168, 224), false);

            if (idx == 0)
            {
                Put(card, "开局就站在这里，不需要任何条件。", 16, 96, 8.5f, Color.FromArgb(120, 132, 122), false);
            }
            else
            {
                int need = idx - 1;
                Cond(card, "声誉 " + G.Reputation.ToString("0") + "/" + Cfg.StageNeedRep[need], 16, 96, G.Reputation >= Cfg.StageNeedRep[need]);
                Cond(card, "存栏 " + G.Pigs.Count + "/" + Cfg.StageNeedPigs[need] + " 头", 170, 96, G.Pigs.Count >= Cfg.StageNeedPigs[need]);
                Cond(card, "现金 " + Cfg.Money(G.Money) + "/" + Cfg.Money(Cfg.StageNeedMoney[need]), 320, 96, G.Money >= Cfg.StageNeedMoney[need]);
            }
            return card;
        }

        private void Cond(Control parent, string text, int x, int y, bool ok)
        {
            string mark = ok ? "✓ " : "· ";
            Put(parent, mark + text, x, y, 8.5f, ok ? Color.FromArgb(111, 207, 123) : Color.FromArgb(196, 132, 120), false);
        }

        private void RefreshFoot()
        {
            if (up == null) return;
            if (G.StageMaxed)
            {
                up.Text = "已是最高阶段";
                up.Enabled = false;
            }
            else
            {
                up.Text = "申请升「" + Cfg.StageName[G.Stage + 1] + "」";
                up.Width = 150;
                up.Enabled = G.StageReady;
            }
        }

        private void DoUpgrade()
        {
            string err = G.UpgradeStage();
            if (err != null) { Warn(err); return; }
            Body.Controls.Clear();
            BuildCards();
            RefreshFoot();
            Changed();
            Warn("恭喜！猪场正式升级为「" + G.StageName + "」。\r\n猪圈上限已放开到 " + Cfg.PenCapacity[G.StageMaxPen] + " 头，经营加成同步生效。");
        }
    }

    public class BreedDialog : DarkDialog
    {
        private ComboBox boarBox;
        private ComboBox sowBox;
        private Label hint;
        private Button go;
        private List<Pig> boarList = new List<Pig>();
        private List<Pig> sowList = new List<Pig>();

        public BreedDialog(GameState g, Action after)
            : base(g, after, "配种", 620, 540)
        {
            Body.Controls.Add(Line("让栏里的猪自己生小猪", 13f, Color.FromArgb(229, 140, 170), true));
            Label breedTip = Line("配种花 " + Cfg.Money(Cfg.BreedCost) + "。母猪怀孕 6 天后产下 2-4 头仔猪，不用再花钱买。", 9f, Color.FromArgb(160, 170, 160), false);
            Body.Controls.Add(breedTip);
            Label breedTip2 = Line("条件：公猪养够 4 天、健康 50 以上、没生病；母猪 5 天以上、没生病、且没在怀孕。", 8.5f, Color.FromArgb(138, 150, 140), false);
            Body.Controls.Add(breedTip2);
            Body.Controls.Add(Line("", 3f, Color.Gray, false));

            Panel card = Card(146);
            Put(card, "选择公猪", 16, 8, 9f, Color.FromArgb(242, 193, 78), true);
            boarBox = MakeBox(card, 16, 30);
            Put(card, "选择母猪", 16, 78, 9f, Color.FromArgb(229, 140, 170), true);
            sowBox = MakeBox(card, 16, 100);
            Body.Controls.Add(card);

            hint = Line("", 9f, Color.FromArgb(150, 162, 150), false);
            Body.Controls.Add(hint);

            go = FootButton("开始配种", delegate { DoMate(); });
            go.Width = 110;
            FootButton("关闭", delegate { Close(); });
            Fill();
        }

        private ComboBox MakeBox(Control parent, int x, int y)
        {
            ComboBox b = new ComboBox();
            b.DropDownStyle = ComboBoxStyle.DropDownList;
            b.Location = new Point(x, y);
            b.Width = ContentWidth - 34;
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = Color.FromArgb(24, 30, 26);
            b.ForeColor = Color.FromArgb(226, 234, 222);
            b.Font = new Font("Microsoft YaHei UI", 9f);
            parent.Controls.Add(b);
            return b;
        }

        private void Fill()
        {
            boarList = G.Boars();
            sowList = G.Sows();
            boarBox.Items.Clear();
            sowBox.Items.Clear();
            for (int i = 0; i < boarList.Count; i++)
                boarBox.Items.Add(PigLabel(boarList[i]));
            for (int i = 0; i < sowList.Count; i++)
                sowBox.Items.Add(PigLabel(sowList[i]));
            if (boarBox.Items.Count > 0) boarBox.SelectedIndex = 0;
            if (sowBox.Items.Count > 0) sowBox.SelectedIndex = 0;

            if (boarList.Count == 0)
                hint.Text = "栏里还没有够格的公猪：养够 4 天、健康 50 以上、没生病才行。";
            else if (sowList.Count == 0)
                hint.Text = "没有可配种的母猪：要 5 天以上、没生病、且不在怀孕中。";
            else
                hint.Text = "可选公猪 " + boarList.Count + " 头，可配母猪 " + sowList.Count + " 头。";
            hint.ForeColor = (boarList.Count == 0 || sowList.Count == 0)
                ? Color.FromArgb(196, 132, 120) : Color.FromArgb(150, 162, 150);
            go.Enabled = boarList.Count > 0 && sowList.Count > 0;
        }

        private string PigLabel(Pig p)
        {
            return p.Name + "（" + p.Breed + " · " + p.Weight.ToString("0.0") + "kg · 健康 " + p.Health.ToString("0") + "）";
        }

        private void DoMate()
        {
            Pig b = boarBox.SelectedIndex >= 0 && boarBox.SelectedIndex < boarList.Count ? boarList[boarBox.SelectedIndex] : null;
            Pig s = sowBox.SelectedIndex >= 0 && sowBox.SelectedIndex < sowList.Count ? sowList[sowBox.SelectedIndex] : null;
            if (b == null || s == null) { Warn("先把公猪和母猪都选上。"); return; }
            string err = G.Mate(b, s);
            if (err != null) { Warn(err); Fill(); return; }
            Changed();
            Fill();
            Warn("配种成功：「" + s.Name + "」怀孕了，6 天后产仔。");
        }
    }

    public class OfferDialog : DarkDialog
    {
        private Panel content;
        private Label hint;
        private int cardCount = 0;

        public OfferDialog(GameState g, Action after)
            : base(g, after, "收猪", 660, 600)
        {
            Body.Controls.Add(Line("上门的买家", 13f, Color.FromArgb(126, 168, 224), true));
            Body.Controls.Add(Line("买家只留 1-3 天，越往后价越低，走之前还会再压一口价。关掉这个窗口，生意照样在跑。",
                8.8f, Color.FromArgb(160, 170, 160), false));

            hint = Line("", 9f, Color.FromArgb(150, 162, 150), false);
            Body.Controls.Add(hint);

            content = new Panel();
            content.Width = ContentWidth;
            content.Height = 10;
            content.BackColor = Color.FromArgb(20, 24, 21);
            Body.Controls.Add(content);

            FootButton("关闭", delegate { Close(); });
            Fill();
        }

        // UiProbe 用来数卡片，不依赖截图
        public int CardCount { get { return cardCount; } }
        public string HintText { get { return hint == null ? "" : hint.Text; } }

        public void RefreshVisual()
        {
            Fill();
        }

        private void Fill()
        {
            content.SuspendLayout();
            content.Controls.Clear();
            cardCount = 0;
            int y = 0;

            if (G.StormDaysLeft > 0)
            {
                Panel storm = Card(44);
                storm.Location = new Point(0, y);
                content.Controls.Add(storm);
                Put(storm, "暴雪封路 " + G.StormDaysLeft + " 天", 14, 12, 9.5f, Color.FromArgb(126, 168, 224), true);
                Put(storm, "车进不来，这几天没人上门，料也拉不回来", 160, 13, 8.8f, Color.FromArgb(160, 170, 160), false);
                y += 52;
            }

            if (G.Offers != null)
            {
                for (int i = 0; i < G.Offers.Count; i++)
                {
                    Offer o = G.Offers[i];
                    Panel card = MakeOfferCard(o);
                    card.Location = new Point(0, y);
                    content.Controls.Add(card);
                    y += card.Height + 8;
                    cardCount++;
                }
            }

            PurchaseType pt = G.CurrentPurchaseType;
            if (pt != null)
            {
                Panel card = MakePurchaseCard(pt);
                card.Location = new Point(0, y);
                content.Controls.Add(card);
                y += card.Height + 8;
                cardCount++;
            }

            if (cardCount == 0)
            {
                Label empty = Line("这会儿没人上门。行情好的时候买家来得勤，不着急就把猪再压几天。",
                    9f, Color.FromArgb(150, 160, 150), false);
                empty.Location = new Point(0, 0);
                empty.Width = ContentWidth;
                content.Controls.Add(empty);
                y = 40;
                hint.Text = "暂时没有上门的买家";
                hint.ForeColor = Color.FromArgb(150, 162, 150);
            }
            else
            {
                hint.Text = "共 " + cardCount + " 份上门的生意";
                hint.ForeColor = Color.FromArgb(150, 205, 190);
            }

            content.Height = y > 10 ? y : 10;
            content.ResumeLayout();
        }

        private Panel MakeOfferCard(Offer o)
        {
            Panel card = Card(112);
            card.BackColor = Color.FromArgb(29, 36, 32);
            Color accent = o.Contract ? Color.FromArgb(150, 140, 190)
                : (o.IsHog && o.IsBreeder && o.IsSow ? Color.FromArgb(196, 160, 96)
                : (o.Mul >= 1.10 ? Color.FromArgb(111, 207, 123) : Color.FromArgb(242, 193, 78)));

            Panel stripe = new Panel();
            stripe.BackColor = accent;
            stripe.Location = new Point(0, 0);
            stripe.Size = new Size(4, card.Height);
            card.Controls.Add(stripe);

            Put(card, o.BuyerName, 14, 8, 10f, accent, true);
            double rate = G.OfferRate(o);
            Put(card, Cfg.Money2(rate) + "/kg", 300, 8, 10f, Color.FromArgb(248, 205, 96), true);
            Put(card, "剩 " + o.DaysLeft + "/" + o.MaxDays + " 天", 460, 9, 9f,
                o.DaysLeft <= 1 ? Color.FromArgb(229, 120, 105) : Color.FromArgb(160, 172, 160), false);

            List<Pig> picks = G.OfferPicks(o);
            double total = 0;
            for (int i = 0; i < picks.Count; i++) total += G.OfferValue(o, picks[i]);
            int pool = G.OfferPigs(o).Count;
            int need = G.OfferMinimum(o);
            int signed = 0;
            for (int i = 0; i < G.Pigs.Count; i++) if (G.Pigs[i].Reserved) signed++;

            string line1 = o.Info == null ? "" : o.Info.Desc;
            Put(card, line1, 14, 34, 8.5f, Color.FromArgb(150, 162, 150), false);

            string line2;
            if (signed > 0 && o.Contract) line2 = "合同里已压 " + signed + " 头，长到均重就到手";
            else if (pool < need) line2 = "栏里够格的只有 " + pool + " 头，至少 " + need + " 头才成交";
            else line2 = "可卖 " + picks.Count + " 头，合计约 " + Cfg.Money(total);
            Put(card, line2, 14, 56, 8.8f,
                (signed == 0 && pool < need) ? Color.FromArgb(196, 132, 120) : Color.FromArgb(196, 208, 194), false);

            Label btnLabel = Put(card, "", 0, 0, 1f, Color.Transparent, false);
            btnLabel.Visible = false;

            Button go = Button(card, ContractButtonText(o, pool, need, signed), 0, 76, 132, 26,
                delegate { DoAccept(o); }, Color.FromArgb(36, 46, 40));
            go.Left = card.Width - 148;
            go.Width = 132;

            Button no = Button(card, "婉拒", 0, 76, 56, 26,
                delegate { DoDecline(o); }, Color.FromArgb(31, 38, 33));
            no.Left = card.Width - 148 - 62;
            no.Width = 56;

            go.Enabled = pool >= need || signed > 0;
            return card;
        }

        private string ContractButtonText(Offer o, int pool, int need, int signed)
        {
            if (o.Contract) return signed > 0 ? "交货收钱" : "签合同";
            return "整批成交";
        }

        private Panel MakePurchaseCard(PurchaseType t)
        {
            Panel card = Card(112);
            Color accent = Color.FromArgb(150, 205, 190);

            Panel stripe = new Panel();
            stripe.BackColor = accent;
            stripe.Location = new Point(0, 0);
            stripe.Size = new Size(4, card.Height);
            card.Controls.Add(stripe);

            Put(card, t.Name + " · " + t.Buyer, 14, 8, 10f, accent, true);
            Put(card, "剩 " + G.PurchaseDaysLeft + " 天", 460, 9, 9f, Color.FromArgb(160, 172, 160), false);
            Put(card, t.Desc, 14, 34, 8.5f, Color.FromArgb(150, 162, 150), false);

            List<Pig> pool = G.PurchasePigs();
            if (pool.Count == 0)
            {
                Put(card, "栏里没有人家要的那种猪（仔猪 / 小公猪 / 后备小母猪）", 14, 56, 8.8f, Color.FromArgb(196, 132, 120), false);
            }
            else
            {
                Pig best = pool[0];
                Put(card, "栏里够格 " + pool.Count + " 头，最值钱的「" + best.Name + "」可卖 "
                    + Cfg.Money(t.Value(best)), 14, 56, 8.8f, Color.FromArgb(196, 208, 194), false);
                Button go = Button(card, "卖掉「" + best.Name + "」", 0, 76, 132, 26,
                    delegate { DoSellPurchase(best); }, Color.FromArgb(36, 46, 40));
                go.Left = card.Width - 148;
                go.Width = 132;
            }
            return card;
        }

        private void DoAccept(Offer o)
        {
            if (o.Contract && G.NeedsContractSigning(o))
            {
                string se = G.SignContract(o, G.OfferPicks(o));
                if (se != null) { Warn(se); return; }
                Changed();
                Fill();
                return;
            }
            string err = G.AcceptOffer(o);
            if (err != null) { Warn(err); return; }
            Changed();
            Fill();
        }

        private void DoDecline(Offer o)
        {
            string err = G.DeclineOffer(o);
            if (err != null) { Warn(err); return; }
            Changed();
            Fill();
        }

        private void DoSellPurchase(Pig p)
        {
            string err = G.SellToPurchase(p);
            if (err != null) { Warn(err); return; }
            Changed();
            Fill();
        }
    }

    // 生意：替集团代养（稳）和自己屠宰压冷库（险），两条路都吃各自的周期
    // 选址：换一块地，换一种活法。三个乘数写在卡上，让玩家自己算这笔账
    public class FarmDialog : DarkDialog
    {
        private Label top;
        private List<Button> btns = new List<Button>();

        public FarmDialog(GameState g, Action after)
            : base(g, after, "选址 · 换一块地", 700, 600)
        {
            top = Line("", 9.2f, Color.FromArgb(242, 193, 78), true);
            Body.Controls.Add(top);
            Body.Controls.Add(Line("每块地都有自己的命：饲料贵贱、猪长得快慢、卖价高低、病多病少。搬家带不走猪和料，旧场也不能全折回来。",
                8.6f, Color.FromArgb(160, 170, 160), false));

            for (int i = 0; i < Cfg.Farms.Length; i++)
            {
                FarmInfo f = Cfg.Farms[i];
                int idx = i;
                Panel card = Card(124);
                Put(card, f.Name, 20, 8, 10.5f, Color.FromArgb(232, 240, 228), true);
                Label d = Put(card, f.Desc, 20, 34, 8.5f, Color.FromArgb(150, 162, 150), false);
                d.AutoSize = false;
                d.Width = ContentWidth - 420;
                d.Height = 40;
                Put(card, "饲料 ×" + f.FeedMul.ToString("0.00") + "   长势 ×" + f.GrowthMul.ToString("0.00")
                    + "   售价 ×" + f.SellMul.ToString("0.00") + "   病情 ×" + f.DiseaseMul.ToString("0.00")
                    + "   租金 ×" + f.UpkeepMul.ToString("0.00"), 20, 78, 8.8f, Color.FromArgb(111, 207, 123), true);

                Button b = Button(card, "", ContentWidth - 316, 18, 296, 38, delegate { DoMove(idx); }, Color.FromArgb(46, 92, 52));
                btns.Add(b);
                Put(card, f.Hint, ContentWidth - 316, 64, 8.2f, Color.FromArgb(140, 150, 140), false);
                Body.Controls.Add(card);
            }

            FootButton("关闭", delegate { Close(); });
            UpdateAll();
        }

        public int FarmCount { get { return Cfg.Farms.Length; } }

        private void DoMove(int i)
        {
            FarmInfo f = Cfg.Farms[i];
            if (f.Id == G.FarmId) return;
            if (MessageBox.Show(this, "搬到「" + f.Name + "」要 " + Cfg.Money(f.Price) + "（旧场折回 " + Cfg.Money(G.FarmMoveCost)
                + "）。栏里的猪、料仓、冷库都带不走，确定搬吗？", "搬家", MessageBoxButtons.OKCancel) != DialogResult.OK) return;
            string err = G.MoveFarm(f.Id);
            if (err != null) { Warn(err); return; }
            UpdateAll();
            Changed();
        }

        private void UpdateAll()
        {
            top.Text = "现金 " + Cfg.Money(G.Money) + "   现在站在「" + G.Farm.Name + "」"
                + (G.Settled ? "" : "（头一茬猪还在认门，" + G.SettleDays.ToString("0") + "/" + Cfg.MoveSettleDays.ToString("0") + " 天）");
            for (int i = 0; i < Cfg.Farms.Length; i++)
            {
                FarmInfo f = Cfg.Farms[i];
                if (f.Id == G.FarmId)
                {
                    btns[i].Text = "当前所在地";
                    btns[i].Enabled = false;
                    continue;
                }
                double need = f.Price - G.FarmMoveCost;
                if (need < 0) need = 0;
                btns[i].Text = need <= 0 ? "搬家（倒找钱）" : "搬家 " + Cfg.Money(need);
                btns[i].Enabled = G.Money >= need && !G.Stopped;
            }
        }
    }

    // 环保：粪污库存与处理设施。抽检不是月考，是随时可能来的
    public class ManureDialog : DarkDialog
    {
        private Label top;
        private Label[] lvs = new Label[4];
        private Button[] btns = new Button[4];

        public ManureDialog(GameState g, Action after)
            : base(g, after, "粪污处理与环保", 680, 580)
        {
            top = Line("", 9.2f, Color.FromArgb(242, 193, 78), true);
            Body.Controls.Add(top);
            Body.Controls.Add(Line("粪是天天在产的。排放超过设施能处理的量，就等于是把罚款单攒着——下一次抽检不知道哪天来。",
                8.6f, Color.FromArgb(160, 170, 160), false));

            for (int k = 0; k < 4; k++)
            {
                int kind = k;
                Panel card = Card(78);
                Put(card, Cfg.ManureName[kind], 20, 8, 10.5f, Color.FromArgb(232, 240, 228), true);
                Put(card, Cfg.ManureDesc[kind] + "  ·  能处理 " + CapOf(kind).ToString("0") + " 头猪的粪污", 20, 34, 8.5f,
                    Color.FromArgb(140, 150, 140), false);
                lvs[kind] = Put(card, "", 20, 54, 8.5f, Color.FromArgb(111, 207, 123), true);
                btns[kind] = Button(card, "建", ContentWidth - 170, 20, 150, 36, delegate { DoBuild(kind); }, Color.FromArgb(46, 92, 52));
                Body.Controls.Add(card);
            }

            FootButton("关闭", delegate { Close(); });
            UpdateAll();
        }

        public int BuildCount { get { return 4; } }

        private double CapOf(int kind)
        {
            if (kind == 0) return Cfg.ManureCapDump;
            if (kind == 1) return Cfg.ManureCapCompost;
            if (kind == 2) return Cfg.ManureCapSeparate;
            return Cfg.ManureCapBiogas;
        }

        private void DoBuild(int kind)
        {
            if (G.ManureLv != kind) { Warn("要一级一级地建，先把前一级立起来"); return; }
            string err = G.UpgradeManure();
            if (err != null) { Warn(err); return; }
            UpdateAll();
            Changed();
        }

        private void UpdateAll()
        {
            string state = G.ManureOverload
                ? "粪污已超标 ×" + G.ManureOver.ToString("0.0") + "，抽检还有 " + G.CheckDaysLeft + " 天"
                : "粪污处理得过来";
            top.Text = "现金 " + Cfg.Money(G.Money) + "   现存粪污 " + G.Manure.ToString("0") + " 公斤   " + state;
            if (G.Stopped) top.Text += "   停产整顿 " + G.StopDaysLeft + " 天";
            for (int k = 0; k < 4; k++)
            {
                if (k < G.ManureLv)
                {
                    lvs[k].Text = "已建成";
                    btns[k].Text = "已建";
                    btns[k].Enabled = false;
                }
                else if (k == G.ManureLv)
                {
                    lvs[k].Text = "下一级";
                    btns[k].Text = "建 " + Cfg.Money(Cfg.ManurePrice[k]);
                    btns[k].Enabled = G.Money >= Cfg.ManurePrice[k];
                }
                else
                {
                    lvs[k].Text = "需要先建上一级";
                    btns[k].Text = "未解锁";
                    btns[k].Enabled = false;
                }
            }
        }
    }

    public class BusinessDialog : DarkDialog
    {
        private Label money;
        private Label[] vals = new Label[3];
        private Button[] btns = new Button[3];

        public BusinessDialog(GameState g, Action after)
            : base(g, after, "生意", 660, 560)
        {
            money = Line("", 9.5f, Color.FromArgb(242, 193, 78), true);
            Body.Controls.Add(money);
            Body.Controls.Add(Line("两种赚钱的法子：替集团代养拿固定代养费，或者自己开屠宰场把猪变成白条，等肉价好的时候出手。",
                8.8f, Color.FromArgb(160, 170, 160), false));

            string[] desc = new string[]
            {
                "按栏里存栏每天结代养费，猪长到均重集团直接拉走，稳但薄",
                "把达标的猪屠宰成白条进冷库，多一道加工钱，但得自己赌行情",
                "冷库越大能压的货越多，压得越多赌得越大"
            };
            for (int i = 0; i < 3; i++)
            {
                int k = i;
                Panel card = Card(96);
                Put(card, Title(k), 20, 8, 10.5f, Color.FromArgb(232, 240, 228), true);
                Put(card, desc[k], 20, 32, 8.5f, Color.FromArgb(140, 150, 140), false);
                vals[k] = Put(card, "", 20, 54, 8.8f, Color.FromArgb(111, 207, 123), true);
                btns[k] = Button(card, "…", ContentWidth - 180, 30, 160, 38, delegate { Do(k); }, Color.FromArgb(46, 92, 52));
                Body.Controls.Add(card);
            }

            FootButton("关闭", delegate { Close(); });
            UpdateAll();
        }

        // UiProbe 用来确认三张卡片都在
        public int CardCount { get { return 3; } }

        private string Title(int k)
        {
            if (k == 0) return G.Contracted ? "集团代养  ·  合同进行中" : "集团代养";
            if (k == 1) return G.SlaughterLv > 0 ? "自营屠宰场  ·  Lv." + G.SlaughterLv : "自营屠宰场";
            return "冷链仓  ·  能装 " + G.ColdCap.ToString("0") + " 公斤";
        }

        private void Do(int k)
        {
            string err = null;
            if (k == 0)
            {
                if (G.Contracted) { BreakContractWithConfirm(); return; }
                err = G.StartContract();
            }
            else if (k == 1)
            {
                err = G.Butcher(G.ButcherReadyCount);
            }
            else
            {
                if (G.ColdKg > 1) err = G.SellCold(G.ColdKg);
                else err = G.UpgradeCold();
            }
            if (err != null) { Warn(err); return; }
            UpdateAll();
            Changed();
        }

        private void BreakContractWithConfirm()
        {
            DialogResult r = MessageBox.Show(this, "现在毁约会掉 6 点声誉，这一期的代养费也拿不到，确定吗？", "毁约",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r != DialogResult.Yes) return;
            G.BreakContract();
            UpdateAll();
            Changed();
        }

        private void UpdateAll()
        {
            money.Text = "现金 " + Cfg.Money(G.Money);

            if (G.Contracted)
                vals[0].Text = "剩 " + G.ContractDaysLeft + " 天 · 每天 " + Cfg.Money2(G.ContractDaily) + " · 已收 " + Cfg.Money(G.ContractPaid);
            else
                vals[0].Text = "声誉 " + G.Reputation.ToString("0") + "/" + Cfg.ContractRepMin + " · 每头每天 " + Cfg.Money2(Cfg.ContractBase);

            if (G.SlaughterLv > 0)
                vals[1].Text = "能杀 " + G.ButcherReadyCount + " 头 · 白条 " + G.ColdLeft.ToString("0") + " 公斤还能进";
            else
                vals[1].Text = "还没建屠宰场";

            vals[2].Text = "库存 " + G.ColdKg.ToString("0") + " 公斤 · 每公斤 " + Cfg.Money2(G.ColdPricePerKg) + " · 值 " + Cfg.Money(G.ColdValue);

            if (G.Contracted) btns[0].Text = "毁约";
            else btns[0].Text = "接下代养";
            btns[0].Enabled = G.Contracted || G.Reputation >= Cfg.ContractRepMin;

            if (G.SlaughterLv <= 0) { btns[1].Text = "先建屠宰场"; btns[1].Enabled = false; }
            else { btns[1].Text = "宰 " + G.ButcherReadyCount + " 头"; btns[1].Enabled = G.ButcherReadyCount > 0 && G.ColdLeft > 1; }

            if (G.ColdKg > 1) { btns[2].Text = "全部出货"; btns[2].Enabled = true; }
            else if (G.SlaughterLv >= Cfg.ColdPrice.Length) { btns[2].Text = "已满级"; btns[2].Enabled = false; }
            else { btns[2].Text = "扩建 " + Cfg.Money(G.ColdUpgradePrice); btns[2].Enabled = G.Money >= G.ColdUpgradePrice; }
        }
    }

    // v2.0 金融：贷款 / 期货套保 / 政策性保险，一页三张卡
    public class FinanceDialog : DarkDialog
    {
        private Label info;
        private Label loanInfo, futInfo, insInfo;
        private Button bBorrow5, bBorrow10, bRepayHalf, bRepayAll;
        private Button bFut20, bFut40, bInsure;
        private Timer refresh;

        public FinanceDialog(GameState g, Action after)
            : base(g, after, "金融 · 贷款 / 期货 / 保险", 720, 660)
        {
            info = Line("", 9.5f, Color.FromArgb(242, 193, 78), true);
            Body.Controls.Add(info);

            Panel loan = Card(150);
            Put(loan, "银行助农贷款", 20, 8, 10.5f, Color.FromArgb(232, 240, 228), true);
            Put(loan, "年化 6%（游戏年 160 天），额度看猪圈投入与存栏市值；欠息 30 天银行强制出栏抵债", 20, 30, 8.5f, Color.FromArgb(140, 150, 140), false);
            loanInfo = Put(loan, "", 20, 52, 9f, Color.FromArgb(200, 214, 200), false);
            bBorrow5 = Button(loan, "借 ¥5,000", 20, 100, 120, 34, delegate { DoBorrow(5000); }, Color.FromArgb(46, 92, 52));
            bBorrow10 = Button(loan, "借 ¥10,000", 150, 100, 120, 34, delegate { DoBorrow(10000); }, Color.FromArgb(46, 92, 52));
            bRepayHalf = Button(loan, "还一半", ContentWidth - 270, 100, 110, 34, delegate { DoRepay(true); }, Color.FromArgb(70, 86, 110));
            bRepayAll = Button(loan, "全部还清", ContentWidth - 150, 100, 130, 34, delegate { DoRepay(false); }, Color.FromArgb(70, 86, 110));
            Body.Controls.Add(loan);

            Panel fut = Card(190);
            Put(fut, "生猪期货 · 卖出套保", 20, 8, 10.5f, Color.FromArgb(232, 240, 228), true);
            Put(fut, "1 手 = 500kg 毛猪，保证金 15%；到期交达标猪按锁价结算，浮亏穿保证金会被强平", 20, 30, 8.5f, Color.FromArgb(140, 150, 140), false);
            futInfo = Put(fut, "", 20, 52, 9f, Color.FromArgb(200, 214, 200), false);
            bFut20 = Button(fut, "开 20 天 1 手", 20, 144, 140, 34, delegate { DoOpen(20); }, Color.FromArgb(96, 84, 52));
            bFut40 = Button(fut, "开 40 天 1 手", 170, 144, 140, 34, delegate { DoOpen(40); }, Color.FromArgb(96, 84, 52));
            Body.Controls.Add(fut);

            Panel ins = Card(130);
            Put(ins, "政策性育肥猪保险", 20, 8, 10.5f, Color.FromArgb(232, 240, 228), true);
            Put(ins, "财政补贴后自缴 ¥8/头，保额 ¥600/头，保期 40 天；病猪拒保，投保头 3 天观察期不赔", 20, 30, 8.5f, Color.FromArgb(140, 150, 140), false);
            insInfo = Put(ins, "", 20, 52, 9f, Color.FromArgb(200, 214, 200), false);
            bInsure = Button(ins, "投保全部健康猪", ContentWidth - 200, 84, 180, 34, delegate { DoInsure(); }, Color.FromArgb(46, 92, 52));
            Body.Controls.Add(ins);

            FootButton("关闭", delegate { Close(); });
            UpdateAll();

            // 模态背后日子照走：利息、盯市、保期都在变，每秒刷一次
            refresh = new Timer();
            refresh.Interval = 1000;
            refresh.Tick += new EventHandler(delegate(object s, EventArgs e) { if (!IsDisposed) UpdateAll(); });
            refresh.Start();
            FormClosed += new FormClosedEventHandler(delegate(object s, FormClosedEventArgs e) { refresh.Stop(); refresh.Dispose(); });
        }

        private void DoBorrow(double v)
        {
            string err = G.BorrowLoan(v);
            if (err != null) { Warn(err); return; }
            UpdateAll();
            Changed();
        }

        private void DoRepay(bool half)
        {
            double v = half ? G.LoanPrincipal / 2.0 : G.LoanPrincipal;
            string err = G.RepayLoan(v);
            if (err != null) { Warn(err); return; }
            UpdateAll();
            Changed();
        }

        private void DoOpen(int days)
        {
            string err = G.OpenFuture(days, 1);
            if (err != null) { Warn(err); return; }
            UpdateAll();
            Changed();
        }

        private void DoInsure()
        {
            string err = G.InsureAll();
            if (err != null) { Warn(err); return; }
            UpdateAll();
            Changed();
        }

        private void UpdateAll()
        {
            info.Text = "现金 " + Cfg.Money(G.Money) + "   ·   " + G.SeasonClock + "   ·   " + G.SeasonHint();

            string loan = "额度 " + Cfg.Money(G.LoanCap) + "   欠款 " + Cfg.Money(G.LoanPrincipal)
                + "   日息约 " + Cfg.Money2(G.LoanPrincipal * Cfg.LoanDailyRate);
            if (G.LoanOverdueDays > 0) loan += "   欠息 " + G.LoanOverdueDays + "/" + Cfg.LoanOverdueLimit + " 天";
            if (G.LoanFrozen) loan += "   [已冻结]";
            loanInfo.Text = loan;
            loanInfo.ForeColor = G.LoanOverdueDays >= 10 || G.LoanFrozen ? Color.FromArgb(240, 130, 115) : Color.FromArgb(200, 214, 200);
            bBorrow5.Enabled = G.LoanAvailable >= 5000;
            bBorrow10.Enabled = G.LoanAvailable >= 10000;
            bRepayHalf.Enabled = G.LoanPrincipal > 0 && G.Money > 0;
            bRepayAll.Enabled = G.LoanPrincipal > 0 && G.Money >= G.LoanPrincipal;

            string fut = "现价 " + Cfg.Money2(G.FutMarketPrice) + "/kg   在手 " + G.Futures.Count + "/" + Cfg.FutMaxPositions
                + "   累计交割 " + G.FuturesDone + " · 违约 " + G.FuturesBreach + " · 强平 " + G.FuturesForced;
            for (int i = 0; i < G.Futures.Count; i++)
            {
                FuturesContract f = G.Futures[i];
                double pnl = (f.LockedPrice - G.FutMarketPrice) * f.Kg;
                fut += "\r\n#" + f.Id + "  " + f.Kg.ToString("0") + "kg × " + Cfg.Money2(f.LockedPrice)
                    + "   剩 " + f.DaysLeft + " 天   浮动盈亏 " + (pnl >= 0 ? "+" : "") + Cfg.Money(pnl);
            }
            futInfo.Text = fut;
            double margin1 = Cfg.FutKgPerLot * G.FutMarketPrice * Cfg.FutMarginRate;
            bFut20.Enabled = G.Futures.Count < Cfg.FutMaxPositions && G.Money >= margin1 * 0.97;
            bFut40.Enabled = bFut20.Enabled;
            bFut20.Text = "开 20 天 1 手（约 " + Cfg.Money(margin1) + "）";
            bFut40.Text = "开 40 天 1 手（约 " + Cfg.Money(margin1) + "）";

            int insurable = G.InsurableCount;
            insInfo.Text = "已保 " + G.InsuredCount + " 头   可投 " + insurable + " 头   累计保费 " + Cfg.Money(G.InsTotalPremium)
                + "   累计赔付 " + Cfg.Money(G.InsTotalPay) + "（" + G.InsPayouts + " 次）";
            bInsure.Enabled = insurable > 0 && G.Money >= insurable * Cfg.InsPremium;
            bInsure.Text = insurable > 0 ? "投保 " + insurable + " 头（" + Cfg.Money(insurable * Cfg.InsPremium) + "）" : "没有可投保的猪";
        }
    }

    // v2.1 雇工：三个工种各一张卡，雇/辞/欠薪一目了然
    public class StaffDialog : DarkDialog
    {
        private Label info;
        private Label[] roleTitle = new Label[3];
        private Panel[] rowsHost = new Panel[3];
        private Button[,] hire = new Button[3, 3];
        private string lastSig = "";
        private Timer refresh;

        private static readonly string[] RoleDesc = new string[]
        {
            "每人 +8 头人工照看容量；最高技能省料 3%/级，喂到 70/80/90。签约费 ¥500",
            "压发病 10%/级，每天巡栏自动治病（药费 ¥15/头），疫情防护 8%/级。签约费 ¥800",
            "声誉获取 ×1.15，报价 +2%/级，维护 −5%/级，员工离职率减半。签约费 ¥1,200",
        };

        public StaffDialog(GameState g, Action after)
            : base(g, after, "雇工 · 饲养员 / 兽医 / 场长", 760, 700)
        {
            info = Line("", 9.5f, Color.FromArgb(242, 193, 78), true);
            Body.Controls.Add(info);

            for (int r = 0; r < 3; r++)
            {
                int role = r;
                Panel card = Card(184);
                roleTitle[r] = Put(card, "", 20, 8, 10.5f, Color.FromArgb(232, 240, 228), true);
                Put(card, RoleDesc[r], 20, 30, 8.5f, Color.FromArgb(140, 150, 140), false);
                rowsHost[r] = new Panel();
                rowsHost[r].Location = new Point(20, 50);
                rowsHost[r].Size = new Size(ContentWidth - 40, 62);
                rowsHost[r].BackColor = Color.Transparent;
                card.Controls.Add(rowsHost[r]);
                for (int s = 1; s <= 3; s++)
                {
                    int skill = s;
                    double wage = Cfg.StaffWage[r][s - 1];
                    hire[r, s - 1] = Button(card, Cfg.StaffSkillName[s - 1] + " ¥" + wage.ToString("0") + "/天",
                        20 + (s - 1) * 185, 124, 175, 36,
                        delegate { DoHire(role, skill); }, Color.FromArgb(46, 92, 52));
                }
                Body.Controls.Add(card);
            }

            FootButton("关闭", delegate { Close(); });
            UpdateAll();

            refresh = new Timer();
            refresh.Interval = 1000;
            refresh.Tick += new EventHandler(delegate(object s, EventArgs e) { if (!IsDisposed) UpdateAll(); });
            refresh.Start();
            FormClosed += new FormClosedEventHandler(delegate(object s, FormClosedEventArgs e) { refresh.Stop(); refresh.Dispose(); });
        }

        private void DoHire(int role, int skill)
        {
            string err = G.HireStaff(role, skill);
            if (err != null) { Warn(err); return; }
            UpdateAll();
            Changed();
        }

        private void DoFire(int id)
        {
            string err = G.FireStaff(id);
            if (err != null) { Warn(err); return; }
            UpdateAll();
            Changed();
        }

        private void UpdateAll()
        {
            info.Text = "现金 " + Cfg.Money(G.Money) + "   ·   日薪合计 " + Cfg.Money(G.DailyWage)
                + "   ·   人工照看容量 " + G.CareLimit + " 头   ·   累计工资 " + Cfg.Money(G.TotalWagePay);

            string sig = "";
            for (int i = 0; i < G.Staff.Count; i++)
                sig += G.Staff[i].Id + ":" + G.Staff[i].Skill + ":" + G.Staff[i].UnpaidDays + ":" + G.Staff[i].DaysWorked + "|";
            if (sig != lastSig)
            {
                lastSig = sig;
                for (int r = 0; r < 3; r++)
                {
                    rowsHost[r].Controls.Clear();
                    int row = 0;
                    for (int i = 0; i < G.Staff.Count; i++)
                    {
                        Employee e = G.Staff[i];
                        if (e.Role != r) continue;
                        string txt = e.Name + " · " + Cfg.StaffSkillName[e.Skill - 1] + " · ¥" + e.Wage.ToString("0") + "/天 · 工龄 " + e.DaysWorked + " 天";
                        if (e.UnpaidDays > 0) txt += " · 欠薪 " + e.UnpaidDays + "/" + Cfg.StaffUnpaidLimit;
                        Label lb = new Label();
                        lb.Text = txt;
                        lb.Font = new Font("Microsoft YaHei UI", 9f);
                        lb.ForeColor = e.UnpaidDays > 0 ? Color.FromArgb(240, 130, 115) : Color.FromArgb(200, 214, 200);
                        lb.AutoSize = true;
                        lb.Location = new Point(0, row * 21 + 2);
                        rowsHost[r].Controls.Add(lb);
                        int id = e.Id;
                        Button fire = new Button();
                        fire.Text = "辞退";
                        fire.Font = new Font("Microsoft YaHei UI", 8f);
                        fire.Size = new Size(56, 20);
                        fire.Location = new Point(rowsHost[r].Width - 60, row * 21);
                        fire.FlatStyle = FlatStyle.Flat;
                        fire.FlatAppearance.BorderColor = Color.FromArgb(120, 70, 60);
                        fire.ForeColor = Color.FromArgb(235, 160, 145);
                        fire.BackColor = Color.FromArgb(58, 38, 34);
                        fire.Click += new EventHandler(delegate(object s, EventArgs ev) { DoFire(id); });
                        rowsHost[r].Controls.Add(fire);
                        row++;
                    }
                    if (row == 0)
                    {
                        Label empty = new Label();
                        empty.Text = "还没雇人";
                        empty.Font = new Font("Microsoft YaHei UI", 9f);
                        empty.ForeColor = Color.FromArgb(110, 120, 110);
                        empty.AutoSize = true;
                        empty.Location = new Point(0, 2);
                        rowsHost[r].Controls.Add(empty);
                    }
                }
            }

            for (int r = 0; r < 3; r++)
            {
                int n = G.RoleCount(r);
                roleTitle[r].Text = Cfg.StaffRoleName[r] + "  " + n + "/" + Cfg.StaffCap[r];
                for (int s = 0; s < 3; s++)
                    hire[r, s].Enabled = n < Cfg.StaffCap[r] && G.Money >= Cfg.StaffSignFee[r];
            }
        }
    }

    // v2.2 深加工：车间 + 三种产品 + 循环收入
    public class ProcessDialog : DarkDialog
    {
        private Label info, shopInfo, fertInfo;
        private Label[] stockLbl = new Label[3];
        private Button bUpgrade, bSellFert;
        private Button[,] start = new Button[3, 2];
        private Button[] sell = new Button[3];
        private Timer refresh;

        public ProcessDialog(GameState g, Action after)
            : base(g, after, "深加工 · 腊味 / 香肠 / 品牌肉", 760, 730)
        {
            info = Line("", 9.5f, Color.FromArgb(242, 193, 78), true);
            Body.Controls.Add(info);

            Panel shop = Card(92);
            Put(shop, "加工车间", 20, 8, 10.5f, Color.FromArgb(232, 240, 228), true);
            shopInfo = Put(shop, "", 20, 32, 9f, Color.FromArgb(200, 214, 200), false);
            bUpgrade = Button(shop, "扩建车间", ContentWidth - 180, 44, 160, 34, delegate
            {
                string err = G.UpgradeProcess();
                if (err != null) { Warn(err); return; }
                UpdateAll(); Changed();
            }, Color.FromArgb(70, 86, 110));
            Body.Controls.Add(shop);

            for (int p = 0; p < 3; p++)
            {
                int prod = p;
                Panel card = Card(112);
                Put(card, Cfg.ProductName[p], 20, 8, 10.5f, Color.FromArgb(232, 240, 228), true);
                Put(card, "得率 " + (Cfg.ProductYield[p] * 100).ToString("0") + "% · " + Cfg.ProductDays[p] + " 天 · 售价 ×" + Cfg.ProductMul[p].ToString("0.0")
                    + (p == 0 ? "（冬季再 ×1.15）" : "") + (Cfg.ProductRep[p] > 0 ? " · 需声誉 " + Cfg.ProductRep[p].ToString("0") : ""),
                    20, 30, 8.5f, Color.FromArgb(140, 150, 140), false);
                stockLbl[p] = Put(card, "", 20, 52, 9f, Color.FromArgb(200, 214, 200), false);
                start[p, 0] = Button(card, "投料 20kg", 20, 74, 110, 30, delegate { DoStart(prod, 20); }, Color.FromArgb(96, 84, 52));
                start[p, 1] = Button(card, "投料 50kg", 140, 74, 110, 30, delegate { DoStart(prod, 50); }, Color.FromArgb(96, 84, 52));
                sell[p] = Button(card, "出货", ContentWidth - 150, 74, 130, 30, delegate { DoSell(prod); }, Color.FromArgb(46, 92, 52));
                Body.Controls.Add(card);
            }

            Panel circ = Card(100);
            Put(circ, "循环收入 · 有机肥 / 沼气", 20, 8, 10.5f, Color.FromArgb(232, 240, 228), true);
            Put(circ, "粪污设施消纳的粪转有机肥（¥0.5/kg）；沼气池（4 级）每天发电补贴", 20, 30, 8.5f, Color.FromArgb(140, 150, 140), false);
            fertInfo = Put(circ, "", 20, 52, 9f, Color.FromArgb(200, 214, 200), false);
            bSellFert = Button(circ, "卖有机肥", ContentWidth - 160, 56, 140, 32, delegate
            {
                string err = G.SellFert();
                if (err != null) { Warn(err); return; }
                UpdateAll(); Changed();
            }, Color.FromArgb(46, 92, 52));
            Body.Controls.Add(circ);

            FootButton("关闭", delegate { Close(); });
            UpdateAll();

            refresh = new Timer();
            refresh.Interval = 1000;
            refresh.Tick += new EventHandler(delegate(object s, EventArgs e) { if (!IsDisposed) UpdateAll(); });
            refresh.Start();
            FormClosed += new FormClosedEventHandler(delegate(object s, FormClosedEventArgs e) { refresh.Stop(); refresh.Dispose(); });
        }

        private void DoStart(int prod, double kg)
        {
            string err = G.StartBatch(prod, kg);
            if (err != null) { Warn(err); return; }
            UpdateAll(); Changed();
        }

        private void DoSell(int prod)
        {
            string err = G.SellProduct(prod);
            if (err != null) { Warn(err); return; }
            UpdateAll(); Changed();
        }

        private void UpdateAll()
        {
            info.Text = "冷库白条 " + G.ColdKg.ToString("0") + "kg   ·   在制 " + G.InProcessKg.ToString("0") + "/" + G.ProcessCapacity.ToString("0") + "kg   ·   现金 " + Cfg.Money(G.Money);
            shopInfo.Text = G.ProcessLv == 0 ? "还没建车间（需先有屠宰场）" : "Lv." + G.ProcessLv + " · 在制容量 " + G.ProcessCapacity.ToString("0") + "kg · 累计加工收入 " + Cfg.Money(G.TotalProcessEarn);
            if (G.ProcessLv < Cfg.ProcessPrice.Length)
            {
                bUpgrade.Enabled = G.SlaughterLv >= 1 && G.Money >= Cfg.ProcessPrice[G.ProcessLv];
                bUpgrade.Text = (G.ProcessLv == 0 ? "建车间 " : "扩建 ") + Cfg.Money(Cfg.ProcessPrice[G.ProcessLv]);
            }
            else { bUpgrade.Enabled = false; bUpgrade.Text = "已满级"; }

            for (int p = 0; p < 3; p++)
            {
                stockLbl[p].Text = "库存 " + G.CureStock[p].ToString("0.0") + "kg · 现价 " + Cfg.Money2(G.ProductPrice(p)) + "/kg";
                bool can = G.ProcessLv > 0 && G.Reputation >= Cfg.ProductRep[p];
                start[p, 0].Enabled = can && G.ColdKg >= 20 && G.InProcessKg + 20 <= G.ProcessCapacity;
                start[p, 1].Enabled = can && G.ColdKg >= 50 && G.InProcessKg + 50 <= G.ProcessCapacity;
                sell[p].Enabled = G.CureStock[p] >= 0.1;
                sell[p].Text = G.CureStock[p] >= 0.1 ? "出货 " + Cfg.Money(G.CureStock[p] * G.ProductPrice(p)) : "出货";
            }

            fertInfo.Text = "有机肥 " + G.FertKg.ToString("0") + "kg（值 " + Cfg.Money(G.FertKg * Cfg.FertPrice) + "）   ·   沼气累计 " + Cfg.Money(G.BiogasEarn) + (G.ManureLv >= 4 ? "（每日约 " + Cfg.Money(Math.Min(G.Pigs.Count, Cfg.BiogasCap) * Cfg.BiogasPerPig) + "）" : "（需沼气池）");
            bSellFert.Enabled = G.FertKg >= 1;
        }
    }

    // v2.3 系谱：三代血脉树 + 品系进度 + 采精出售
    public class PedigreeDialog : DarkDialog
    {
        private ComboBox pick;
        private Label tree, lineInfo;
        private Button bSemen;
        private Pig sel;

        public PedigreeDialog(GameState g, Action after)
            : base(g, after, "系谱 · 血脉 / 品系 / 采精", 760, 660)
        {
            Body.Controls.Add(Line("档案 " + G.Studbook.Count + " 条 · 品系育成 " + G.LineDone.Count + " 个", 9.5f, Color.FromArgb(242, 193, 78), true));

            Panel top = Card(70);
            Put(top, "选一头猪查三代血脉", 20, 8, 10f, Color.FromArgb(232, 240, 228), true);
            pick = new ComboBox();
            pick.DropDownStyle = ComboBoxStyle.DropDownList;
            pick.FlatStyle = FlatStyle.Flat;
            pick.BackColor = Color.FromArgb(30, 42, 34);
            pick.ForeColor = Color.FromArgb(225, 238, 225);
            pick.Font = new Font("Microsoft YaHei UI", 9.5f);
            pick.Location = new Point(20, 32);
            pick.Size = new Size(360, 28);
            for (int i = 0; i < G.Pigs.Count; i++)
                pick.Items.Add(G.Pigs[i].Id + " · " + G.Pigs[i].Name + " · " + G.Pigs[i].Breed);
            if (pick.Items.Count > 0) pick.SelectedIndex = 0;
            pick.SelectedIndexChanged += new EventHandler(delegate(object s, EventArgs e) { UpdateTree(); });
            top.Controls.Add(pick);
            bSemen = Button(top, "采精出售", ContentWidth - 180, 28, 160, 32, delegate
            {
                if (sel == null) { Warn("先选一头猪"); return; }
                string err = G.SellSemen(sel);
                if (err != null) { Warn(err); return; }
                UpdateTree(); Changed();
            }, Color.FromArgb(96, 84, 52));
            Body.Controls.Add(top);

            Panel treeCard = Card(210);
            Put(treeCard, "三代系谱", 20, 8, 10.5f, Color.FromArgb(232, 240, 228), true);
            tree = Put(treeCard, "", 20, 32, 9.5f, Color.FromArgb(200, 214, 200), false);
            Body.Controls.Add(treeCard);

            Panel lineCard = Card(180);
            Put(lineCard, "品系育成（同品种·非近亲·潜力 ≥1.08 的后代满 5 头）", 20, 8, 10f, Color.FromArgb(232, 240, 228), true);
            lineInfo = Put(lineCard, "", 20, 32, 9f, Color.FromArgb(200, 214, 200), false);
            Body.Controls.Add(lineCard);

            FootButton("关闭", delegate { Close(); });
            UpdateTree();
        }

        private void UpdateTree()
        {
            sel = null;
            if (pick.SelectedIndex >= 0 && pick.SelectedIndex < G.Pigs.Count) sel = G.Pigs[pick.SelectedIndex];
            if (sel == null) { tree.Text = "栏里还没有猪"; bSemen.Enabled = false; }
            else
            {
                string t = "本人：" + sel.Name + "（" + sel.Breed + "·" + sel.HybridText + "·潜力 " + sel.Potential.ToString("0.00") + " " + sel.StarText + "）\r\n";
                t += "├ 父：" + G.StudLine(sel.SireId) + "\r\n";
                string fg = "不详", fm = "不详";
                StudRecord sr;
                if (sel.SireId > 0 && G.Studbook.TryGetValue(sel.SireId, out sr)) { fg = G.StudLine(sr.SireId); fm = G.StudLine(sr.ParentId); }
                else for (int i = 0; i < G.Pigs.Count; i++) if (G.Pigs[i].Id == sel.SireId) { fg = G.StudLine(G.Pigs[i].SireId); fm = G.StudLine(G.Pigs[i].ParentId); }
                t += "│   ├ 祖父：" + fg + "\r\n│   └ 祖母：" + fm + "\r\n";
                t += "└ 母：" + G.StudLine(sel.ParentId) + "\r\n";
                string mg = "不详", mm = "不详";
                StudRecord dr;
                if (sel.ParentId > 0 && G.Studbook.TryGetValue(sel.ParentId, out dr)) { mg = G.StudLine(dr.SireId); mm = G.StudLine(dr.ParentId); }
                else for (int i = 0; i < G.Pigs.Count; i++) if (G.Pigs[i].Id == sel.ParentId) { mg = G.StudLine(G.Pigs[i].SireId); mm = G.StudLine(G.Pigs[i].ParentId); }
                t += "    ├ 外祖父：" + mg + "\r\n    └ 外祖母：" + mm;
                tree.Text = t;
                bool can = sel.Male && sel.IsMature && !sel.Sick && sel.Health >= 50 && sel.Potential >= Cfg.SemenMinPotential && sel.SemenCooldown <= 0;
                bSemen.Enabled = can;
                bSemen.Text = sel.SemenCooldown > 0 ? "冷却 " + sel.SemenCooldown.ToString("0.0") + " 天" : "采精出售 " + Cfg.Money(Cfg.SemenBase * sel.Potential);
            }

            string li = "";
            for (int i = 0; i < Cfg.AllBreeds.Count; i++)
            {
                string bn = Cfg.AllBreeds[i].Name;
                int n = G.LineOf(bn);
                bool done = G.HasLine(bn);
                li += (done ? "★ " : "· ") + bn + "  " + (done ? "已育成（售价 ×1.06）" : n + "/" + Cfg.LineGoal) + "\r\n";
            }
            lineInfo.Text = li.TrimEnd();
        }
    }

    public class RivalDialog : DarkDialog
    {
        private Label lblPrice, lblContest, lblAnnual, lblChallenge;
        private Label[] lblRival = new Label[3];
        private System.Windows.Forms.Timer tick;

        public RivalDialog(GameState g, Action after)
            : base(g, after, "对手 · 年报 / 猪王大赛", 780, 700)
        {
            lblPrice = Line("", 9.5f, Color.FromArgb(242, 193, 78), true);
            Body.Controls.Add(lblPrice);

            for (int i = 0; i < 3; i++)
            {
                Panel c = Card(64);
                lblRival[i] = Put(c, "", 20, 10, 9.5f, Color.FromArgb(214, 226, 214), false);
                lblRival[i].Height = 44;
                Body.Controls.Add(c);
            }

            Panel contest = Card(96);
            Put(contest, "猪王大赛（每年一届，按出栏·净利·声誉评分）", 20, 8, 10f, Color.FromArgb(232, 240, 228), true);
            lblContest = Put(contest, "", 20, 32, 9f, Color.FromArgb(200, 214, 200), false);
            lblContest.Height = 56;
            Body.Controls.Add(contest);

            Panel annual = Card(200);
            Put(annual, "历年年报", 20, 8, 10f, Color.FromArgb(232, 240, 228), true);
            lblAnnual = Put(annual, "", 20, 32, 9f, Color.FromArgb(200, 214, 200), false);
            lblAnnual.Height = 160;
            Body.Controls.Add(annual);

            Panel chal = Card(96);
            Put(chal, "挑战开局", 20, 8, 10f, Color.FromArgb(232, 240, 228), true);
            lblChallenge = Put(chal, "", 20, 32, 9f, Color.FromArgb(200, 214, 200), false);
            lblChallenge.Height = 56;
            Body.Controls.Add(chal);

            FootButton("关闭", delegate { Close(); });

            tick = new System.Windows.Forms.Timer();
            tick.Interval = 1000;
            tick.Tick += new EventHandler(delegate(object s, EventArgs e) { RefreshInfo(); });
            FormClosed += new FormClosedEventHandler(delegate(object s, FormClosedEventArgs e)
            {
                if (tick != null) { tick.Stop(); tick.Dispose(); tick = null; }
            });
            RefreshInfo();
            tick.Start();
        }

        private void RefreshInfo()
        {
            if (G == null) return;
            double mul = G.RivalPriceMul;
            lblPrice.Text = "对手总存栏 " + G.RivalHerdTotal.ToString("0") + " 头（基准 " + Cfg.RivalBaseHerd.ToString("0") + "）· 本地猪价影响 ×" + mul.ToString("0.000");
            for (int i = 0; i < 3 && i < G.Rivals.Count; i++)
            {
                Rival r = G.Rivals[i];
                string sn = r.Strategy >= 0 && r.Strategy < Cfg.RivalStrategyName.Length ? Cfg.RivalStrategyName[r.Strategy] : "?";
                lblRival[i].Text = r.Name + "  ·  " + sn + "  ·  存栏 " + r.Herd.ToString("0") + " 头  ·  声誉 " + r.Rep.ToString("0") +
                    "\r\n上届评分 " + r.LastScore.ToString("0") + "（激进爱扩栏、稳健跟行情、保守慢半拍）";
            }
            string ct = "夺冠 " + G.ContestWins + " 次";
            if (G.YearReports.Count > 0)
            {
                AnnualReport last = G.YearReports[G.YearReports.Count - 1];
                ct += "  ·  上届第 " + (last.Rank + 1) + " 名，奖金 " + Cfg.Money(last.Prize);
            }
            ct += "\r\n评分 = 出栏×50 + 净利×0.02 + 声誉×2；对手按存栏×策略×30 + 声誉×2 计。";
            lblContest.Text = ct;

            string an = "";
            int from = G.YearReports.Count - 6; if (from < 0) from = 0;
            for (int i = from; i < G.YearReports.Count; i++)
            {
                AnnualReport a = G.YearReports[i];
                an += "第" + a.Year + "年  收" + Cfg.Money(a.Income) + "  支" + Cfg.Money(a.Expense) +
                    "  净利" + Cfg.Money(a.Profit) + "  出栏" + a.Sold + "  第" + (a.Rank + 1) + "名\r\n";
            }
            double yIn = G.LifeIncome - G.YearStartIncome, yEx = G.LifeExpense - G.YearStartExpense;
            an += "今年（第" + G.YearNumber + "年）进度：收" + Cfg.Money(yIn) + "  支" + Cfg.Money(yEx) +
                "  出栏" + (G.TotalSold - G.YearStartSold) + "  出生" + (G.TotalBorn - G.YearStartBorn) + "  死亡" + (G.TotalDied - G.YearStartDied);
            lblAnnual.Text = an;

            if (G.ChallengeMode)
            {
                string t = G.ChallengeOver ? "【已终局】" : "【进行中】";
                t += " 特质：";
                for (int i = 0; i < G.Traits.Count; i++)
                    t += (i > 0 ? "、" : "") + G.Traits[i] + "（" + G.TraitDesc(G.Traits[i]) + "）";
                lblChallenge.Text = t;
            }
            else lblChallenge.Text = "普通经营。菜单里可选「挑战开局（肉鸽）」：随机 3 特质，破产即终局。";
        }
    }

    public class RelationDialog : DarkDialog
    {
        private Label[] lblNpc = new Label[4];
        private Button[] gift = new Button[4];
        private Label lblChain;
        private System.Windows.Forms.Timer tick;

        public RelationDialog(GameState g, Action after)
            : base(g, after, "关系网 · 人情 / 剧情", 780, 720)
        {
            Body.Controls.Add(Line("好感 ≥40 才生效加成 · 成交 +2 · 每季送礼 ¥500 → +5 · 10 天无互动 −1", 9f, Color.FromArgb(242, 193, 78), true));
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                Panel c = Card(72);
                lblNpc[i] = Put(c, "", 20, 8, 9.5f, Color.FromArgb(214, 226, 214), false);
                lblNpc[i].Height = 52;
                gift[i] = Button(c, "送礼", ContentWidth - 150, 20, 130, 32, delegate
                {
                    string err = G.GiftNpc(idx);
                    if (err != null) { Warn(err); return; }
                    RefreshInfo(); Changed();
                }, Color.FromArgb(96, 84, 52));
                Body.Controls.Add(c);
            }
            Panel chain = Card(150);
            Put(chain, "剧情链（三幕，幕间隔 ≥6 天，走完一条解锁成就）", 20, 8, 10f, Color.FromArgb(232, 240, 228), true);
            lblChain = Put(chain, "", 20, 32, 9f, Color.FromArgb(200, 214, 200), false);
            lblChain.Height = 110;
            Body.Controls.Add(chain);

            FootButton("关闭", delegate { Close(); });
            tick = new System.Windows.Forms.Timer();
            tick.Interval = 1000;
            tick.Tick += new EventHandler(delegate(object s, EventArgs e) { RefreshInfo(); });
            FormClosed += new FormClosedEventHandler(delegate(object s, FormClosedEventArgs e)
            {
                if (tick != null) { tick.Stop(); tick.Dispose(); tick = null; }
            });
            RefreshInfo();
            tick.Start();
        }

        private void RefreshInfo()
        {
            if (G == null) return;
            for (int i = 0; i < 4; i++)
            {
                bool act = G.NpcActive(i);
                lblNpc[i].Text = Cfg.NpcName[i] + "  ·  好感 " + G.NpcFavor[i].ToString("0") + "/100  " + (act ? "【加成生效】" : "（未达 40）") +
                    "\r\n" + Cfg.NpcBonusDesc[i];
                bool gifted = false;
                // 本季是否已送礼：用送礼季快照判断
                gifted = (G.NpcLastGiftSeason[i] == G.YearNumber * 4 + G.SeasonIndex);
                gift[i].Text = gifted ? "本季已送礼" : "送礼 " + Cfg.Money(Cfg.NpcGiftCost);
                gift[i].Enabled = !gifted;
            }
            string ct = "";
            for (int i = 0; i < G.Chains.Count; i++)
            {
                ChainState cs = G.Chains[i];
                int ni = System.Array.IndexOf(Cfg.ChainId, cs.Id);
                string nm = ni >= 0 ? Cfg.ChainName[ni] : cs.Id;
                string st = cs.Done ? "已走完" : "第 " + (cs.Act + 1) + "/" + Cfg.ChainActs + " 幕 · 下一幕第 " + cs.NextDay + " 天";
                ct += (cs.Done ? "★ " : "· ") + nm + "  " + st + "\r\n";
            }
            ct += "已走完 " + G.ChainsDone + " 条。当前第 " + G.DayNumber + " 天。";
            lblChain.Text = ct;
        }
    }

    public class EventCardDialog : DarkDialog
    {
        private Panel card;
        private Label body;
        private List<Button> choices = new List<Button>();

        public EventCardDialog(GameState g, Action after)
            : base(g, after, "有人递了张纸", 600, 470)
        {
            body = Line("", 9.2f, Color.FromArgb(190, 200, 188), false);
            body.Height = 120;
            Body.Controls.Add(body);

            card = new Panel();
            card.Width = ContentWidth;
            card.Height = 10;
            card.BackColor = Color.FromArgb(20, 24, 21);
            Body.Controls.Add(card);

            FootButton("先放着", delegate { Close(); });
            Fill();
        }

        // UiProbe 用来核对：这一张卡有几个选项
        public int ChoiceCount { get { return choices.Count; } }
        public string TitleText { get { return G.PendingCard == null ? "" : G.PendingCard.Title; } }

        private int RowHeight(int count)
        {
            int h = ContentWidth / count;
            return h > 132 ? 132 : h;
        }

        private void Fill()
        {
            EventCard c = G.PendingCard;
            if (c == null) { body.Text = "眼下没有要拍板的事。"; return; }
            body.Text = c.Body;
            card.SuspendLayout();
            card.Controls.Clear();
            choices.Clear();

            int n = c.Choices.Length;
            int gap = 8;
            int w = (ContentWidth - gap * (n - 1)) / n;
            int h = RowHeight(n);
            // 一张纸，几处签名：选项并排摆在下面，代价写在按钮和注释上
            for (int i = 0; i < n; i++)
            {
                EventChoice ch = c.Choices[i];
                int idx = i;
                string money = MoneyText(ch);
                string label = ch.Label + (money == "" ? "" : "\r\n" + money);
                Button b = Button(card, label, i * (w + gap), 0, w, h,
                    delegate { G.ResolveCard(idx); Changed(); Close(); },
                    Color.FromArgb(33, 60, 44));
                choices.Add(b);

                string note = ch.Detail;
                if (ch.Rep != 0) note += "，" + (ch.Rep > 0 ? "声誉 +" : "声誉 ") + ch.Rep.ToString("0.0");
                if (ch.EventDays > 0) note += "，持续 " + ch.EventDays + " 天";
                if (ch.Vaccine > 0) note += "，疫苗 +" + ch.Vaccine;
                if (ch.Clean != 0) note += "，清洁 " + (ch.Clean > 0 ? "+" : "") + ch.Clean.ToString("0");
                if (ch.Epidemic != null) note += "，疫情风险";
                Label nl = Put(card, note, i * (w + gap), h - 34, 8.2f, Color.FromArgb(150, 162, 150), false);
                nl.AutoSize = false;
                nl.Width = w;
                nl.Height = 30;
            }
            card.Height = h;
            card.ResumeLayout();
        }

        private string MoneyText(EventChoice c)
        {
            double gain = G.ChoiceGain(c);
            if (gain > 0) return "约 +" + Cfg.Money(gain);
            if (c.Money < 0) return "-" + Cfg.Money(-c.Money);
            return "";
        }
    }

    public class AchievementDialog : DarkDialog
    {
        public AchievementDialog(GameState g, Action after)
            : base(g, after, "成就", 640, 600)
        {
            Body.Controls.Add(Line("牧场成就", 13f, Color.FromArgb(242, 193, 78), true));
            Body.Controls.Add(Line("已解锁 " + g.AchCount + " / " + Cfg.Achievements.Length
                + "。成就达成时会飘字提示并记进日志，存档会一并保存。", 9f, Color.FromArgb(160, 170, 160), false));
            Body.Controls.Add(Line("", 3f, Color.Gray, false));
            for (int i = 0; i < Cfg.Achievements.Length; i++) Body.Controls.Add(AchCard(Cfg.Achievements[i], g));
            FootButton("关闭", delegate { Close(); });
        }

        private Panel AchCard(AchInfo a, GameState g)
        {
            bool got = g.HasAch(a.Id);
            Panel card = Card(52);
            card.BackColor = got ? Color.FromArgb(36, 46, 34) : Color.FromArgb(27, 33, 29);
            Label mark = Put(card, got ? "★" : "☆", 14, 12, 13f,
                got ? Color.FromArgb(242, 193, 78) : Color.FromArgb(96, 106, 98), false);
            mark.Width = 24;
            Put(card, a.Name, 44, 8, 10f,
                got ? Color.FromArgb(242, 193, 78) : Color.FromArgb(150, 162, 150), true);
            Label d = Put(card, a.Desc, 44, 28, 8.5f,
                got ? Color.FromArgb(180, 194, 178) : Color.FromArgb(104, 116, 106), false);
            d.AutoSize = false;
            d.Width = ContentWidth - 130;
            d.Height = 18;
            Label tag = Put(card, got ? "已达成" : "未达成", ContentWidth - 90, 10, 8.5f,
                got ? Color.FromArgb(111, 207, 123) : Color.FromArgb(96, 106, 98), true);
            tag.AutoSize = false;
            tag.Width = 74;
            tag.Height = 18;
            tag.TextAlign = ContentAlignment.MiddleRight;
            return card;
        }
    }

    public class DailyReportDialog : DarkDialog
    {
        public DailyReportDialog(GameState g, Action after)
            : base(g, after, "每日结算", 680, 560)
        {
            Body.Controls.Add(Line("每日结算日报", 13f, Color.FromArgb(150, 140, 190), true));
            Body.Controls.Add(Line("每天零点结算一次：维护费、饲料、卖猪全部入账，最多保留最近 " + Cfg.ReportKeepDays + " 天。", 9f, Color.FromArgb(160, 170, 160), false));

            double net = g.TodayIncome - g.TodayExpense;
            Body.Controls.Add(Line("今天（第 " + g.DayNumber + " 天）实时：收入 " + Cfg.Money(g.TodayIncome)
                + " · 支出 " + Cfg.Money(g.TodayExpense) + " · 净 " + Cfg.Money(net), 9.5f,
                net >= 0 ? Color.FromArgb(111, 207, 123) : Color.FromArgb(232, 150, 120), true));
            Body.Controls.Add(Line("", 3f, Color.Gray, false));

            if (g.Reports.Count == 0)
            {
                Body.Controls.Add(Line("还没有跨过零点，过一天就会有第一份日报。", 9f, Color.FromArgb(150, 162, 150), false));
            }
            else
            {
                Body.Controls.Add(HeadRow());
                for (int i = g.Reports.Count - 1; i >= 0; i--) Body.Controls.Add(RepRow(g.Reports[i], i == g.Reports.Count - 1));
            }
            FootButton("关闭", delegate { Close(); });
        }

        private Panel HeadRow()
        {
            Panel row = new Panel();
            row.Width = ContentWidth;
            row.Height = 26;
            row.Margin = new Padding(0, 0, 0, 2);
            row.BackColor = Color.FromArgb(33, 41, 35);
            Put(row, "日期", 12, 5, 8.5f, Color.FromArgb(150, 162, 150), true);
            Put(row, "收入", 104, 5, 8.5f, Color.FromArgb(150, 162, 150), true);
            Put(row, "支出", 208, 5, 8.5f, Color.FromArgb(150, 162, 150), true);
            Put(row, "净利", 312, 5, 8.5f, Color.FromArgb(150, 162, 150), true);
            Put(row, "出栏 / 产仔", 410, 5, 8.5f, Color.FromArgb(150, 162, 150), true);
            Put(row, "存栏", 516, 5, 8.5f, Color.FromArgb(150, 162, 150), true);
            return row;
        }

        private Panel RepRow(DayReport r, bool newest)
        {
            Panel row = new Panel();
            row.Width = ContentWidth;
            row.Height = 28;
            row.Margin = new Padding(0, 0, 0, 2);
            row.BackColor = newest ? Color.FromArgb(31, 40, 34) : Color.FromArgb(24, 30, 26);
            Color dim = Color.FromArgb(196, 206, 194);

            Put(row, "第 " + r.Day + " 天", 12, 6, 9f, Color.FromArgb(226, 234, 222), true);
            PutRight(row, Cfg.Money(r.Income), 100, dim);
            PutRight(row, Cfg.Money(r.Expense), 204, dim);
            PutRight(row, Cfg.Money(r.Net), 308, r.Net >= 0 ? Color.FromArgb(111, 207, 123) : Color.FromArgb(232, 150, 120));
            PutRight(row, r.Sold + " / " + r.Born, 406, dim);
            PutRight(row, r.Pigs + " 头", 512, Color.FromArgb(126, 168, 224));
            return row;
        }

        private void PutRight(Control parent, string text, int x, Color color)
        {
            Label l = Put(parent, text, x, 6, 9f, color, false);
            l.AutoSize = false;
            l.Width = 96;
            l.Height = 18;
            l.TextAlign = ContentAlignment.MiddleRight;
        }
    }

    public class EpidemicDialog : DarkDialog
    {
        private Panel content;
        private Label hint;
        private int btnCount = 0;

        public EpidemicDialog(GameState g, Action after)
            : base(g, after, "防疫", 700, 660)
        {
            Body.Controls.Add(Line("防疫与处置", 13f, Color.FromArgb(232, 150, 120), true));
            Body.Controls.Add(Line("防疫是要花钱的：药、疫苗、隔离服、试剂都得买，但真出事时它们决定你倒几头。",
                8.8f, Color.FromArgb(160, 170, 160), false));

            hint = Line("", 9f, Color.FromArgb(150, 162, 150), false);
            Body.Controls.Add(hint);

            content = new Panel();
            content.Width = ContentWidth;
            content.Height = 10;
            content.BackColor = Color.FromArgb(20, 24, 21);
            Body.Controls.Add(content);

            FootButton("关闭", delegate { Close(); });
            Fill();
        }

        public int BtnCount { get { return btnCount; } }
        public string HintText { get { return hint == null ? "" : hint.Text; } }

        public void RefreshVisual() { Fill(); }

        private Panel Accent(int h, Color c)
        {
            Panel p = Card(h);
            p.Paint += delegate(object s, PaintEventArgs e)
            {
                using (SolidBrush b = new SolidBrush(c)) e.Graphics.FillRectangle(b, new Rectangle(0, 0, 4, p.Height));
            };
            return p;
        }

        private void Fill()
        {
            content.SuspendLayout();
            content.Controls.Clear();
            btnCount = 0;
            int y = 0;

            DiseaseType d = G.Disease;
            if (d != null)
            {
                Panel card = Accent(108, Color.FromArgb(232, 120, 105));
                card.Location = new Point(0, y);
                content.Controls.Add(card);
                Put(card, "正在进行：" + d.Name, 14, 10, 10.5f, Color.FromArgb(240, 140, 120), true);
                Put(card, "还要拖 " + G.DiseaseDaysLeft + " / " + G.DiseaseTotalDays + " 天 · 病死率 " + (d.KillRate * 100).ToString("0") + "% · 扩散 ×" + d.Spread.ToString("0.0"),
                    190, 12, 8.6f, Color.FromArgb(200, 170, 160), false);
                Put(card, d.Desc, 14, 34, 8.6f, Color.FromArgb(170, 178, 168), false);
                int sick = 0;
                for (int i = 0; i < G.Pigs.Count; i++) if (G.Pigs[i].Sick) sick++;
                Put(card, "栏里 " + G.Pigs.Count + " 头，其中 " + sick + " 头已经发病。上报：扑杀病猪并按比例处理同栏，补偿 " + Cfg.Money(d.PayPerPig) + "/头，声誉 -" + Cfg.ReportRepLoss.ToString("0"),
                    14, 56, 8.4f, Color.FromArgb(200, 178, 168), false);

                Button(card, "上报防疫部门", ContentWidth - 316, 70, 140, 30,
                    delegate
                    {
                        string err = G.ReportToAuthority();
                        if (err != null) { Warn(err); return; }
                        Changed(); Fill();
                    }, Color.FromArgb(40, 62, 48));
                btnCount++;
                Button(card, "自己处理", ContentWidth - 168, 70, 140, 30,
                    delegate
                    {
                        string err = G.HandleInHouse();
                        if (err != null) { Warn(err); return; }
                        Changed(); Fill();
                    }, Color.FromArgb(72, 52, 40));
                btnCount++;
                y += card.Height + 8;
            }
            else if (G.CoverupDaysLeft > 0)
            {
                Panel card = Accent(56, Color.FromArgb(240, 176, 96));
                card.Location = new Point(0, y);
                content.Controls.Add(card);
                Put(card, "瞒报观察期：还剩 " + G.CoverupDaysLeft + " 天", 14, 8, 10f, Color.FromArgb(240, 176, 96), true);
                Put(card, "这几天检疫人员随时可能上门，被查到就是罚款加声誉，猪照样得处理。", 14, 32, 8.6f, Color.FromArgb(170, 178, 168), false);
                y += card.Height + 8;
            }

            if (G.LockdownDaysLeft > 0)
            {
                Panel card = Accent(50, Color.FromArgb(126, 168, 224));
                card.Location = new Point(0, y);
                content.Controls.Add(card);
                Put(card, "封场中，还剩 " + G.LockdownDaysLeft + " 天", 14, 6, 9.5f, Color.FromArgb(126, 168, 224), true);
                Put(card, "外来车人一律不进，扩散降得很低，但收猪的也别来了。", 14, 28, 8.5f, Color.FromArgb(165, 175, 165), false);
                y += card.Height + 8;
            }

            Panel sup = Card(158);
            sup.Location = new Point(0, y);
            content.Controls.Add(sup);
            Put(sup, "防疫物资", 14, 8, 10f, Color.FromArgb(126, 168, 224), true);
            for (int i = 0; i < Cfg.Supplies.Length; i++)
            {
                SupplyType st = Cfg.Supplies[i];
                int x = 14 + (i % 2) * 300;
                int yy = 32 + (i / 2) * 38;
                double have = G.SupplyCount(st.Id);
                Color c = have <= 0 ? Color.FromArgb(200, 130, 115) : Color.FromArgb(205, 218, 205);
                Put(sup, st.Name + "  " + have.ToString("0.#") + " 份", x, yy + 4, 9f, c, false);
                Button(sup, "买 " + st.PackSize.ToString("0") + " 份", x + 118, yy, 148, 26,
                    delegate
                    {
                        string err = G.BuySupply(st.Id);
                        if (err != null) { Warn(err); return; }
                        Changed(); Fill();
                    }, Color.FromArgb(33, 41, 35));
                btnCount++;
            }
            Put(sup, "消毒药每次全场用 4 份 · 疫苗按头打 · 封场要 4 套隔离服 · 试剂用于抽检",
                14, 116, 8.2f, Color.FromArgb(140, 150, 140), false);
            y += sup.Height + 8;

            Panel fac = Card(96);
            fac.Location = new Point(0, y);
            content.Controls.Add(fac);
            Put(fac, "防控设施", 14, 8, 10f, Color.FromArgb(111, 207, 123), true);
            Put(fac, G.BioIsolate ? "✔ 隔离栏：病猪单独关，扩散 ×0.65" : "✘ 没有隔离栏：病猪和好猪挨着，会多传一轮",
                14, 32, 8.8f, G.BioIsolate ? Color.FromArgb(150, 205, 165) : Color.FromArgb(200, 150, 140), false);
            if (!G.BioIsolate)
            {
                Button(fac, "建隔离栏 " + Cfg.Money(Cfg.BioIsolatePrice), ContentWidth - 172, 28, 160, 28,
                    delegate
                    {
                        string err = G.BuyBioFacility(1);
                        if (err != null) { Warn(err); return; }
                        Changed(); Fill();
                    }, Color.FromArgb(33, 41, 35));
                btnCount++;
            }
            Put(fac, G.BioLockdown ? "✔ 封场围栏：可以随时封场，扩散 ×0.45" : "✘ 没有封场围栏：出事了想封也封不住",
                14, 60, 8.8f, G.BioLockdown ? Color.FromArgb(150, 205, 165) : Color.FromArgb(200, 150, 140), false);
            if (!G.BioLockdown)
            {
                Button(fac, "建封场围栏 " + Cfg.Money(Cfg.BioLockdownPrice), ContentWidth - 172, 56, 160, 28,
                    delegate
                    {
                        string err = G.BuyBioFacility(2);
                        if (err != null) { Warn(err); return; }
                        Changed(); Fill();
                    }, Color.FromArgb(33, 41, 35));
                btnCount++;
            }
            y += fac.Height + 8;

            Panel act = Card(60);
            act.Location = new Point(0, y);
            content.Controls.Add(act);
            Put(act, "日常防控", 14, 6, 9.5f, Color.FromArgb(232, 193, 78), true);
            Button(act, "全场消毒 4 份", 14, 28, 152, 26,
                delegate
                {
                    string err = G.DisinfectFarm();
                    if (err != null) { Warn(err); return; }
                    Changed(); Fill();
                }, Color.FromArgb(33, 41, 35));
            btnCount++;
            Button(act, "全场免疫 按头扣", 174, 28, 160, 26,
                delegate
                {
                    string err = G.VaccinateAll();
                    if (err != null) { Warn(err); return; }
                    Changed(); Fill();
                }, Color.FromArgb(33, 41, 35));
            btnCount++;
            Button(act, "封场 5 天", 342, 28, 120, 26,
                delegate
                {
                    string err = G.Lockdown();
                    if (err != null) { Warn(err); return; }
                    Changed(); Fill();
                }, Color.FromArgb(33, 41, 35));
            btnCount++;
            y += act.Height + 8;

            Panel st2 = Card(46);
            st2.Location = new Point(0, y);
            content.Controls.Add(st2);
            Put(st2, "累计：上报 " + G.ReportedCount + " 次 · 扑杀 " + G.CulledCount + " 头 · 被查处 " + G.CoverupCaught + " 次 · 补偿 " + Cfg.Money(G.TotalCullPay) + " · 罚款 " + Cfg.Money(G.TotalFine),
                14, 12, 8.6f, Color.FromArgb(160, 170, 160), false);
            y += st2.Height + 8;

            if (d != null) { hint.Text = "疫情还没结束，处置越快损失越小"; hint.ForeColor = Color.FromArgb(240, 150, 130); }
            else if (G.CoverupDaysLeft > 0) { hint.Text = "正压着，祈祷别被查到"; hint.ForeColor = Color.FromArgb(240, 176, 96); }
            else
            {
                int need = G.Pigs.Count > 0 ? (int)Math.Max(0, G.Pigs.Count - G.Vaccine) : 0;
                hint.Text = need > 0 ? "栏里还有 " + need + " 头没打疫苗" : "眼下猪场干净，物资备着防患于未然";
                hint.ForeColor = Color.FromArgb(150, 205, 170);
            }

            content.Height = y > 10 ? y : 10;
            content.ResumeLayout();
        }
    }
}

