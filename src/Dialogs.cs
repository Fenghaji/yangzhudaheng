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
            BackColor = Color.FromArgb(20, 24, 21);
            ForeColor = Color.FromArgb(223, 231, 219);
            Font = new Font("Microsoft YaHei UI", 9.5f);
            DoubleBuffered = true;

            Body = new FlowLayoutPanel();
            Body.Dock = DockStyle.Fill;
            Body.FlowDirection = FlowDirection.TopDown;
            Body.WrapContents = false;
            Body.AutoScroll = true;
            Body.Padding = new Padding(16, 12, 16, 8);
            Body.BackColor = Color.FromArgb(20, 24, 21);

            Foot = new FlowLayoutPanel();
            Foot.Dock = DockStyle.Bottom;
            Foot.Height = 56;
            Foot.FlowDirection = FlowDirection.RightToLeft;
            Foot.Padding = new Padding(16, 10, 16, 10);
            Foot.BackColor = Color.FromArgb(20, 24, 21);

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
            p.BackColor = Color.FromArgb(29, 36, 32);
            p.Margin = new Padding(0, 0, 0, 8);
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
            b.FlatAppearance.BorderColor = Color.FromArgb(58, 70, 60);
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 64, 54);
            b.BackColor = back;
            b.ForeColor = Color.FromArgb(230, 238, 226);
            b.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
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
            b.FlatAppearance.BorderColor = Color.FromArgb(58, 70, 60);
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 64, 54);
            b.BackColor = Color.FromArgb(33, 41, 35);
            b.ForeColor = Color.FromArgb(223, 231, 219);
            b.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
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

            for (int i = 0; i < Cfg.Breeds.Length; i++)
            {
                BreedInfo b = Cfg.Breeds[i];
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
            : base(g, after, "设施升级", 640, 500)
        {
            info = Line("", 9.5f, Color.FromArgb(242, 193, 78), true);
            Body.Controls.Add(info);

            string[] descs = new string[]
            {
                "自动投喂，猪不会再饿着（每级提高自动补料目标）",
                "自动清粪，缓解清洁度下滑",
                "提高治病的性价比，并降低发病率",
                "降低被偷猪的概率，满级可完全防住"
            };

            for (int k = 0; k < 4; k++)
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
            for (int k = 0; k < 4; k++)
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
            Add("11 疫情与防疫", "碰上疫情会连着 3~4 天扩散，越脏越容易传染。病猪掉膘、卖价砍半，拖久了会死。「全场防疫」按头打疫苗，30 天内不易染病。");
            Add("12 三段生长", "保育期长得慢、生长期最快、育肥后期越来越慢。120kg 的白猪约 20 天出栏；超重 15% 就不长肉，且每超 1kg 掉 1.2% 卖价。");
            Add("13 日报", "点表格上方的「日报」看每天的收入、支出、净利、出栏和产仔数，判断自己到底赚不赚。");
            Add("14 成就", "一共 15 个成就，达成时会飘字提示并记进日志。点表格上方的「成就」查看进度。");
            Add("15 提示音", "卖猪、升阶、解锁成就时会有一声系统提示音（成功高音、失败低音）。在「菜单」里可以开关。");
            Add("16 饲料原料", "猪料由玉米（能量）和豆粕（蛋白）配成，两种主料价格各自波动，行情卡第二行就是它们。玉米看收成、豆粕看进口，跌了就囤料。");
            Add("17 调整配方", "「购买饲料」里可以往配方里加麦麸、花生粕、鱼粉（最多两种）：麦麸便宜但长得慢，花生粕省豆粕钱，鱼粉贵却明显料肉比更好、长势更快。精料省料不省钱，粗料省钱不省时间。");
            Add("18 收猪上门", "每天都会有人上门收猪，点表格上方的「收猪」看报价：散户收得便宜但什么都收，猪贩子价高些要 2 头起，屠宰场出价最高但一次至少 3 头。报价只留 2~3 天，越临近到期越压价，早卖晚卖差得出来。体重不到品种目标 85% 会被压价，最多压 25%。");
            Add("19 合同猪", "声誉到 20 会有合同猪企业上门：价按当天行情打 97 折，但签单后行情再跌也照这个价收——等于上了保险。签完猪被锁住，养到达标才能交货；拖着不交货会毁约，掉 8 点声誉。");
            Add("20 求购仔猪", "小猪、种公猪、后备母猪也会有人上门求购，出价比当初买仔猪还高。想周转现金或者调整种群结构，可以拿它换钱，但卖掉的就再也养不大了。");
            Add("21 突发：封路与行情", "暴雪封路 2~4 天：没有车来收猪、不让买料，猪圈还会脏得更快。节日需求会把肉价顶上去，是该出手的时候；猪价暴跌会砍掉两成多，扛过去又是一轮。");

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
            : base(g, after, "猪只详情", 480, 400)
        {
            P = p;
            Body.Controls.Add(Line(p.Name + "（" + p.Breed + "，" + (p.Male ? "公" : "母") + "）", 13f, Color.FromArgb(232, 240, 228), true));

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
            body.Height = 96;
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
}

