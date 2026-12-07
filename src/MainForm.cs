using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace PigTycoon
{
    internal static class DashboardPalette
    {
        public static readonly Color Canvas = Color.FromArgb(20, 24, 21);
        public static readonly Color Panel = Color.FromArgb(29, 36, 32);
        public static readonly Color PanelRaised = Color.FromArgb(33, 41, 35);
        public static readonly Color Text = Color.FromArgb(223, 231, 219);
        public static readonly Color Muted = Color.FromArgb(138, 150, 140);
        public static readonly Color Positive = Color.FromArgb(111, 207, 123);
        public static readonly Color Opportunity = Color.FromArgb(242, 193, 78);
        public static readonly Color Risk = Color.FromArgb(232, 120, 105);
        public static readonly Color Primary = Color.FromArgb(126, 168, 224);
        public static readonly Color Secondary = Color.FromArgb(150, 140, 190);
        public static readonly Color Border = Color.FromArgb(50, 63, 53);

        public static Color Blend(Color from, Color to, double amount)
        {
            if (amount < 0) amount = 0;
            if (amount > 1) amount = 1;
            return Color.FromArgb(
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }
    }

    // v2.8 引入方案A的图案/美术语言：纯 GDI+ 矢量图标，无外部资源、不破坏单 exe。
    public enum IconKind
    {
        None, Money, Pig, Feed, Star, Chart, Leaf, Syringe, Heart, Card, Coin, Map, Bank,
        Person, Box, Tree, Flag, Link, List, Trophy, Broom, Cross, Tag, Tags, Expand, Gear,
        Shield, Virus, Sun, Scale, Blossom
    }

    // v3.0：嵌入 exe 的卡通位图图标加载层；缺失时回退矢量自绘，保证任何环境都有图标
    public static class IconBitmap
    {
        private static readonly Dictionary<string, Image> cache = new Dictionary<string, Image>();

        public static Image Get(string key)
        {
            Image im;
            if (cache.TryGetValue(key, out im)) return im;
            try
            {
                System.Reflection.Assembly asm = System.Reflection.Assembly.GetExecutingAssembly();
                using (System.IO.Stream s = asm.GetManifestResourceStream("PigTycoon.icons." + key + ".png"))
                {
                    im = s == null ? null : Image.FromStream(s);
                }
            }
            catch (Exception) { im = null; }
            cache[key] = im;
            return im;
        }

        public static bool Draw(Graphics g, string key, Rectangle r)
        {
            if (key == null) return false;
            Image im = Get(key);
            if (im == null) return false;
            g.DrawImage(im, r);
            return true;
        }

        public static int ResourceCount
        {
            get
            {
                string[] names = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceNames();
                int n = 0;
                for (int i = 0; i < names.Length; i++) if (names[i].StartsWith("PigTycoon.icons.")) n++;
                return n;
            }
        }

        public static string KeyFor(IconKind k)
        {
            switch (k)
            {
                case IconKind.Money: return "money";
                case IconKind.Pig: return "pigface";
                case IconKind.Scale: return "scale";
                case IconKind.Chart: return "chart";
                case IconKind.Blossom: return "blossom";
                case IconKind.Syringe: return "syringe";
                case IconKind.Heart: return "heart";
                case IconKind.Card: return "card";
                case IconKind.Coin: return "coin";
                case IconKind.Map: return "map";
                case IconKind.Leaf: return "leaf";
                case IconKind.Bank: return "bank";
                case IconKind.Person: return "person";
                case IconKind.Box: return "box";
                case IconKind.Tree: return "tree";
                case IconKind.Flag: return "flag";
                case IconKind.Link: return "link";
                case IconKind.List: return "list";
                case IconKind.Trophy: return "trophy";
                case IconKind.Feed: return "feed";
                case IconKind.Broom: return "broom";
                case IconKind.Cross: return "cross";
                case IconKind.Tag: return "tag";
                case IconKind.Tags: return "tags";
                case IconKind.Expand: return "expand";
                case IconKind.Gear: return "gear";
                case IconKind.Shield: return "shield";
                case IconKind.Virus: return "virus";
                default: return null;
            }
        }

        public static string PigKey(string breed)
        {
            switch (breed)
            {
                case "土猪": return "pig_tu";
                case "白猪": return "pig_bai";
                case "花猪": return "pig_hua";
                case "黑猪": return "pig_hei";
                case "藏香猪": return "pig_zang";
                case "长白猪": return "pig_chang";
                case "杜洛克": return "pig_du";
                default: return null;
            }
        }
    }

    public static class IconPainter
    {
        public static void DrawLine(Graphics g, IconKind kind, Rectangle r, Color c)
        {
            if (kind == IconKind.None || r.Width < 4 || r.Height < 4) return;
            bool aa = g.SmoothingMode != System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (aa) g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (SolidBrush b = new SolidBrush(c))
            using (Pen p = new Pen(c, Math.Max(1.2f, r.Width / 12f)))
            {
                float x = r.X, y = r.Y, w = r.Width, h = r.Height;
                switch (kind)
                {
                    case IconKind.Money:
                        g.DrawRectangle(p, x + 1, y + h * 0.22f, w - 2, h * 0.56f);
                        g.FillEllipse(b, x + w * 0.36f, y + h * 0.36f, w * 0.28f, h * 0.28f);
                        break;
                    case IconKind.Pig:
                        DrawPigFace(g, r, c, false);
                        break;
                    case IconKind.Feed:
                        g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.25f, y + h * 0.3f), new PointF(x + w * 0.75f, y + h * 0.3f), new PointF(x + w * 0.9f, y + h * 0.9f), new PointF(x + w * 0.1f, y + h * 0.9f) });
                        g.FillRectangle(b, x + w * 0.35f, y + h * 0.08f, w * 0.3f, h * 0.2f);
                        break;
                    case IconKind.Star:
                        g.FillPolygon(b, StarPts(x + w / 2, y + h / 2, w * 0.5f, h * 0.5f));
                        break;
                    case IconKind.Chart:
                        g.FillRectangle(b, x + w * 0.12f, y + h * 0.55f, w * 0.2f, h * 0.35f);
                        g.FillRectangle(b, x + w * 0.4f, y + h * 0.3f, w * 0.2f, h * 0.6f);
                        g.FillRectangle(b, x + w * 0.68f, y + h * 0.1f, w * 0.2f, h * 0.8f);
                        break;
                    case IconKind.Leaf:
                        g.FillEllipse(b, x + w * 0.15f, y + h * 0.1f, w * 0.7f, h * 0.6f);
                        g.DrawLine(p, x + w * 0.2f, y + h * 0.9f, x + w * 0.75f, y + h * 0.25f);
                        break;
                    case IconKind.Syringe:
                        g.FillRectangle(b, x + w * 0.3f, y + h * 0.25f, w * 0.4f, h * 0.5f);
                        g.DrawLine(p, x + w * 0.5f, y + h * 0.75f, x + w * 0.5f, y + h * 0.95f);
                        g.DrawLine(p, x + w * 0.5f, y + h * 0.05f, x + w * 0.5f, y + h * 0.25f);
                        g.DrawLine(p, x + w * 0.3f, y + h * 0.12f, x + w * 0.7f, y + h * 0.12f);
                        break;
                    case IconKind.Heart:
                        g.FillEllipse(b, x + w * 0.12f, y + h * 0.15f, w * 0.4f, h * 0.4f);
                        g.FillEllipse(b, x + w * 0.48f, y + h * 0.15f, w * 0.4f, h * 0.4f);
                        g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.14f, y + h * 0.4f), new PointF(x + w * 0.86f, y + h * 0.4f), new PointF(x + w * 0.5f, y + h * 0.92f) });
                        break;
                    case IconKind.Card:
                        g.DrawRectangle(p, x + w * 0.15f, y + h * 0.1f, w * 0.7f, h * 0.8f);
                        g.DrawLine(p, x + w * 0.28f, y + h * 0.35f, x + w * 0.72f, y + h * 0.35f);
                        g.DrawLine(p, x + w * 0.28f, y + h * 0.55f, x + w * 0.72f, y + h * 0.55f);
                        break;
                    case IconKind.Coin:
                        g.FillEllipse(b, x + w * 0.1f, y + h * 0.1f, w * 0.8f, h * 0.8f);
                        using (SolidBrush hb = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
                            g.FillEllipse(hb, x + w * 0.32f, y + h * 0.32f, w * 0.36f, h * 0.36f);
                        break;
                    case IconKind.Map:
                        g.FillEllipse(b, x + w * 0.2f, y + h * 0.08f, w * 0.6f, h * 0.55f);
                        g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.28f, y + h * 0.45f), new PointF(x + w * 0.72f, y + h * 0.45f), new PointF(x + w * 0.5f, y + h * 0.95f) });
                        break;
                    case IconKind.Bank:
                        g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.5f, y + h * 0.05f), new PointF(x + w * 0.95f, y + h * 0.35f), new PointF(x + w * 0.05f, y + h * 0.35f) });
                        g.FillRectangle(b, x + w * 0.15f, y + h * 0.4f, w * 0.14f, h * 0.4f);
                        g.FillRectangle(b, x + w * 0.43f, y + h * 0.4f, w * 0.14f, h * 0.4f);
                        g.FillRectangle(b, x + w * 0.71f, y + h * 0.4f, w * 0.14f, h * 0.4f);
                        g.FillRectangle(b, x + w * 0.08f, y + h * 0.85f, w * 0.84f, h * 0.1f);
                        break;
                    case IconKind.Person:
                        g.FillEllipse(b, x + w * 0.3f, y + h * 0.08f, w * 0.4f, h * 0.4f);
                        g.FillEllipse(b, x + w * 0.15f, y + h * 0.5f, w * 0.7f, h * 0.5f);
                        break;
                    case IconKind.Box:
                        g.FillRectangle(b, x + w * 0.12f, y + h * 0.3f, w * 0.76f, h * 0.6f);
                        g.FillRectangle(b, x + w * 0.06f, y + h * 0.12f, w * 0.88f, h * 0.16f);
                        break;
                    case IconKind.Tree:
                        g.FillRectangle(b, x + w * 0.44f, y + h * 0.5f, w * 0.12f, h * 0.45f);
                        g.FillEllipse(b, x + w * 0.28f, y + h * 0.05f, w * 0.44f, h * 0.44f);
                        g.FillEllipse(b, x + w * 0.08f, y + h * 0.3f, w * 0.36f, h * 0.36f);
                        g.FillEllipse(b, x + w * 0.56f, y + h * 0.3f, w * 0.36f, h * 0.36f);
                        break;
                    case IconKind.Flag:
                        g.DrawLine(p, x + w * 0.25f, y + h * 0.05f, x + w * 0.25f, y + h * 0.95f);
                        g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.25f, y + h * 0.08f), new PointF(x + w * 0.9f, y + h * 0.25f), new PointF(x + w * 0.25f, y + h * 0.45f) });
                        break;
                    case IconKind.Link:
                        g.DrawEllipse(p, x + w * 0.08f, y + h * 0.3f, w * 0.5f, h * 0.4f);
                        g.DrawEllipse(p, x + w * 0.42f, y + h * 0.3f, w * 0.5f, h * 0.4f);
                        break;
                    case IconKind.List:
                        g.DrawRectangle(p, x + w * 0.15f, y + h * 0.08f, w * 0.7f, h * 0.84f);
                        g.DrawLine(p, x + w * 0.28f, y + h * 0.3f, x + w * 0.72f, y + h * 0.3f);
                        g.DrawLine(p, x + w * 0.28f, y + h * 0.5f, x + w * 0.72f, y + h * 0.5f);
                        g.DrawLine(p, x + w * 0.28f, y + h * 0.7f, x + w * 0.72f, y + h * 0.7f);
                        break;
                    case IconKind.Trophy:
                        g.FillRectangle(b, x + w * 0.25f, y + h * 0.1f, w * 0.5f, h * 0.4f);
                        g.FillRectangle(b, x + w * 0.42f, y + h * 0.5f, w * 0.16f, h * 0.25f);
                        g.FillRectangle(b, x + w * 0.28f, y + h * 0.78f, w * 0.44f, h * 0.14f);
                        g.DrawArc(p, x + w * 0.05f, y + h * 0.12f, w * 0.3f, h * 0.3f, 90, 180);
                        g.DrawArc(p, x + w * 0.65f, y + h * 0.12f, w * 0.3f, h * 0.3f, 270, 180);
                        break;
                    case IconKind.Broom:
                        g.DrawLine(p, x + w * 0.7f, y + h * 0.05f, x + w * 0.4f, y + h * 0.55f);
                        g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.25f, y + h * 0.5f), new PointF(x + w * 0.55f, y + h * 0.6f), new PointF(x + w * 0.45f, y + h * 0.95f), new PointF(x + w * 0.1f, y + h * 0.8f) });
                        break;
                    case IconKind.Cross:
                        g.FillRectangle(b, x + w * 0.38f, y + h * 0.1f, w * 0.24f, h * 0.8f);
                        g.FillRectangle(b, x + w * 0.1f, y + h * 0.38f, w * 0.8f, h * 0.24f);
                        break;
                    case IconKind.Tag:
                        g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.1f, y + h * 0.1f), new PointF(x + w * 0.6f, y + h * 0.1f), new PointF(x + w * 0.9f, y + h * 0.5f), new PointF(x + w * 0.6f, y + h * 0.9f), new PointF(x + w * 0.1f, y + h * 0.9f) });
                        using (SolidBrush hb = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                            g.FillEllipse(hb, x + w * 0.2f, y + h * 0.4f, w * 0.18f, h * 0.18f);
                        break;
                    case IconKind.Tags:
                        g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.05f, y + h * 0.2f), new PointF(x + w * 0.5f, y + h * 0.2f), new PointF(x + w * 0.75f, y + h * 0.5f), new PointF(x + w * 0.5f, y + h * 0.8f), new PointF(x + w * 0.05f, y + h * 0.8f) });
                        g.DrawPolygon(p, new PointF[] { new PointF(x + w * 0.3f, y + h * 0.05f), new PointF(x + w * 0.75f, y + h * 0.05f), new PointF(x + w * 0.95f, y + h * 0.35f), new PointF(x + w * 0.75f, y + h * 0.6f) });
                        break;
                    case IconKind.Expand:
                        g.DrawLine(p, x + w * 0.1f, y + h * 0.35f, x + w * 0.1f, y + h * 0.1f);
                        g.DrawLine(p, x + w * 0.1f, y + h * 0.1f, x + w * 0.35f, y + h * 0.1f);
                        g.DrawLine(p, x + w * 0.9f, y + h * 0.65f, x + w * 0.9f, y + h * 0.9f);
                        g.DrawLine(p, x + w * 0.9f, y + h * 0.9f, x + w * 0.65f, y + h * 0.9f);
                        g.DrawLine(p, x + w * 0.1f, y + h * 0.1f, x + w * 0.9f, y + h * 0.9f);
                        break;
                    case IconKind.Gear:
                        g.FillEllipse(b, x + w * 0.25f, y + h * 0.25f, w * 0.5f, h * 0.5f);
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4;
                            float cx = x + w / 2 + (float)Math.Cos(a) * w * 0.4f;
                            float cy = y + h / 2 + (float)Math.Sin(a) * h * 0.4f;
                            g.FillRectangle(b, cx - w * 0.08f, cy - h * 0.08f, w * 0.16f, h * 0.16f);
                        }
                        using (SolidBrush hb = new SolidBrush(Color.FromArgb(140, 0, 0, 0)))
                            g.FillEllipse(hb, x + w * 0.38f, y + h * 0.38f, w * 0.24f, h * 0.24f);
                        break;
                    case IconKind.Shield:
                        g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.5f, y + h * 0.05f), new PointF(x + w * 0.9f, y + h * 0.2f), new PointF(x + w * 0.9f, y + h * 0.55f), new PointF(x + w * 0.5f, y + h * 0.95f), new PointF(x + w * 0.1f, y + h * 0.55f), new PointF(x + w * 0.1f, y + h * 0.2f) });
                        break;
                    case IconKind.Virus:
                        g.FillEllipse(b, x + w * 0.25f, y + h * 0.25f, w * 0.5f, h * 0.5f);
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4;
                            g.DrawLine(p, x + w / 2 + (float)Math.Cos(a) * w * 0.25f, y + h / 2 + (float)Math.Sin(a) * h * 0.25f,
                                x + w / 2 + (float)Math.Cos(a) * w * 0.45f, y + h / 2 + (float)Math.Sin(a) * h * 0.45f);
                        }
                        break;
                    case IconKind.Sun:
                        g.FillEllipse(b, x + w * 0.3f, y + h * 0.3f, w * 0.4f, h * 0.4f);
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4;
                            g.DrawLine(p, x + w / 2 + (float)Math.Cos(a) * w * 0.3f, y + h / 2 + (float)Math.Sin(a) * h * 0.3f,
                                x + w / 2 + (float)Math.Cos(a) * w * 0.48f, y + h / 2 + (float)Math.Sin(a) * h * 0.48f);
                        }
                        break;
                    case IconKind.Scale:
                        g.DrawLine(p, x + w * 0.5f, y + h * 0.1f, x + w * 0.5f, y + h * 0.8f);
                        g.DrawLine(p, x + w * 0.15f, y + h * 0.25f, x + w * 0.85f, y + h * 0.25f);
                        g.DrawArc(p, x + w * 0.05f, y + h * 0.25f, w * 0.3f, h * 0.35f, 0, 180);
                        g.DrawArc(p, x + w * 0.65f, y + h * 0.25f, w * 0.3f, h * 0.35f, 0, 180);
                        g.FillRectangle(b, x + w * 0.3f, y + h * 0.82f, w * 0.4f, h * 0.12f);
                        break;
                }
            }
            if (aa) g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.Default;
        }

        // v2.9 彩色填充卡通图标（方案B美术）：多色填充+高光，c 仅作徽章/描边强调色
        public static void Draw(Graphics g, IconKind kind, Rectangle r, Color c)
        {
            if (kind == IconKind.None || r.Width < 4 || r.Height < 4) return;
            if (IconBitmap.Draw(g, IconBitmap.KeyFor(kind), r)) return;
            bool aa = g.SmoothingMode != System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (aa) g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            float x = r.X, y = r.Y, w = r.Width, h = r.Height;
            Color green = Color.FromArgb(126, 200, 126), greenD = Color.FromArgb(70, 140, 80);
            Color pink = Color.FromArgb(246, 168, 184), pinkD = Color.FromArgb(214, 120, 140);
            Color gold = Color.FromArgb(244, 197, 66), goldD = Color.FromArgb(190, 140, 40);
            Color orange = Color.FromArgb(232, 163, 61), orangeD = Color.FromArgb(180, 115, 40);
            Color tan = Color.FromArgb(216, 176, 106), tanD = Color.FromArgb(160, 120, 60);
            Color blue = Color.FromArgb(110, 160, 220), blueD = Color.FromArgb(70, 110, 170);
            Color purple = Color.FromArgb(180, 138, 224), red = Color.FromArgb(226, 90, 90);
            Color gray = Color.FromArgb(170, 180, 175), grayD = Color.FromArgb(110, 120, 115);
            Color white = Color.FromArgb(245, 248, 245), teal = Color.FromArgb(90, 190, 180);
            using (SolidBrush b = new SolidBrush(green))
            using (Pen p = new Pen(greenD, Math.Max(1f, w / 14f)))
            {
                switch (kind)
                {
                    case IconKind.Money:
                        b.Color = green; g.FillRectangle(b, x + w * 0.06f, y + h * 0.24f, w * 0.88f, h * 0.52f);
                        p.Color = greenD; g.DrawRectangle(p, x + w * 0.06f, y + h * 0.24f, w * 0.88f, h * 0.52f);
                        b.Color = Color.FromArgb(220, 245, 220); g.FillEllipse(b, x + w * 0.36f, y + h * 0.34f, w * 0.28f, h * 0.32f);
                        b.Color = greenD; g.FillRectangle(b, x + w * 0.12f, y + h * 0.3f, w * 0.08f, h * 0.4f);
                        g.FillRectangle(b, x + w * 0.8f, y + h * 0.3f, w * 0.08f, h * 0.4f);
                        break;
                    case IconKind.Pig:
                        DrawPigFace(g, r, pink, false);
                        break;
                    case IconKind.Feed:
                        b.Color = tan; g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.25f, y + h * 0.3f), new PointF(x + w * 0.75f, y + h * 0.3f), new PointF(x + w * 0.9f, y + h * 0.92f), new PointF(x + w * 0.1f, y + h * 0.92f) });
                        b.Color = tanD; g.FillRectangle(b, x + w * 0.32f, y + h * 0.1f, w * 0.36f, h * 0.18f);
                        b.Color = gold; g.FillEllipse(b, x + w * 0.35f, y + h * 0.5f, w * 0.1f, h * 0.1f);
                        g.FillEllipse(b, x + w * 0.55f, y + h * 0.62f, w * 0.1f, h * 0.1f);
                        break;
                    case IconKind.Star:
                        b.Color = gold; g.FillPolygon(b, StarPts(x + w / 2, y + h / 2, w * 0.5f, h * 0.5f));
                        b.Color = Color.FromArgb(255, 235, 160); g.FillEllipse(b, x + w * 0.36f, y + h * 0.3f, w * 0.16f, h * 0.16f);
                        break;
                    case IconKind.Chart:
                        b.Color = orange; g.FillRectangle(b, x + w * 0.12f, y + h * 0.55f, w * 0.2f, h * 0.35f);
                        b.Color = gold; g.FillRectangle(b, x + w * 0.4f, y + h * 0.3f, w * 0.2f, h * 0.6f);
                        b.Color = orangeD; g.FillRectangle(b, x + w * 0.68f, y + h * 0.1f, w * 0.2f, h * 0.8f);
                        break;
                    case IconKind.Leaf:
                        b.Color = green; g.FillEllipse(b, x + w * 0.15f, y + h * 0.1f, w * 0.7f, h * 0.62f);
                        p.Color = greenD; g.DrawLine(p, x + w * 0.2f, y + h * 0.9f, x + w * 0.75f, y + h * 0.25f);
                        break;
                    case IconKind.Syringe:
                        b.Color = Color.FromArgb(210, 230, 245); g.FillRectangle(b, x + w * 0.3f, y + h * 0.25f, w * 0.4f, h * 0.5f);
                        b.Color = blue; g.FillRectangle(b, x + w * 0.3f, y + h * 0.5f, w * 0.4f, h * 0.25f);
                        p.Color = gray; g.DrawLine(p, x + w * 0.5f, y + h * 0.75f, x + w * 0.5f, y + h * 0.95f);
                        g.DrawLine(p, x + w * 0.5f, y + h * 0.05f, x + w * 0.5f, y + h * 0.25f);
                        g.DrawLine(p, x + w * 0.28f, y + h * 0.12f, x + w * 0.72f, y + h * 0.12f);
                        break;
                    case IconKind.Heart:
                        b.Color = pinkD; g.FillEllipse(b, x + w * 0.12f, y + h * 0.15f, w * 0.4f, h * 0.4f);
                        g.FillEllipse(b, x + w * 0.48f, y + h * 0.15f, w * 0.4f, h * 0.4f);
                        g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.14f, y + h * 0.4f), new PointF(x + w * 0.86f, y + h * 0.4f), new PointF(x + w * 0.5f, y + h * 0.92f) });
                        b.Color = Color.FromArgb(255, 200, 215); g.FillEllipse(b, x + w * 0.24f, y + h * 0.24f, w * 0.14f, h * 0.14f);
                        break;
                    case IconKind.Card:
                        b.Color = purple; g.FillRectangle(b, x + w * 0.15f, y + h * 0.1f, w * 0.7f, h * 0.8f);
                        b.Color = white; g.FillRectangle(b, x + w * 0.26f, y + h * 0.3f, w * 0.48f, h * 0.08f);
                        g.FillRectangle(b, x + w * 0.26f, y + h * 0.5f, w * 0.48f, h * 0.08f);
                        g.FillRectangle(b, x + w * 0.26f, y + h * 0.7f, w * 0.3f, h * 0.08f);
                        break;
                    case IconKind.Coin:
                        b.Color = gold; g.FillEllipse(b, x + w * 0.08f, y + h * 0.08f, w * 0.84f, h * 0.84f);
                        p.Color = goldD; g.DrawEllipse(p, x + w * 0.08f, y + h * 0.08f, w * 0.84f, h * 0.84f);
                        using (Font ft = new Font("Microsoft YaHei UI", Math.Max(6f, h * 0.42f), FontStyle.Bold))
                        using (SolidBrush tb = new SolidBrush(goldD))
                            g.DrawString("¥", ft, tb, x + w * 0.28f, y + h * 0.2f);
                        break;
                    case IconKind.Map:
                        b.Color = green; g.FillEllipse(b, x + w * 0.2f, y + h * 0.08f, w * 0.6f, h * 0.55f);
                        g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.28f, y + h * 0.45f), new PointF(x + w * 0.72f, y + h * 0.45f), new PointF(x + w * 0.5f, y + h * 0.95f) });
                        b.Color = white; g.FillEllipse(b, x + w * 0.4f, y + h * 0.24f, w * 0.2f, h * 0.2f);
                        break;
                    case IconKind.Bank:
                        b.Color = gold; g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.5f, y + h * 0.05f), new PointF(x + w * 0.95f, y + h * 0.35f), new PointF(x + w * 0.05f, y + h * 0.35f) });
                        b.Color = gray; g.FillRectangle(b, x + w * 0.15f, y + h * 0.4f, w * 0.14f, h * 0.4f);
                        g.FillRectangle(b, x + w * 0.43f, y + h * 0.4f, w * 0.14f, h * 0.4f);
                        g.FillRectangle(b, x + w * 0.71f, y + h * 0.4f, w * 0.14f, h * 0.4f);
                        b.Color = grayD; g.FillRectangle(b, x + w * 0.08f, y + h * 0.85f, w * 0.84f, h * 0.1f);
                        break;
                    case IconKind.Person:
                        b.Color = Color.FromArgb(240, 200, 170); g.FillEllipse(b, x + w * 0.3f, y + h * 0.08f, w * 0.4f, h * 0.4f);
                        b.Color = blue; g.FillEllipse(b, x + w * 0.15f, y + h * 0.5f, w * 0.7f, h * 0.5f);
                        b.Color = white; g.FillRectangle(b, x + w * 0.44f, y + h * 0.55f, w * 0.12f, h * 0.3f);
                        break;
                    case IconKind.Box:
                        b.Color = tan; g.FillRectangle(b, x + w * 0.12f, y + h * 0.3f, w * 0.76f, h * 0.6f);
                        b.Color = tanD; g.FillRectangle(b, x + w * 0.06f, y + h * 0.12f, w * 0.88f, h * 0.16f);
                        b.Color = gold; g.FillRectangle(b, x + w * 0.44f, y + h * 0.3f, w * 0.12f, h * 0.6f);
                        break;
                    case IconKind.Tree:
                        b.Color = tanD; g.FillRectangle(b, x + w * 0.44f, y + h * 0.5f, w * 0.12f, h * 0.45f);
                        b.Color = green; g.FillEllipse(b, x + w * 0.28f, y + h * 0.05f, w * 0.44f, h * 0.44f);
                        g.FillEllipse(b, x + w * 0.08f, y + h * 0.3f, w * 0.36f, h * 0.36f);
                        g.FillEllipse(b, x + w * 0.56f, y + h * 0.3f, w * 0.36f, h * 0.36f);
                        break;
                    case IconKind.Flag:
                        p.Color = gray; g.DrawLine(p, x + w * 0.25f, y + h * 0.05f, x + w * 0.25f, y + h * 0.95f);
                        b.Color = red; g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.25f, y + h * 0.08f), new PointF(x + w * 0.9f, y + h * 0.25f), new PointF(x + w * 0.25f, y + h * 0.45f) });
                        break;
                    case IconKind.Link:
                        p.Color = teal; g.DrawEllipse(p, x + w * 0.08f, y + h * 0.3f, w * 0.5f, h * 0.4f);
                        p.Color = blue; g.DrawEllipse(p, x + w * 0.42f, y + h * 0.3f, w * 0.5f, h * 0.4f);
                        break;
                    case IconKind.List:
                        b.Color = white; g.FillRectangle(b, x + w * 0.15f, y + h * 0.08f, w * 0.7f, h * 0.84f);
                        p.Color = gray; g.DrawLine(p, x + w * 0.28f, y + h * 0.3f, x + w * 0.72f, y + h * 0.3f);
                        g.DrawLine(p, x + w * 0.28f, y + h * 0.5f, x + w * 0.72f, y + h * 0.5f);
                        g.DrawLine(p, x + w * 0.28f, y + h * 0.7f, x + w * 0.72f, y + h * 0.7f);
                        break;
                    case IconKind.Trophy:
                        b.Color = gold; g.FillRectangle(b, x + w * 0.25f, y + h * 0.1f, w * 0.5f, h * 0.4f);
                        g.FillRectangle(b, x + w * 0.42f, y + h * 0.5f, w * 0.16f, h * 0.25f);
                        g.FillRectangle(b, x + w * 0.28f, y + h * 0.78f, w * 0.44f, h * 0.14f);
                        p.Color = goldD; g.DrawArc(p, x + w * 0.05f, y + h * 0.12f, w * 0.3f, h * 0.3f, 90, 180);
                        g.DrawArc(p, x + w * 0.65f, y + h * 0.12f, w * 0.3f, h * 0.3f, 270, 180);
                        b.Color = Color.FromArgb(255, 235, 160); g.FillRectangle(b, x + w * 0.3f, y + h * 0.15f, w * 0.1f, h * 0.3f);
                        break;
                    case IconKind.Broom:
                        p.Color = tanD; g.DrawLine(p, x + w * 0.7f, y + h * 0.05f, x + w * 0.4f, y + h * 0.55f);
                        b.Color = tan; g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.25f, y + h * 0.5f), new PointF(x + w * 0.55f, y + h * 0.6f), new PointF(x + w * 0.45f, y + h * 0.95f), new PointF(x + w * 0.1f, y + h * 0.8f) });
                        break;
                    case IconKind.Cross:
                        b.Color = blue; g.FillRectangle(b, x + w * 0.08f, y + h * 0.08f, w * 0.84f, h * 0.84f);
                        b.Color = white; g.FillRectangle(b, x + w * 0.38f, y + h * 0.2f, w * 0.24f, h * 0.6f);
                        g.FillRectangle(b, x + w * 0.2f, y + h * 0.38f, w * 0.6f, h * 0.24f);
                        break;
                    case IconKind.Tag:
                        b.Color = gold; g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.1f, y + h * 0.1f), new PointF(x + w * 0.6f, y + h * 0.1f), new PointF(x + w * 0.9f, y + h * 0.5f), new PointF(x + w * 0.6f, y + h * 0.9f), new PointF(x + w * 0.1f, y + h * 0.9f) });
                        b.Color = goldD; g.FillEllipse(b, x + w * 0.2f, y + h * 0.4f, w * 0.18f, h * 0.18f);
                        break;
                    case IconKind.Tags:
                        b.Color = gold; g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.05f, y + h * 0.2f), new PointF(x + w * 0.5f, y + h * 0.2f), new PointF(x + w * 0.75f, y + h * 0.5f), new PointF(x + w * 0.5f, y + h * 0.8f), new PointF(x + w * 0.05f, y + h * 0.8f) });
                        b.Color = orange; g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.3f, y + h * 0.05f), new PointF(x + w * 0.75f, y + h * 0.05f), new PointF(x + w * 0.95f, y + h * 0.35f), new PointF(x + w * 0.75f, y + h * 0.6f), new PointF(x + w * 0.5f, y + h * 0.35f) });
                        break;
                    case IconKind.Expand:
                        p.Color = green; g.DrawLine(p, x + w * 0.1f, y + h * 0.35f, x + w * 0.1f, y + h * 0.1f);
                        g.DrawLine(p, x + w * 0.1f, y + h * 0.1f, x + w * 0.35f, y + h * 0.1f);
                        g.DrawLine(p, x + w * 0.9f, y + h * 0.65f, x + w * 0.9f, y + h * 0.9f);
                        g.DrawLine(p, x + w * 0.9f, y + h * 0.9f, x + w * 0.65f, y + h * 0.9f);
                        g.DrawLine(p, x + w * 0.1f, y + h * 0.1f, x + w * 0.9f, y + h * 0.9f);
                        break;
                    case IconKind.Gear:
                        b.Color = gray; g.FillEllipse(b, x + w * 0.25f, y + h * 0.25f, w * 0.5f, h * 0.5f);
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4;
                            float cx = x + w / 2 + (float)Math.Cos(a) * w * 0.4f;
                            float cy = y + h / 2 + (float)Math.Sin(a) * h * 0.4f;
                            g.FillRectangle(b, cx - w * 0.08f, cy - h * 0.08f, w * 0.16f, h * 0.16f);
                        }
                        b.Color = grayD; g.FillEllipse(b, x + w * 0.38f, y + h * 0.38f, w * 0.24f, h * 0.24f);
                        break;
                    case IconKind.Shield:
                        b.Color = green; g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.5f, y + h * 0.05f), new PointF(x + w * 0.9f, y + h * 0.2f), new PointF(x + w * 0.9f, y + h * 0.55f), new PointF(x + w * 0.5f, y + h * 0.95f), new PointF(x + w * 0.1f, y + h * 0.55f), new PointF(x + w * 0.1f, y + h * 0.2f) });
                        p.Color = white; g.DrawLine(p, x + w * 0.32f, y + h * 0.45f, x + w * 0.45f, y + h * 0.6f);
                        g.DrawLine(p, x + w * 0.45f, y + h * 0.6f, x + w * 0.7f, y + h * 0.3f);
                        break;
                    case IconKind.Virus:
                        p.Color = Color.FromArgb(180, 60, 60);
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4;
                            g.DrawLine(p, x + w / 2 + (float)Math.Cos(a) * w * 0.25f, y + h / 2 + (float)Math.Sin(a) * h * 0.25f,
                                x + w / 2 + (float)Math.Cos(a) * w * 0.45f, y + h / 2 + (float)Math.Sin(a) * h * 0.45f);
                        }
                        b.Color = red; g.FillEllipse(b, x + w * 0.25f, y + h * 0.25f, w * 0.5f, h * 0.5f);
                        b.Color = Color.FromArgb(255, 160, 160); g.FillEllipse(b, x + w * 0.35f, y + h * 0.35f, w * 0.12f, h * 0.12f);
                        break;
                    case IconKind.Sun:
                        p.Color = orange;
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4;
                            g.DrawLine(p, x + w / 2 + (float)Math.Cos(a) * w * 0.3f, y + h / 2 + (float)Math.Sin(a) * h * 0.3f,
                                x + w / 2 + (float)Math.Cos(a) * w * 0.48f, y + h / 2 + (float)Math.Sin(a) * h * 0.48f);
                        }
                        b.Color = gold; g.FillEllipse(b, x + w * 0.3f, y + h * 0.3f, w * 0.4f, h * 0.4f);
                        break;
                    case IconKind.Scale:
                        p.Color = goldD; g.DrawLine(p, x + w * 0.5f, y + h * 0.1f, x + w * 0.5f, y + h * 0.8f);
                        g.DrawLine(p, x + w * 0.15f, y + h * 0.25f, x + w * 0.85f, y + h * 0.25f);
                        b.Color = gold; g.FillRectangle(b, x + w * 0.3f, y + h * 0.82f, w * 0.4f, h * 0.12f);
                        p.Color = gold; g.DrawArc(p, x + w * 0.05f, y + h * 0.25f, w * 0.3f, h * 0.35f, 0, 180);
                        g.DrawArc(p, x + w * 0.65f, y + h * 0.25f, w * 0.3f, h * 0.35f, 0, 180);
                        break;
                    case IconKind.Blossom:
                        b.Color = pink;
                        for (int i = 0; i < 5; i++)
                        {
                            double a = -Math.PI / 2 + i * 2 * Math.PI / 5;
                            g.FillEllipse(b, x + w / 2 + (float)Math.Cos(a) * w * 0.26f - w * 0.16f, y + h / 2 + (float)Math.Sin(a) * h * 0.26f - h * 0.16f, w * 0.32f, h * 0.32f);
                        }
                        b.Color = gold; g.FillEllipse(b, x + w * 0.4f, y + h * 0.4f, w * 0.2f, h * 0.2f);
                        break;
                }
            }
            if (aa) g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.Default;
        }

        // 圆形徽章底 + 卡通图标（KPI 用，方案B的彩色圆底）
        public static void DrawBadged(Graphics g, IconKind kind, Rectangle r, Color accent)
        {
            bool aa = g.SmoothingMode != System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (aa) g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (SolidBrush cb = new SolidBrush(DashboardPalette.Blend(accent, Color.FromArgb(16, 19, 17), 0.45)))
                g.FillEllipse(cb, r);
            int inset = Math.Max(2, r.Width / 5);
            Draw(g, kind, new Rectangle(r.X + inset, r.Y + inset, r.Width - inset * 2, r.Height - inset * 2), accent);
            if (aa) g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.Default;
        }

        // 侧视卡通猪（表格头像，方案B的粉色小猪）
        public static void DrawPigSide(Graphics g, Rectangle r, Color tint, bool sick)
        {
            bool aa = g.SmoothingMode != System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (aa) g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            float x = r.X, y = r.Y, w = r.Width, h = r.Height;
            Color dark = DashboardPalette.Blend(tint, Color.Black, 0.3);
            using (SolidBrush b = new SolidBrush(tint))
            using (SolidBrush db = new SolidBrush(dark))
            {
                g.FillRectangle(db, x + w * 0.2f, y + h * 0.7f, w * 0.1f, h * 0.28f);
                g.FillRectangle(db, x + w * 0.42f, y + h * 0.7f, w * 0.1f, h * 0.28f);
                g.FillRectangle(db, x + w * 0.62f, y + h * 0.7f, w * 0.1f, h * 0.28f);
                g.FillEllipse(b, x + w * 0.1f, y + h * 0.25f, w * 0.68f, h * 0.55f);
                g.FillEllipse(b, x + w * 0.6f, y + h * 0.18f, w * 0.36f, h * 0.42f);
                g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.66f, y + h * 0.22f), new PointF(x + w * 0.74f, y + h * 0.02f), new PointF(x + w * 0.84f, y + h * 0.2f) });
                g.FillEllipse(db, x + w * 0.86f, y + h * 0.34f, w * 0.14f, h * 0.16f);
                g.FillEllipse(b, x + w * 0.02f, y + h * 0.35f, w * 0.1f, h * 0.1f);
            }
            using (SolidBrush eb = new SolidBrush(Color.FromArgb(160, 0, 0, 0)))
                g.FillEllipse(eb, x + w * 0.74f, y + h * 0.3f, w * 0.06f, h * 0.08f);
            if (sick)
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(160, 200, 70, 60)))
                    g.FillEllipse(sb, x + w * 0.3f, y + h * 0.3f, w * 0.2f, h * 0.2f);
            if (aa) g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.Default;
        }

        // 表格头像：优先品种位图猪，mod 新品种等缺失时回退矢量侧视猪
        public static void DrawPigAuto(Graphics g, Rectangle r, string breed, Color tint, bool sick)
        {
            if (IconBitmap.Draw(g, IconBitmap.PigKey(breed), r)) return;
            DrawPigSide(g, r, tint, sick);
        }

        private static PointF[] StarPts(float cx, float cy, float rx, float ry)
        {
            PointF[] pts = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double a = -Math.PI / 2 + i * Math.PI / 5;
                float rr = i % 2 == 0 ? 1f : 0.45f;
                pts[i] = new PointF(cx + (float)Math.Cos(a) * rx * rr, cy + (float)Math.Sin(a) * ry * rr);
            }
            return pts;
        }

        // 卡通猪脸：品种色画头，耳朵+鼻子+眼睛，病猪加红晕
        public static void DrawPigFace(Graphics g, Rectangle r, Color tint, bool sick)
        {
            bool aa = g.SmoothingMode != System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (aa) g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            float x = r.X, y = r.Y, w = r.Width, h = r.Height;
            using (SolidBrush b = new SolidBrush(tint))
            {
                g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.12f, y + h * 0.3f), new PointF(x + w * 0.3f, y + h * 0.02f), new PointF(x + w * 0.42f, y + h * 0.3f) });
                g.FillPolygon(b, new PointF[] { new PointF(x + w * 0.58f, y + h * 0.3f), new PointF(x + w * 0.7f, y + h * 0.02f), new PointF(x + w * 0.88f, y + h * 0.3f) });
                g.FillEllipse(b, x + w * 0.08f, y + h * 0.18f, w * 0.84f, h * 0.78f);
            }
            using (SolidBrush sn = new SolidBrush(DashboardPalette.Blend(tint, Color.Black, 0.25)))
                g.FillEllipse(sn, x + w * 0.32f, y + h * 0.5f, w * 0.36f, h * 0.3f);
            using (SolidBrush nb = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
                g.FillEllipse(nb, x + w * 0.4f, y + h * 0.6f, w * 0.07f, h * 0.1f);
                g.FillEllipse(nb, x + w * 0.53f, y + h * 0.6f, w * 0.07f, h * 0.1f);
                g.FillEllipse(nb, x + w * 0.26f, y + h * 0.38f, w * 0.08f, h * 0.1f);
                g.FillEllipse(nb, x + w * 0.66f, y + h * 0.38f, w * 0.08f, h * 0.1f);
            }
            if (sick)
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(160, 200, 70, 60)))
                    g.FillEllipse(sb, x + w * 0.7f, y + h * 0.2f, w * 0.26f, h * 0.26f);
            if (aa) g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.Default;
        }
    }

    public class BarPanel : Control
    {
        public double Value;
        public Color FillColor = DashboardPalette.Positive;
        public Color TrackColor = Color.FromArgb(38, 46, 40);

        public BarPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 8;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics gfx = e.Graphics;
            gfx.Clear(Parent == null ? DashboardPalette.Canvas : Parent.BackColor);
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
        public Color LineColor = DashboardPalette.Primary;
        public Color FillColor = Color.FromArgb(28, 42, 38);

        public SparkPanel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint, true);
            BackColor = DashboardPalette.Panel;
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
        public Color AccentColor = DashboardPalette.Positive;
        public bool Highlight;

        public StatCard(string caption)
        {
            BackColor = DashboardPalette.Panel;
            Height = 54;
            Margin = new Padding(0, 0, 0, 4);
            Cap = new Label();
            Cap.Text = caption;
            Cap.ForeColor = Color.FromArgb(155, 171, 157);
            Cap.BackColor = Color.Transparent;
            Cap.Font = new Font("Microsoft YaHei UI", 8.5f);
            Cap.AutoSize = false;
            Cap.AutoEllipsis = true;
            Cap.Dock = DockStyle.Top;
            Cap.Height = 18;
            Cap.Padding = new Padding(12, 4, 8, 0);
            Val = new Label();
            Val.Text = "-";
            Val.ForeColor = DashboardPalette.Text;
            Val.BackColor = Color.Transparent;
            Val.Font = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold);
            Val.AutoSize = false;
            Val.AutoEllipsis = true;
            Val.Dock = DockStyle.Fill;
            Val.TextAlign = ContentAlignment.MiddleLeft;
            Val.Padding = new Padding(12, 0, 8, 4);
            Controls.Add(Val);
            Controls.Add(Cap);
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Color accent = AccentColor == Color.Empty ? DashboardPalette.Positive : AccentColor;
            if (Highlight)
            {
                using (SolidBrush glow = new SolidBrush(DashboardPalette.Blend(BackColor, accent, 0.12)))
                    e.Graphics.FillRectangle(glow, new Rectangle(4, 0, Width - 4, Height - 1));
            }
            using (SolidBrush b = new SolidBrush(accent))
                e.Graphics.FillRectangle(b, new Rectangle(0, 0, 4, Height));
            using (Pen p = new Pen(DashboardPalette.Blend(DashboardPalette.Border, accent, Highlight ? 0.48 : 0.20)))
                e.Graphics.DrawRectangle(p, new Rectangle(0, 0, Width - 1, Height - 1));
        }
    }

    // v2.7 方案B：顶部 KPI 大卡（大数字 + 同比箭头 + 迷你走势）
    public class KpiCard : Panel
    {
        public Label Cap;
        public Label Val;
        public Label Delta;
        public SparkPanel Spark;
        public Color AccentColor = DashboardPalette.Positive;
        public IconKind Icon = IconKind.None;

        public KpiCard(string caption)
        {
            BackColor = DashboardPalette.Panel;
            Height = 92;
            Margin = new Padding(0, 0, 8, 0);
            Cap = new Label();
            Cap.Text = caption;
            Cap.ForeColor = Color.FromArgb(155, 171, 157);
            Cap.BackColor = Color.Transparent;
            Cap.Font = new Font("Microsoft YaHei UI", 8.5f);
            Cap.AutoSize = false;
            Cap.AutoEllipsis = true;
            Cap.Dock = DockStyle.Top;
            Cap.Height = 20;
            Cap.Padding = new Padding(32, 5, 8, 0);
            Val = new Label();
            Val.Text = "-";
            Val.ForeColor = DashboardPalette.Text;
            Val.BackColor = Color.Transparent;
            Val.Font = new Font("Microsoft YaHei UI", 16f, FontStyle.Bold);
            Val.AutoSize = false;
            Val.AutoEllipsis = true;
            Val.Dock = DockStyle.Fill;
            Val.TextAlign = ContentAlignment.MiddleLeft;
            Val.Padding = new Padding(12, 0, 4, 0);
            Delta = new Label();
            Delta.Text = "";
            Delta.ForeColor = DashboardPalette.Muted;
            Delta.BackColor = Color.Transparent;
            Delta.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            Delta.AutoSize = false;
            Delta.Dock = DockStyle.Right;
            Delta.Width = 46;
            Delta.TextAlign = ContentAlignment.MiddleRight;
            Delta.Padding = new Padding(0, 0, 10, 0);
            Spark = new SparkPanel();
            Spark.Dock = DockStyle.Bottom;
            Spark.Height = 26;
            Spark.LineColor = DashboardPalette.Primary;
            Controls.Add(Val);
            Controls.Add(Delta);
            Controls.Add(Spark);
            Controls.Add(Cap);
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Color accent = AccentColor == Color.Empty ? DashboardPalette.Positive : AccentColor;
            using (SolidBrush b = new SolidBrush(accent))
                e.Graphics.FillRectangle(b, new Rectangle(0, 0, 4, Height));
            using (Pen p = new Pen(DashboardPalette.Blend(DashboardPalette.Border, accent, 0.30)))
                e.Graphics.DrawRectangle(p, new Rectangle(0, 0, Width - 1, Height - 1));
            IconPainter.DrawBadged(e.Graphics, Icon, new Rectangle(8, 4, 22, 22), accent);
        }
    }

    public class ActionButton : Button
    {
        public Color AccentColor = DashboardPalette.Positive;
        public string Description;
        private Color baseBackColor;
        private bool hovering;
        private bool pressed;
        public bool LeftAlignSingle;
        public IconKind Icon = IconKind.None;
        private readonly Font titleFont = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
        private readonly Font detailFont = new Font("Microsoft YaHei UI", 8f, FontStyle.Regular);

        public ActionButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            baseBackColor = DashboardPalette.Panel;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            MouseEnter += new EventHandler(delegate(object s, EventArgs e)
            {
                if (!Enabled) return;
                if (!hovering) baseBackColor = BackColor;
                hovering = true;
                BackColor = DashboardPalette.Blend(baseBackColor, AccentColor, 0.16);
                Invalidate();
            });
            MouseLeave += new EventHandler(delegate(object s, EventArgs e)
            {
                hovering = false;
                pressed = false;
                BackColor = Enabled ? baseBackColor : DashboardPalette.Blend(baseBackColor, DashboardPalette.Canvas, 0.35);
                Invalidate();
            });
            EnabledChanged += new EventHandler(delegate(object s, EventArgs e)
            {
                Cursor = Enabled ? Cursors.Hand : Cursors.Default;
                if (!Enabled)
                {
                    hovering = false;
                    pressed = false;
                    baseBackColor = BackColor;
                    BackColor = DashboardPalette.Blend(baseBackColor, DashboardPalette.Canvas, 0.35);
                }
                else BackColor = baseBackColor;
                Invalidate();
            });
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (Enabled && e.Button == MouseButtons.Left)
            {
                pressed = true;
                BackColor = DashboardPalette.Blend(baseBackColor, DashboardPalette.Canvas, 0.24);
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            pressed = false;
            if (Enabled && hovering) BackColor = DashboardPalette.Blend(baseBackColor, AccentColor, 0.16);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color accent = Enabled ? AccentColor : DashboardPalette.Blend(AccentColor, DashboardPalette.Canvas, 0.55);
            bool card = !string.IsNullOrEmpty(Description);
            if (card)
            {
                // v2.9 方案B：日常操作改彩色渐变圆角卡 + 白色卡通图标/文字
                using (System.Drawing.Drawing2D.GraphicsPath rr = RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), 8))
                {
                    using (System.Drawing.Drawing2D.LinearGradientBrush gb = new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Point(0, 0), new Point(0, Height),
                        DashboardPalette.Blend(accent, Color.White, hovering ? 0.22 : 0.10),
                        DashboardPalette.Blend(accent, Color.Black, pressed ? 0.45 : 0.30)))
                        e.Graphics.FillPath(gb, rr);
                    using (Pen edge = new Pen(Color.FromArgb(60, 255, 255, 255)))
                        e.Graphics.DrawPath(edge, rr);
                }
            }
            else
            {
                using (SolidBrush bg = new SolidBrush(BackColor))
                    e.Graphics.FillRectangle(bg, ClientRectangle);
                using (SolidBrush stripe = new SolidBrush(accent))
                    e.Graphics.FillRectangle(stripe, new Rectangle(0, 6, 4, Height - 12));
                using (Pen edge = new Pen(DashboardPalette.Blend(DashboardPalette.Border, accent, pressed ? 0.55 : (hovering ? 0.42 : 0.16))))
                    e.Graphics.DrawRectangle(edge, new Rectangle(0, 0, Width - 1, Height - 1));
            }

            Color titleColor = card ? (Enabled ? Color.White : DashboardPalette.Blend(Color.White, BackColor, 0.5))
                                    : (Enabled ? ForeColor : DashboardPalette.Blend(ForeColor, BackColor, 0.55));
            Color descColor = card ? (Enabled ? Color.FromArgb(215, 255, 255, 255) : DashboardPalette.Blend(Color.White, BackColor, 0.6))
                                   : (Enabled ? DashboardPalette.Muted : DashboardPalette.Blend(DashboardPalette.Muted, BackColor, 0.45));
            if (Icon != IconKind.None)
            {
                int isz = card ? 20 : 16;
                IconPainter.Draw(e.Graphics, Icon, new Rectangle(card ? 12 : 10, (Height - isz) / 2, isz, isz), accent);
            }
            int tx = Icon != IconKind.None ? (card ? 40 : 34) : 16;
            if (card)
            {
                Rectangle titleRect = new Rectangle(tx, 4, Width - tx - 8, 21);
                Rectangle detailRect = new Rectangle(tx, 25, Width - tx - 8, Height - 27);
                TextRenderer.DrawText(e.Graphics, Text, titleFont, titleRect, titleColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(e.Graphics, Description, detailFont, detailRect, descColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            else
            {
                int sx = LeftAlignSingle ? (Icon != IconKind.None ? 34 : 14) : 8;
                Rectangle textRect = new Rectangle(sx, 0, Width - sx - 6, Height);
                TextRenderer.DrawText(e.Graphics, Text, Font, textRect, titleColor,
                    (LeftAlignSingle ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter) | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            if (Focused && ShowFocusCues)
            {
                Rectangle focus = new Rectangle(5, 4, Width - 11, Height - 9);
                ControlPaint.DrawFocusRectangle(e.Graphics, focus, titleColor, BackColor);
            }
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundRect(Rectangle r, int rad)
        {
            System.Drawing.Drawing2D.GraphicsPath p = new System.Drawing.Drawing2D.GraphicsPath();
            int d = rad * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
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
                    IconKind ik = TagIcon(items[idx].Text);
                    layout.X = ik == IconKind.None ? 2 : 20;
                    layout.Width = Width - 8 - (layout.X - 2);
                    if (ik != IconKind.None)
                        IconPainter.Draw(gfx, ik, new Rectangle(3, y + 3, 13, 13), items[idx].Tint);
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

        // 日志标签 → 小图标（v2.8 方案A美术语言）
        private static IconKind TagIcon(string t)
        {
            if (t == null) return IconKind.None;
            if (t.Contains("【防疫】")) return IconKind.Shield;
            if (t.Contains("【成就】")) return IconKind.Trophy;
            if (t.Contains("【疫情】")) return IconKind.Virus;
            if (t.Contains("【环保】")) return IconKind.Leaf;
            if (t.Contains("【生意】")) return IconKind.Coin;
            if (t.Contains("【金融】")) return IconKind.Bank;
            if (t.Contains("【雇工】")) return IconKind.Person;
            if (t.Contains("【加工】")) return IconKind.Box;
            if (t.Contains("【育种】")) return IconKind.Heart;
            if (t.Contains("【关系】")) return IconKind.Link;
            if (t.Contains("【对手】")) return IconKind.Flag;
            if (t.Contains("【年报】")) return IconKind.List;
            if (t.Contains("【剧情】")) return IconKind.Card;
            if (t.Contains("【挑战】")) return IconKind.Flag;
            return IconKind.None;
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
        private bool openingCard;
        private bool closing;          // 关窗/销毁后不再碰任何控件，计时器即使被触发也直接返回
        private bool shuttingDown;     // 用户已经在关窗：期间计时器先停一拍（e.Cancel 时再恢复）
        private bool cardResume;       // 这次暂停是事件卡打的：卡翻完自动继续
        private bool afterLocked;      // ResetGame 期间锁住对话框回调，免得刷到半截状态
        private EventCardDialog cardDlg;   // 无模式的事件卡，由计时器驱动，不阻塞主窗体
        private DateTime lastAutoSaveCheck = DateTime.Now;

        private Label lblClock, lblClean, lblEmpty;
        private Label lblSeason;
        private Label lblTableSum;
        private Label lblStageName, lblStageSub, lblStageGoal;
        private StatCard cMoney, cFeed, cRep, cPen, cPrice, cEvent;
        private BarPanel barClean;
        private DataGridView grid;
        private LogPanel log;
        private SparkPanel spark;
        private SparkPanel trendPanel;
        private KpiCard kMoney, kHerd, kNet, kPrice, kSeason;
        private FlowLayoutPanel navRail;
        private readonly List<double> hMoney = new List<double>();
        private readonly List<double> hHerd = new List<double>();
        private readonly List<double> hNet = new List<double>();
        private readonly List<double> hPrice = new List<double>();
        private int kpiDay = -1;
        private List<FloatingText> floats = new List<FloatingText>();
        private Timer floatTimer;
        private bool soundOn = true;
        private Button btnPause;
        private List<Button> speedBtns = new List<Button>();

        public MainForm()
        {
            BuildUi();
            SaveSystem.LoadCurrentSlot();
            Cfg.LoadMods(SaveSystem.ResolveDir());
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
            // 走之前存一次：以前点「保存并退出」其实什么都没存
            FormClosing += new FormClosingEventHandler(OnFormClosing);
            FormClosed += new FormClosedEventHandler(OnFormClosed);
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
            BackColor = DashboardPalette.Canvas;
            ForeColor = DashboardPalette.Text;
            Font = F(9.5f, FontStyle.Regular);
            DoubleBuffered = true;

            Panel center = new Panel();
            center.Dock = DockStyle.Fill;
            center.Padding = new Padding(6, 10, 6, 8);
            center.BackColor = DashboardPalette.Canvas;

            Panel left = new Panel();
            left.Dock = DockStyle.Left;
            left.Width = 292;
            left.Padding = new Padding(18, 12, 10, 12);
            left.BackColor = DashboardPalette.Canvas;

            Panel right = new Panel();
            right.Dock = DockStyle.Right;
            right.Width = 312;
            right.Padding = new Padding(10, 12, 18, 12);
            right.BackColor = DashboardPalette.Canvas;

            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = 132;
            bottom.Padding = new Padding(18, 0, 18, 14);
            bottom.BackColor = DashboardPalette.Canvas;

            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 78;
            header.BackColor = Color.FromArgb(24, 30, 26);
            header.Padding = new Padding(20, 12, 20, 8);
            header.Paint += new PaintEventHandler(delegate(object sender, PaintEventArgs e)
            {
                using (Pen line = new Pen(Color.FromArgb(42, 55, 45)))
                    e.Graphics.DrawLine(line, 0, header.Height - 1, header.Width, header.Height - 1);
                using (SolidBrush accent = new SolidBrush(DashboardPalette.Positive))
                    e.Graphics.FillRectangle(accent, new Rectangle(0, header.Height - 3, 150, 2));
                if (!IconBitmap.Draw(e.Graphics, "pigface", new Rectangle(140, 12, 26, 24)))
                    IconPainter.DrawPigFace(e.Graphics, new Rectangle(140, 12, 26, 24), Color.FromArgb(240, 160, 170), false);
                IconPainter.Draw(e.Graphics, IconKind.Leaf, new Rectangle(170, 18, 14, 14), DashboardPalette.Positive);
            });

            // v2.7 方案B：标题栏之下加一条 KPI 大卡横条（现金/存栏/今日净利/猪价/季节）
            Panel kpi = new Panel();
            kpi.Dock = DockStyle.Top;
            kpi.Height = 92;
            kpi.Padding = new Padding(18, 8, 18, 6);
            kpi.BackColor = DashboardPalette.Canvas;
            BuildKpi(kpi);

            Controls.Add(center);
            Controls.Add(left);
            Controls.Add(right);
            Controls.Add(bottom);
            Controls.Add(kpi);
            Controls.Add(header);

            BuildGrid(center);
            BuildCenterHeader(center);
            BuildTrend(center);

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
            sub.ForeColor = DashboardPalette.Muted;
            sub.AutoSize = true;
            sub.Location = new Point(22, 46);
            header.Controls.Add(sub);

            lblClock = new Label();
            lblClock.Text = "第 1 天 06:00";
            lblClock.Font = F(12.5f, FontStyle.Bold);
            lblClock.ForeColor = Color.FromArgb(248, 205, 96);
            lblClock.AutoSize = true;
            lblClock.Location = new Point(430, 22);
            lblClock.Anchor = AnchorStyles.Top;
            header.Controls.Add(lblClock);

            // 季节与年份：时钟下方一行小字，换季时一眼能看到
            lblSeason = new Label();
            lblSeason.Text = "第1年 · 春季";
            lblSeason.Font = F(8.5f, FontStyle.Regular);
            lblSeason.ForeColor = Color.FromArgb(150, 200, 160);
            lblSeason.AutoSize = true;
            lblSeason.Location = new Point(430, 50);
            lblSeason.Anchor = AnchorStyles.Top;
            header.Controls.Add(lblSeason);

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

            // 顶栏随窗口宽度整体移动，避免缩小时时钟、倍速和存档按钮互相覆盖。
            header.Resize += new EventHandler(delegate(object s, EventArgs e)
            {
                int speedLeft = Math.Max(500, header.Width - 620);
                bSpeed1.Left = speedLeft;
                bSpeed2.Left = speedLeft + 52;
                bSpeed4.Left = speedLeft + 104;
                btnPause.Left = speedLeft + 164;
                lblClock.Left = Math.Max(300, speedLeft - 190);
                lblSeason.Left = lblClock.Left;
            });

            BuildLeft(left);
            BuildRight(right);
            BuildBottom(bottom);
            RefreshPlaybackStyle();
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
            b.BackColor = DashboardPalette.PanelRaised;
            b.ForeColor = DashboardPalette.Text;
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
            bar.Height = 38;
            bar.BackColor = Color.FromArgb(24, 30, 26);
            bar.Paint += new PaintEventHandler(delegate(object s, PaintEventArgs e)
            {
                using (Pen line = new Pen(Color.FromArgb(42, 55, 45)))
                    e.Graphics.DrawLine(line, 0, bar.Height - 1, bar.Width, bar.Height - 1);
                using (SolidBrush accent = new SolidBrush(DashboardPalette.Positive))
                    e.Graphics.FillRectangle(accent, new Rectangle(0, 0, 4, bar.Height - 1));
            });

            Panel heading = new Panel();
            heading.Location = new Point(0, 0);
            heading.Size = new Size(bar.Width, 38);
            heading.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            heading.BackColor = bar.BackColor;
            bar.Controls.Add(heading);

            Label cap = new Label();
            cap.Text = "存栏明细";
            cap.Font = F(10.5f, FontStyle.Bold);
            cap.ForeColor = Color.FromArgb(210, 222, 208);
            cap.AutoSize = true;
            cap.BackColor = Color.Transparent;
            cap.Location = new Point(16, 8);
            heading.Controls.Add(cap);

            lblTableSum = new Label();
            lblTableSum.Text = "共 0 头";
            lblTableSum.Font = F(8.5f, FontStyle.Regular);
            lblTableSum.ForeColor = DashboardPalette.Muted;
            lblTableSum.AutoSize = false;
            lblTableSum.AutoEllipsis = true;
            lblTableSum.Height = 22;
            lblTableSum.BackColor = Color.Transparent;
            lblTableSum.Location = new Point(108, 8);
            lblTableSum.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTableSum.TextAlign = ContentAlignment.MiddleLeft;
            heading.Controls.Add(lblTableSum);
            heading.Resize += new EventHandler(delegate(object s, EventArgs e)
            {
                lblTableSum.Width = Math.Max(100, heading.Width - 124);
            });

            // v2.7 方案B：15 个高级入口移到左侧垂直分组导航（BuildNavRail），中部只留表头与摘要，把空间让给猪表与走势图。
            host.Controls.Add(bar);
        }

        // 中心表头右侧的小入口按钮
        private Button MakeChip(string text, EventHandler onClick, Color accent)
        {
            ActionButton b = new ActionButton();
            b.Text = text;
            b.Size = new Size(text.Length > 2 ? 76 : 66, 26);
            b.Location = new Point(0, 9);
            b.Anchor = AnchorStyles.None;
            b.Margin = new Padding(2);
            b.AccentColor = accent;
            b.BackColor = DashboardPalette.Panel;
            b.ForeColor = DashboardPalette.Text;
            b.Font = F(9f, FontStyle.Bold);
            b.TextAlign = ContentAlignment.MiddleCenter;
            b.Padding = new Padding(6, 0, 0, 0);
            b.Click += onClick;
            return b;
        }

        // 文案 → 矢量图标 的统一映射（导航与日常操作共用）
        private static IconKind IconFor(string text)
        {
            switch (text)
            {
                case "收猪": case "买仔猪": return IconKind.Pig;
                case "防疫": return IconKind.Syringe;
                case "配种": return IconKind.Heart;
                case "事件卡": return IconKind.Card;
                case "生意": return IconKind.Coin;
                case "选址": return IconKind.Map;
                case "环保": return IconKind.Leaf;
                case "金融": return IconKind.Bank;
                case "雇工": return IconKind.Person;
                case "加工": return IconKind.Box;
                case "系谱": return IconKind.Tree;
                case "对手": case "农场阶段": return IconKind.Flag;
                case "关系": return IconKind.Link;
                case "日报": return IconKind.List;
                case "成就": return IconKind.Trophy;
                case "投喂全栏": case "购买饲料": return IconKind.Feed;
                case "冲洗猪圈": return IconKind.Broom;
                case "请兽医": return IconKind.Cross;
                case "卖出选中": return IconKind.Tag;
                case "一键出栏": return IconKind.Tags;
                case "扩建猪圈": return IconKind.Expand;
                case "设施升级": return IconKind.Gear;
                case "经营报表": return IconKind.Chart;
                default: return IconKind.None;
            }
        }

        // v2.7 方案B：左侧垂直分组导航（15 入口，功能与旧三行网格完全一致）
        private void BuildNavRail(FlowLayoutPanel host)
        {
            navRail = new FlowLayoutPanel();
            navRail.FlowDirection = FlowDirection.TopDown;
            navRail.WrapContents = false;
            navRail.AutoSize = true;
            navRail.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            navRail.Margin = new Padding(0, 0, 0, 8);
            navRail.BackColor = host.BackColor;
            host.Controls.Add(navRail);

            navRail.Controls.Add(MakeGroupCap("养殖"));
            navRail.Controls.Add(MakeNavBtn("收猪", delegate { OpenOffers(); }, DashboardPalette.Primary));
            navRail.Controls.Add(MakeNavBtn("防疫", delegate { OpenEpidemic(); }, Color.FromArgb(229, 120, 110)));
            navRail.Controls.Add(MakeNavBtn("配种", delegate { OpenBreed(); }, Color.FromArgb(229, 140, 170)));
            navRail.Controls.Add(MakeNavBtn("事件卡", delegate { OpenEventCard(); }, Color.FromArgb(196, 160, 240)));
            navRail.Controls.Add(MakeGroupCap("经营"));
            navRail.Controls.Add(MakeNavBtn("生意", delegate { OpenBusiness(); }, Color.FromArgb(214, 170, 120)));
            navRail.Controls.Add(MakeNavBtn("选址", delegate { OpenFarm(); }, Color.FromArgb(150, 200, 160)));
            navRail.Controls.Add(MakeNavBtn("环保", delegate { OpenManure(); }, Color.FromArgb(160, 190, 120)));
            navRail.Controls.Add(MakeNavBtn("金融", delegate { OpenFinance(); }, Color.FromArgb(240, 190, 90)));
            navRail.Controls.Add(MakeNavBtn("雇工", delegate { OpenStaff(); }, Color.FromArgb(150, 200, 240)));
            navRail.Controls.Add(MakeNavBtn("加工", delegate { OpenProcess(); }, Color.FromArgb(226, 168, 120)));
            navRail.Controls.Add(MakeGroupCap("育种"));
            navRail.Controls.Add(MakeNavBtn("系谱", delegate { OpenPedigree(); }, Color.FromArgb(200, 160, 220)));
            navRail.Controls.Add(MakeGroupCap("社交"));
            navRail.Controls.Add(MakeNavBtn("对手", delegate { OpenRival(); }, Color.FromArgb(230, 150, 130)));
            navRail.Controls.Add(MakeNavBtn("关系", delegate { OpenRelation(); }, Color.FromArgb(180, 200, 150)));
            navRail.Controls.Add(MakeGroupCap("报表"));
            navRail.Controls.Add(MakeNavBtn("日报", delegate { OpenDaily(); }, DashboardPalette.Secondary));
            navRail.Controls.Add(MakeNavBtn("成就", delegate { OpenAchievements(); }, DashboardPalette.Opportunity));

            navRail.Resize += new EventHandler(delegate(object s2, EventArgs e)
            {
                int w = navRail.ClientSize.Width - 4;
                if (w < 120) w = 120;
                for (int i = 0; i < navRail.Controls.Count; i++) navRail.Controls[i].Width = w;
            });
        }

        private Label MakeGroupCap(string text)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = F(8f, FontStyle.Bold);
            l.ForeColor = DashboardPalette.Muted;
            l.BackColor = Color.Transparent;
            l.AutoSize = false;
            l.Height = 20;
            l.Width = 250;
            l.Margin = new Padding(0, 6, 0, 2);
            l.Padding = new Padding(4, 0, 0, 0);
            l.TextAlign = ContentAlignment.MiddleLeft;
            return l;
        }

        private Button MakeNavBtn(string text, EventHandler onClick, Color accent)
        {
            ActionButton b = new ActionButton();
            b.Text = text;
            b.Tag = "nav";
            b.LeftAlignSingle = true;
            b.Icon = IconFor(text);
            b.Width = 250;
            b.Height = 30;
            b.Margin = new Padding(0, 0, 0, 2);
            b.AccentColor = accent;
            b.BackColor = DashboardPalette.Panel;
            b.ForeColor = DashboardPalette.Text;
            b.Font = F(9f, FontStyle.Bold);
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(12, 0, 0, 0);
            b.Click += onClick;
            return b;
        }

        // v2.7 方案B：顶部 KPI 大卡横条
        private void BuildKpi(Panel host)
        {
            TableLayoutPanel t = new TableLayoutPanel();
            t.Dock = DockStyle.Fill;
            t.ColumnCount = 5;
            t.RowCount = 1;
            t.BackColor = host.BackColor;
            for (int i = 0; i < 5; i++) t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            host.Controls.Add(t);

            kMoney = new KpiCard("现金 / 金币");
            kMoney.AccentColor = DashboardPalette.Opportunity;
            kMoney.Val.ForeColor = Color.FromArgb(248, 205, 96);
            kMoney.Spark.LineColor = DashboardPalette.Opportunity;
            kHerd = new KpiCard("存栏 / 上限");
            kHerd.AccentColor = DashboardPalette.Positive;
            kHerd.Spark.LineColor = DashboardPalette.Positive;
            kNet = new KpiCard("今日净利");
            kNet.AccentColor = DashboardPalette.Secondary;
            kNet.Spark.LineColor = DashboardPalette.Secondary;
            kPrice = new KpiCard("猪价倍率");
            kPrice.AccentColor = DashboardPalette.Primary;
            kPrice.Spark.LineColor = DashboardPalette.Primary;
            kSeason = new KpiCard("季节 / 年份");
            kSeason.AccentColor = Color.FromArgb(150, 200, 160);
            kSeason.Spark.LineColor = Color.FromArgb(150, 200, 160);
            kMoney.Icon = IconKind.Money;
            kHerd.Icon = IconKind.Pig;
            kNet.Icon = IconKind.Scale;
            kPrice.Icon = IconKind.Chart;
            kSeason.Icon = IconKind.Blossom;

            KpiCard[] ks = new KpiCard[] { kMoney, kHerd, kNet, kPrice, kSeason };
            for (int i = 0; i < ks.Length; i++)
            {
                ks[i].Dock = DockStyle.Fill;
                t.Controls.Add(ks[i], i, 0);
            }
        }

        // v2.7 方案B：中央下方猪价走势面积图
        private void BuildTrend(Panel host)
        {
            Panel box = new Panel();
            box.Dock = DockStyle.Bottom;
            box.Height = 176;
            box.Padding = new Padding(0, 6, 0, 0);
            box.BackColor = DashboardPalette.Canvas;

            trendPanel = new SparkPanel();
            trendPanel.Dock = DockStyle.Fill;
            trendPanel.LineColor = DashboardPalette.Primary;
            trendPanel.Name = "trendChart";
            box.Controls.Add(trendPanel);

            Label cap = SectionCaption("猪价走势", 0, DashboardPalette.Primary);
            cap.Dock = DockStyle.Top;
            cap.Height = 24;
            box.Controls.Add(cap);

            host.Controls.Add(box);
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

            BuildNavRail(flow);
            flow.Controls.Add(SectionCaption("经营状况", 260, DashboardPalette.Positive));

            Panel stageBox = new Panel();
            stageBox.Height = 84;
            stageBox.Width = 260;
            stageBox.Margin = new Padding(0, 0, 0, 4);
            stageBox.BackColor = Color.FromArgb(31, 43, 33);
            stageBox.Paint += new PaintEventHandler(delegate(object s0, PaintEventArgs e0)
            {
                using (SolidBrush acc = new SolidBrush(DashboardPalette.Opportunity))
                    e0.Graphics.FillRectangle(acc, new Rectangle(0, 0, 4, stageBox.Height));
                using (Pen edge = new Pen(Color.FromArgb(52, 68, 55)))
                    e0.Graphics.DrawRectangle(edge, new Rectangle(0, 0, stageBox.Width - 1, stageBox.Height - 1));
            });
            lblStageName = new Label();
            lblStageName.Text = "散户";
            lblStageName.ForeColor = DashboardPalette.Opportunity;
            lblStageName.Font = F(12f, FontStyle.Bold);
            lblStageName.Location = new Point(12, 6);
            lblStageName.AutoSize = true;
            stageBox.Controls.Add(lblStageName);
            lblStageSub = new Label();
            lblStageSub.Text = "一两间猪圈，自己起早贪黑地喂。";
            lblStageSub.ForeColor = DashboardPalette.Muted;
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
            lblStageGoal.Height = 32;
            stageBox.Controls.Add(lblStageGoal);
            flow.Controls.Add(stageBox);

            cMoney = new StatCard("现金 / 金币");
            cMoney.Val.ForeColor = Color.FromArgb(248, 205, 96);
            cMoney.AccentColor = DashboardPalette.Opportunity;
            flow.Controls.Add(cMoney);

            cFeed = new StatCard("饲料库存");
            cFeed.AccentColor = Color.FromArgb(196, 160, 96);
            cFeed.Cap.ForeColor = Color.FromArgb(170, 146, 96);
            flow.Controls.Add(cFeed);

            cPen = new StatCard("猪圈占用");
            cPen.AccentColor = DashboardPalette.Positive;
            cPen.Val.Font = F(12.5f, FontStyle.Bold);
            flow.Controls.Add(cPen);

            Panel cleanBox = new Panel();
            cleanBox.Height = 54;
            cleanBox.Width = 260;
            cleanBox.Margin = new Padding(0, 0, 0, 4);
            cleanBox.BackColor = DashboardPalette.Panel;
            cleanBox.Paint += new PaintEventHandler(delegate(object s0, PaintEventArgs e0)
            {
                using (SolidBrush acc = new SolidBrush(DashboardPalette.Primary))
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
            barClean.Height = 8;
            barClean.Width = 232;
            cleanBox.Controls.Add(barClean);
            cleanBox.Resize += new EventHandler(delegate(object s2, EventArgs e) { barClean.Width = cleanBox.Width - 28; });
            flow.Controls.Add(cleanBox);

            cRep = new StatCard("声誉（影响售价与解锁）");
            cRep.AccentColor = DashboardPalette.Secondary;
            flow.Controls.Add(cRep);

            cPrice = new StatCard("行情（猪价 / 原料）");
            cPrice.Val.Font = F(10f, FontStyle.Bold);
            cPrice.Height = 120;
            cPrice.AccentColor = DashboardPalette.Primary;
            spark = new SparkPanel();
            spark.Dock = DockStyle.Bottom;
            spark.Height = 30;
            spark.Margin = new Padding(0);
            spark.LineColor = DashboardPalette.Primary;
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
            Label cap = SectionCaption("日常操作", 260, DashboardPalette.Positive);
            cap.Height = 26;

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.FlowDirection = FlowDirection.TopDown;
            flow.WrapContents = false;
            flow.AutoScroll = true;
            p.Controls.Add(flow);
            flow.Controls.Add(cap);

            flow.Controls.Add(MakeAction("买仔猪", "挑选品种，补充存栏", delegate { OpenBuy(); }, DashboardPalette.Positive));
            flow.Controls.Add(MakeAction("农场阶段", "查看目标，达标后申请升阶", delegate { OpenStage(); }, DashboardPalette.Positive));
            flow.Controls.Add(MakeAction("投喂全栏", "消耗饲料，让所有猪吃饱", delegate { Act(g.FeedAll()); }, DashboardPalette.Positive));
            flow.Controls.Add(MakeAction("冲洗猪圈", "恢复清洁度，降低患病风险", delegate { Act(g.CleanPen()); }, DashboardPalette.Positive));
            flow.Controls.Add(MakeAction("请兽医", "治疗所有生病的猪", delegate { Act(g.HealSick()); }, DashboardPalette.Opportunity));
            flow.Controls.Add(MakeAction("卖出选中", "把表格里选中的猪出栏", delegate { SellSelected(); }, DashboardPalette.Opportunity));
            flow.Controls.Add(MakeAction("一键出栏", "卖出所有达标的猪", delegate { SellAll(); }, DashboardPalette.Opportunity));
            flow.Controls.Add(MakeAction("购买饲料", "补货并调整饲料配方", delegate { OpenFeed(); }, DashboardPalette.Primary));
            flow.Controls.Add(MakeAction("扩建猪圈", "提高可养殖数量上限", delegate { Act(g.ExpandPen()); }, DashboardPalette.Primary));
            flow.Controls.Add(MakeAction("设施升级", "自动喂料 / 清粪 / 兽医 / 监控", delegate { OpenFacility(); }, DashboardPalette.Primary));
            flow.Controls.Add(MakeAction("经营报表", "查看累计数据与养殖成绩", delegate { OpenReport(); }, DashboardPalette.Secondary));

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
            b.Text = title;
            b.Description = desc;
            b.Icon = IconFor(title);
            b.Width = 248;
            b.Height = 44;
            b.Margin = new Padding(0, 0, 0, 3);
            b.AccentColor = accent;
            b.BackColor = DashboardPalette.Panel;
            b.ForeColor = DashboardPalette.Text;
            b.Font = F(9f, FontStyle.Regular);
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(14, 0, 0, 0);
            b.Click += onClick;
            return b;
        }

        private void BuildBottom(Panel p)
        {
            Label cap = SectionCaption("牧场日志", 0, DashboardPalette.Secondary);
            cap.Location = new Point(0, 0);
            cap.Size = new Size(p.ClientSize.Width, 24);
            cap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            p.Controls.Add(cap);

            log = new LogPanel();
            log.Location = new Point(0, 26);
            log.Size = new Size(p.ClientSize.Width, Math.Max(60, p.ClientSize.Height - 26));
            log.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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
            grid.ColumnHeadersHeight = 36;
            grid.RowTemplate.Height = 36;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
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
            // 计时器可能比窗体晚一拍被销毁：这时候再去读 g、写控件就是「访问已释放的对象」
            if (closing || shuttingDown || IsDisposed || Disposing || !IsHandleCreated) return;
            try
            {
                // 卡在手上就得先做决定：游戏停在这里等玩家点一个，选完再接着跑
                if (g.PendingCard != null && !openingCard)
                {
                    openingCard = true;
                    try { OpenEventCard(); }
                    finally { openingCard = false; }
                    RefreshAll();
                    return;
                }
                // 卡翻完了：恢复出卡时按下的暂停（玩家自己按过的暂停不动）
                if (cardResume && g.PendingCard == null)
                {
                    cardResume = false;
                    paused = false;
                    btnPause.Text = "暂停";
                    RefreshPlaybackStyle();
                }
                if (!paused)
                {
                    double minutes = 0.25 * Cfg.GameMinutesPerRealSecond * speed;
                    g.Advance(minutes, false);
                }
                RefreshAll();
                FlushLog();
            }
            catch (Exception)
            {
                if (closing || IsDisposed || Disposing) return;
                throw;
            }
            // 自动存档每 30 秒最多写一次，且必须等整个界面初始化完（否则会在构造期间重入）
            if ((DateTime.Now - lastAutoSaveCheck).TotalSeconds >= 30)
            {
                lastAutoSaveCheck = DateTime.Now;
                DoSave(false);
            }
        }

        private void SetSpeed(double s)
        {
            speed = s;
            paused = false;
            btnPause.Text = "暂停";
            RefreshPlaybackStyle();
        }

        private void RefreshPlaybackStyle()
        {
            for (int i = 0; i < speedBtns.Count; i++)
            {
                bool on = !paused && ((i == 0 && speed == 1.0) || (i == 1 && speed == 2.0) || (i == 2 && speed == 4.0));
                speedBtns[i].BackColor = on ? Color.FromArgb(48, 78, 56) : DashboardPalette.PanelRaised;
                speedBtns[i].ForeColor = on ? DashboardPalette.Positive : DashboardPalette.Text;
                speedBtns[i].FlatAppearance.BorderColor = on ? Color.FromArgb(91, 143, 99) : Color.FromArgb(58, 70, 60);
            }
            btnPause.BackColor = paused ? Color.FromArgb(72, 60, 38) : DashboardPalette.PanelRaised;
            btnPause.ForeColor = paused ? DashboardPalette.Opportunity : DashboardPalette.Text;
            btnPause.FlatAppearance.BorderColor = paused ? Color.FromArgb(144, 116, 62) : Color.FromArgb(58, 70, 60);
        }

        private void TogglePause()
        {
            paused = !paused;
            cardResume = false;   // 玩家自己按的暂停/继续，不再被卡的收尾逻辑改写
            btnPause.Text = paused ? "继续" : "暂停";
            RefreshPlaybackStyle();
        }

        private void RefreshAll()
        {
            if (closing || IsDisposed || Disposing) return;
            try { RefreshInner(); }
            catch (Exception)
            {
                if (closing || IsDisposed || Disposing) return;
                throw;
            }
        }

        private void RefreshInner()
        {
            lblClock.Text = Cfg.DayTime(g.Ticks) + "   " + (paused ? "[已暂停]" : "");
            lblSeason.Text = g.SeasonClock + (g.Hvac > 0 ? "  ·  环控 Lv." + g.Hvac : "");
            lblSeason.ForeColor = g.SeasonIndex == 1 || g.SeasonIndex == 3 ? Color.FromArgb(232, 176, 96) : Color.FromArgb(150, 200, 160);

            // v2.7 方案B：顶部 KPI 大卡 + 迷你走势（每游戏日采样一次）
            double netToday = g.TodayIncome - g.TodayExpense;
            if (kpiDay != g.DayNumber)
            {
                kpiDay = g.DayNumber;
                PushH(hMoney, g.Money);
                PushH(hHerd, g.Pigs.Count);
                PushH(hNet, netToday);
                PushH(hPrice, g.MarketPrice);
            }
            kMoney.Val.Text = Cfg.Money(g.Money);
            kHerd.Val.Text = g.Pigs.Count + " / " + g.Capacity + " 头";
            kNet.Val.Text = (netToday >= 0 ? "+" : "") + Cfg.Money2(netToday);
            kNet.Val.ForeColor = netToday >= 0 ? DashboardPalette.Positive : DashboardPalette.Risk;
            kPrice.Val.Text = "×" + g.MarketPrice.ToString("0.00");
            kPrice.Val.ForeColor = g.MarketPrice >= 1.0 ? DashboardPalette.Positive : Color.FromArgb(232, 150, 120);
            kSeason.Val.Text = g.SeasonClock;
            kSeason.Val.Font = F(12f, FontStyle.Bold);
            SetKpiSpark(kMoney, hMoney);
            SetKpiSpark(kHerd, hHerd);
            SetKpiSpark(kNet, hNet);
            SetKpiSpark(kPrice, hPrice);
            if (trendPanel != null)
            {
                trendPanel.Values = g.MarketHistory;
                trendPanel.LineColor = g.MarketPrice >= 1.0 ? DashboardPalette.Primary : Color.FromArgb(232, 150, 120);
                trendPanel.Invalidate();
            }
            cMoney.Val.Text = Cfg.Money(g.Money);
            cFeed.Val.Text = g.Feed.ToString("N1") + " 公斤";
            cFeed.Cap.Text = "饲料库存  ·  " + g.RecipeShort;
            cFeed.Highlight = g.Pigs.Count > 0 && g.Feed < 10;
            cPen.Val.Text = g.Pigs.Count.ToString() + " / " + g.Capacity.ToString() + " 头   猪圈 Lv." + g.PenLevel.ToString();
            cPen.Cap.Text = g.ManureOverload
                ? "粪污超标 ×" + g.ManureOver.ToString("0.0") + "  ·  抽检 " + g.CheckDaysLeft + " 天后"
                : g.Farm.Name + "  ·  " + g.ManureLvName;
            cPen.Highlight = g.ManureOverload || g.Stopped;
            cRep.Val.Text = g.Reputation.ToString("N0") + " 点";
            lblStageName.Text = g.StageName + "  ·  上限 " + Cfg.PenCapacity[g.StageMaxPen].ToString() + " 头";
            lblStageSub.Text = g.StageDesc;
            lblStageGoal.Text = g.StageHint();
            lblStageGoal.ForeColor = g.StageReady ? DashboardPalette.Opportunity : DashboardPalette.Muted;
            double trend = g.MarketPrice - 1.0;
            string arrow = trend > 0.015 ? "↑" : (trend < -0.015 ? "↓" : "→");
            double ratio = g.PigCornRatio();
            string ratioTag = ratio >= Cfg.RatioHot ? "过热" : (ratio >= Cfg.RatioBreakEven ? "有赚" : (ratio >= Cfg.RatioWarning ? "压线" : "亏损"));
            cPrice.Val.Text = "肉价 ×" + g.MarketPrice.ToString("0.00") + "  " + arrow
                + "\r\n玉 " + g.CornPrice.ToString("0.00") + " 豆 " + g.SoyPrice.ToString("0.00") + "  料 " + Cfg.Money2(g.FeedBuyPrice)
                + "\r\n猪粮比 " + ratio.ToString("0.0") + " " + ratioTag;
            if (ratio < Cfg.RatioWarning) cPrice.Val.ForeColor = DashboardPalette.Risk;
            else if (ratio >= Cfg.RatioHot) cPrice.Val.ForeColor = DashboardPalette.Opportunity;
            else if (trend > 0.015) cPrice.Val.ForeColor = DashboardPalette.Positive;
            else if (trend < -0.015) cPrice.Val.ForeColor = Color.FromArgb(232, 150, 120);
            else cPrice.Val.ForeColor = Color.FromArgb(232, 238, 228);
            cPrice.Highlight = ratio < Cfg.RatioWarning || ratio >= Cfg.RatioHot;
            if (spark != null)
            {
                // 走势线跟着豆粕走：原料行情才是这一栏真正要盯的东西
                spark.Values = g.SoyHistory.Count > 2 ? g.SoyHistory : g.MarketHistory;
                double soyTrend = g.SoyHistory.Count > 1 ? g.SoyPrice - g.SoyHistory[g.SoyHistory.Count - 2] : 0;
                spark.LineColor = soyTrend > 0.02 ? Color.FromArgb(232, 150, 120)
                                 : (soyTrend < -0.02 ? Color.FromArgb(125, 214, 135) : DashboardPalette.Primary);
                spark.Invalidate();
            }

            barClean.Value = g.Cleanliness / 100.0;
            if (g.Cleanliness >= 60) barClean.FillColor = DashboardPalette.Positive;
            else if (g.Cleanliness >= 30) barClean.FillColor = DashboardPalette.Opportunity;
            else barClean.FillColor = Color.FromArgb(229, 83, 75);
            string cleanHint = g.Cleanliness >= 70 ? "干净整洁" : (g.Cleanliness >= 40 ? "有些脏了" : "该打扫了");
            lblClean.Text = "清洁度 " + g.Cleanliness.ToString("0") + "%　·　" + cleanHint;
            lblClean.ForeColor = g.Cleanliness < 40 ? Color.FromArgb(232, 150, 120) : Color.FromArgb(160, 174, 161);

            // 事件卡优先显示正在发生的事，其次才是上门生意；都没有才算风平浪静
            if (g.PendingCard != null)
            {
                cEvent.Cap.Text = "有人递了张纸  ·  待决定";
                cEvent.Val.Text = g.PendingCard.Title;
                cEvent.Val.ForeColor = Color.FromArgb(229, 140, 110);
            }
            else if (g.Disease != null)
            {
                cEvent.Cap.Text = "当前事件  ·  疫情";
                cEvent.Val.Text = g.Disease.Name + "（还剩 " + g.DiseaseDaysLeft + " 天）";
                cEvent.Val.ForeColor = Color.FromArgb(240, 130, 115);
            }
            else if (g.CoverupDaysLeft > 0)
            {
                cEvent.Cap.Text = "当前事件  ·  瞒报中";
                cEvent.Val.Text = "观察期剩 " + g.CoverupDaysLeft + " 天";
                cEvent.Val.ForeColor = Color.FromArgb(240, 176, 96);
            }
            else if (g.LockdownDaysLeft > 0)
            {
                cEvent.Cap.Text = "当前事件  ·  封场";
                cEvent.Val.Text = "封场中（剩 " + g.LockdownDaysLeft + " 天）";
                cEvent.Val.ForeColor = DashboardPalette.Primary;
            }
            else if (g.StormDaysLeft > 0)
            {
                cEvent.Cap.Text = "当前事件  ·  封路中";
                cEvent.Val.Text = "暴雪封路（剩 " + g.StormDaysLeft + " 天）";
                cEvent.Val.ForeColor = DashboardPalette.Primary;
            }
            else if (g.EventKind != 0 && g.EventDaysLeft > 0)
            {
                cEvent.Cap.Text = "当前事件  ·  行情";
                cEvent.Val.Text = g.EventName + "（剩 " + g.EventDaysLeft + " 天）";
                cEvent.Val.ForeColor = g.EventKind == 1 || g.EventKind == 3 || g.EventKind == 6 ? DashboardPalette.Positive : Color.FromArgb(229, 83, 75);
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
            else if (g.LoanOverdueDays >= 10)
            {
                cEvent.Cap.Text = "当前事件  ·  贷款欠息";
                cEvent.Val.Text = "欠息 " + g.LoanOverdueDays + "/" + Cfg.LoanOverdueLimit + " 天，满期银行强平";
                cEvent.Val.ForeColor = Color.FromArgb(240, 130, 115);
            }
            else
            {
                cEvent.Cap.Text = "当前事件";
                cEvent.Val.Text = "风平浪静";
                cEvent.Val.ForeColor = Color.FromArgb(150, 160, 150);
            }

            cEvent.Highlight = g.Disease != null || g.CoverupDaysLeft > 0 || g.LoanOverdueDays >= 10;
            cRep.Highlight = g.Reputation < 40;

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
                lblTableSum.ForeColor = sick > 0 ? Color.FromArgb(232, 150, 120) : DashboardPalette.Muted;
            }

            SyncGrid();
            lblEmpty.Visible = g.Pigs.Count == 0;
            FlushNewAchievements();
        }

        private void PushH(List<double> list, double v)
        {
            list.Add(v);
            while (list.Count > 40) list.RemoveAt(0);
        }

        private void SetKpiSpark(KpiCard card, List<double> hist)
        {
            card.Spark.Values = hist;
            if (hist.Count > 1)
            {
                double d = hist[hist.Count - 1] - hist[hist.Count - 2];
                card.Delta.Text = d > 0.0001 ? "↑" : (d < -0.0001 ? "↓" : "→");
                card.Delta.ForeColor = d > 0.0001 ? DashboardPalette.Positive
                    : (d < -0.0001 ? Color.FromArgb(232, 150, 120) : DashboardPalette.Muted);
            }
            else card.Delta.Text = "";
            card.Spark.Invalidate();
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
                if (a != null) AddFloat("★ " + a.Name, 0, DashboardPalette.Opportunity);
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
                    row.Cells[0].Value = "      " + p.Name;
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
            for (int cell = 0; cell < row.Cells.Count; cell++) row.Cells[cell].ToolTipText = "双击查看「" + p.Name + "」的详情";
            row.Cells[2].Value = p.Weight.ToString("0.0") + " / " + p.Info.TargetWeight.ToString("0") + "kg";
            row.Cells[3].Value = p.Health.ToString("0");
            row.Cells[4].Value = p.Hunger.ToString("0");
            row.Cells[5].Value = p.Emoji + " " + p.StatusText;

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

        // 品种色点与数据进度条，让一行猪的状态不用逐字读也能看清。
        private void GridCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Graphics == null) return;
            if (e.ColumnIndex < 0 || e.ColumnIndex > 4) return;
            DataGridViewRow row = grid.Rows[e.RowIndex];
            Pig p = row.Tag as Pig;
            if (p == null) return;

            if (e.ColumnIndex >= 2)
            {
                double ratio;
                Color tint;
                if (e.ColumnIndex == 2)
                {
                    ratio = p.Info.TargetWeight <= 0 ? 0 : p.Weight / p.Info.TargetWeight;
                    tint = p.IsMature ? DashboardPalette.Positive : DashboardPalette.Primary;
                }
                else if (e.ColumnIndex == 3)
                {
                    ratio = p.Health / 100.0;
                    tint = p.Health < 40 ? DashboardPalette.Risk : (p.Health < 70 ? DashboardPalette.Opportunity : DashboardPalette.Positive);
                }
                else
                {
                    ratio = p.Hunger / 100.0;
                    tint = p.Hunger < 30 ? DashboardPalette.Risk : (p.Hunger < 60 ? DashboardPalette.Opportunity : DashboardPalette.Primary);
                }
                if (ratio < 0) ratio = 0;
                if (ratio > 1) ratio = 1;

                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
                Color textColor = selected ? e.CellStyle.SelectionForeColor : e.CellStyle.ForeColor;
                Rectangle textRect = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + 1, e.CellBounds.Width - 14, e.CellBounds.Height - 7);
                TextRenderer.DrawText(e.Graphics, e.Value == null ? "" : e.Value.ToString(), e.CellStyle.Font, textRect, textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

                Rectangle track = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Bottom - 5, Math.Max(12, e.CellBounds.Width - 18), 2);
                using (SolidBrush tb = new SolidBrush(DashboardPalette.Blend(e.CellStyle.BackColor, tint, 0.18)))
                    e.Graphics.FillRectangle(tb, track);
                int fillWidth = (int)Math.Round(track.Width * ratio);
                if (fillWidth > 0)
                {
                    using (SolidBrush fb = new SolidBrush(tint))
                        e.Graphics.FillRectangle(fb, new Rectangle(track.X, track.Y, fillWidth, track.Height));
                }
                e.Handled = true;
                return;
            }

            if (e.ColumnIndex == 0)
            {
                // v2.8 名字列换卡通猪脸头像：自绘背景+头像+文字并 Handled，避免被默认底色盖住
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                Color tint = p.Info.Tint;
                int cy = e.CellBounds.Top + e.CellBounds.Height / 2;
                int bx = e.CellBounds.Left + 6;
                IconPainter.DrawPigAuto(e.Graphics, new Rectangle(bx, cy - 9, 22, 18), p.Breed, tint, p.Sick);
                bool sel0 = (e.State & DataGridViewElementStates.Selected) != 0;
                Color tc0 = sel0 ? e.CellStyle.SelectionForeColor : e.CellStyle.ForeColor;
                Rectangle tr0 = new Rectangle(e.CellBounds.X + 30, e.CellBounds.Y + 1, e.CellBounds.Width - 36, e.CellBounds.Height - 2);
                TextRenderer.DrawText(e.Graphics, e.Value == null ? "" : e.Value.ToString().TrimStart(), e.CellStyle.Font, tr0, tc0,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                e.Handled = true;
                return;
            }

            Color t = p.Info.Tint;
            int ccy = e.CellBounds.Top + e.CellBounds.Height / 2;
            using (SolidBrush b = new SolidBrush(t))
                e.Graphics.FillEllipse(b, e.CellBounds.Left + 5, ccy - 3, 6, 6);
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
            if (closing || IsDisposed || Disposing) return;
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

        // 关窗顺序：先拦住「还在跑的东西」（计时器、无模式对话框），再存盘，最后才让窗体真的关掉
        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            shuttingDown = true;
            try { if (tick != null) tick.Stop(); }
            catch { }
            if (e.Cancel)
            {
                // 有人取消了关闭：把运行原样恢复
                shuttingDown = false;
                try { if (tick != null) tick.Start(); }
                catch { }
                return;
            }
            try { if (g != null) DoSave(false); }
            catch { }
        }

        private void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            // 关窗过程里拆子窗口不安全（底层句柄正在销毁），必须等 Closed 之后再收
            StopRuntime();
        }

        private void StopRuntime()
        {
            if (closing) return;
            closing = true;
            shuttingDown = true;
            try { if (tick != null) tick.Stop(); }
            catch { }
            try { if (floatTimer != null) floatTimer.Stop(); }
            catch { }
            try
            {
                if (cardDlg != null)
                {
                    EventCardDialog d = cardDlg;
                    cardDlg = null;
                    // 先脱离主窗体：它随主窗体一起被销毁，再被 Close 一次就会炸「已释放的对象」
                    try { if (d.Owner != null) d.Owner = null; } catch { }
                    if (!d.IsDisposed) d.Close();
                }
            }
            catch { }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) StopRuntime();
            base.Dispose(disposing);
        }

        public bool TimerRunning { get { return tick != null && tick.Enabled; } }
        public bool IsPausedForCard { get { return cardResume || cardDlg != null; } }

        // UiProbe 里窗体是 Show() 出来的：Close 之后把关闭流程再跑一次，让探针能验「关得干净」
        public void RunClosingForProbe()
        {
            OnFormClosing(this, new FormClosingEventArgs(CloseReason.UserClosing, false));
        }

        private void FlushLog()
        {
            if (closing || IsDisposed || Disposing) return;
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
            if (text.IndexOf("【行情】") >= 0 || text.IndexOf("【市场】") >= 0) c = DashboardPalette.Primary;
            else if (text.IndexOf("【疫情】") >= 0 || text.IndexOf("【治安】") >= 0 || text.IndexOf("【天气】") >= 0) c = Color.FromArgb(230, 120, 110);
            else if (text.IndexOf("【喜事】") >= 0 || text.IndexOf("【荣誉】") >= 0) c = DashboardPalette.Opportunity;
            else if (text.IndexOf("出栏") >= 0 || text.IndexOf("产仔") >= 0) c = DashboardPalette.Positive;

            log.Append(text, c);
        }
    }
}
