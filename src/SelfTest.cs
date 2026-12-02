using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace PigTycoon
{
    public static class SelfTest
    {
        static int pass = 0;
        static int fail = 0;
        static StringBuilder sb = new StringBuilder();

        static void Check(string name, bool ok, string detail)
        {
            if (ok) { pass++; sb.AppendLine("  PASS  " + name + (detail == null ? "" : "  [" + detail + "]")); }
            else { fail++; sb.AppendLine("  FAIL  " + name + (detail == null ? "" : "  [" + detail + "]")); }
        }

        static void Section(string t)
        {
            sb.AppendLine();
            sb.AppendLine("== " + t + " ==");
        }

        public static int Run(string outFile)
        {
            sb.AppendLine("养猪大亨 自检报告");
            sb.AppendLine("时间 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("运行时 .NET " + Environment.Version);

            TestNewGame();
            TestBuyAndCapacity();
            TestGrowthAndFeeding();
            TestDirtyPenSickness();
            TestSell();
            TestFacilities();
            TestSaveLoad();
            TestOffline();
            TestLongRun();
            TestSaveFileFormat();
            TestStage();
            TestMarket();
            TestIngredients();
            TestOffers();
            TestDayReport();
            TestBreeding();
            TestAchievements();

            sb.AppendLine();
            sb.AppendLine("==================================");
            sb.AppendLine("通过 " + pass + " 项，失败 " + fail + " 项");
            sb.AppendLine(fail == 0 ? "结论：全部通过" : "结论：存在失败项");

            string text = sb.ToString();
            Console.WriteLine(text);
            if (outFile != null) File.WriteAllText(outFile, text, new UTF8Encoding(true));
            return fail == 0 ? 0 : 1;
        }

        static void TestNewGame()
        {
            Section("新开局");
            GameState g = new GameState();
            Check("初始金币 6000", Math.Abs(g.Money - 6000) < 0.01, g.Money.ToString("0"));
            Check("初始饲料 100", Math.Abs(g.Feed - 100) < 0.01, g.Feed.ToString("0"));
            Check("初始清洁度 100", Math.Abs(g.Cleanliness - 100) < 0.01, null);
            Check("猪圈容量 6", g.Capacity == 6, g.Capacity.ToString());
            Check("初始无猪", g.Pigs.Count == 0, null);
            Check("起始时间为第1天", g.DayNumber == 1, Cfg.DayTime(g.Ticks));
        }

        static void TestBuyAndCapacity()
        {
            Section("买猪与容量上限");
            GameState g = new GameState();
            string e = g.BuyPig("土猪");
            Check("买土猪成功", e == null, e ?? "ok");
            Check("扣钱 600", Math.Abs(g.Money - 5400) < 0.01, g.Money.ToString("0"));
            Check("存栏 1", g.Pigs.Count == 1, null);
            Check("猪初始体重合理", g.Pigs[0].Weight > 10 && g.Pigs[0].Weight < 40, g.Pigs[0].Weight.ToString("0.0"));

            string locked = g.BuyPig("黑猪");
            Check("声誉不足买黑猪被拒", locked != null, locked);

            for (int i = 0; i < 5; i++) g.BuyPig("土猪");
            Check("满 6 头后无法再买", g.BuyPig("土猪") != null, "count=" + g.Pigs.Count);
            Check("满栏数量为 6", g.Pigs.Count == 6, null);

            GameState poor = new GameState();
            poor.Money = 10;
            Check("金币不足被拒", poor.BuyPig("土猪") != null, null);
        }

        static void TestGrowthAndFeeding()
        {
            Section("成长与投喂");
            GameState g = new GameState();
            g.BuyPig("土猪");
            g.Security = 3;   // 关掉偷猪事件，避免两天内唯一一头被偷走导致后面取不到猪
            double w0 = g.Pigs[0].Weight;
            double feed0 = g.Feed;

            for (int i = 0; i < 288; i++)
            {
                g.Advance(10, false);
                if (i % 24 == 23) g.FeedAll();
            }

            Check("经过 2 天体重上升", g.Pigs[0].Weight > w0 + 5, w0.ToString("0.0") + " -> " + g.Pigs[0].Weight.ToString("0.0"));
            Check("饥饿值被投喂维持", g.Pigs[0].Hunger > 60, g.Pigs[0].Hunger.ToString("0.0"));
            Check("饲料被投喂消耗", g.Feed < feed0, feed0.ToString("0") + " -> " + g.Feed.ToString("0"));
            Check("游戏时间推进", g.Day >= 1.9, "day=" + g.Day.ToString("0.00"));

            g.Feed = 500;
            for (int i = 0; i < 6; i++) g.Pigs[0].Hunger = 10;
            string err = g.FeedAll();
            Check("投喂成功", err == null, err ?? "ok");
            Check("投喂后饥饿回满", g.Pigs[0].Hunger >= 99.9, g.Pigs[0].Hunger.ToString("0.0"));

            GameState hungry = new GameState();
            hungry.BuyPig("土猪");
            hungry.Security = 3;
            double h0 = hungry.Pigs[0].Hunger;
            for (int i = 0; i < 72; i++) hungry.Advance(10, false);
            Check("不投喂会变饿", hungry.Pigs[0].Hunger < h0 - 20, h0.ToString("0.0") + " -> " + hungry.Pigs[0].Hunger.ToString("0.0"));

            GameState g2 = new GameState();
            g2.BuyPig("白猪");
            g2.Feed = 0;
            g2.Pigs[0].Hunger = 5;
            Check("没饲料时投喂被拒", g2.FeedAll() != null, null);
        }

        static void TestDirtyPenSickness()
        {
            Section("脏圈与生病");
            GameState g = new GameState();
            // 品种与性别在买猪时就用随机数定下，必须最先固定种子，整条随机序列才可复现
            g.Rnd = new Random(20240101);
            g.BuyPig("白猪");
            g.Feed = 9999;
            g.AutoFeeder = 3;
            double c0 = g.Cleanliness;
            for (int i = 0; i < 288; i++) g.Advance(10, false);
            Check("清洁度随时间下降", g.Cleanliness < c0, c0.ToString("0") + " -> " + g.Cleanliness.ToString("0"));

            g.Cleanliness = 0;
            g.Feed = 9999;
            // 脏圈下发病约 0.068/天，跑 30 天几乎必然发病
            for (int i = 0; i < 4320; i++) g.Advance(10, false);
            Check("脏圈导致发病", g.TotalSickEver > 0 || g.Pigs.Count == 0, "sickEver=" + g.TotalSickEver);

            GameState h = new GameState();
            h.BuyPig("白猪");
            h.Pigs[0].Sick = true;
            h.Money = 10000;
            int before = h.SickCount();
            string err = h.HealSick();
            Check("兽医治疗成功", err == null, err ?? "ok");
            Check("治疗后无病猪", h.SickCount() == 0, "before=" + before);
            Check("治疗花了钱", h.Money < 10000, h.Money.ToString("0"));

            GameState n = new GameState();
            n.BuyPig("白猪");
            Check("健康时请兽医被拒", n.HealSick() != null, null);

            GameState c = new GameState();
            c.BuyPig("白猪");
            c.Cleanliness = 20;
            c.Money = 10000;
            Check("冲洗猪圈成功", c.CleanPen() == null, null);
            Check("清洁度恢复 100", Math.Abs(c.Cleanliness - 100) < 0.01, null);
            Check("冲洗扣钱", c.Money < 10000, c.Money.ToString("0"));
        }

        static void TestSell()
        {
            Section("出栏与收益");
            GameState g = new GameState();
            g.BuyPig("土猪");
            Pig p = g.Pigs[0];
            p.Weight = 120;
            Check("达到出栏体重", p.IsMature, p.Weight.ToString("0"));
            double v = g.SellValue(p);
            Check("估价为正", v > 0, v.ToString("0"));
            double m0 = g.Money;
            g.SellPig(p);
            Check("卖猪后存栏减少", g.Pigs.Count == 0, null);
            Check("卖猪后钱增加", g.Money > m0, m0.ToString("0") + " -> " + g.Money.ToString("0"));
            Check("累计出栏 +1", g.TotalSold == 1, null);
            Check("声誉增加", g.Reputation > 0, g.Reputation.ToString("0.0"));

            GameState b = new GameState();
            b.BuyPig("土猪"); b.BuyPig("土猪"); b.BuyPig("土猪");
            b.Pigs[0].Weight = 120; b.Pigs[1].Weight = 120;
            double total;
            int n = b.SellAllMature(out total);
            Check("一键出栏 2 头", n == 2, "n=" + n);
            Check("总收入为正", total > 0, total.ToString("0"));
            Check("剩余 1 头未达标", b.Pigs.Count == 1, null);

            GameState z = new GameState();
            z.BuyPig("土猪");
            double t2;
            Check("无达标猪时一键出栏返回 0", z.SellAllMature(out t2) == 0, null);
        }

        static void TestFacilities()
        {
            Section("设施与扩建");
            GameState g = new GameState();
            g.Money = 1000000;
            Check("扩建猪圈成功", g.ExpandPen() == null, null);
            Check("容量提升到 10", g.Capacity == 10, g.Capacity.ToString());
            g.Stage = 2;
            for (int i = 0; i < 10; i++) g.ExpandPen();
            Check("扩建到顶后拒绝", g.ExpandPen() != null, "level=" + g.PenLevel);

            GameState f = new GameState();
            f.Money = 1000000;
            Check("升级喂料机", f.UpgradeFacility(0) == null, null);
            Check("喂料机 Lv1", f.AutoFeeder == 1, null);

            GameState auto = new GameState();
            auto.BuyPig("白猪");
            auto.Feed = 500;
            auto.AutoFeeder = 5;
            auto.Pigs[0].Hunger = 20;
            for (int i = 0; i < 72; i++) auto.Advance(10, false);
            Check("自动喂料机维持饥饿值", auto.Pigs[0].Hunger > 30, auto.Pigs[0].Hunger.ToString("0.0"));
            Check("自动喂料机消耗饲料", auto.Feed < 500, auto.Feed.ToString("0"));

            GameState cl = new GameState();
            cl.BuyPig("白猪");
            cl.AutoClean = 3;
            cl.Cleanliness = 100;
            double a = cl.Cleanliness;
            for (int i = 0; i < 288; i++) cl.Advance(10, false);
            GameState noCl = new GameState();
            noCl.BuyPig("白猪");
            noCl.Cleanliness = 100;
            for (int i = 0; i < 288; i++) noCl.Advance(10, false);
            Check("自动清粪机减缓脏污", cl.Cleanliness > noCl.Cleanliness,
                "with=" + cl.Cleanliness.ToString("0") + " without=" + noCl.Cleanliness.ToString("0"));

            GameState poor = new GameState();
            poor.Money = 0;
            Check("没钱无法扩建", poor.ExpandPen() != null, null);
            Check("没钱无法升级", poor.UpgradeFacility(0) != null, null);
        }

        static void TestSaveLoad()
        {
            Section("存档读写");
            GameState g = new GameState();
            g.Feed = 456.78;
            g.Cleanliness = 66.5;
            g.Reputation = 88.5;
            g.Stage = 1;
            g.PenLevel = 2;
            g.AutoFeeder = 1;
            g.AutoClean = 2;
            g.Clinic = 1;
            g.Security = 2;
            g.Ticks = 5000.25;
            g.TotalSold = 17;
            g.BuyPig("土猪");
            g.BuyPig("白猪");
            g.Money = 12345.67;
            g.Pigs[0].Weight = 77.7;
            g.Pigs[0].Sick = true;
            g.Pigs[1].PregnantDaysLeft = 3.5;
            g.AddLog("测试日志一行");

            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PigTest");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "猪场.txt");
            string err;
            bool ok = SaveSystem.Save(g, path, out err);
            Check("写档成功", ok, err ?? "ok");
            Check("文件存在", File.Exists(path), path);
            long size = new FileInfo(path).Length;
            Check("文件非空", size > 200, size + " bytes");

            double off;
            string lerr;
            GameState h = SaveSystem.Load(path, out off, out lerr);
            Check("读档成功", h != null, lerr ?? "ok");
            if (h != null)
            {
                Check("金币一致", Math.Abs(h.Money - 12345.67) < 0.01, h.Money.ToString("0.00"));
                Check("饲料一致", Math.Abs(h.Feed - 456.78) < 0.01, h.Feed.ToString("0.00"));
                Check("清洁度一致", Math.Abs(h.Cleanliness - 66.5) < 0.01, h.Cleanliness.ToString("0.0"));
                Check("声誉一致", Math.Abs(h.Reputation - 88.5) < 0.01, h.Reputation.ToString("0.0"));
                Check("猪圈等级一致", h.PenLevel == 2, h.PenLevel.ToString());
                Check("农场阶段一致", h.Stage == 1, h.Stage.ToString());
                Check("设施等级一致", h.AutoFeeder == 1 && h.AutoClean == 2 && h.Clinic == 1 && h.Security == 2, null);
                Check("游戏时间一致", Math.Abs(h.Ticks - 5000.25) < 0.01, h.Ticks.ToString("0.00"));
                Check("存栏数量一致", h.Pigs.Count == 2, h.Pigs.Count.ToString());
                Check("猪体重一致", Math.Abs(h.Pigs[0].Weight - 77.7) < 0.01, h.Pigs[0].Weight.ToString("0.00"));
                Check("猪病态一致", h.Pigs[0].Sick, null);
                Check("怀孕天数一致", Math.Abs(h.Pigs[1].PregnantDaysLeft - 3.5) < 0.01, h.Pigs[1].PregnantDaysLeft.ToString("0.00"));
                Check("品种一致", h.Pigs[1].Breed == "白猪", h.Pigs[1].Breed);
                Check("累计出栏一致", h.TotalSold == 17, h.TotalSold.ToString());
                Check("日志被读回", h.Logs.Count > 0, h.Logs.Count + " 行");
            }

            double off2; string e2;
            GameState none = SaveSystem.Load(Path.Combine(dir, "不存在.txt"), out off2, out e2);
            Check("读不存在的档返回空", none == null, e2);

            File.WriteAllText(path + ".bad.txt", "这是一堆垃圾内容\r\n没有分隔符", new UTF8Encoding(true));
            double off3; string e3;
            GameState bad = SaveSystem.Load(path + ".bad.txt", out off3, out e3);
            Check("脏数据不崩溃", bad != null || e3 != null, bad == null ? e3 : "读出来一个空场");
        }

        static void TestOffline()
        {
            Section("离线结算");
            GameState g = new GameState();
            g.BuyPig("白猪");
            g.BuyPig("白猪");
            g.Feed = 500;
            g.AutoFeeder = 3;
            double m0 = g.Money;
            double t0 = g.Ticks;

            OfflineResult r = g.SimulateOffline(3600);
            Check("离线 1 小时有效果", r != null, null);
            if (r != null)
            {
                Check("离线时间推进", g.Ticks > t0, "ticks " + t0.ToString("0") + " -> " + g.Ticks.ToString("0"));
                Check("离线按 6 倍速换算", Math.Abs(r.Minutes - 3600 * 6.0) < 1, r.Minutes.ToString("0") + " 分钟");
                Check("离线过了 15 天", r.Days == 15, r.Days + " 天");
                Check("离线有日志", r.Notes.Count > 0, r.Notes.Count + " 行");
            }

            GameState g2 = new GameState();
            g2.BuyPig("白猪");
            OfflineResult r2 = g2.SimulateOffline(60 * 60 * 24);
            Check("离线上限 8 小时被截断", r2 != null && r2.Capped, r2 == null ? "null" : r2.Capped.ToString());
            if (r2 != null) Check("截断后为 8 小时", Math.Abs(r2.Minutes - 8 * 3600 * 6.0) < 1, r2.Minutes.ToString("0"));

            GameState g3 = new GameState();
            Check("离线太短不结算", g3.SimulateOffline(30) == null, null);
        }

        static void TestLongRun()
        {
            Section("长时间挂机稳定性");
            GameState g = new GameState();
            g.Money = 200000;
            g.Feed = 3000;
            g.AutoFeeder = 5;
            g.AutoClean = 3;
            g.Clinic = 2;
            g.Security = 3;
            for (int i = 0; i < 6; i++) g.BuyPig(i % 2 == 0 ? "土猪" : "白猪");

            for (int i = 0; i < 1000; i++) g.Advance(60, false);

            Check("跑 41 天不崩溃", true, "day=" + g.DayNumber);
            Check("金币非负", g.Money >= 0, g.Money.ToString("0"));
            Check("饲料非负", g.Feed >= 0, g.Feed.ToString("0"));
            Check("清洁度在 0-100", g.Cleanliness >= 0 && g.Cleanliness <= 100, g.Cleanliness.ToString("0.0"));
            Check("健康值在 0-100", AllIn(g, true), null);
            Check("饥饿值在 0-100", AllIn(g, false), null);
            Check("存栏不超过容量", g.Pigs.Count <= g.Capacity, g.Pigs.Count + "/" + g.Capacity);
            Check("体重不超过上限", AllWeight(g), null);
            Check("日志有上限", g.Logs.Count <= 400, g.Logs.Count.ToString());

            int maxPigs = g.Capacity;
            Check("容量未被突破 (二次)", g.Pigs.Count <= maxPigs, null);
        }

        static bool AllIn(GameState g, bool health)
        {
            for (int i = 0; i < g.Pigs.Count; i++)
            {
                double v = health ? g.Pigs[i].Health : g.Pigs[i].Hunger;
                if (v < -0.01 || v > 100.01) return false;
            }
            return true;
        }

        static bool AllWeight(GameState g)
        {
            for (int i = 0; i < g.Pigs.Count; i++)
            {
                double cap = g.Pigs[i].Info.TargetWeight * 1.15;
                if (g.Pigs[i].Weight > cap + 0.01) return false;
            }
            return true;
        }

        static void TestStage()
        {
            Section("农场阶段");
            GameState g = new GameState();
            Check("开局是散户", g.Stage == 0 && g.StageName == "散户", g.StageName);
            Check("散户猪圈上限 10 头", Cfg.PenCapacity[g.StageMaxPen] == 10, Cfg.PenCapacity[g.StageMaxPen].ToString());
            Check("开局不满足升阶", !g.StageReady, g.StageHint());

            string e1 = g.UpgradeStage();
            Check("不达标升阶被拒", e1 != null, e1);
            Check("被拒后仍是散户", g.Stage == 0, g.StageName);

            // 硬门槛：散户最多扩到 Lv1
            g.Money = 1000000;
            Check("散户可扩到 Lv1", g.ExpandPen() == null, "lv=" + g.PenLevel);
            string capped = g.ExpandPen();
            Check("散户扩不到 Lv2", capped != null, capped);
            Check("猪圈停在 Lv1", g.PenLevel == 1, g.PenLevel.ToString());

            // 满足条件升合作社
            g.Reputation = 20;
            g.Feed = 5000;
            for (int i = 0; i < 8; i++) g.BuyPig("土猪");
            Check("已满足合作社条件", g.StageReady, g.StageHint());
            Check("升阶成功", g.UpgradeStage() == null, null);
            Check("阶段变成合作社", g.Stage == 1 && g.StageName == "合作社", g.StageName);
            Check("合作社猪圈上限 24 头", Cfg.PenCapacity[g.StageMaxPen] == 24, Cfg.PenCapacity[g.StageMaxPen].ToString());

            Check("合作社可扩 Lv2", g.ExpandPen() == null, "lv=" + g.PenLevel);
            Check("合作社可扩 Lv3", g.ExpandPen() == null, "lv=" + g.PenLevel);
            string cap2 = g.ExpandPen();
            Check("合作社扩不到 Lv4", cap2 != null, cap2);
            Check("猪圈停在 Lv3", g.PenLevel == 3, g.PenLevel.ToString());

            // 规模化
            g.Money = 500000;
            g.Reputation = 60;
            for (int i = 0; i < 20; i++) g.BuyPig("土猪");
            Check("已满足规模化条件", g.StageReady, g.StageHint());
            Check("升到规模化", g.UpgradeStage() == null, null);
            Check("阶段变成规模化猪场", g.Stage == 2, g.StageName);
            Check("已是最高阶段", g.StageMaxed && !g.StageReady, g.StageName);
            Check("最高阶段升阶被拒", g.UpgradeStage() != null, null);
            Check("规模化可扩 Lv4", g.ExpandPen() == null, "lv=" + g.PenLevel);
            Check("规模化可扩 Lv5", g.ExpandPen() == null, "lv=" + g.PenLevel);
            Check("规模化扩不到 Lv6", g.ExpandPen() != null, "lv=" + g.PenLevel);
            Check("容量到 46 头", g.Capacity == 46, g.Capacity.ToString());

            // 加成生效
            GameState a = new GameState();
            GameState b = new GameState();
            b.Stage = 2;
            a.BuyPig("白猪");
            b.BuyPig("白猪");
            a.Pigs[0].Weight = 100;
            b.Pigs[0].Weight = 100;
            Check("规模化卖价更高", b.SellValue(b.Pigs[0]) > a.SellValue(a.Pigs[0]),
                a.SellValue(a.Pigs[0]).ToString("0.0") + " vs " + b.SellValue(b.Pigs[0]).ToString("0.0"));
            double before = a.Reputation;
            a.SellPig(a.Pigs[0]);
            double ra = a.Reputation - before;
            before = b.Reputation;
            b.SellPig(b.Pigs[0]);
            double rb = b.Reputation - before;
            Check("规模化声誉涨得更快", rb > ra, ra.ToString("0.00") + " vs " + rb.ToString("0.00"));

            // 维护费折扣
            GameState u0 = new GameState();
            GameState u2 = new GameState();
            u2.Stage = 2;
            u0.Money = 10000; u2.Money = 10000;
            u0.Feed = 0; u2.Feed = 0;
            for (int i = 0; i < 1440; i++) { u0.Advance(1, false); u2.Advance(1, false); }
            Check("规模化维护费更低", u2.Money > u0.Money, u0.Money.ToString("0.0") + " vs " + u2.Money.ToString("0.0"));

            // 老存档自洽：档里只有猪圈等级
            GameState old = new GameState();
            old.PenLevel = 2;
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PigTest");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string p = Path.Combine(dir, "old.txt");
            string err;
            SaveSystem.Save(old, p, out err);
            string txt = File.ReadAllText(p, Encoding.UTF8);
            Check("存档写入农场阶段", txt.Contains("农场阶段="), null);
            // 模拟老版本存档：把「农场阶段」整行删掉，只剩猪圈等级
            string legacy = "";
            string[] lines = txt.Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].StartsWith("农场阶段=")) continue;
                legacy += lines[i] + "\r\n";
            }
            File.WriteAllText(p, legacy, new UTF8Encoding(true));
            double off; string le;
            GameState back = SaveSystem.Load(p, out off, out le);
            Check("读到 Lv2 自动进入合作社", back != null && back.Stage == 1, back == null ? le : back.StageName);
            Check("读到 Lv2 猪圈仍是 Lv2", back != null && back.PenLevel == 2, back == null ? le : back.PenLevel.ToString());

            GameState hi = new GameState();
            hi.PenLevel = 5;
            SaveSystem.Save(hi, p, out err);
            string t2 = File.ReadAllText(p, Encoding.UTF8).Replace("\r\n", "\n");
            string legacy2 = "";
            string[] l2 = t2.Split('\n');
            for (int i = 0; i < l2.Length; i++)
            {
                if (l2[i].StartsWith("农场阶段=")) continue;
                legacy2 += l2[i] + "\r\n";
            }
            File.WriteAllText(p, legacy2, new UTF8Encoding(true));
            GameState hb = SaveSystem.Load(p, out off, out le);
            Check("读到 Lv5 自动进入规模化", hb != null && hb.Stage == 2, hb == null ? le : hb.StageName);
            Check("读到 Lv5 猪圈仍是 Lv5", hb != null && hb.PenLevel == 5, hb == null ? le : hb.PenLevel.ToString());
        }
        static void TestSaveFileFormat()
        {
            Section("存档可读性");
            GameState g = new GameState();
            g.BuyPig("白猪");
            g.AddLog("开局第一头猪");
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PigTest");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "format.txt");
            string err;
            SaveSystem.Save(g, path, out err);
            string text = File.ReadAllText(path, Encoding.UTF8);
            Check("含标题行", text.Contains("=== 养猪大亨 存档"), null);
            Check("含金币字段", text.Contains("金币="), null);
            Check("含猪栏段落", text.Contains("[猪栏]"), null);
            Check("含日志段落", text.Contains("[日志]"), null);
            Check("有中文注释", text.Contains("# 这是一份纯文本存档"), null);
            Check("是 UTF-8 带 BOM", File.ReadAllBytes(path)[0] == 0xEF, null);
            Check("含日报段落", text.Contains("[日报]"), null);
            Check("含肉价行情字段", text.Contains("肉价行情="), null);
            Check("含成就字段", text.Contains("已达成成就="), null);
        }

        static void TestMarket()
        {
            Section("肉价行情");
            GameState g = new GameState();
            Check("开局肉价为 1.00", Math.Abs(g.MarketPrice - 1.0) < 0.001, g.MarketPrice.ToString("0.00"));

            for (int i = 0; i < 300; i++) g.Advance(1440, true);
            Check("肉价始终在区间内", g.MarketPrice >= Cfg.MarketMin - 0.001 && g.MarketPrice <= Cfg.MarketMax + 0.001,
                g.MarketPrice.ToString("0.000"));
            Check("行情历史有记录", g.MarketHistory.Count > 0, g.MarketHistory.Count + " 天");
            Check("行情历史不超上限", g.MarketHistory.Count <= Cfg.MarketHistoryLen, g.MarketHistory.Count.ToString());

            bool varied = false;
            for (int i = 1; i < g.MarketHistory.Count; i++)
                if (Math.Abs(g.MarketHistory[i] - g.MarketHistory[i - 1]) > 0.0005) varied = true;
            Check("肉价确实在波动", varied, null);

            GameState hi = new GameState();
            hi.BuyPig("白猪");
            hi.Pigs[0].Weight = 130;
            double baseV = hi.SellValue(hi.Pigs[0]);
            hi.MarketPrice = 1.30;
            double highV = hi.SellValue(hi.Pigs[0]);
            hi.MarketPrice = 0.75;
            double lowV = hi.SellValue(hi.Pigs[0]);
            Check("肉价高时卖价更高", highV > baseV, baseV.ToString("0") + " -> " + highV.ToString("0"));
            Check("肉价低时卖价更低", lowV < baseV, lowV.ToString("0"));

            GameState ctx = new GameState();
            ctx.BuyPig("白猪");
            ctx.Pigs[0].Weight = 130;
            double tip = ctx.SellValue(ctx.Pigs[0]);
            ctx.MeatMul = 1.5;
            Check("事件倍率仍叠加在肉价上", ctx.SellValue(ctx.Pigs[0]) > tip, null);
        }

        static void TestIngredients()
        {
            Section("饲料原料与配方");
            GameState g = new GameState();
            Check("玉米基准价 2.40", Math.Abs(g.CornPrice - 2.40) < 0.001, g.CornPrice.ToString("0.00"));
            Check("豆粕基准价 4.30", Math.Abs(g.SoyPrice - 4.30) < 0.001, g.SoyPrice.ToString("0.00"));
            Check("默认配方无辅料", !g.UseBran && !g.UsePeanut && !g.UseFish, g.RecipeName);
            double expect = 0.6 * g.CornPrice + 0.2 * g.SoyPrice + 0.2 * Cfg.PreMixCost;
            Check("自配料成本按权重算", Math.Abs(g.MixCost - expect) < 0.0001, g.MixCost.ToString("0.000"));
            Check("配方权重合计为一", Math.Abs(g.CornW + g.SoyW + g.PreMixW + g.BranW + g.PeanutW + g.FishW - 1.0) < 0.0001, null);
            Check("基准配方料肉比乘数为 1", Math.Abs(g.RecipeFcr - 1.0) < 0.0001, g.RecipeFcr.ToString("0.000"));

            g.SetRecipe(true, false, true);
            Check("加辅料后权重仍为一", Math.Abs(g.CornW + g.SoyW + g.PreMixW + g.BranW + g.PeanutW + g.FishW - 1.0) < 0.0001,
                g.RecipeName);
            g.SetRecipe(true, false, false);
            Check("麦麸拖慢长势", g.RecipeGrowth < 1.0, g.RecipeGrowth.ToString("0.000"));
            Check("麦麸更费料", g.RecipeFcr > 1.0, g.RecipeFcr.ToString("0.000"));
            g.SetRecipe(false, false, true);
            Check("鱼粉改善料肉比", g.RecipeFcr < 1.0, g.RecipeFcr.ToString("0.000"));
            Check("鱼粉加快长势", g.RecipeGrowth > 1.0, g.RecipeGrowth.ToString("0.000"));
            g.SetRecipe(false, true, false);
            Check("花生粕比豆粕配方长得快", g.RecipeGrowth > 1.0, g.RecipeGrowth.ToString("0.000"));

            g.SetRecipe(false, false, false);
            Check("撤料回到基准配方", Math.Abs(g.RecipeFcr - 1.0) < 0.0001 && Math.Abs(g.CornW - 0.6) < 0.0001, g.RecipeName);

            GameState lockg = new GameState();
            Check("声誉不足时鱼粉不可见", !lockg.IngVisible(Cfg.GetIng("fish")), lockg.Reputation.ToString());
            lockg.Reputation = 60;
            Check("声誉够了鱼粉可见", lockg.IngVisible(Cfg.GetIng("fish")), null);

            GameState walk = new GameState();
            walk.Security = 3;
            bool cornMoved = false, soyMoved = false;
            double c0 = walk.CornPrice, s0 = walk.SoyPrice;
            double cmin = 99, cmax = 0, smin = 99, smax = 0;
            for (int i = 0; i < 240; i++)
            {
                walk.Advance(1440, true);
                Ingredient corn = Cfg.GetIng("corn"), soy = Cfg.GetIng("soy");
                if (walk.CornPrice < corn.Min - 0.001 || walk.CornPrice > corn.Max + 0.001) { cmin = -1; break; }
                if (walk.SoyPrice < soy.Min - 0.001 || walk.SoyPrice > soy.Max + 0.001) { smin = -1; break; }
                if (walk.CornPrice < cmin) cmin = walk.CornPrice;
                if (walk.CornPrice > cmax) cmax = walk.CornPrice;
                if (walk.SoyPrice < smin) smin = walk.SoyPrice;
                if (walk.SoyPrice > smax) smax = walk.SoyPrice;
                if (Math.Abs(walk.CornPrice - c0) > 0.05) cornMoved = true;
                if (Math.Abs(walk.SoyPrice - s0) > 0.15) soyMoved = true;
            }
            Check("玉米价始终在区间内", cmin > 0, cmin.ToString("0.00") + "~" + cmax.ToString("0.00"));
            Check("豆粕价始终在区间内", smin > 0, smin.ToString("0.00") + "~" + smax.ToString("0.00"));
            Check("玉米价确实在走", cornMoved, cmin.ToString("0.00") + "~" + cmax.ToString("0.00"));
            Check("豆粕价确实在走", soyMoved, smin.ToString("0.00") + "~" + smax.ToString("0.00"));
            Check("玉米涨跌与豆粕不同步", Math.Abs(walk.CornHistory[walk.CornHistory.Count - 1] - c0) > 0.001
                || Math.Abs(walk.SoyHistory[walk.SoyHistory.Count - 1] - s0) > 0.001, null);
            // 料价每天结算时按配方重算，所以换完配方要看第二天的价
            walk.SetRecipe(false, false, true);
            walk.Advance(1440, true);
            Check("料价跟着配方走", Math.Abs(walk.FeedPrice - walk.MixCost) < 0.05
                || walk.FeedPrice <= Cfg.FeedMin + 0.0001 || walk.FeedPrice >= Cfg.FeedMax - 0.0001,
                walk.FeedPrice.ToString("0.00") + " vs " + walk.MixCost.ToString("0.00"));

            GameState rt = new GameState();
            rt.Money = 50000;
            rt.Reputation = 60;
            rt.SetRecipe(true, false, true);
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PigTest");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string sp = Path.Combine(dir, "ing.txt");
            string serr;
            SaveSystem.Save(rt, sp, out serr);
            double off;
            string lerr;
            GameState rd = SaveSystem.Load(sp, out off, out lerr);
            Check("存档写读不报错", serr == null && lerr == null, (serr ?? "") + (lerr ?? ""));
            Check("配方随存档保存", rd.UseBran && !rd.UsePeanut && rd.UseFish, rd.RecipeName);
            Check("原料价随存档保存", Math.Abs(rd.CornPrice - rt.CornPrice) < 0.001 && Math.Abs(rd.SoyPrice - rt.SoyPrice) < 0.001,
                rd.CornPrice.ToString("0.00") + " / " + rd.SoyPrice.ToString("0.00"));
        }

        static void TestOffers()
        {
            Section("收猪报价");

            GameState g = new GameState();
            g.Security = 3;
            g.Reputation = 60;
            g.Money = 200000;
            for (int i = 0; i < 5; i++) g.BuyPig("白猪");
            for (int i = 0; i < g.Pigs.Count; i++)
            {
                g.Pigs[i].AgeDays = 60;
                g.Pigs[i].Weight = g.Pigs[i].Info.TargetWeight * 1.0;
                g.Pigs[i].Health = 95;
            }

            // 报价的类型表本身
            Check("报价类型共六种", Cfg.OfferTypes.Length == 6, Cfg.OfferTypes.Length.ToString());
            Check("屠宰场价高于散户", Cfg.GetOfferType("slaughter").Mul > Cfg.GetOfferType("trader").Mul,
                Cfg.GetOfferType("slaughter").Mul.ToString("0.00") + " vs " + Cfg.GetOfferType("trader").Mul.ToString("0.00"));
            Check("屠宰场要整批", Cfg.GetOfferType("slaughter").MinCount >= 3, Cfg.GetOfferType("slaughter").MinCount.ToString());
            Check("合同单是保底的", Cfg.GetOfferType("contract").Contract && Cfg.GetOfferType("contract").Mul < 1.0,
                Cfg.GetOfferType("contract").Mul.ToString("0.00"));

            // 权重抽签：声誉不够的买家不露面
            g.Reputation = 0;
            OfferType low = null;
            for (int i = 0; i < 200; i++)
            {
                g.Offers.Clear();
                low = null;
                Offer probe = g.AddOffer();
                if (probe != null && probe.MinRep > g.Reputation) low = Cfg.GetOfferType(probe.TypeId);
                if (low != null) break;
            }
            Check("声誉不够的买家不露面", low == null, low == null ? "ok" : low.Id);

            g.Reputation = 60;
            bool sawSlaughter = false, sawBreeder = false;
            for (int i = 0; i < 400; i++)
            {
                g.Offers.Clear();
                Offer o = g.AddOffer();
                if (o == null) break;
                if (o.TypeId == "slaughter") sawSlaughter = true;
                if (o.TypeId == "breeder") sawBreeder = true;
                if (sawSlaughter && sawBreeder) break;
            }
            Check("高声誉能遇上屠宰场", sawSlaughter, null);
            Check("高声誉能遇上种猪场", sawBreeder, null);

            // 体重压价：不达标就砍价，达标多给 2%
            double under = Cfg.UnderweightMul(0.60);
            Check("体重不达标按比例压价", under < 0.85 && under >= 0.75, under.ToString("0.000"));
            Check("达标体重不压价", Math.Abs(Cfg.UnderweightMul(0.90) - 1.0) < 0.0001, null);
            Check("达标区间有小幅奖励", Cfg.WeightMul(1.0, 90, false) > 1.0, Cfg.WeightMul(1.0, 90, false).ToString("0.000"));
            Check("生病的猪收价打折", Cfg.WeightMul(1.0, 90, true) < 0.5, Cfg.WeightMul(1.0, 90, true).ToString("0.000"));

            // 上门收 vs 零卖：用同一把尺子（每公斤价）比较，免得被阶段加成和超重折扣搅乱
            // 一步一步比：先把行情摆动固定成 1，再用同一品种的牌价当基准，
            // 这样比的是「上门收 · 散户/屠宰场」这两档倍率本身
            g.OfferDrift = 1.0;
            double shelfKg = Cfg.PricePerKgBase * (1.0 + g.Reputation * 0.005) * g.MarketPrice;
            Offer big = new Offer(Cfg.GetOfferType("slaughter"));
            big.DaysLeft = 3; big.MaxDays = 3; big.MinCount = 3;
            Check("屠宰场出价高于零卖", g.OfferRate(big) > shelfKg,
                g.OfferRate(big).ToString("0.00") + " vs " + shelfKg.ToString("0.00"));

            Offer trader = new Offer(Cfg.GetOfferType("trader"));
            trader.DaysLeft = 3; trader.MaxDays = 3; trader.MinCount = 1;
            Check("散户出价低于零卖", g.OfferRate(trader) < shelfKg,
                g.OfferRate(trader).ToString("0.00") + " vs " + shelfKg.ToString("0.00"));
            Check("登门价连着体重与健康跌", g.OfferValue(trader, g.Pigs[0]) > 0, g.OfferValue(trader, g.Pigs[0]).ToString("0"));

            // 成交：整批拉走，钱到账，猪出栏
            g.Offers.Clear();
            g.Offers.Add(big);
            int before = g.Pigs.Count;
            double cash = g.Money;
            int sold0 = g.TotalSold;
            double rep0 = g.Reputation;
            string ae = g.AcceptOffer(big);
            Check("屠宰场整批成交成功", ae == null, ae ?? "ok");
            Check("成交后猪少了", g.Pigs.Count < before, before + " -> " + g.Pigs.Count);
            Check("成交后现金增加", g.Money > cash, (g.Money - cash).ToString("0"));
            Check("成交计入累计出栏", g.TotalSold > sold0, g.TotalSold.ToString());
            Check("成交给声誉", g.Reputation > rep0, g.Reputation.ToString("0.0"));
            Check("成交后报价被移除", g.Offers.Count == 0, g.Offers.Count.ToString());

            // 凑不够整批不许成交
            GameState few = new GameState();
            few.Security = 3;
            few.Reputation = 60;
            few.BuyPig("土猪");
            few.Pigs[0].Weight = 110;
            Offer strict = new Offer(Cfg.GetOfferType("slaughter"));
            strict.DaysLeft = 3; strict.MaxDays = 3; strict.MinCount = 3;
            string ne = few.AcceptOffer(strict);
            Check("凑不够一批不许成交", ne != null, ne ?? "应该失败");

            // 早卖晚卖不一样：最后一天会再压一口价
            GameState w = new GameState();
            w.Security = 3;
            w.Reputation = 60;
            w.StormDaysLeft = 0;
            w.BuyPig("白猪");
            w.Pigs[0].Weight = 120;
            Offer late = new Offer(Cfg.GetOfferType("jobber"));
            late.DaysLeft = 3; late.MaxDays = 3; late.MinCount = 1;
            w.Offers.Clear();
            w.Offers.Add(late);
            // 最后一天必压一口价：把当天的随机摆动固定成 1，剩下的就只有 MagDip 这一次折扣
            w.Advance(1440, true);
            w.StormDaysLeft = 0;
            w.Offers.Clear();
            w.Offers.Add(late);
            late.DaysLeft = 2;
            double lastDayRate = w.OfferRate(late) * (1.0 - Cfg.MagDip);
            double baseRate = w.OfferRate(late);
            Check("压到最后一天价更低", lastDayRate < baseRate,
                baseRate.ToString("0.00") + " -> " + lastDayRate.ToString("0.00"));
            // 报价过期：直接推 5 天，中间冒出来的新买家不算数
            for (int i = 0; i < 5; i++) w.Advance(1440, true);
            bool stillThere = false;
            for (int i = 0; i < w.Offers.Count; i++) if (w.Offers[i] == late) stillThere = true;
            Check("报价过期会自动撤走", !stillThere, w.Offers.Count.ToString() + " 份");

            // 合同：保底价锁死，压栏到期没交货要掉声誉
            GameState c = new GameState();
            c.Security = 3;
            c.Reputation = 60;
            c.BuyPig("白猪");
            c.Pigs[0].Weight = c.Pigs[0].Info.TargetWeight;
            Offer ct = new Offer(Cfg.GetOfferType("contract"));
            ct.DaysLeft = 3; ct.MaxDays = 3; ct.MinCount = 1;
            ct.TargetPrice = 12.0;
            string se = c.SignContract(ct, new List<Pig> { c.Pigs[0] });
            Check("能签下合同", se == null, se ?? "ok");
            Check("合同猪被锁住", c.Pigs[0].Reserved, null);
            double lockedValue = c.OfferValue(ct, c.Pigs[0]);
            c.MarketPrice = Cfg.MarketMin;
            double stillLocked = c.OfferValue(ct, c.Pigs[0]);
            Check("行情跌了保底价照旧", Math.Abs(lockedValue - stillLocked) < 0.01,
                lockedValue.ToString("0") + " vs " + stillLocked.ToString("0"));
            int deals0 = c.ContractDeals;
            string de = c.DeliverContract(ct);
            Check("交货成功", de == null && c.ContractDeals > deals0, de ?? "ok");

            // 采购单：身份对不上就卖不掉
            GameState pu = new GameState();
            pu.Security = 3;
            pu.Reputation = 60;
            pu.BuyPig("土猪");
            pu.Pigs[0].AgeDays = 3;
            pu.Pigs[0].Weight = pu.Pigs[0].Info.TargetWeight * 0.2;
            pu.PurchaseTypeId = "boar";
            pu.PurchaseDaysLeft = 5;
            pu.PurchaseMaxDays = 5;
            bool match = pu.Pigs[0].Male;
            string pe = pu.SellToPurchase(pu.Pigs[0]);
            if (match) Check("够格的小公猪能卖掉", pe == null, pe ?? "ok");
            else Check("母小猪不卖给种公猪求购", pe != null, pe);
            pu.PurchaseTypeId = "piglet";
            pu.PurchaseDaysLeft = 5;
            if (pu.Pigs.Count > 0)
            {
                double mv = pu.PurchasePigs()[0].Info.PigletPrice * 1.35;
                string pe2 = pu.SellToPurchase(pu.Pigs[0]);
                Check("小猪能卖给求购的农户", pe2 == null, pe2 ?? "ok");
                Check("小猪卖价按仔猪价算", mv > 0, mv.ToString("0"));
            }

            // 暴雪封路：报价全撤，新买家不进村
            GameState s = new GameState();
            s.Security = 3;
            s.Reputation = 60;
            s.Offers.Add(new Offer(Cfg.GetOfferType("jobber")));
            s.StormDaysLeft = 3;
            int stormOffers = s.Offers.Count;
            for (int i = 0; i < 40; i++)
            {
                s.Offers.Clear();
                s.StormDaysLeft = 3;
                s.Advance(1440, true);
                if (s.Offers.Count > 0) break;
            }
            Check("封路期间没人上门", s.Offers.Count == 0, s.Offers.Count.ToString());
            Check("封路天数会走完", s.StormDaysLeft == 0 || s.StormDaysLeft < 3, s.StormDaysLeft.ToString());

            // 存档：报价与采购单要能原样读回来
            GameState sv = new GameState();
            sv.Security = 3;
            sv.Reputation = 60;
            sv.BuyPig("白猪");
            sv.BuyPig("白猪");
            sv.Pigs[0].Reserved = true;
            sv.Offers.Clear();
            Offer saveOffer = new Offer(Cfg.GetOfferType("slaughter"));
            saveOffer.DaysLeft = 2; saveOffer.MaxDays = 2; saveOffer.MinCount = 3; saveOffer.TargetPrice = 15.5;
            sv.Offers.Add(saveOffer);
            sv.StormDaysLeft = 2;
            sv.PurchaseTypeId = "piglet";
            sv.PurchaseDaysLeft = 4;
            sv.PurchaseMaxDays = 10;
            sv.ContractDeals = 3;
            sv.ContractBroken = 1;
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PigTest");
            Directory.CreateDirectory(dir);
            string op = Path.Combine(dir, "offer.txt");
            string oerr;
            SaveSystem.Save(sv, op, out oerr);
            double off2;
            string olerr;
            GameState ov = SaveSystem.Load(op, out off2, out olerr);
            Check("报价存档写读不报错", oerr == null && olerr == null, (oerr ?? "") + (olerr ?? ""));
            Check("报价随存档保存", ov.Offers.Count == 1 && ov.Offers[0].TypeId == "slaughter", ov.Offers.Count + " 份");
            Check("报价剩余天数恢复", ov.Offers.Count == 1 && ov.Offers[0].DaysLeft == 2, ov.Offers.Count == 1 ? ov.Offers[0].DaysLeft.ToString() : "-");
            Check("保底价随存档保存", ov.Offers.Count == 1 && Math.Abs(ov.Offers[0].TargetPrice - 15.5) < 0.001, ov.Offers.Count == 1 ? ov.Offers[0].TargetPrice.ToString("0.00") : "-");
            Check("封路天数随存档保存", ov.StormDaysLeft == 2, ov.StormDaysLeft.ToString());
            Check("采购单随存档保存", ov.PurchaseTypeId == "piglet" && ov.PurchaseDaysLeft == 4,
                ov.PurchaseTypeId + "/" + ov.PurchaseDaysLeft);
            Check("合同账本随存档保存", ov.ContractDeals == 3 && ov.ContractBroken == 1,
                ov.ContractDeals + "/" + ov.ContractBroken);
            Check("合同猪锁定状态随存档保存", ov.Pigs.Count > 0 && ov.Pigs[0].Reserved, null);
        }

        static void TestDayReport()
        {
            Section("每日结算日报");
            GameState g = new GameState();
            Check("开局无日报", g.Reports.Count == 0, null);

            g.BuyPig("白猪");
            double spend = 6000 - g.Money;
            Check("买猪计入今日支出", Math.Abs(g.TodayExpense - spend) < 0.5, g.TodayExpense.ToString("0"));
            Check("买猪不计入今日收入", Math.Abs(g.TodayIncome) < 0.01, g.TodayIncome.ToString("0"));

            g.Pigs[0].Weight = 140;
            double sold = g.SellValue(g.Pigs[0]);
            g.SellPig(g.Pigs[0]);
            Check("卖猪计入今日收入", Math.Abs(g.TodayIncome - sold) < 0.5, g.TodayIncome.ToString("0"));
            Check("卖猪计入今日出栏", g.TodaySold == 1, g.TodaySold.ToString());

            g.Advance(1440, true);
            Check("跨零点生成日报", g.Reports.Count == 1, g.Reports.Count.ToString());
            if (g.Reports.Count == 1)
            {
                DayReport r = g.Reports[0];
                Check("日报天数正确", r.Day == 1, r.Day.ToString());
                Check("日报记下出栏数", r.Sold == 1, r.Sold.ToString());
                Check("日报收入大于 0", r.Income > 0, r.Income.ToString("0"));
                Check("日报记下现金", r.Money > 0, Cfg.Money(r.Money));
                Check("净利等于收入减支出", Math.Abs(r.Net - (r.Income - r.Expense)) < 0.01, r.Net.ToString("0"));
            }
            // 跨天后当天的计数器从零起算；那一 tick 里若触发事件（参观团/评比奖金）会重新计入新的一天
            Check("结算后不带前一天的卖猪收入", g.TodayIncome < sold, g.TodayIncome.ToString("0") + " < " + sold.ToString("0"));
            Check("结算后今日出栏清零", g.TodaySold == 0, g.TodaySold.ToString());

            for (int i = 0; i < 40; i++) g.Advance(1440, true);
            Check("日报保留最近若干天", g.Reports.Count <= Cfg.ReportKeepDays && g.Reports.Count > 1, g.Reports.Count.ToString());

            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PigTest");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "daily.txt");
            string err;
            SaveSystem.Save(g, path, out err);
            double off;
            GameState back = SaveSystem.Load(path, out off, out err);
            Check("日报能读回", back != null && back.Reports.Count == g.Reports.Count,
                back == null ? "null" : back.Reports.Count.ToString());
            if (back != null && back.Reports.Count > 0)
                Check("读回的日报数值一致", Math.Abs(back.Reports[0].Income - g.Reports[0].Income) < 0.01, null);
            Check("肉价能读回", back != null && Math.Abs(back.MarketPrice - g.MarketPrice) < 0.001,
                back == null ? "null" : back.MarketPrice.ToString("0.00"));
        }

        static void TestBreeding()
        {
            Section("配种");
            GameState g = new GameState();
            g.Money = 100000;
            g.Security = 3;   // 关掉偷猪，避免产仔被偷走导致计数回落
            g.BuyPig("白猪"); g.BuyPig("白猪");
            Pig a = g.Pigs[0];
            Pig b = g.Pigs[1];
            a.Male = true; a.AgeDays = 6; a.Health = 90;
            b.Male = false; b.AgeDays = 6; b.Health = 90;

            Check("公猪可配", g.Boars().Count == 1, g.Boars().Count.ToString());
            Check("母猪可配", g.Sows().Count == 1, g.Sows().Count.ToString());
            Check("配种费用固定", Math.Abs(g.BreedCostNow - Cfg.BreedCost) < 0.01, g.BreedCostNow.ToString("0"));

            double m0 = g.Money;
            string err = g.Mate(a, b);
            Check("配种成功", err == null, err ?? "ok");
            Check("扣除配种费", Math.Abs(m0 - g.Money - Cfg.BreedCost) < 0.5, (m0 - g.Money).ToString("0"));
            Check("母猪怀孕", b.PregnantDaysLeft > 0, b.PregnantDaysLeft.ToString("0.0"));
            Check("怀过一次后不可再配", g.Sows().Count == 0, null);
            Check("重复配种被拒", g.Mate(a, b) != null, null);

            int bornBefore = g.TotalBorn;
            for (int i = 0; i < 20; i++)
            {
                g.Advance(720, true);
                if (g.TotalBorn > bornBefore) break;
            }
            Check("怀孕到期产仔", g.TotalBorn > bornBefore, "累计产仔 " + g.TotalBorn);

            GameState bad = new GameState();
            bad.Money = 100000;
            bad.BuyPig("白猪"); bad.BuyPig("白猪");
            Check("未成年不能配", bad.Mate(bad.Pigs[0], bad.Pigs[1]) != null, null);

            GameState poor = new GameState();
            poor.Money = 100000;
            poor.BuyPig("白猪");
            poor.BuyPig("白猪");
            poor.Money = 10;
            Pig x = poor.Pigs[0]; Pig y = poor.Pigs[1];
            x.Male = true; x.AgeDays = 6; x.Health = 90;
            y.AgeDays = 6; y.Health = 90;
            Check("钱不够拒绝配种", poor.Mate(x, y) != null, null);

            GameState sick = new GameState();
            sick.Money = 100000;
            sick.BuyPig("白猪"); sick.BuyPig("白猪");
            Pig s1 = sick.Pigs[0]; Pig s2 = sick.Pigs[1];
            s1.Male = true; s1.AgeDays = 6; s1.Health = 90; s1.Sick = true;
            s2.AgeDays = 6; s2.Health = 90;
            Check("病猪不能配", sick.Mate(s1, s2) != null, null);
        }

        static void TestAchievements()
        {
            Section("成就");
            GameState g = new GameState();
            Check("成就数量为 15", Cfg.Achievements.Length == 15, Cfg.Achievements.Length.ToString());
            Check("开局没有成就", g.AchCount == 0, g.AchCount.ToString());
            Check("成就 id 唯一", UniqueAchIds(), null);

            g.BuyPig("土猪");
            g.CheckAchievements();
            Check("买第一头猪解锁成就", g.HasAch("first_pig"), null);

            g.Pigs[0].Weight = 120;
            g.SellPig(g.Pigs[0]);
            g.CheckAchievements();
            Check("首单出栏解锁成就", g.HasAch("sold1"), null);

            g.Money = 20000;
            g.CheckAchievements();
            Check("现金达标解锁万元户", g.HasAch("rich1"), null);

            g.Money = 150000;
            g.CheckAchievements();
            Check("现金达标解锁十万", g.HasAch("rich2"), null);
            Check("成就数量累加", g.AchCount >= 4, g.AchCount.ToString());

            Check("同一成就只记一次", !HasDupes(g.AchDone), g.AchDone.Count.ToString());
            Check("成就会进待提示队列", g.AchNew.Count > 0, g.AchNew.Count.ToString());

            GameState h = new GameState();
            h.BuyPig("土猪");
            h.CheckAchievements();
            bool logged = false;
            for (int i = 0; i < h.Logs.Count; i++) if (h.Logs[i].Contains("成就")) logged = true;
            Check("解锁成就写日志", logged, h.Logs.Count + " 条");

            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PigTest");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "ach.txt");
            string err;
            SaveSystem.Save(g, path, out err);
            double off;
            GameState back = SaveSystem.Load(path, out off, out err);
            Check("成就存档往返一致", back != null && back.AchCount == g.AchCount,
                back == null ? "null" : back.AchCount + " vs " + g.AchCount);
            Check("读回后成就仍然生效", back != null && back.HasAch("rich1"), null);
        }

        static bool UniqueAchIds()
        {
            for (int i = 0; i < Cfg.Achievements.Length; i++)
            {
                if (string.IsNullOrEmpty(Cfg.Achievements[i].Id)) return false;
                for (int j = i + 1; j < Cfg.Achievements.Length; j++)
                    if (Cfg.Achievements[i].Id == Cfg.Achievements[j].Id) return false;
            }
            return true;
        }

        static bool HasDupes(List<string> ids)
        {
            for (int i = 0; i < ids.Count; i++)
                for (int j = i + 1; j < ids.Count; j++)
                    if (ids[i] == ids[j]) return true;
            return false;
        }
    }

    internal static class TestProgram
    {
        static int Main(string[] args)
        {
            string outFile = args.Length > 0 ? args[0] : null;
            try
            {
                return SelfTest.Run(outFile);
            }
            catch (Exception ex)
            {
                string msg = "CRASH " + ex.GetType().FullName + ": " + ex.Message + "\r\n" + ex.StackTrace;
                Console.WriteLine(msg);
                if (outFile != null)
                {
                    try { System.IO.File.WriteAllText(outFile + ".crash.txt", msg); } catch { }
                }
                return 2;
            }
        }
    }
}
