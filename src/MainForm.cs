using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace PigTycoon
{
    public class BarPanel : Control
    {
        public double Value;
        public Color FillColor = Color.FromArgb(111, 207, 123);
        public Color TrackColor = Color.FromArgb(38, 46, 40);

        public BarPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 8;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics gfx = e.Graphics;
            gfx.Clear(Parent == null ? Color.FromArgb(20, 24, 21) : Parent.BackColor);
            Rectangle r = new Rectangle(0, 0, Width, Height - 1);
            using (SolidBrush tb = new SolidBrush(TrackColor)) gfx.FillRectangle(tb, r);
            double v = Value;
            if (v < 0) v = 0;
            if (v > 1) v = 1;
            int w = (int)Math.Round(Width * v);
            if (w > 0)
            {
                using (SolidBrush fb = new SolidBrush(FillColor)) gfx.FillRectangle(fb, new Rectangle(0, 0, w, Height - 1));
            }
        }
    }

    // 迷你走势图：把最近几天的肉价画成折线，一眼看出趋势
    public class SparkPanel : Control
    {
        public List<double> Values = new List<double>();
        public Color LineColor = Color.FromArgb(126, 168, 224);
        public Color FillColor = Color.FromArgb(28, 42, 38);

        public SparkPanel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint, true);
            BackColor = Color.FromArgb(29, 36, 32);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Rectangle r = new Rectangle(1, 1, Width - 2, Height - 2);
            using (SolidBrush bg = new SolidBrush(FillColor)) e.Graphics.FillRectangle(bg, r);
            if (Values == null || Values.Count < 2)
            {
                using (Pen dash = new Pen(Color.FromArgb(44, 56, 47)))
                    e.Graphics.DrawLine(dash, r.Left + 4, r.Bottom - 8, r.Right - 4, r.Bottom - 8);
                using (Font ft = new Font("Microsoft YaHei UI", 7.5f))
                using (SolidBrush tb = new SolidBrush(Color.FromArgb(92, 104, 95)))
                    e.Graphics.DrawString("走势：数据收集中", ft, tb, r.Left + 5, r.Top + 3);
                return;
            }
            double lo = Values[0], hi = Values[0];
            for (int i = 1; i < Values.Count; i++)
            {
                if (Values[i] < lo) lo = Values[i];
                if (Values[i] > hi) hi = Values[i];
            }
            if (hi - lo < 0.04) { hi = lo + 0.04; }
            double pad = (hi - lo) * 0.18;
            lo -= pad; hi += pad;

            PointF[] pts = new PointF[Values.Count];
            for (int i = 0; i < Values.Count; i++)
            {
                float x = r.Left + 3 + (r.Width - 6) * i / (float)(Values.Count - 1);
                float y = r.Bottom - 3 - (r.Height - 6) * (float)((Values[i] - lo) / (hi - lo));
                pts[i] = new PointF(x, y);
            }
            using (System.Drawing.Drawing2D.GraphicsPath area = new System.Drawing.Drawing2D.GraphicsPath())
            {
                area.AddLines(pts);
                area.AddLine(pts[pts.Length - 1].X, r.Bottom - 1, pts[0].X, r.Bottom - 1);
                area.CloseFigure();
                using (System.Drawing.Drawing2D.LinearGradientBrush fade = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Point(r.Left, r.Top), new Point(r.Left, r.Bottom),
                    Color.FromArgb(70, LineColor), Color.FromArgb(0, LineColor)))
                {
                    e.Graphics.FillPath(fade, area);
                }
            }
            using (Pen p = new Pen(LineColor, 1.6f))
            {
                p.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                e.Graphics.DrawLines(p, pts);
            }
            using (SolidBrush dot = new SolidBrush(LineColor))
                e.Graphics.FillEllipse(dot, pts[pts.Length - 1].X - 2.2f, pts[pts.Length - 1].Y - 2.2f, 4.4f, 4.4f);
        }
    }

    public class StatCard : Panel
    {
        public Label Cap;
        public Label Val;
        public Color AccentColor = Color.FromArgb(111, 207, 123);

        public StatCard(string caption)
        {
            BackColor = Color.FromArgb(29, 36, 32);
            Height = 56;
            Margin = new Padding(0, 0, 0, 4);
            Cap = new Label();
            Cap.Text = caption;
            Cap.ForeColor = Color.FromArgb(155, 171, 157);
            Cap.BackColor = Color.Transparent;
            Cap.Font = new Font("Microsoft YaHei UI", 8.5f);
            Cap.AutoSize = false;
            Cap.Dock = DockStyle.Top;
            Cap.Height = 18;
            Cap.Padding = new Padding(12, 4, 0, 0);
            Val = new Label();
            Val.Text = "-";
            Val.ForeColor = Color.FromArgb(223, 231, 219);
            Val.BackColor = Color.Transparent;
            Val.Font = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold);
            Val.AutoSize = false;
            Val.Dock = DockStyle.Fill;
            Val.TextAlign = ContentAlignment.MiddleLeft;
            Val.Padding = new Padding(12, 0, 0, 4);
            Controls.Add(Val);
            Controls.Add(Cap);
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (SolidBrush b = new SolidBrush(AccentColor))
                e.Graphics.FillRectangle(b, new Rectangle(0, 0, 4, Height));
            using (Pen p = new Pen(Color.FromArgb(47, 59, 49)))
                e.Graphics.DrawLine(p, 5, Height - 1, Width - 1, Height - 1);
        }
    }

    public class ActionButton : Button
    {
        public Color AccentColor = Color.FromArgb(111, 207, 123);

        public ActionButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 1;
            Cursor = Cursors.Hand;
            MouseEnter += new EventHandler(delegate(object s, EventArgs e)
            {
                BackColor = Color.FromArgb(43, 55, 45);
                Invalidate();
            });
            MouseLeave += new EventHandler(delegate(object s, EventArgs e)
            {
                BackColor = Color.FromArgb(29, 36, 32);
                Invalidate();
            });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (SolidBrush b = new SolidBrush(AccentColor))
                e.Graphics.FillRectangle(b, new Rectangle(0, 5, 4, Height - 10));
            using (Pen p = new Pen(Color.FromArgb(50, 63, 53)))
                e.Graphics.DrawRectangle(p, new Rectangle(0, 0, Width - 1, Height - 1));
        }
    }

    public class LogEntry
    {
        public string Text;
        public Color Tint;
    }

    // 自绘日志面板：不依赖 RichTextBox 的原生文本渲染，保证任何环境下都能画出来
    public class LogPanel : Control
    {
        private List<LogEntry> items = new List<LogEntry>();
        private int firstLine;
        private int lineHeight;

        public LogPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Color.FromArgb(16, 19, 17);
            Font = new Font("Microsoft YaHei UI", 9.5f);
            lineHeight = Font.Height + 5;
            TabStop = true;
        }

        public int Count { get { return items.Count; } }

        public string[] Lines()
        {
            string[] r = new string[items.Count];
            for (int i = 0; i < items.Count; i++) r[i] = items[i].Text;
            return r;
        }

        public string AllText()
        {
            System.Text.StringBuilder b = new System.Text.StringBuilder();
            for (int i = 0; i < items.Count; i++) b.AppendLine(items[i].Text);
            return b.ToString();
        }

        public void ClearLog()
        {
            items.Clear();
            firstLine = 0;
            Invalidate();
        }

        public void Append(string text, Color tint)
        {
            LogEntry e = new LogEntry();
            e.Text = text;
            e.Tint = tint;
            items.Add(e);
            if (items.Count > 600) items.RemoveAt(0);
            if (ScrollAtBottom) ScrollToBottom();
            Invalidate();
        }

        private int VisibleLines
        {
            get { int v = (Height - 10) / lineHeight; return v < 1 ? 1 : v; }
        }

        private bool ScrollAtBottom
        {
            get { return firstLine >= items.Count - VisibleLines - 1; }
        }

        public void ScrollToBottom()
        {
            firstLine = items.Count - VisibleLines;
            if (firstLine < 0) firstLine = 0;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics gfx = e.Graphics;
            gfx.Clear(BackColor);
            if (firstLine > items.Count - VisibleLines) ScrollToBottom();

            int max = VisibleLines;
            int y = 5;
            using (StringFormat sf = new StringFormat())
            {
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                Rectangle layout = new Rectangle(2, 0, Width - 8, lineHeight);
                for (int i = 0; i < max; i++)
                {
                    int idx = firstLine + i;
                    if (idx >= items.Count) break;
                    layout.Y = y;
                    using (SolidBrush br = new SolidBrush(items[idx].Tint))
                    {
                        gfx.DrawString(items[idx].Text, Font, br, layout, sf);
                    }
                    y += lineHeight;
                }
            }

            if (items.Count > VisibleLines)
            {
                int trackH = Height - 4;
                int thumbH = Math.Max(18, (int)(trackH * (double)VisibleLines / items.Count));
                int span = items.Count - VisibleLines;
                int pos = span <= 0 ? 0 : (int)((trackH - thumbH) * (double)firstLine / span);
                using (SolidBrush tb = new SolidBrush(Color.FromArgb(30, 37, 31)))
                    gfx.FillRectangle(tb, new Rectangle(Width - 6, 2, 4, trackH));
                using (SolidBrush th = new SolidBrush(Color.FromArgb(64, 78, 66)))
                    gfx.FillRectangle(th, new Rectangle(Width - 6, 2 + pos, 4, thumbH));
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus();
            base.OnMouseDown(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            int step = e.Delta > 0 ? -3 : 3;
            firstLine += step;
            if (firstLine > items.Count - VisibleLines) firstLine = items.Count - VisibleLines;
            if (firstLine < 0) firstLine = 0;
            Invalidate();
            base.OnMouseWheel(e);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.PageUp || keyData == Keys.PageDown) return true;
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up) firstLine -= 1;
            else if (e.KeyCode == Keys.Down) firstLine += 1;
            else if (e.KeyCode == Keys.PageUp) firstLine -= VisibleLines;
            else if (e.KeyCode == Keys.PageDown) firstLine += VisibleLines;
            else if (e.KeyCode == Keys.End) firstLine = items.Count;
            else if (e.KeyCode == Keys.Home) firstLine = 0;
            if (firstLine > items.Count - VisibleLines) firstLine = items.Count - VisibleLines;
            if (firstLine < 0) firstLine = 0;
            Invalidate();
            base.OnKeyDown(e);
        }
    }

    // 一条向上飘并淡出的收益数字
    public class FloatingText
    {
        public string Text;
        public int Row;
        public double Life;
        public Color Tint;
    }

    public partial class MainForm : Form
    {
        private GameState g;
        private Timer tick;
        private double speed = 1.0;
        private bool paused;
        private DateTime lastAutoSave = DateTime.Now;
        private int lastLogCount;
        private string lastSig = "";
        private bool rebuilding;

        private Label lblClock, lblClean, lblEmpty;
        private Label lblTableSum;
        private Label lblStageName, lblStageSub, lblStageGoal;
        private StatCard cMoney, cFeed, cRep, cPen, cPrice, cEvent;
        private BarPanel barClean;
        private DataGridView grid;
        private LogPanel log;
        private SparkPanel spark;
        private List<FloatingText> floats = new List<FloatingText>();
        private Timer floatTimer;
        private bool soundOn = true;
        private Button btnPause;
        private List<Button> speedBtns = new List<Button>();

        public MainForm()
        {
            BuildUi();
            LoadOrNew();
            tick = new Timer();
            tick.Interval = 250;
            tick.Tick += new EventHandler(OnTick);
            tick.Start();
            floatTimer = new Timer();
            floatTimer.Interval = 40;
            floatTimer.Tick += new EventHandler(OnFloatTick);
            floatTimer.Start();
            RefreshAll();
            FlushLog();
        }

        public static void EnableDoubleBuffer(Control c)
        {
            try
            {
                PropertyInfo pi = c.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
                if (pi != null) pi.SetValue(c, true, null);
            }
            catch { }
        }

        private Font F(float size, FontStyle style)
        {
            return new Font("Microsoft YaHei UI", size, style);
        }

        private void BuildUi()
        {
            Text = "养猪大亨 · 文字挂机模拟经营";
            ClientSize = new Size(1260, 880);
            MinimumSize = new Size(1120, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(20, 24, 21);
            ForeColor = Color.FromArgb(223, 231, 219);
            Font = F(9.5f, FontStyle.Regular);
            DoubleBuffered = true;

            Panel center = new Panel();
            center.Dock = DockStyle.Fill;
            center.Padding = new Padding(6, 10, 6, 8);
            center.BackColor = Color.FromArgb(20, 24, 21);

            Panel left = new Panel();
            left.Dock = DockStyle.Left;
            left.Width = 292;
            left.Padding = new Padding(18, 12, 10, 12);
            left.BackColor = Color.FromArgb(20, 24, 21);

            Panel right = new Panel();
            right.Dock = DockStyle.Right;
            right.Width = 312;
            right.Padding = new Padding(10, 12, 18, 12);
            right.BackColor = Color.FromArgb(20, 24, 21);

            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = 180;
            bottom.Padding = new Padding(18, 0, 18, 14);
            bottom.BackColor = Color.FromArgb(20, 24, 21);

            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 78;
            header.BackColor = Color.FromArgb(24, 30, 26);
            header.Padding = new Padding(20, 12, 20, 8);
            header.Paint += new PaintEventHandler(delegate(object sender, PaintEventArgs e)
            {
                using (Pen line = new Pen(Color.FromArgb(42, 55, 45)))
                    e.Graphics.DrawLine(line, 0, header.Height - 1, header.Width, header.Height - 1);
                using (SolidBrush accent = new SolidBrush(Color.FromArgb(111, 207, 123)))
                    e.Graphics.FillRectangle(accent, new Rectangle(0, header.Height - 3, 150, 2));
            });

            Controls.Add(center);
            Controls.Add(left);
            Controls.Add(right);
            Controls.Add(bottom);
            Controls.Add(header);

            BuildGrid(center);
            BuildCenterHeader(center);

            Label title = new Label();
            title.Text = "养猪大亨";
            title.Font = F(21f, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(125, 224, 135);
            title.AutoSize = true;
            title.Location = new Point(20, 8);
            header.Controls.Add(title);

            Label sub = new Label();
            sub.Text = "文字挂机模拟经营 · 离线照样赚钱 · 存档为 txt 文本";
            sub.Font = F(8.5f, FontStyle.Regular);
            sub.ForeColor = Color.FromArgb(138, 150, 140);
            sub.AutoSize = true;
            sub.Location = new Point(22, 46);
            header.Controls.Add(sub);

            lblClock = new Label();
            lblClock.Text = "第 1 天 06:00";
            lblClock.Font = F(12.5f, FontStyle.Bold);
            lblClock.ForeColor = Color.FromArgb(248, 205, 96);
            lblClock.AutoSize = true;
            lblClock.Location = new Point(430, 22);
            lblClock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            header.Controls.Add(lblClock);

            int bx = 640;
            Button bSpeed1 = MakeHeaderBtn("1×", bx, 20);
            Button bSpeed2 = MakeHeaderBtn("2×", bx + 52, 20);
            Button bSpeed4 = MakeHeaderBtn("4×", bx + 104, 20);
            speedBtns.Add(bSpeed1);
            speedBtns.Add(bSpeed2);
            speedBtns.Add(bSpeed4);
            bSpeed1.Click += new EventHandler(delegate(object s, EventArgs e) { SetSpeed(1.0); });
            bSpeed2.Click += new EventHandler(delegate(object s, EventArgs e) { SetSpeed(2.0); });
            bSpeed4.Click += new EventHandler(delegate(object s, EventArgs e) { SetSpeed(4.0); });
            header.Controls.Add(bSpeed1);
            header.Controls.Add(bSpeed2);
            header.Controls.Add(bSpeed4);

            btnPause = MakeHeaderBtn("暂停", bx + 164, 20);
            btnPause.Width = 64;
            btnPause.Click += new EventHandler(delegate(object s, EventArgs e) { TogglePause(); });
            header.Controls.Add(btnPause);

            Button bSave = MakeHeaderBtn("存档", 1000, 20);
            bSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bSave.Click += new EventHandler(delegate(object s, EventArgs e) { DoSave(true); });
            header.Controls.Add(bSave);

            Button bMenu = MakeHeaderBtn("菜单", 1070, 20);
            bMenu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bMenu.Width = 64;
            bMenu.Click += new EventHandler(delegate(object s, EventArgs e) { OpenMenu(); });
            header.Controls.Add(bMenu);

            Button bHelp = MakeHeaderBtn("玩法", 1150, 20);
            bHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bHelp.Width = 64;
            bHelp.Click += new EventHandler(delegate(object s, EventArgs e) { ShowHelp(); });
            header.Controls.Add(bHelp);

            BuildLeft(left);
            BuildRight(right);
            BuildBottom(bottom);
        }

        private Button MakeHeaderBtn(string text, int x, int y)
        {
            Button b = new Button();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(46, 32);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = Color.FromArgb(58, 70, 60);
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 58, 48);
            b.BackColor = Color.FromArgb(33, 41, 35);
            b.ForeColor = Color.FromArgb(223, 231, 219);
            b.Font = F(9f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 92, 62);
            return b;
        }

        private Label SectionCaption(string text, int width, Color accent)
        {
            Label cap = new Label();
            cap.Text = text;
            cap.Font = F(9f, FontStyle.Bold);
            cap.ForeColor = Color.FromArgb(158, 172, 160);
            cap.Height = 26;
            cap.Width = width;
            cap.Margin = new Padding(0, 0, 0, 2);
            cap.AutoSize = false;
            cap.TextAlign = ContentAlignment.MiddleLeft;
            cap.Padding = new Padding(12, 0, 0, 0);
            cap.Tag = accent;
            cap.Paint += new PaintEventHandler(delegate(object s, PaintEventArgs e)
            {
                Control c = (Control)s;
                Color ac = (Color)c.Tag;
                using (SolidBrush b = new SolidBrush(ac))
                    e.Graphics.FillRectangle(b, new Rectangle(0, 8, 4, c.Height - 16));
            });
            return cap;
        }

        private void BuildCenterHeader(Panel host)
        {
            Panel bar = new Panel();
            bar.Dock = DockStyle.Top;
            bar.Height = 44;
            bar.BackColor = Color.FromArgb(24, 30, 26);
            bar.Paint += new PaintEventHandler(delegate(object s, PaintEventArgs e)
            {
                using (Pen line = new Pen(Color.FromArgb(42, 55, 45)))
                    e.Graphics.DrawLine(line, 0, bar.Height - 1, bar.Width, bar.Height - 1);
                using (SolidBrush accent = new SolidBrush(Color.FromArgb(111, 207, 123)))
                    e.Graphics.FillRectangle(accent, new Rectangle(0, 0, 4, bar.Height - 1));
            });

            Label cap = new Label();
            cap.Text = "存栏明细";
            cap.Font = F(10.5f, FontStyle.Bold);
            cap.ForeColor = Color.FromArgb(210, 222, 208);
            cap.AutoSize = true;
            cap.BackColor = Color.Transparent;
            cap.Location = new Point(16, 12);
            bar.Controls.Add(cap);

            lblTableSum = new Label();
            lblTableSum.Text = "共 0 头";
            lblTableSum.Font = F(9f, FontStyle.Regular);
            lblTableSum.ForeColor = Color.FromArgb(138, 150, 140);
            lblTableSum.AutoSize = false;
            lblTableSum.AutoEllipsis = true;
            lblTableSum.Height = 20;
            lblTableSum.Width = 260;
            lblTableSum.BackColor = Color.Transparent;
            lblTableSum.Location = new Point(100, 13);
            lblTableSum.TextAlign = ContentAlignment.MiddleLeft;
            bar.Controls.Add(lblTableSum);

            Button bAch = MakeChip("成就", delegate { OpenAchievements(); }, Color.FromArgb(242, 193, 78));
            Button bDay = MakeChip("日报", delegate { OpenDaily(); }, Color.FromArgb(150, 140, 190));
            Button bBreed = MakeChip("配种", delegate { OpenBreed(); }, Color.FromArgb(229, 140, 170));
            Button bOffer = MakeChip("收猪", delegate { OpenOffers(); }, Color.FromArgb(126, 168, 224));
            bar.Controls.Add(bOffer);
            bar.Controls.Add(bBreed);
            bar.Controls.Add(bDay);
            bar.Controls.Add(bAch);

            bar.Resize += new EventHandler(delegate(object s, EventArgs e)
            {
                bAch.Left = bar.Width - 16 - 66;
                bDay.Left = bAch.Left - 6 - 66;
                bBreed.Left = bDay.Left - 6 - 66;
                bOffer.Left = bBreed.Left - 6 - 66;
                int room = bOffer.Left - lblTableSum.Left - 14;
                lblTableSum.Width = room > 80 ? room : 80;
            });

            host.Controls.Add(bar);
        }

        // 中心表头右侧的小入口按钮
        private Button MakeChip(string text, EventHandler onClick, Color accent)
        {
            ActionButton b = new ActionButton();
            b.Text = text;
            b.Size = new Size(66, 26);
            b.Location = new Point(0, 9);
            b.AccentColor = accent;
            b.BackColor = Color.FromArgb(29, 36, 32);
            b.ForeColor = Color.FromArgb(223, 231, 219);
            b.Font = F(9f, FontStyle.Bold);
            b.TextAlign = ContentAlignment.MiddleCenter;
            b.Padding = new Padding(6, 0, 0, 0);
            b.Click += onClick;
            return b;
        }

        private void BuildLeft(Panel p)
        {
            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.FlowDirection = FlowDirection.TopDown;
            flow.WrapContents = false;
            flow.AutoScroll = true;
            flow.BackColor = p.BackColor;
            p.Controls.Add(flow);

            flow.Controls.Add(SectionCaption("经营状况", 260, Color.FromArgb(111, 207, 123)));

            Panel stageBox = new Panel();
            stageBox.Height = 88;
            stageBox.Width = 260;
            stageBox.Margin = new Padding(0, 0, 0, 4);
            stageBox.BackColor = Color.FromArgb(31, 43, 33);
            stageBox.Paint += new PaintEventHandler(delegate(object s0, PaintEventArgs e0)
            {
                using (SolidBrush acc = new SolidBrush(Color.FromArgb(242, 193, 78)))
                    e0.Graphics.FillRectangle(acc, new Rectangle(0, 0, 4, stageBox.Height));
                using (Pen edge = new Pen(Color.FromArgb(52, 68, 55)))
                    e0.Graphics.DrawRectangle(edge, new Rectangle(0, 0, stageBox.Width - 1, stageBox.Height - 1));
            });
            lblStageName = new Label();
            lblStageName.Text = "散户";
            lblStageName.ForeColor = Color.FromArgb(242, 193, 78);
            lblStageName.Font = F(12f, FontStyle.Bold);
            lblStageName.Location = new Point(12, 6);
            lblStageName.AutoSize = true;
            stageBox.Controls.Add(lblStageName);
            lblStageSub = new Label();
            lblStageSub.Text = "一两间猪圈，自己起早贪黑地喂。";
            lblStageSub.ForeColor = Color.FromArgb(138, 150, 140);
            lblStageSub.Font = F(8.5f, FontStyle.Regular);
            lblStageSub.Location = new Point(12, 32);
            lblStageSub.AutoSize = false;
            lblStageSub.Width = 236;
            lblStageSub.Height = 18;
            stageBox.Controls.Add(lblStageSub);
            lblStageGoal = new Label();
            lblStageGoal.Text = "";
            lblStageGoal.ForeColor = Color.FromArgb(150, 200, 160);
            lblStageGoal.Font = F(8.5f, FontStyle.Regular);
            lblStageGoal.Location = new Point(12, 50);
            lblStageGoal.AutoSize = false;
            lblStageGoal.Width = 236;
            lblStageGoal.Height = 36;
            stageBox.Controls.Add(lblStageGoal);
            flow.Controls.Add(stageBox);

            cMoney = new StatCard("现金 / 金币");
            cMoney.Val.ForeColor = Color.FromArgb(248, 205, 96);
            cMoney.AccentColor = Color.FromArgb(242, 193, 78);
            flow.Controls.Add(cMoney);

            cFeed = new StatCard("饲料库存");
            cFeed.AccentColor = Color.FromArgb(196, 160, 96);
            cFeed.Cap.ForeColor = Color.FromArgb(170, 146, 96);
            flow.Controls.Add(cFeed);

            cPen = new StatCard("猪圈占用");
            cPen.AccentColor = Color.FromArgb(111, 207, 123);
            flow.Controls.Add(cPen);

            Panel cleanBox = new Panel();
            cleanBox.Height = 58;
            cleanBox.Width = 260;
            cleanBox.Margin = new Padding(0, 0, 0, 4);
            cleanBox.BackColor = Color.FromArgb(29, 36, 32);
            cleanBox.Paint += new PaintEventHandler(delegate(object s0, PaintEventArgs e0)
            {
                using (SolidBrush acc = new SolidBrush(Color.FromArgb(126, 168, 224)))
                    e0.Graphics.FillRectangle(acc, new Rectangle(0, 0, 4, cleanBox.Height));
                using (Pen edge = new Pen(Color.FromArgb(46, 58, 49)))
                    e0.Graphics.DrawLine(edge, 5, cleanBox.Height - 1, cleanBox.Width - 1, cleanBox.Height - 1);
            });
            lblClean = new Label();
            lblClean.Text = "清洁度 100%";
            lblClean.ForeColor = Color.FromArgb(160, 174, 161);
            lblClean.BackColor = Color.Transparent;
            lblClean.Font = F(8.5f, FontStyle.Regular);
            lblClean.Location = new Point(14, 7);
            lblClean.AutoSize = true;
            cleanBox.Controls.Add(lblClean);
            barClean = new BarPanel();
            barClean.Location = new Point(14, 30);
            barClean.Height = 10;
            barClean.Width = 232;
            cleanBox.Controls.Add(barClean);
            cleanBox.Resize += new EventHandler(delegate(object s2, EventArgs e) { barClean.Width = cleanBox.Width - 28; });
            flow.Controls.Add(cleanBox);

            cRep = new StatCard("声誉（影响售价与解锁）");
            cRep.AccentColor = Color.FromArgb(150, 140, 190);
            flow.Controls.Add(cRep);

            cPrice = new StatCard("行情（猪价 / 原料）");
            cPrice.Val.Font = F(10f, FontStyle.Bold);
            cPrice.Height = 112;
            cPrice.AccentColor = Color.FromArgb(126, 168, 224);
            spark = new SparkPanel();
            spark.Dock = DockStyle.Bottom;
            spark.Height = 30;
            spark.Margin = new Padding(0);
            spark.LineColor = Color.FromArgb(126, 168, 224);
            cPrice.Padding = new Padding(0, 0, 0, 6);
            cPrice.Controls.Add(spark);
            flow.Controls.Add(cPrice);

            cEvent = new StatCard("当前事件");
            cEvent.Val.Font = F(9.5f, FontStyle.Bold);
            cEvent.AccentColor = Color.FromArgb(229, 140, 110);
            flow.Controls.Add(cEvent);

            flow.Resize += new EventHandler(delegate(object s2, EventArgs e)
            {
                int w = flow.ClientSize.Width - 4;
                if (w < 120) w = 120;
                for (int i = 0; i < flow.Controls.Count; i++) flow.Controls[i].Width = w;
                barClean.Width = w - 28;
            });
        }

        private void BuildRight(Panel p)
        {
            Label cap = SectionCaption("日常操作", 0, Color.FromArgb(111, 207, 123));
            cap.Dock = DockStyle.Top;
            cap.Width = 0;
            p.Controls.Add(cap);

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.FlowDirection = FlowDirection.TopDown;
            flow.WrapContents = false;
            flow.AutoScroll = true;
            p.Controls.Add(flow);

            flow.Controls.Add(MakeAction("买仔猪", "挑选品种，补充存栏", delegate { OpenBuy(); }, Color.FromArgb(111, 207, 123)));
            flow.Controls.Add(MakeAction("农场阶段", "看阶段目标，达标后申请升阶", delegate { OpenStage(); }, Color.FromArgb(111, 207, 123)));
            flow.Controls.Add(MakeAction("投喂全栏", "消耗饲料，让所有猪吃饱", delegate { Act(g.FeedAll()); }, Color.FromArgb(111, 207, 123)));
            flow.Controls.Add(MakeAction("冲洗猪圈", "花钱请人清洗，恢复清洁度", delegate { Act(g.CleanPen()); }, Color.FromArgb(111, 207, 123)));
            flow.Controls.Add(MakeAction("请兽医", "治疗所有生病的猪", delegate { Act(g.HealSick()); }, Color.FromArgb(242, 193, 78)));
            flow.Controls.Add(MakeAction("全场防疫", "打疫苗，30 天内不易染病 · " + Cfg.Money2(GameState.VaxCost) + "/头", delegate { Act(g.Vaccinate()); }, Color.FromArgb(242, 193, 78)));
            flow.Controls.Add(MakeAction("卖出选中", "把表格里选中的猪出栏", delegate { SellSelected(); }, Color.FromArgb(242, 193, 78)));
            flow.Controls.Add(MakeAction("一键出栏", "卖出所有达标的猪", delegate { SellAll(); }, Color.FromArgb(242, 193, 78)));
            flow.Controls.Add(MakeAction("购买饲料", "为料仓补货", delegate { OpenFeed(); }, Color.FromArgb(126, 168, 224)));
            flow.Controls.Add(MakeAction("扩建猪圈", "提高可养殖数量上限", delegate { Act(g.ExpandPen()); }, Color.FromArgb(126, 168, 224)));
            flow.Controls.Add(MakeAction("设施升级", "自动喂料 / 清粪 / 兽医 / 监控", delegate { OpenFacility(); }, Color.FromArgb(126, 168, 224)));
            flow.Controls.Add(MakeAction("经营报表", "查看累计数据与养殖成绩", delegate { OpenReport(); }, Color.FromArgb(150, 140, 190)));

            flow.Resize += new EventHandler(delegate(object s2, EventArgs e)
            {
                int w = flow.ClientSize.Width - 4;
                if (w < 160) w = 160;
                for (int i = 0; i < flow.Controls.Count; i++) flow.Controls[i].Width = w;
            });
        }

        private Button MakeAction(string title, string desc, EventHandler onClick, Color accent)
        {
            ActionButton b = new ActionButton();
            b.Text = title + "\r\n" + desc;
            b.Width = 248;
            b.Height = 45;
            b.Margin = new Padding(0, 0, 0, 4);
            b.AccentColor = accent;
            b.BackColor = Color.FromArgb(29, 36, 32);
            b.ForeColor = Color.FromArgb(223, 231, 219);
            b.Font = F(9f, FontStyle.Regular);
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(14, 0, 0, 0);
            b.Click += onClick;
            return b;
        }

        private void BuildBottom(Panel p)
        {
            Label cap = SectionCaption("牧场日志", 0, Color.FromArgb(150, 140, 190));
            cap.Dock = DockStyle.Top;
            cap.Height = 24;
            p.Controls.Add(cap);

            log = new LogPanel();
            log.Dock = DockStyle.Fill;
            p.Controls.Add(log);
        }

        private void BuildGrid(Panel host)
        {
            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.FromArgb(16, 19, 17);
            grid.GridColor = Color.FromArgb(36, 43, 37);
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeight = 34;
            grid.RowTemplate.Height = 30;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 38, 32);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(158, 176, 160);
            grid.ColumnHeadersDefaultCellStyle.Font = F(9f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(28, 34, 29);
            grid.DefaultCellStyle.BackColor = Color.FromArgb(23, 29, 24);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(215, 223, 212);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 82, 56);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(240, 245, 236);
            grid.DefaultCellStyle.Font = F(9.5f, FontStyle.Regular);
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(244, 250, 240);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(27, 34, 28);
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 82, 56);
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(244, 250, 240);
            grid.CellDoubleClick += new DataGridViewCellEventHandler(GridDoubleClick);
            grid.Paint += new PaintEventHandler(GridOverlayPaint);
            grid.CellPainting += new DataGridViewCellPaintingEventHandler(GridCellPainting);
            EnableDoubleBuffer(grid);

            BuildColumns();

            host.Controls.Add(grid);

            lblEmpty = new Label();
            lblEmpty.Dock = DockStyle.Fill;
            lblEmpty.Text = "还没有猪\r\n\r\n点右侧【买仔猪】挑选品种，开始你的养猪生意";
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            lblEmpty.Font = F(11f, FontStyle.Regular);
            lblEmpty.ForeColor = Color.FromArgb(78, 88, 80);
            lblEmpty.BackColor = Color.FromArgb(16, 19, 17);
            lblEmpty.Visible = false;
            host.Controls.Add(lblEmpty);
            lblEmpty.BringToFront();
        }

        private void BuildColumns()
        {
            if (grid == null || grid.Columns.Count > 0) return;
            string[] heads = new string[] { "名字", "品种", "体重", "健康", "饥饿", "状态" };
            for (int i = 0; i < heads.Length; i++)
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                col.HeaderText = heads[i];
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                col.ReadOnly = true;
                grid.Columns.Add(col);
            }
            grid.Columns[0].FillWeight = 90;
            grid.Columns[1].FillWeight = 70;
            grid.Columns[2].FillWeight = 110;
            grid.Columns[3].FillWeight = 70;
            grid.Columns[4].FillWeight = 70;
            grid.Columns[5].FillWeight = 100;
        }

        private void LoadOrNew()
        {
            string path = SaveSystem.SavePath();
            if (SaveSystem.Exists())
            {
                double off;
                string err;
                GameState loaded = SaveSystem.Load(path, out off, out err);
                if (loaded != null)
                {
                    g = loaded;
                    OfflineResult r = null;
                    if (off > 90)
                    {
                        r = g.SimulateOffline(off);
                    }
                    if (r != null)
                    {
                        using (OfflineDialog d = new OfflineDialog(g, r, RefreshAll)) d.ShowDialog(this);
                    }
                    return;
                }
            }
            g = new GameState();
            g.AddLog("欢迎来到你的生态猪场！先买几头仔猪，再囤点饲料。");
        }

        private void OnTick(object sender, EventArgs e)
        {
            if (!paused)
            {
                double minutes = 0.25 * Cfg.GameMinutesPerRealSecond * speed;
                g.Advance(minutes, false);
            }
            RefreshAll();
            FlushLog();
            if ((DateTime.Now - lastAutoSave).TotalSeconds >= 30)
            {
                lastAutoSave = DateTime.Now;
                DoSave(false);
            }
        }

        private void SetSpeed(double s)
        {
            speed = s;
            paused = false;
            btnPause.Text = "暂停";
            for (int i = 0; i < speedBtns.Count; i++)
            {
                bool on = (i == 0 && s == 1.0) || (i == 1 && s == 2.0) || (i == 2 && s == 4.0);
                speedBtns[i].BackColor = on ? Color.FromArgb(60, 92, 62) : Color.FromArgb(33, 41, 35);
            }
        }

        private void TogglePause()
        {
            paused = !paused;
            btnPause.Text = paused ? "继续" : "暂停";
        }

        private void RefreshAll()
        {
            lblClock.Text = Cfg.DayTime(g.Ticks) + "   " + (paused ? "[已暂停]" : "");
            cMoney.Val.Text = Cfg.Money(g.Money);
            cFeed.Val.Text = g.Feed.ToString("N1") + " 公斤";
            cFeed.Cap.Text = "饲料库存  ·  " + g.RecipeShort;
            cPen.Val.Text = g.Pigs.Count.ToString() + " / " + g.Capacity.ToString() + " 头   猪圈 Lv." + g.PenLevel.ToString();
            cRep.Val.Text = g.Reputation.ToString("N0") + " 点";
            lblStageName.Text = g.StageName + "  ·  上限 " + Cfg.PenCapacity[g.StageMaxPen].ToString() + " 头";
            lblStageSub.Text = g.StageDesc;
            lblStageGoal.Text = g.StageHint();
            lblStageGoal.ForeColor = g.StageReady ? Color.FromArgb(242, 193, 78) : Color.FromArgb(138, 150, 140);
            double trend = g.MarketPrice - 1.0;
            string arrow = trend > 0.015 ? "↑" : (trend < -0.015 ? "↓" : "→");
            double ratio = g.PigCornRatio();
            string ratioTag = ratio >= Cfg.RatioHot ? "过热" : (ratio >= Cfg.RatioBreakEven ? "有赚" : (ratio >= Cfg.RatioWarning ? "压线" : "亏损"));
            cPrice.Val.Text = "肉价 ×" + g.MarketPrice.ToString("0.00") + "  " + arrow
                + "\r\n玉 " + g.CornPrice.ToString("0.00") + " 豆 " + g.SoyPrice.ToString("0.00") + "  料 " + Cfg.Money2(g.FeedBuyPrice)
                + "\r\n猪粮比 " + ratio.ToString("0.0") + " " + ratioTag;
            if (ratio < Cfg.RatioWarning) cPrice.Val.ForeColor = Color.FromArgb(232, 120, 105);
            else if (ratio >= Cfg.RatioHot) cPrice.Val.ForeColor = Color.FromArgb(248, 176, 96);
            else if (trend > 0.015) cPrice.Val.ForeColor = Color.FromArgb(125, 214, 135);
            else if (trend < -0.015) cPrice.Val.ForeColor = Color.FromArgb(232, 150, 120);
            else cPrice.Val.ForeColor = Color.FromArgb(232, 238, 228);
            if (spark != null)
            {
                // 走势线跟着豆粕走：原料行情才是这一栏真正要盯的东西
                spark.Values = g.SoyHistory.Count > 2 ? g.SoyHistory : g.MarketHistory;
                double soyTrend = g.SoyHistory.Count > 1 ? g.SoyPrice - g.SoyHistory[g.SoyHistory.Count - 2] : 0;
                spark.LineColor = soyTrend > 0.02 ? Color.FromArgb(232, 150, 120)
                                 : (soyTrend < -0.02 ? Color.FromArgb(125, 214, 135) : Color.FromArgb(126, 168, 224));
                spark.Invalidate();
            }

            barClean.Value = g.Cleanliness / 100.0;
            if (g.Cleanliness >= 60) barClean.FillColor = Color.FromArgb(111, 207, 123);
            else if (g.Cleanliness >= 30) barClean.FillColor = Color.FromArgb(242, 193, 78);
            else barClean.FillColor = Color.FromArgb(229, 83, 75);
            string cleanHint = g.Cleanliness >= 70 ? "干净整洁" : (g.Cleanliness >= 40 ? "有些脏了" : "该打扫了");
            lblClean.Text = "清洁度 " + g.Cleanliness.ToString("0") + "%　·　" + cleanHint;
            lblClean.ForeColor = g.Cleanliness < 40 ? Color.FromArgb(232, 150, 120) : Color.FromArgb(160, 174, 161);

            // 事件卡优先显示正在发生的事，其次才是上门生意；都没有才算风平浪静
            if (g.StormDaysLeft > 0)
            {
                cEvent.Cap.Text = "当前事件  ·  封路中";
                cEvent.Val.Text = "暴雪封路（剩 " + g.StormDaysLeft + " 天）";
                cEvent.Val.ForeColor = Color.FromArgb(126, 168, 224);
            }
            else if (g.EventKind != 0 && g.EventDaysLeft > 0)
            {
                cEvent.Cap.Text = "当前事件  ·  行情";
                cEvent.Val.Text = g.EventName + "（剩 " + g.EventDaysLeft + " 天）";
                cEvent.Val.ForeColor = g.EventKind == 1 || g.EventKind == 3 || g.EventKind == 6 ? Color.FromArgb(111, 207, 123) : Color.FromArgb(229, 83, 75);
            }
            else if (g.Offers != null && g.Offers.Count > 0)
            {
                Offer first = g.Offers[0];
                cEvent.Cap.Text = "当前事件  ·  " + (g.Offers.Count > 1 ? "共 " + g.Offers.Count + " 拨人上门" : "有人上门");
                cEvent.Val.Text = first.BuyerName + " 收" + first.KindName + "（剩 " + first.DaysLeft + " 天）";
                cEvent.Val.ForeColor = Color.FromArgb(248, 205, 96);
            }
            else if (g.CurrentPurchaseType != null)
            {
                cEvent.Cap.Text = "当前事件  ·  求购";
                cEvent.Val.Text = g.CurrentPurchaseType.Name + "（剩 " + g.PurchaseDaysLeft + " 天）";
                cEvent.Val.ForeColor = Color.FromArgb(150, 205, 190);
            }
            else
            {
                cEvent.Cap.Text = "当前事件";
                cEvent.Val.Text = "风平浪静";
                cEvent.Val.ForeColor = Color.FromArgb(150, 160, 150);
            }

            if (lblTableSum != null)
            {
                int mature = 0, sick = 0;
                double totalKg = 0;
                for (int i = 0; i < g.Pigs.Count; i++)
                {
                    Pig p = g.Pigs[i];
                    if (p.IsMature) mature++;
                    if (p.Sick) sick++;
                    totalKg += p.Weight;
                }
                lblTableSum.Text = "共 " + g.Pigs.Count + " 头 · 可出栏 " + mature + " 头 · 生病 " + sick + " 头 · 存栏总重 " + totalKg.ToString("N0") + " 公斤";
                lblTableSum.ForeColor = sick > 0 ? Color.FromArgb(232, 150, 120) : Color.FromArgb(138, 150, 140);
            }

            SyncGrid();
            lblEmpty.Visible = g.Pigs.Count == 0;
            FlushNewAchievements();
        }

        private void FlushNewAchievements()
        {
            if (g.AchNew.Count == 0) return;
            List<string> got = new List<string>(g.AchNew);
            g.AchNew.Clear();
            Beep(true);
            for (int i = 0; i < got.Count; i++)
            {
                AchInfo a = Cfg.GetAch(got[i]);
                if (a != null) AddFloat("★ " + a.Name, 0, Color.FromArgb(242, 193, 78));
            }
        }

        private string PigSignature()
        {
            string s = "";
            for (int i = 0; i < g.Pigs.Count; i++) s += g.Pigs[i].Id.ToString() + ",";
            return s;
        }

        private void SyncGrid()
        {
            if (grid == null) return;
            // 兜底：某些环境下表格列可能被清空，缺列时 Rows.Add 会抛「不能向没有列的 DataGridView 添加行」。
            // 重建列后必须让签名失效，强制走整表重建分支，否则会被当成「无变化」而留下空表。
            if (grid.Columns.Count == 0) { BuildColumns(); lastSig = ""; }
            string sig = PigSignature();
            if (sig != lastSig)
            {
                int keepId = -1;
                if (grid.CurrentRow != null && grid.CurrentRow.Tag is Pig) keepId = ((Pig)grid.CurrentRow.Tag).Id;
                rebuilding = true;
                grid.Rows.Clear();
                for (int i = 0; i < g.Pigs.Count; i++)
                {
                    Pig p = g.Pigs[i];
                    int idx = grid.Rows.Add();
                    DataGridViewRow row = grid.Rows[idx];
                    row.Tag = p;
                    row.Cells[0].Value = p.Name;
                    row.Cells[1].Value = p.Breed;
                    FillRow(row, p);
                    if (p.Id == keepId) grid.CurrentCell = row.Cells[0];
                }
                rebuilding = false;
                lastSig = sig;
            }
            else
            {
                rebuilding = true;
                for (int i = 0; i < g.Pigs.Count && i < grid.Rows.Count; i++)
                {
                    DataGridViewRow row = grid.Rows[i];
                    row.Tag = g.Pigs[i];
                    FillRow(row, g.Pigs[i]);
                }
                rebuilding = false;
            }
            if (grid.Rows.Count == 0)
            {
                grid.Rows.Clear();
            }
        }

        private void FillRow(DataGridViewRow row, Pig p)
        {
            row.Cells[2].Value = p.Weight.ToString("0.0") + " / " + p.Info.TargetWeight.ToString("0") + "kg";
            row.Cells[3].Value = p.Health.ToString("0");
            row.Cells[4].Value = p.Hunger.ToString("0");
            row.Cells[5].Value = p.StatusText;

            Color back = Color.FromArgb(21, 26, 22);
            Color fore = Color.FromArgb(215, 223, 212);
            if (p.Sick)
            {
                back = Color.FromArgb(48, 26, 26);
                fore = Color.FromArgb(240, 150, 140);
            }
            else if (p.Hunger < 30)
            {
                back = Color.FromArgb(48, 42, 22);
                fore = Color.FromArgb(242, 205, 120);
            }
            else if (p.IsMature)
            {
                back = Color.FromArgb(24, 40, 27);
                fore = Color.FromArgb(150, 220, 150);
            }
            row.DefaultCellStyle.BackColor = back;
            row.DefaultCellStyle.ForeColor = fore;
        }

        // 品种色点，让一行猪在视觉上先分清品种
        private void GridCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 1 || e.Graphics == null) return;
            DataGridViewRow row = grid.Rows[e.RowIndex];
            Pig p = row.Tag as Pig;
            if (p == null) return;
            Color tint = p.Info.Tint;
            int cy = e.CellBounds.Top + e.CellBounds.Height / 2;
            using (SolidBrush b = new SolidBrush(tint))
                e.Graphics.FillEllipse(b, e.CellBounds.Left + 5, cy - 3, 6, 6);
        }

        private void GridOverlayPaint(object sender, PaintEventArgs e)
        {
            if (floats.Count == 0) return;
            for (int i = 0; i < floats.Count; i++)
            {
                FloatingText f = floats[i];
                if (f.Row < 0 || f.Row >= grid.Rows.Count) continue;
                Rectangle r = grid.GetRowDisplayRectangle(f.Row, false);
                if (r.Height <= 0) continue;
                int alpha = (int)(255 * Math.Min(1.0, f.Life));
                if (alpha <= 0) continue;
                using (Font ft = F(9.5f, FontStyle.Bold))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(alpha, f.Tint)))
                {
                    SizeF sz = e.Graphics.MeasureString(f.Text, ft);
                    float x = r.Right - sz.Width - 18;
                    float y = r.Top + (r.Height - sz.Height) / 2 - (float)((1.0 - f.Life) * 22.0);
                    e.Graphics.DrawString(f.Text, ft, b, x, y);
                }
            }
        }

        private void OnFloatTick(object sender, EventArgs e)
        {
            if (floats.Count == 0) return;
            bool live = false;
            for (int i = 0; i < floats.Count; i++)
            {
                floats[i].Life -= 0.035;
                if (floats[i].Life > 0) live = true;
            }
            if (!live) floats.Clear();
            else
            {
                List<FloatingText> keep = new List<FloatingText>();
                for (int i = 0; i < floats.Count; i++) if (floats[i].Life > 0) keep.Add(floats[i]);
                floats = keep;
            }
            if (grid != null) grid.Invalidate();
        }

        private void AddFloat(string text, int row, Color tint)
        {
            FloatingText f = new FloatingText();
            f.Text = text;
            f.Row = row;
            f.Life = 1.0;
            f.Tint = tint;
            floats.Add(f);
            if (floats.Count > 12) floats.RemoveAt(0);
            if (grid != null) grid.Invalidate();
        }

        // 用系统提示音做反馈：不引入任何音频依赖，也仍然满足「零依赖单文件」
        private void Beep(bool good)
        {
            if (!soundOn) return;
            try
            {
                if (good) Console.Beep(880, 70);
                else Console.Beep(320, 110);
            }
            catch { }
        }

        private void FlushLog()
        {
            if (lastLogCount == 0 && g.Logs.Count > 0)
            {
                int from = g.Logs.Count - 60;
                if (from < 0) from = 0;
                log.ClearLog();
                for (int i = from; i < g.Logs.Count; i++)
                {
                    AppendLogLine(g.Logs[i]);
                }
                lastLogCount = g.Logs.Count;
                return;
            }
            if (g.Logs.Count < lastLogCount) lastLogCount = 0;
            for (int i = lastLogCount; i < g.Logs.Count; i++)
            {
                AppendLogLine(g.Logs[i]);
            }
            lastLogCount = g.Logs.Count;
        }

        private void AppendLogLine(string text)
        {
            Color c = Color.FromArgb(150, 160, 150);
            if (text.IndexOf("【行情】") >= 0 || text.IndexOf("【市场】") >= 0) c = Color.FromArgb(126, 168, 224);
            else if (text.IndexOf("【疫情】") >= 0 || text.IndexOf("【治安】") >= 0 || text.IndexOf("【天气】") >= 0) c = Color.FromArgb(230, 120, 110);
            else if (text.IndexOf("【喜事】") >= 0 || text.IndexOf("【荣誉】") >= 0) c = Color.FromArgb(242, 193, 78);
            else if (text.IndexOf("出栏") >= 0 || text.IndexOf("产仔") >= 0) c = Color.FromArgb(111, 207, 123);

            log.Append(text, c);
        }
    }
}
