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
            for (int i = 0; i < acts.Count; i++) if (acts[i].Width == 66) chips.Add(acts[i]);
            Check("中心栏有四个入口按钮", chips.Count == 4, chips.Count + " 个");
            string chipText = "";
            for (int i = 0; i < chips.Count; i++) chipText += chips[i].Text + " ";
            Check("入口按钮为收猪/配种/日报/成就", chipText.Contains("收猪") && chipText.Contains("配种") && chipText.Contains("日报") && chipText.Contains("成就"), chipText.Trim());

            List<SparkPanel> sparks = All<SparkPanel>(f);
            Check("行情卡带走势图", sparks.Count == 1, sparks.Count + " 个");

            sb.AppendLine();
            sb.AppendLine("== 模拟操作 ==");
            GameState g = GetGame(f);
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

            f.Close();
            f.Dispose();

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

    internal static class UiProbeProgram
    {
        [STAThread]
        static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            return UiProbe.Run(args.Length > 0 ? args[0] : null);
        }
    }
}
