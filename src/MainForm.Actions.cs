using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PigTycoon
{
    public partial class MainForm
    {
        private void Act(string err)
        {
            if (err != null)
            {
                MessageBox.Show(this, err, "做不到", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenBuy()
        {
            using (BuyDialog d = new BuyDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenFeed()
        {
            using (FeedDialog d = new FeedDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenFacility()
        {
            using (FacilityDialog d = new FacilityDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenBusiness()
        {
            using (BusinessDialog d = new BusinessDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenStage()
        {
            using (StageDialog d = new StageDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenReport()
        {
            using (ReportDialog d = new ReportDialog(g, After()))
            {
                d.ShowDialog(this);
            }
        }

        private void OpenBreed()
        {
            using (BreedDialog d = new BreedDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenEpidemic()
        {
            EpidemicDialog d = new EpidemicDialog(g, After());
            d.ShowDialog(this);
        }

        private void OpenAchievements()
        {
            using (AchievementDialog d = new AchievementDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenDaily()
        {
            using (DailyReportDialog d = new DailyReportDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenOffers()
        {
            using (OfferDialog d = new OfferDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenFarm()
        {
            using (FarmDialog d = new FarmDialog(g, After()))
            {
                d.ShowDialog(this);
            }
        }

        private void OpenManure()
        {
            using (ManureDialog d = new ManureDialog(g, After()))
            {
                d.ShowDialog(this);
            }
        }

        private void OpenFinance()
        {
            using (FinanceDialog d = new FinanceDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenStaff()
        {
            using (StaffDialog d = new StaffDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenProcess()
        {
            using (ProcessDialog d = new ProcessDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenPedigree()
        {
            using (PedigreeDialog d = new PedigreeDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        // 事件卡不弹模态框：ShowDialog 会开一层嵌套消息循环，关主窗时计时器仍在这层循环里跑，
        // 撞上已经释放的 MainForm 就是这个崩溃的来源。改成窗边对话框 + 主窗体主动暂停，
        // 拿到的是和模态一样的「不选完日子不走」，但生命周期只有一个消息循环管着。
        private void OpenEventCard()
        {
            if (closing || IsDisposed || Disposing) return;
            if (g.PendingCard == null) return;
            if (cardDlg != null && !cardDlg.IsDisposed) return;
            // 先停表再弹卡：中途 store 出一张卡时，这一刻的日子就不再走了
            cardResume = false;
            paused = true;
            btnPause.Text = "继续";
            RefreshPlaybackStyle();
            EventCardDialog d = new EventCardDialog(g, After());
            cardDlg = d;
            d.FormClosed += new FormClosedEventHandler(delegate(object s, FormClosedEventArgs a)
            {
                if (cardDlg == d) cardDlg = null;
                if (!closing && !IsDisposed)
                {
                    // 卡翻完了：把因为这张卡停下的时间放回去
                    if (g.PendingCard == null) cardResume = true;
                    RefreshAll();
                    FlushLog();
                }
            });
            d.Show(this);
        }

        private void ShowHelp()
        {
            using (HelpDialog d = new HelpDialog(g, After()))
            {
                d.ShowDialog(this);
            }
        }

        private Action After()
        {
            return new Action(delegate
            {
                if (closing || afterLocked || IsDisposed || Disposing) return;
                RefreshAll();
                FlushLog();
            });
        }

        private Pig SelectedPig()
        {
            if (grid == null) return null;
            if (grid.CurrentRow == null) return null;
            return grid.CurrentRow.Tag as Pig;
        }

        private void GridDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (rebuilding) return;
            if (e.RowIndex < 0) return;
            Pig p = SelectedPig();
            if (p == null) return;
            using (PigDialog d = new PigDialog(g, p, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void SellSelected()
        {
            Pig p = SelectedPig();
            if (p == null)
            {
                MessageBox.Show(this, "先在表格里选中一头猪（也可以双击它查看详情）", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            double v = g.SellValue(p);
            DialogResult r = MessageBox.Show(this, "按 " + Cfg.Money(v) + " 卖出「" + p.Name + "」（" + p.Weight.ToString("0.0") + "kg）？",
                "确认出栏", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (r != DialogResult.OK) return;
            g.SellPig(p);
            Beep(true);
            AddFloat("+" + Cfg.Money(v), 0, Color.FromArgb(125, 214, 135));
            g.AddLog("【出栏】卖出「" + p.Name + "」，进账 " + Cfg.Money(v));
            RefreshAll();
            FlushLog();
        }

        private void SellAll()
        {
            double total;
            int n = g.SellAllMature(out total);
            if (n == 0)
            {
                MessageBox.Show(this, "还没有达标的猪。体重达到品种目标的 85% 才能出栏。", "暂无可出栏", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Beep(true);
            AddFloat("+" + Cfg.Money(total), 0, Color.FromArgb(125, 214, 135));
            MessageBox.Show(this, "出栏 " + n + " 头，收入 " + Cfg.Money(total), "出栏成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshAll();
            FlushLog();
        }

        private void TogglePause2()
        {
            TogglePause();
            RefreshAll();
        }

        private void DoSave(bool notify)
        {
            if (notify && g.Ironman)
            {
                MessageBox.Show(this, "铁人模式禁止手动存档。\r\n进度会在退出时自动保存，且不留 .bak 回档。", "铁人模式", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string err;
            string path = SaveSystem.SavePath();
            if (SaveSystem.Save(g, path, out err))
            {
                lastAutoSave = DateTime.Now;
                if (notify)
                {
                    MessageBox.Show(this, "已保存到：\r\n" + path, "存档成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show(this, "保存失败：" + err, "出错", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenMenu()
        {
            ContextMenuStrip m = new ContextMenuStrip();
            m.BackColor = Color.FromArgb(29, 36, 32);
            m.ForeColor = Color.FromArgb(223, 231, 219);
            m.Font = new Font("Microsoft YaHei UI", 9.5f);
            m.Renderer = new ToolStripProfessionalRenderer(new DarkColorTable());

            ToolStripMenuItem save = new ToolStripMenuItem("立即存档");
            save.Click += new EventHandler(delegate(object s, EventArgs e) { DoSave(true); });
            m.Items.Add(save);

            ToolStripMenuItem open = new ToolStripMenuItem("打开存档目录");
            open.Click += new EventHandler(delegate(object s, EventArgs e)
            {
                string dir = SaveSystem.ResolveDir();
                try { System.Diagnostics.Process.Start("explorer.exe", "\"" + dir + "\""); }
                catch (Exception ex) { MessageBox.Show(this, ex.Message); }
            });
            m.Items.Add(open);

            ToolStripMenuItem read = new ToolStripMenuItem("用记事本打开存档");
            read.Click += new EventHandler(delegate(object s, EventArgs e)
            {
                string path = SaveSystem.SavePath();
                if (!File.Exists(path)) { MessageBox.Show(this, "还没有存档文件"); return; }
                try { System.Diagnostics.Process.Start("notepad.exe", "\"" + path + "\""); }
                catch (Exception ex) { MessageBox.Show(this, ex.Message); }
            });
            m.Items.Add(read);

            ToolStripMenuItem slots = new ToolStripMenuItem("存档槽（当前 " + SaveSystem.CurrentSlot + "）");
            for (int s = 1; s <= SaveSystem.MaxSlot; s++)
            {
                int slot = s;
                ToolStripMenuItem it = new ToolStripMenuItem("槽 " + slot + (slot == SaveSystem.CurrentSlot ? "（当前）" : ""));
                it.Click += new EventHandler(delegate(object ss, EventArgs ee) { SwitchSlot(slot); });
                slots.DropDownItems.Add(it);
            }
            m.Items.Add(slots);

            ToolStripMenuItem iron = new ToolStripMenuItem(g.Ironman ? "铁人模式：开（不可关）" : "铁人模式：关");
            iron.Click += new EventHandler(delegate(object s, EventArgs e) { ToggleIronman(); });
            m.Items.Add(iron);

            ToolStripMenuItem mod = new ToolStripMenuItem("重载 Mod（" + Cfg.ModBreeds + " 品种 / " + Cfg.ModCards + " 卡）");
            mod.Click += new EventHandler(delegate(object s, EventArgs e)
            {
                int n = Cfg.LoadMods(SaveSystem.ResolveDir());
                MessageBox.Show(this, "已重载 mods 目录，新增 " + n + " 条（品种 " + Cfg.ModBreeds + " / 事件卡 " + Cfg.ModCards + "）。", "Mod", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshAll();
            });
            m.Items.Add(mod);

            m.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem sound = new ToolStripMenuItem();
            sound.Text = soundOn ? "音效：开" : "音效：关";
            sound.Click += new EventHandler(delegate(object s, EventArgs e)
            {
                soundOn = !soundOn;
                Beep(true);
            });
            m.Items.Add(sound);

            m.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem help = new ToolStripMenuItem("玩法说明");
            help.Click += new EventHandler(delegate(object s, EventArgs e) { ShowHelp(); });
            m.Items.Add(help);

            ToolStripMenuItem about = new ToolStripMenuItem("关于本作");
            about.Click += new EventHandler(delegate(object s, EventArgs e)
            {
                MessageBox.Show(this,
                    "养猪大亨 v" + Cfg.Version + "\r\n\r\n" +
                    "纯离线文字挂机模拟经营，从散户一路做到规模化猪场。\r\n" +
                    "存档为纯文本 txt，可备份、可手改、可阅读。\r\n\r\n" +
                    "游戏时间：现实中 1 秒 = 游戏内 6 分钟。\r\n" +
                    "关闭程序后仍按真实时间结算离线收益，上限 8 小时。",
                    "关于", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            m.Items.Add(about);

            m.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem challenge = new ToolStripMenuItem("挑战开局（肉鸽）");
            challenge.ForeColor = Color.FromArgb(240, 190, 90);
            challenge.Click += new EventHandler(delegate(object s, EventArgs e) { StartChallengeGame(); });
            m.Items.Add(challenge);

            ToolStripMenuItem restart = new ToolStripMenuItem("重新开始（清空存档）");
            restart.ForeColor = Color.FromArgb(230, 120, 110);
            restart.Click += new EventHandler(delegate(object s, EventArgs e) { ResetGame(); });
            m.Items.Add(restart);

            ToolStripMenuItem quit = new ToolStripMenuItem("保存并退出");
            quit.Click += new EventHandler(delegate(object s, EventArgs e) { Close(); });
            m.Items.Add(quit);

            m.Show(Cursor.Position);
        }

        private void ResetGame()
        {
            DialogResult r = MessageBox.Show(this,
                "确定要清空当前存档、从一头猪都没有重新开始吗？\r\n旧存档会备份为 .bak 文件。",
                "重新开始", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (r != DialogResult.OK) return;

            string path = SaveSystem.SavePath();
            if (File.Exists(path))
            {
                try { File.Copy(path, path + ".old", true); } catch { }
            }
            afterLocked = true;   // 重建期间挡掉对话框回调，免得刷到半截状态
            g = new GameState();
            g.AddLog("牧场重新开张，一切从头开始。");
            lastLogCount = 0;
            lastSig = "";
            log.ClearLog();
            paused = false;
            btnPause.Text = "暂停";
            SetSpeed(1.0);
            DoSave(false);
            RefreshAll();
            FlushLog();
            afterLocked = false;
        }

        private void OpenRival()
        {
            using (RivalDialog d = new RivalDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        private void OpenRelation()
        {
            using (RelationDialog d = new RelationDialog(g, After()))
            {
                d.ShowDialog(this);
            }
            RefreshAll();
            FlushLog();
        }

        // 肉鸽挑战：重开一局并随机 3 特质，破产即终局
        private void StartChallengeGame()
        {
            DialogResult r = MessageBox.Show(this,
                "挑战开局会清空当前进度，随机抽 3 个特质（有好有坏），\r\n现金归零、无猪无料还欠银行时这一局就结束。\r\n\r\n确定要开始吗？旧存档会备份为 .old 文件。",
                "挑战开局", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (r != DialogResult.OK) return;

            string path = SaveSystem.SavePath();
            if (File.Exists(path))
            {
                try { File.Copy(path, path + ".old", true); } catch { }
            }
            afterLocked = true;
            g = new GameState();
            g.StartChallenge();
            lastLogCount = 0;
            lastSig = "";
            log.ClearLog();
            paused = false;
            btnPause.Text = "暂停";
            SetSpeed(1.0);
            DoSave(false);
            RefreshAll();
            FlushLog();
            afterLocked = false;
        }

        // 切换存档槽：先存当前，再读目标槽（没有就新开）
        private void SwitchSlot(int slot)
        {
            if (g.Ironman) { MessageBox.Show(this, "铁人模式禁止切换存档槽。", "铁人模式", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (slot == SaveSystem.CurrentSlot) return;
            DialogResult r = MessageBox.Show(this,
                "切换到存档槽 " + slot + "？\r\n会先自动保存当前槽 " + SaveSystem.CurrentSlot + " 的进度。",
                "切换存档槽", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (r != DialogResult.OK) return;
            DoSave(false);
            SaveSystem.CurrentSlot = slot;
            SaveSystem.SaveCurrentSlot();
            afterLocked = true;
            string path = SaveSystem.SavePath();
            GameState loaded = null;
            if (File.Exists(path))
            {
                double off; string err;
                loaded = SaveSystem.Load(path, out off, out err);
            }
            g = loaded != null ? loaded : new GameState();
            if (loaded == null) g.AddLog("存档槽 " + slot + " 开张，一切从头开始。");
            lastLogCount = 0;
            lastSig = "";
            log.ClearLog();
            paused = false;
            btnPause.Text = "暂停";
            SetSpeed(1.0);
            RefreshAll();
            FlushLog();
            afterLocked = false;
        }

        // 铁人一旦开启不可关闭
        private void ToggleIronman()
        {
            if (g.Ironman) { MessageBox.Show(this, "铁人模式一旦开启就不能关闭，这一局只能一条道走到黑。", "铁人模式", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            DialogResult r = MessageBox.Show(this,
                "开启铁人模式？\r\n· 禁止手动存档（仅退出时自动保存）\r\n· 禁止切换存档槽\r\n· 不再生成 .bak 回档\n\r\n开启后不可关闭。确定吗？",
                "铁人模式", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (r != DialogResult.OK) return;
            g.Ironman = true;
            g.AddLog("【铁人】铁人模式开启：不手动存档、不回档、不切槽。");
            DoSave(false);
            RefreshAll();
            FlushLog();
        }
    }

    public class DarkColorTable : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground { get { return Color.FromArgb(29, 36, 32); } }
        public override Color ImageMarginGradientBegin { get { return Color.FromArgb(29, 36, 32); } }
        public override Color ImageMarginGradientMiddle { get { return Color.FromArgb(29, 36, 32); } }
        public override Color ImageMarginGradientEnd { get { return Color.FromArgb(29, 36, 32); } }
        public override Color MenuBorder { get { return Color.FromArgb(58, 70, 60); } }
        public override Color MenuItemBorder { get { return Color.FromArgb(60, 92, 62); } }
        public override Color MenuItemSelected { get { return Color.FromArgb(44, 56, 46); } }
        public override Color SeparatorDark { get { return Color.FromArgb(48, 58, 50); } }
        public override Color SeparatorLight { get { return Color.FromArgb(48, 58, 50); } }
    }
}
