using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PigTycoon
{
    public static class UiProbe
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool PrintWindow(IntPtr hwnd, IntPtr hdc, uint flags);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        struct RECT { public int Left, Top, Right, Bottom; }

        static Bitmap CaptureControl(Control c)
        {
            Bitmap bmp = new Bitmap(c.Width, c.Height);
            using (Graphics gfx = Graphics.FromImage(bmp))
            {
                IntPtr hdc = gfx.GetHdc();
                IntPtr hwnd = IntPtr.Zero;
                hwnd = c.Handle;
                PrintWindow(hwnd, hdc, 2); // PW_RENDERFULLCONTENT
                gfx.ReleaseHdc(hdc);
            }
            return bmp;
        }

        static StringBuilder sb = new StringBuilder();
        static int pass = 0;
        static int fail = 0;

        static void Check(string name, bool ok, string detail)
        {
            if (ok) { pass++; sb.AppendLine("  PASS  " + name + (detail == null ? "" : "  [" + detail + "]")); }
            else { fail++; sb.AppendLine("  FAIL  " + name + (detail == null ? "" : "  [" + detail + "]")); }
        }

        static Control Find(Control root, string typeName)
        {
            if (root.GetType().Name == typeName) return root;
            for (int i = 0; i < root.Controls.Count; i++)
            {
                Control c = Find(root.Controls[i], typeName);
                if (c != null) return c;
            }
            return null;
        }

        static List<T> All<T>(Control root) where T : Control
        {
            List<T> list = new List<T>();
            Collect(root, list);
            return list;
        }

        static void Collect<T>(Control root, List<T> list) where T : Control
        {
            T t = root as T;
            if (t != null) list.Add(t);
            for (int i = 0; i < root.Controls.Count; i++) Collect(root.Controls[i], list);
        }

        public static int Run(string outFile)
        {
            sb.AppendLine("养猪大亨 界面自检");
            sb.AppendLine("时间 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("存档路径 " + SaveSystem.SavePath());
            sb.AppendLine();

            // 清掉旧档，保证从零开局（否则会自动读档，断言全部失真）
            SaveSystem.CurrentSlot = 1;
            try { System.IO.File.Delete(SaveSystem.SavePath()); } catch { }
            try { System.IO.File.Delete(SaveSystem.SavePath() + ".bak"); } catch { }

            MainForm f = new MainForm();
            f.CreateControl();
            f.Show();
            Application.DoEvents();
            System.Threading.Thread.Sleep(600);
            Application.DoEvents();

            sb.AppendLine("== 主窗口 ==");
            Check("窗口已创建", f.IsHandleCreated, null);
            Check("标题正确", f.Text.Contains("养猪大亨"), f.Text);
            Check("最小尺寸合理", f.MinimumSize.Width >= 1000, f.MinimumSize.ToString());

            DataGridView grid = Find(f, "DataGridView") as DataGridView;
            Check("猪只表格存在", grid != null, null);
            if (grid != null)
            {
                Check("表格有 6 列", grid.Columns.Count == 6, grid.Columns.Count.ToString());
                Check("表格整行选中", grid.SelectionMode == DataGridViewSelectionMode.FullRowSelect, grid.SelectionMode.ToString());
                Check("表头是中文", grid.Columns[0].HeaderText == "名字", grid.Columns[0].HeaderText);
            }

            LogPanel log = Find(f, "LogPanel") as LogPanel;
            Check("日志框存在", log != null, null);
            Check("日志非空", log != null && log.Count > 0, log == null ? "null" : log.Count + " 条");
            if (log != null)
            {
                Check("日志有内容", log.Count >= 1, log.Count + " 条");
                Check("日志首行含欢迎语", log.AllText().Contains("生态猪场"), null);
                Check("日志字号可读", log.Font.Size >= 8.5f, log.Font.Name + " " + log.Font.Size);
            }

            List<Button> buttons = All<Button>(f);
            Check("按钮数量充足", buttons.Count >= 15, buttons.Count + " 个");

            List<string> texts = new List<string>();
            for (int i = 0; i < buttons.Count; i++) texts.Add(buttons[i].Text);
            string joined = string.Join(" | ", texts.ToArray());
            Check("有买仔猪按钮", joined.Contains("买仔猪"), null);
            Check("有投喂按钮", joined.Contains("投喂"), null);
            Check("有出栏按钮", joined.Contains("出栏"), null);
            Check("有存档按钮", joined.Contains("存档"), null);
            Check("有暂停按钮", joined.Contains("暂停"), null);
            Check("有扩建按钮", joined.Contains("扩建"), null);
            Check("有设施按钮", joined.Contains("设施"), null);
            Check("有农场阶段按钮", joined.Contains("农场阶段"), null);

            List<Label> labels = All<Label>(f);
            string labelText = "";
            for (int i = 0; i < labels.Count; i++) labelText += labels[i].Text + "|";
            Check("显示天数", labelText.Contains("第"), null);
            Check("显示现金", labelText.Contains("¥"), null);
            Check("显示当前阶段", labelText.Contains("散户"), null);
            Check("显示升阶目标", labelText.Contains("升「合作社」"), null);

            sb.AppendLine();
            sb.AppendLine("== 视觉样式 ==");
            Check("存栏摘要存在", labelText.Contains("共 ") && labelText.Contains("存栏总重"), null);
            Check("有存栏明细标题", labelText.Contains("存栏明细"), null);
            List<ActionButton> acts = All<ActionButton>(f);
            Check("操作按钮为自绘 ActionButton", acts.Count >= 11, acts.Count + " 个");
            int accented = 0;
            for (int i = 0; i < acts.Count; i++) if (acts[i].AccentColor != Color.Empty) accented++;
            Check("操作按钮均带强调色", accented == acts.Count && accented > 0, accented + "/" + acts.Count);
            List<StatCard> cards = All<StatCard>(f);
            Check("状态卡为 StatCard", cards.Count >= 6, cards.Count + " 张");
            int cardAccent = 0;
            for (int i = 0; i < cards.Count; i++) if (cards[i].AccentColor != Color.Empty) cardAccent++;
            Check("状态卡均带强调色", cardAccent == cards.Count && cardAccent > 0, cardAccent + "/" + cards.Count);

            List<ActionButton> chips = new List<ActionButton>();
            for (int i = 0; i < acts.Count; i++) if ("nav".Equals(acts[i].Tag as string)) chips.Add(acts[i]);
            Check("左侧导航有十五个入口按钮", chips.Count == 15, chips.Count + " 个");
            string chipText = "";
            for (int i = 0; i < chips.Count; i++) chipText += chips[i].Text + " ";
            Check("入口按钮含防疫/收猪/配种/日报/成就/生意/事件卡/选址/环保/金融/雇工/加工/系谱/对手/关系", chipText.Contains("防疫") && chipText.Contains("收猪") && chipText.Contains("配种") && chipText.Contains("日报") && chipText.Contains("成就") && chipText.Contains("生意") && chipText.Contains("事件卡") && chipText.Contains("选址") && chipText.Contains("环保") && chipText.Contains("金融") && chipText.Contains("雇工") && chipText.Contains("加工") && chipText.Contains("系谱") && chipText.Contains("对手") && chipText.Contains("关系"), chipText.Trim());

            List<SparkPanel> sparks = All<SparkPanel>(f);
            Check("行情卡带走势图", sparks.Count >= 1, sparks.Count + " 个");
            SparkPanel trendChart = null;
            for (int i = 0; i < sparks.Count; i++) if (sparks[i].Name == "trendChart") trendChart = sparks[i];
            Check("中央猪价走势面积图存在", trendChart != null, null);
            List<KpiCard> kpis = All<KpiCard>(f);
            Check("顶部KPI五张大卡", kpis.Count == 5, kpis.Count + " 张");
            int kpiSpark = 0;
            for (int i = 0; i < kpis.Count; i++) if (kpis[i].Spark != null) kpiSpark++;
            Check("KPI卡均带迷你走势", kpiSpark == kpis.Count && kpiSpark > 0, kpiSpark + "/" + kpis.Count);
            Check("导航含五个分组标题", labelText.Contains("养殖") && labelText.Contains("经营") && labelText.Contains("育种") && labelText.Contains("社交") && labelText.Contains("报表"), null);
            int kpiIcon = 0;
            for (int i = 0; i < kpis.Count; i++) if (kpis[i].Icon != IconKind.None) kpiIcon++;
            Check("KPI卡均带图案图标", kpiIcon == kpis.Count && kpiIcon > 0, kpiIcon + "/" + kpis.Count);
            int navIcon = 0;
            for (int i = 0; i < chips.Count; i++) if (chips[i].Icon != IconKind.None) navIcon++;
            Check("导航入口均带图标", navIcon == chips.Count && navIcon > 0, navIcon + "/" + chips.Count);
            int actIcon = 0;
            for (int i = 0; i < acts.Count; i++) if (!string.IsNullOrEmpty(acts[i].Description) && acts[i].Icon != IconKind.None) actIcon++;
            Check("日常操作均带图标", actIcon == 11, actIcon + " 个");
            Check("卡通位图图标已嵌入exe", IconBitmap.ResourceCount >= 35, IconBitmap.ResourceCount + " 个");

            int describedActions = 0;
            int lastActionBottom = 0;
            Control actionHost = null;
            bool chipRail = chips.Count == 15;
            for (int i = 0; i < acts.Count; i++)
            {
                if (!string.IsNullOrEmpty(acts[i].Description))
                {
                    describedActions++;
                    actionHost = acts[i].Parent;
                    lastActionBottom = Math.Max(lastActionBottom, acts[i].Bottom);
                }
            }
            for (int i = 0; i < chips.Count; i++)
            {
                FlowLayoutPanel rail = chips[i].Parent as FlowLayoutPanel;
                if (rail == null || rail.FlowDirection != FlowDirection.TopDown) chipRail = false;
            }
            Check("高级入口为左侧垂直分组导航", chipRail, null);
            Check("右侧保留十一个高频操作", describedActions == 11, describedActions + " 个");
            Check("默认窗口展示全部日常操作", actionHost != null && lastActionBottom <= actionHost.ClientSize.Height,
                actionHost == null ? "无容器" : lastActionBottom + "/" + actionHost.ClientSize.Height);
            Check("表格数据行高度适合读数", grid != null && grid.RowTemplate.Height >= 36,
                grid == null ? "null" : grid.RowTemplate.Height + "px");

            Button pauseButton = null, saveButton = null, firstSpeed = null;
            Label clockLabel = null;
            for (int i = 0; i < buttons.Count; i++)
            {
                if (buttons[i].Text == "暂停") pauseButton = buttons[i];
                if (buttons[i].Text == "存档") saveButton = buttons[i];
                if (buttons[i].Text == "1×") firstSpeed = buttons[i];
            }
            for (int i = 0; i < labels.Count; i++) if (labels[i].Text.StartsWith("第") && labels[i].Text.Contains("天")) { clockLabel = labels[i]; break; }
            Size normalSize = f.Size;
            f.Size = f.MinimumSize;
            Application.DoEvents();
            Check("最小窗口下倍速与存档不重叠", pauseButton != null && saveButton != null && pauseButton.Right + 8 <= saveButton.Left,
                pauseButton == null || saveButton == null ? "缺按钮" : pauseButton.Right + "/" + saveButton.Left);
            Check("最小窗口下时钟与倍速不重叠", clockLabel != null && firstSpeed != null && clockLabel.Right + 8 <= firstSpeed.Left,
                clockLabel == null || firstSpeed == null ? "缺控件" : clockLabel.Right + "/" + firstSpeed.Left);
            bool chipsFit = true;
            FlowLayoutPanel rail0 = chips.Count > 0 ? chips[0].Parent as FlowLayoutPanel : null;
            FlowLayoutPanel leftFlow = rail0 == null ? null : rail0.Parent as FlowLayoutPanel;
            for (int i = 0; i < chips.Count; i++)
                if (chips[i].Left < 0 || chips[i].Right > chips[i].Parent.ClientSize.Width) chipsFit = false;
            Check("最小窗口下导航横向不越界且外层可滚动", chipsFit && leftFlow != null && leftFlow.AutoScroll, null);
            f.Size = normalSize;
            Application.DoEvents();


            sb.AppendLine();
            sb.AppendLine("== 模拟操作 ==");
            GameState g = GetGame(f);
            // 探针自己驱动游戏，随机出卡会把时间按停、把断言搅乱：后面单独挂卡验证
            if (g != null) g.CardChance = 0;
            Check("初始游戏状态存在", g != null, null);
            if (g != null)
            {
                Check("初始无猪", g.Pigs.Count == 0, g.Pigs.Count.ToString());

                string e = g.BuyPig("土猪");
                Check("通过状态买猪成功", e == null, e ?? "ok");
                Application.DoEvents();
                System.Threading.Thread.Sleep(300);
                Application.DoEvents();
                if (log != null) Check("买猪后日志增加", log.Count >= 2, log.Count + " 条");
                if (grid != null)
                {
                    Check("买猪后表格出现行", grid.Rows.Count >= 1, grid.Rows.Count + " 行");
                    if (grid.Rows.Count > 0)
                        Check("表格行显示品种", grid.Rows[0].Cells[1].Value != null && grid.Rows[0].Cells[1].Value.ToString() == "土猪",
                            grid.Rows[0].Cells[1].Value == null ? "null" : grid.Rows[0].Cells[1].Value.ToString());
                    // 猪的表情要真落到表格里：状态列以这头猪的 Emoji 开头
                    int emojiRows = 0;
                    string emojiSample = "";
                    for (int i = 0; i < grid.Rows.Count; i++)
                    {
                        object v = grid.Rows[i].Cells[5].Value;
                        string s5 = v == null ? "" : v.ToString();
                        Pig rp = grid.Rows[i].Tag as Pig;
                        if (rp != null && s5.StartsWith(rp.Emoji)) emojiRows++;
                        if (emojiSample.Length == 0) emojiSample = s5;
                    }
                    Check("表格状态列带猪的表情", emojiRows == grid.Rows.Count && emojiRows > 0,
                        emojiRows + "/" + grid.Rows.Count + " 行，例：" + emojiSample);
                }
            }

            sb.AppendLine();
            sb.AppendLine("== 表格自愈 ==");
            if (grid != null)
            {
                grid.Columns.Clear();
                Check("人为清空列后列数为 0", grid.Columns.Count == 0, grid.Columns.Count.ToString());
                try
                {
                    System.Reflection.MethodInfo ra = typeof(MainForm).GetMethod("RefreshAll",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    ra.Invoke(f, null);
                    Application.DoEvents();
                    Check("刷新后列自动补回 6 列", grid.Columns.Count == 6, grid.Columns.Count.ToString());
                    Check("刷新后表格仍有行", grid.Rows.Count >= 1, grid.Rows.Count + " 行");
                }
                catch (Exception ex)
                {
                    Exception inner = ex is System.Reflection.TargetInvocationException ? ex.InnerException : ex;
                    Check("缺列时刷新不抛异常", false, inner == null ? ex.Message : inner.Message);
                }
            }

            sb.AppendLine();
            sb.AppendLine("== 对话框 ==");
            try
            {
                g.Money = 99999;
                BuyDialog bd = new BuyDialog(g, null);
                bd.CreateControl(); bd.Show(); Application.DoEvents();
                Check("买猪对话框打开", bd.IsHandleCreated, null);
                List<Button> db = All<Button>(bd);
                Check("对话框有品种按钮", db.Count >= 5, db.Count + " 个");
                bd.Close();

                FeedDialog fd = new FeedDialog(g, null);
                fd.CreateControl(); fd.Show(); Application.DoEvents();
                Check("饲料对话框打开", fd.IsHandleCreated, null);
                fd.Close();

                FacilityDialog facd = new FacilityDialog(g, null);
                facd.CreateControl(); facd.Show(); Application.DoEvents();
                Check("设施对话框打开", facd.IsHandleCreated, null);
                Check("设施对话框有 4 项", All<Button>(facd).Count >= 5, null);
                facd.Close();

                ReportDialog rd = new ReportDialog(g, null);
                rd.CreateControl(); rd.Show(); Application.DoEvents();
                Check("报表对话框打开", rd.IsHandleCreated, null);
                rd.Close();

                HelpDialog hd = new HelpDialog(g, null);
                hd.CreateControl(); hd.Show(); Application.DoEvents();
                Check("帮助对话框打开", hd.IsHandleCreated, null);
                string hdir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "shots");
                if (!System.IO.Directory.Exists(hdir)) System.IO.Directory.CreateDirectory(hdir);
                Bitmap hbm = new Bitmap(hd.Width, hd.Height);
                hd.DrawToBitmap(hbm, new Rectangle(0, 0, hd.Width, hd.Height));
                string hshot = System.IO.Path.Combine(hdir, "help.png");
                hbm.Save(hshot, System.Drawing.Imaging.ImageFormat.Png);
                hbm.Dispose();
                Check("帮助对话框可渲染", new System.IO.FileInfo(hshot).Length > 10000, hshot);
                hd.Close();

                g.BuyPig("白猪");
                PigDialog pd = new PigDialog(g, g.Pigs[0], null);
                pd.CreateControl(); pd.Show(); Application.DoEvents();
                Check("猪只详情打开", pd.IsHandleCreated, null);
                pd.Close();

                StageDialog sd = new StageDialog(g, null);
                sd.CreateControl(); sd.Show(); Application.DoEvents();
                Check("阶段对话框打开", sd.IsHandleCreated, null);
                List<Button> sb2 = All<Button>(sd);
                Check("阶段对话框有升阶按钮", sb2.Count >= 2, sb2.Count + " 个");
                bool hasUp = false;
                for (int i = 0; i < sb2.Count; i++) if (sb2[i].Text.Contains("申请升")) hasUp = true;
                Check("升阶按钮文案正确", hasUp, null);
                List<Label> sl = All<Label>(sd);
                string stageText = "";
                for (int i = 0; i < sl.Count; i++) stageText += sl[i].Text + "|";
                Check("阶段卡列出三档", stageText.Contains("散户") && stageText.Contains("合作社") && stageText.Contains("规模化猪场"), null);
                Check("阶段卡标注当前阶段", stageText.Contains("当前阶段"), null);
                string sdir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "shots");
                if (!System.IO.Directory.Exists(sdir)) System.IO.Directory.CreateDirectory(sdir);
                Bitmap sbm = new Bitmap(sd.Width, sd.Height);
                sd.DrawToBitmap(sbm, new Rectangle(0, 0, sd.Width, sd.Height));
                string sshot = System.IO.Path.Combine(sdir, "stage.png");
                sbm.Save(sshot, System.Drawing.Imaging.ImageFormat.Png);
                sbm.Dispose();
                Check("阶段对话框可渲染", new System.IO.FileInfo(sshot).Length > 10000, sshot);
                sd.Close();

                g.Money = 100000;
                if (g.Pigs.Count < 2) g.BuyPig("白猪");
                if (g.Pigs.Count >= 2)
                {
                    g.Pigs[0].Male = true; g.Pigs[0].AgeDays = 6; g.Pigs[0].Health = 90;
                    g.Pigs[1].Male = false; g.Pigs[1].AgeDays = 6; g.Pigs[1].Health = 90;
                }
                BreedDialog brd = new BreedDialog(g, null);
                brd.CreateControl(); brd.Show(); Application.DoEvents();
                Check("配种对话框打开", brd.IsHandleCreated, null);
                List<ComboBox> cbs = All<ComboBox>(brd);
                Check("配种有两组下拉", cbs.Count == 2, cbs.Count + " 个");
                string bshot = Shot(brd, "breed.png");
                Check("配种对话框可渲染", new System.IO.FileInfo(bshot).Length > 8000, bshot);
                brd.Close();

                AchievementDialog ad = new AchievementDialog(g, null);
                ad.CreateControl(); ad.Show(); Application.DoEvents();
                Check("成就对话框打开", ad.IsHandleCreated, null);
                List<Label> al = All<Label>(ad);
                string achText = "";
                for (int i = 0; i < al.Count; i++) achText += al[i].Text + "|";
                Check("成就列出全部条目", CountOf(achText) == Cfg.Achievements.Length, CountOf(achText) + "/" + Cfg.Achievements.Length);
                string ashot = Shot(ad, "achieve.png");
                Check("成就对话框可渲染", new System.IO.FileInfo(ashot).Length > 8000, ashot);
                ad.Close();

                g.Advance(1440, true);
                DailyReportDialog dd = new DailyReportDialog(g, null);
                dd.CreateControl(); dd.Show(); Application.DoEvents();
                Check("日报对话框打开", dd.IsHandleCreated, null);
                List<Label> dl = All<Label>(dd);
                string dayText = "";
                for (int i = 0; i < dl.Count; i++) dayText += dl[i].Text + "|";
                Check("日报显示收支列", dayText.Contains("收入") && dayText.Contains("支出") && dayText.Contains("净利"), null);
                string dshot = Shot(dd, "daily.png");
                Check("日报对话框可渲染", new System.IO.FileInfo(dshot).Length > 8000, dshot);
                dd.Close();

                // 收猪对话框：造一头能卖的猪 + 一份报价，确认卡片真的画出来了
                g.Reputation = 60;
                g.Money = 200000;
                g.StormDaysLeft = 0;
                g.PurchaseTypeId = "";
                string be = g.BuyPig("白猪");
                Check("收猪用例备好一头猪", be == null && g.Pigs.Count > 0, be ?? "ok");
                if (g.Pigs.Count > 0)
                {
                    g.Pigs[0].Weight = g.Pigs[0].Info.TargetWeight * 0.95;
                    g.Pigs[0].AgeDays = 40;
                }
                g.Offers.Clear();
                Offer probeOffer = new Offer(Cfg.GetOfferType("jobber"));
                probeOffer.DaysLeft = 2;
                probeOffer.MaxDays = 2;
                probeOffer.MinCount = 1;
                g.Offers.Add(probeOffer);

                OfferDialog og = new OfferDialog(g, null);
                og.CreateControl(); og.Show(); Application.DoEvents();
                Check("收猪对话框打开", og.IsHandleCreated, null);
                og.RefreshVisual();
                Application.DoEvents();
                Check("收猪对话框列出报价卡", og.CardCount >= 1, og.CardCount + " 张");
                List<Label> ol = All<Label>(og);
                string offerText = "";
                for (int i = 0; i < ol.Count; i++) offerText += ol[i].Text + "|";
                Check("报价卡显示买家与单价", offerText.Contains("猪贩子") && offerText.Contains("/kg"), null);
                Check("报价卡显示剩余天数", offerText.Contains("剩 "), null);
                string oshot = Shot(og, "offers.png");
                Check("收猪对话框可渲染", new System.IO.FileInfo(oshot).Length > 8000, oshot);
                og.Close();
                g.Offers.Clear();

                // 生意对话框：代养 / 屠宰 / 冷链三块都要画出来
                BusinessDialog biz = new BusinessDialog(g, null);
                biz.CreateControl(); biz.Show(); Application.DoEvents();
                Check("生意对话框打开", biz.IsHandleCreated, null);
                Check("生意对话框列出三张卡", biz.CardCount == 3, biz.CardCount + " 张");
                List<Label> bl = All<Label>(biz);
                string bizText = "";
                for (int i = 0; i < bl.Count; i++) bizText += bl[i].Text + "|";
                Check("生意显示代养/屠宰/冷链", bizText.Contains("集团代养") && bizText.Contains("屠宰场") && bizText.Contains("冷链仓"), null);
                string bshot2 = Shot(biz, "business.png");
                Check("生意对话框可渲染", new System.IO.FileInfo(bshot2).Length > 8000, bshot2);
                List<Button> bb = All<Button>(biz);
                string btnText = "";
                for (int i = 0; i < bb.Count; i++) btnText += bb[i].Text + "|";
                Check("生意对话框有三个操作按钮", bb.Count >= 4 && btnText.Contains("代养") && btnText.Contains("屠宰场") && btnText.Contains("扩建"), btnText.Trim());
                biz.Close();

                // ---- 有人递了张纸：事件卡必须真的弹出选项，并且点一下就落地 ----
                GameState cg = new GameState();
                cg.Money = 50000;
                cg.ChooseCard("netmon");
                Check("事件卡能挂到手上", cg.PendingCard != null, cg.PendingCard == null ? "无" : cg.PendingCard.Title);
                EventCardDialog cd = new EventCardDialog(cg, null);
                cd.CreateControl(); cd.Show(); Application.DoEvents();
                Check("事件卡对话框打开", cd.IsHandleCreated, null);
                Check("事件卡列出选项", cd.ChoiceCount >= 2, cd.ChoiceCount + " 个");
                List<Button> cb = All<Button>(cd);
                string cardBtn = "";
                for (int i = 0; i < cb.Count; i++) cardBtn += cb[i].Text + "|";
                Check("事件卡按钮带金额", cardBtn.Contains("¥"), cardBtn.Replace("\r\n", " ").Trim());
                string cshot = Shot(cd, "eventcard.png");
                Check("事件卡对话框可渲染", new System.IO.FileInfo(cshot).Length > 8000, cshot);
                cd.Close();
                cg.ResolveCard(0);
                Check("点完卡就落地", cg.PendingCard == null, cg.PendingCard == null ? "ok" : cg.PendingCard.Id);

                // ---- 选址与环保：换一块地、建一套处理设施，两个对话框都得能开、能点 ----
                GameState fg = new GameState();
                fg.Money = 300000;
                FarmDialog farmDlg = new FarmDialog(fg, null);
                farmDlg.CreateControl(); farmDlg.Show(); Application.DoEvents();
                Check("选址对话框打开", farmDlg.IsHandleCreated, null);
                Check("选址对话框列出三块地", farmDlg.FarmCount == 3, farmDlg.FarmCount + " 块");
                List<Label> fl = All<Label>(farmDlg);
                string farmText = "";
                for (int i = 0; i < fl.Count; i++) farmText += fl[i].Text + "|";
                Check("地块卡写着三条乘数", farmText.Contains("饲料 ×") && farmText.Contains("长势 ×") && farmText.Contains("售价 ×"), null);
                string fshot = Shot(farmDlg, "farm.png");
                Check("选址对话框可渲染", new System.IO.FileInfo(fshot).Length > 8000, fshot);
                farmDlg.Close();

                ManureDialog md = new ManureDialog(fg, null);
                md.CreateControl(); md.Show(); Application.DoEvents();
                Check("环保对话框打开", md.IsHandleCreated, null);
                Check("环保对话框列出四级设施", md.BuildCount == 4, md.BuildCount + " 级");
                List<Label> ml = All<Label>(md);
                string manureText = "";
                for (int i = 0; i < ml.Count; i++) manureText += ml[i].Text + "|";
                Check("环保对话框写着粪污与抽检", manureText.Contains("粪污") && manureText.Contains("抽检"), null);
                string mshot = Shot(md, "manure.png");
                Check("环保对话框可渲染", new System.IO.FileInfo(mshot).Length > 8000, mshot);
                md.Close();

                // ---- 金融：贷款 / 期货 / 保险三张卡 ----
                FinanceDialog fnd = new FinanceDialog(fg, null);
                fnd.CreateControl(); fnd.Show(); Application.DoEvents();
                Check("金融对话框打开", fnd.IsHandleCreated, null);
                List<Label> fnl = All<Label>(fnd);
                string finText = "";
                for (int i = 0; i < fnl.Count; i++) finText += fnl[i].Text + "|";
                Check("金融对话框列出贷款/期货/保险", finText.Contains("银行助农贷款") && finText.Contains("生猪期货") && finText.Contains("政策性育肥猪保险"), null);
                List<Button> fnb = All<Button>(fnd);
                Check("金融对话框有借款/开仓/投保按钮", fnb.Count >= 8, fnb.Count + " 个");
                string fnshot = Shot(fnd, "finance.png");
                Check("金融对话框可渲染", new System.IO.FileInfo(fnshot).Length > 8000, fnshot);
                fnd.Close();

                // ---- 雇工：三个工种卡 + 雇佣按钮 ----
                StaffDialog stf = new StaffDialog(fg, null);
                stf.CreateControl(); stf.Show(); Application.DoEvents();
                Check("雇工对话框打开", stf.IsHandleCreated, null);
                List<Label> sdl = All<Label>(stf);
                string staffText = "";
                for (int i = 0; i < sdl.Count; i++) staffText += sdl[i].Text + "|";
                Check("雇工对话框列出三个工种", staffText.Contains("饲养员") && staffText.Contains("兽医") && staffText.Contains("场长"), null);
                List<Button> sdb = All<Button>(stf);
                Check("雇工对话框有九个雇佣按钮", sdb.Count >= 10, sdb.Count + " 个");
                string sdshot = Shot(stf, "staff.png");
                Check("雇工对话框可渲染", new System.IO.FileInfo(sdshot).Length > 8000, sdshot);
                stf.Close();

                // ---- 深加工：车间 + 三产品 + 循环 ----
                ProcessDialog prc = new ProcessDialog(fg, null);
                prc.CreateControl(); prc.Show(); Application.DoEvents();
                Check("加工对话框打开", prc.IsHandleCreated, null);
                List<Label> pdl = All<Label>(prc);
                string procText = "";
                for (int i = 0; i < pdl.Count; i++) procText += pdl[i].Text + "|";
                Check("加工对话框列出三种产品", procText.Contains("腊肉") && procText.Contains("香肠") && procText.Contains("品牌冷鲜肉"), null);
                Check("加工对话框含循环收入", procText.Contains("有机肥") && procText.Contains("沼气"), null);
                string pdshot = Shot(prc, "process.png");
                Check("加工对话框可渲染", new System.IO.FileInfo(pdshot).Length > 8000, pdshot);
                prc.Close();

                // ---- 系谱：血脉树 + 品系 ----
                PedigreeDialog ped = new PedigreeDialog(fg, null);
                ped.CreateControl(); ped.Show(); Application.DoEvents();
                Check("系谱对话框打开", ped.IsHandleCreated, null);
                List<Label> pel = All<Label>(ped);
                string pedText = "";
                for (int i = 0; i < pel.Count; i++) pedText += pel[i].Text + "|";
                Check("系谱对话框含三代系谱与品系", pedText.Contains("三代系谱") && pedText.Contains("品系育成"), null);
                string peshot = Shot(ped, "pedigree.png");
                Check("系谱对话框可渲染", new System.IO.FileInfo(peshot).Length > 8000, peshot);
                ped.Close();

                // ---- 对手 · 年报 ----
                RivalDialog rvd = new RivalDialog(fg, null);
                rvd.CreateControl(); rvd.Show(); Application.DoEvents();
                Check("对手对话框打开", rvd.IsHandleCreated, null);
                List<Label> rvl = All<Label>(rvd);
                string rvText = "";
                for (int i = 0; i < rvl.Count; i++) rvText += rvl[i].Text + "|";
                Check("对手对话框含三家与年报大赛", rvText.Contains("东坡猪场") && rvText.Contains("历年年报") && rvText.Contains("猪王大赛"), null);
                string rvshot = Shot(rvd, "rival.png");
                Check("对手对话框可渲染", new System.IO.FileInfo(rvshot).Length > 8000, rvshot);
                rvd.Close();

                // ---- 关系网 · 剧情 ----
                RelationDialog rld = new RelationDialog(fg, null);
                rld.CreateControl(); rld.Show(); Application.DoEvents();
                Check("关系对话框打开", rld.IsHandleCreated, null);
                List<Label> rll = All<Label>(rld);
                string rlText = "";
                for (int i = 0; i < rll.Count; i++) rlText += rll[i].Text + "|";
                Check("关系对话框含四人与剧情链", rlText.Contains("猪贩子老周") && rlText.Contains("村支书") && rlText.Contains("剧情链"), null);
                string rlshot = Shot(rld, "relation.png");
                Check("关系对话框可渲染", new System.IO.FileInfo(rlshot).Length > 8000, rlshot);
                rld.Close();

                // ---- 防疫中心 ----
                g.Money = 200000;
                g.Disinfect = 0; g.Vaccine = 0; g.Suit = 0; g.TestKit = 0;
                g.BioIsolate = false; g.BioLockdown = false;
                EpidemicDialog ed = new EpidemicDialog(g, null);
                ed.CreateControl(); ed.Show(); Application.DoEvents();
                Check("防疫对话框打开", ed.IsHandleCreated, null);
                ed.RefreshVisual();
                Application.DoEvents();
                Check("防疫对话框有操作按钮", ed.BtnCount >= 8, ed.BtnCount + " 个");
                List<Label> el = All<Label>(ed);
                string epiText = "";
                for (int i = 0; i < el.Count; i++) epiText += el[i].Text + "|";
                Check("防疫对话框列出四种物资", epiText.Contains("消毒药") && epiText.Contains("疫苗") && epiText.Contains("隔离服") && epiText.Contains("检测试剂"), null);
                Check("防疫对话框列出防控设施", epiText.Contains("隔离栏") && epiText.Contains("封场围栏"), null);
                string eshot = Shot(ed, "epidemic.png");
                Check("防疫对话框可渲染", new System.IO.FileInfo(eshot).Length > 8000, eshot);

                // 买物资 → 库存增加
                string bw = g.BuySupply("disinfect");
                Check("买消毒药成功", bw == null && g.Disinfect > 0, bw == null ? g.Disinfect.ToString("0") : bw);
                string bv = g.BuySupply("vaccine");
                Check("买疫苗成功", bv == null && g.Vaccine > 0, bv == null ? g.Vaccine.ToString("0") : bv);
                ed.RefreshVisual();
                Application.DoEvents();

                // 疫情爆发 → 上报 → 声誉下降且疫情结束
                g.StartEpidemic("探针");
                Check("疫情爆发后有病种", g.Disease != null, g.Disease == null ? "无" : g.Disease.Name);
                double repBefore = g.Reputation;
                int pigsBefore = g.Pigs.Count;
                string rp = g.ReportToAuthority();
                Check("上报防疫部门成功", rp == null, rp);
                Check("上报后疫情结束", !g.HasDisease, g.DiseaseId);
                Check("上报后声誉下降", g.Reputation < repBefore, repBefore.ToString("0") + "→" + g.Reputation.ToString("0"));
                Check("上报后存栏减少", g.Pigs.Count <= pigsBefore, pigsBefore + "→" + g.Pigs.Count);

                ed.RefreshVisual();
                Application.DoEvents();
                string eshot2 = Shot(ed, "epidemic2.png");
                Check("防疫对话框处置后可重绘", new System.IO.FileInfo(eshot2).Length > 8000, eshot2);
                ed.Close();
            }
            catch (Exception ex)
            {
                Check("对话框全部可打开", false, ex.Message);
            }

            sb.AppendLine();
            sb.AppendLine("== 饲料配方 ==");
            try
            {
                g.Reputation = 60;
                g.Money = 200000;
                FeedDialog fd = new FeedDialog(g, null);
                fd.CreateControl(); fd.Show(); Application.DoEvents();
                List<Label> fl = All<Label>(fd);
                string ft = "";
                for (int i = 0; i < fl.Count; i++) ft += fl[i].Text + "|";
                Check("配方行显示玉米与豆粕", ft.Contains("玉米") && ft.Contains("豆粕"), null);
                Check("配方行显示辅料", ft.Contains("麦麸") && ft.Contains("花生粕") && ft.Contains("鱼粉"), null);
                Check("配方显示料肉比与长势", ft.Contains("料肉比") && ft.Contains("长势"), null);
                Check("默认配方为玉米六成", g.CornW > 0.59 && g.CornW < 0.61 && !g.UseBran, g.CornW.ToString("0.00"));
                g.SetRecipe(false, false, true);
                Check("加鱼粉后料肉比改善", g.RecipeFcr < 0.95 && g.RecipeGrowth > 1.10,
                    "fcr=" + g.RecipeFcr.ToString("0.00") + " g=" + g.RecipeGrowth.ToString("0.00"));
                g.SetRecipe(true, true, true);
                int extras = (g.UseBran ? 1 : 0) + (g.UsePeanut ? 1 : 0) + (g.UseFish ? 1 : 0);
                Check("至多两种辅料", extras <= Cfg.MaxExtraKinds && extras > 0,
                    "bran=" + g.UseBran + " peanut=" + g.UsePeanut + " fish=" + g.UseFish);
                g.SetRecipe(false, false, false);
                Check("撤辅料回到基准配方", Math.Abs(g.MixCost - (0.6 * g.CornPrice + 0.2 * g.SoyPrice + 0.2 * Cfg.PreMixCost)) < 0.001,
                    g.MixCost.ToString("0.00"));
                g.SetRecipe(true, false, false);
                fd.RefreshVisual();
                string fshot = Shot(fd, "feed.png");
                Check("饲料对话框可渲染", new System.IO.FileInfo(fshot).Length > 8000, fshot);
                fd.Close();
                g.SetRecipe(false, false, false);
            }
            catch (Exception ex)
            {
                Check("饲料配方对话框可打开", false, ex.Message);
            }

            sb.AppendLine();
            sb.AppendLine("== 渲染 ==");
            try
            {
                Bitmap bmp = new Bitmap(f.Width, f.Height);
                f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height));
                string dir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "shots");
                if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
                string shot = System.IO.Path.Combine(dir, "main.png");
                bmp.Save(shot, System.Drawing.Imaging.ImageFormat.Png);
                long sz = new System.IO.FileInfo(shot).Length;
                Check("窗口可渲染成图", sz > 10000, sz + " bytes -> " + shot);
                sb.AppendLine("  截图: " + shot);
                bmp.Dispose();

                Bitmap lb = CaptureControl(log);
                string logShot = System.IO.Path.Combine(dir, "log.png");
                lb.Save(logShot, System.Drawing.Imaging.ImageFormat.Png);
                lb.Dispose();
                sb.AppendLine("  日志截图: " + logShot);
                sb.AppendLine("  日志条数: " + log.Count + "，控件尺寸 " + log.Width + "x" + log.Height + "，可见 " + log.Visible);
                Check("日志面板有实际高度", log.Height > 80, log.Height + "px");
                Check("日志面板为自绘控件", log.GetType() == typeof(LogPanel), log.GetType().Name);
                sb.AppendLine("  --- 日志实际内容 ---");
                string[] ll = log.Lines();
                for (int i = 0; i < ll.Length; i++) sb.AppendLine("  | " + ll[i]);
            }
            catch (Exception ex)
            {
                Check("窗口可渲染成图", false, ex.Message);
            }

            // ---- 事件卡自动暂停：卡在手上时主窗体主动停表，翻完再自己接着走 ----
            GameState kill = GetGame(f);
            if (kill == null) kill = new GameState();
            kill.Money = 30000;
            kill.ChooseCard("netmon");
            Application.DoEvents();
            System.Threading.Thread.Sleep(700);   // 让计时器有机会把卡弹出来
            Application.DoEvents();
            System.Reflection.MethodInfo mt = typeof(MainForm).GetMethod("OnTick", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (mt != null) mt.Invoke(f, new object[] { null, EventArgs.Empty });
            System.Reflection.FieldInfo cdf = typeof(MainForm).GetField("cardDlg", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Check("出卡时游戏自动暂停", f.IsPausedForCard, f.IsPausedForCard ? "已暂停" : "在跑");
            if (f.IsPausedForCard)
            {
                string clockBefore = Cfg.DayTime(kill.Ticks);
                System.Threading.Thread.Sleep(800);
                Application.DoEvents();
                Check("暂停期间天数不走", Cfg.DayTime(kill.Ticks) == clockBefore, clockBefore + " → " + Cfg.DayTime(kill.Ticks));
                kill.AutoResolveCard();   // 等于玩家在卡片里点了一个选项
                // EventCardDialog 的选项逻辑：选完自己关窗，FormClosed 里把暂停放回去
                object dlgNow = cdf == null ? null : cdf.GetValue(f);
                if (dlgNow is Form && !((Form)dlgNow).IsDisposed) ((Form)dlgNow).Close();
                Application.DoEvents();
                System.Threading.Thread.Sleep(500);
                Application.DoEvents();
                Check("翻完卡自动继续", !f.IsPausedForCard, f.IsPausedForCard ? "还停着" : "已继续");
            }

            // ---- 关窗：卡还在手上（再挂一张）、对话框还开着，然后直接把主窗体关掉 ----
            kill.ChooseCard("netmon");
            EventCardDialog stray = new EventCardDialog(kill, null);
            stray.CreateControl();
            stray.Show(f);
            Application.DoEvents();
            Check("关窗前事件卡是主窗体的从属窗口", stray.Owner == f, stray.Owner == null ? "无主人" : "ok");
            f.RunClosingForProbe();
            Check("关窗后主窗体停止运行", !f.IsDisposed && !f.TimerRunning, !f.IsDisposed && !f.TimerRunning ? "计时器已停" : "还在跑");
            Check("关窗时事件卡还没被硬拆（拆要等窗口真关掉）", !stray.IsDisposed, stray.IsDisposed ? "在 Closing 里就被拆了" : "ok");
            Application.DoEvents();
            if (!stray.IsDisposed)
            {
                try { stray.Close(); } catch (Exception) { }
            }
            try { stray.Dispose(); } catch (Exception) { }
            try { f.Close(); } catch (Exception ex) { Check("关窗不抛异常", false, ex.Message); }
            // 注意：不能先 IsDisposed 再读 Owner —— 对象已释放时读 Owner 会抛 ObjectDisposedException
            Application.DoEvents();
            bool strayGone = stray.IsDisposed || stray.Owner == null;
            Check("真关窗后事件卡被收走", strayGone, stray.IsDisposed ? "已关闭" : "已脱离");
            Check("主窗体已关闭", f.IsDisposed || !f.Visible, f.IsDisposed ? "已释放" : "已隐藏");
            try { f.Dispose(); } catch (Exception ex) { Check("主窗体释放干净", false, ex.Message); }

            sb.AppendLine();
            sb.AppendLine("==================================");
            sb.AppendLine("通过 " + pass + " 项，失败 " + fail + " 项");
            sb.AppendLine(fail == 0 ? "结论：全部通过" : "结论：存在失败项");

            string text = sb.ToString();
            Console.WriteLine(text);
            if (outFile != null) System.IO.File.WriteAllText(outFile, text, new UTF8Encoding(true));
            return fail == 0 ? 0 : 1;
        }

        static string Shot(Form f, string name)
        {
            string dir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "shots");
            if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
            Bitmap bm = new Bitmap(f.Width, f.Height);
            f.DrawToBitmap(bm, new Rectangle(0, 0, f.Width, f.Height));
            string path = System.IO.Path.Combine(dir, name);
            bm.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            bm.Dispose();
            return path;
        }

        static int CountOf(string text)
        {
            int found = 0;
            for (int i = 0; i < Cfg.Achievements.Length; i++)
                if (text.Contains(Cfg.Achievements[i].Name)) found++;
            return found;
        }

        static GameState GetGame(MainForm f)
        {
            System.Reflection.FieldInfo fi = typeof(MainForm).GetField("g", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (fi == null) return null;
            return fi.GetValue(f) as GameState;
        }
    }

    // 真窗口冒烟：真的显示窗口、真的点关闭，验证关窗时序不会抛「访问已释放的对象」
    public static class CloseSmoke
    {
        public static int Run(string outFile)
        {
            int fail = 0;
            StringBuilder sb = new StringBuilder();
            try { System.IO.File.Delete(SaveSystem.SavePath()); } catch (Exception) { }
            // 关窗冒烟当场能看见异常；主探针不装这个处理器，异常要原样抛到主线程（不然会被吞掉）
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(delegate(object s, System.Threading.ThreadExceptionEventArgs e2)
            {
                fail++;
                sb.AppendLine("  FAIL  关窗过程中抛异常  [" + e2.Exception.Message + "]");
            });
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);

            MainForm f = new MainForm();
            f.Show();
            Application.DoEvents();
            System.Threading.Thread.Sleep(1200);   // 让计时器跑几拍、自动存档有机会触发
            Application.DoEvents();

            // 挂一张卡在手上，模拟「卡还没翻就关窗」
            System.Reflection.FieldInfo gfi = typeof(MainForm).GetField("g", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            GameState st = gfi == null ? null : gfi.GetValue(f) as GameState;
            if (st != null) { st.Money = 30000; st.ChooseCard("netmon"); }
            Application.DoEvents();
            System.Threading.Thread.Sleep(600);
            Application.DoEvents();

            sb.AppendLine("  关窗前: 待翻卡=" + (st != null && st.PendingCard != null ? st.PendingCard.Id : "无") + " 计时器=" + f.TimerRunning + " 卡片暂停=" + f.IsPausedForCard);
            f.Close();
            sb.AppendLine("  关窗后: 计时器=" + f.TimerRunning + " 卡片暂停=" + f.IsPausedForCard + " 窗体释放=" + f.IsDisposed);
            Application.DoEvents();
            System.Threading.Thread.Sleep(300);
            Application.DoEvents();
            if (fail == 0) sb.AppendLine("  PASS  关窗后计时器与卡片都没再碰窗体");
            try { f.Dispose(); }
            catch (Exception ex) { fail++; sb.AppendLine("  FAIL  窗体释放失败  [" + ex.Message + "]"); }
            Application.DoEvents();
            System.Threading.Thread.Sleep(200);
            Application.DoEvents();

            sb.AppendLine(fail == 0 ? "结论：关窗干净" : "结论：关窗有问题");
            Console.WriteLine(sb.ToString());
            if (outFile != null) System.IO.File.WriteAllText(outFile, sb.ToString(), new UTF8Encoding(true));
            return fail == 0 ? 0 : 1;
        }
    }

    internal static class CloseSmokeProgram
    {
        [STAThread]
        static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            return CloseSmoke.Run(args.Length > 0 ? args[0] : null);
        }
    }

    internal static class UiProbeProgram
    {
        [STAThread]
        static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            CrashHook.Install();   // 不装的话未捕获异常会悄悄写到 build\debug.log
            return UiProbe.Run(args.Length > 0 ? args[0] : null);
        }
    }
}
