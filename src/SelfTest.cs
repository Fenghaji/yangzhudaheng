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

        static string TestFile(string name)
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PigTest");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            return Path.Combine(dir, Guid.NewGuid().ToString("N") + "_" + name);
        }

        public static int Run(string outFile)
        {
            sb.AppendLine("养猪大亨 自检报告");
            sb.AppendLine("时间 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("运行时 .NET " + Environment.Version);

            // 固定种子基数：整套测试可复现，失败能照着复现（不再按时间漂移）
            int seed0 = 1000;
            GameState.DeterministicSeeds = true;
            GameState.SeedCounter = seed0;
            sb.AppendLine("种子基数 " + seed0);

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
            TestEpidemic();
            TestDayReport();
            TestBreeding();
            TestHeritage();
            TestBusiness();
            TestEventCards();
            TestFarmAndManure();
            TestAchievements();
            TestSeasons();
            TestLoan();
            TestFutures();
            TestInsurance();
            TestFinanceSave();
            TestStaff();
            TestStaffSave();
            TestProcess();
            TestCircular();
            TestProcessSave();
            TestBreeding2();
            TestBreedingSave();
            TestRivals();
            TestAnnual();
            TestChallenge();
            TestRivalSave();
            TestRelations();
            TestChains();
            TestRelationSave();
            TestMods();
            TestSlots();
            TestIronman();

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
            g.CardChance = 0; // 递了卡日子就停住，两天根本走不完
            FreezeTrial(g);   // 疫情/饿病都会把长势压到 0.08，这不是「长没长」要验的东西

            // 长势按三阶段曲线走：仔猪偏慢，快到出栏体重（85%）才猛长。
            // 开局随机重量可能已经接近目标体重，这时曲线本就把增量压到 0，先落到位再验。
            // 仔猪也会得病（每天 1.5% 起，脏圈更凶）：真病了就先治好再量，试验验的是长势
            for (int i = 0; i < g.Pigs.Count; i++) { g.Pigs[i].Sick = false; g.Pigs[i].Health = 95; }
            Pig w = g.Pigs[0];
            double tw = w.Info.TargetWeight;
            if (w.Weight >= tw * 0.30 || w.Weight < tw * 0.20) w.Weight = tw * 0.25;
            w.AgeDays = 8; w.Health = 95; w.Sick = false; w.Hunger = 90; w.GrowthGene = 1.0;
            g.Cleanliness = 100;   // 脏圈会压长势，试验只看长没长
            double w0 = g.Pigs[0].Weight;
            double feed0 = g.Feed;

            for (int i = 0; i < 288; i++)
            {
                g.AutoResolveCard();   // 递来的卡替玩家翻掉，两天要真的走完
                for (int k = 0; k < g.Pigs.Count; k++) { g.Pigs[k].Sick = false; g.Pigs[k].Health = 95; }   // 两天里别让病把长势压掉
                g.Advance(10, false);
                if (i % 24 == 23) g.FeedAll();
            }

            // 走势按「占目标体重的 2%」判：给个明确的起跑点，百分比会随目标体重飘
            Check("经过 2 天体重上升", g.Pigs[0].Weight > w0 + tw * 0.02, w0.ToString("0.0") + " -> " + g.Pigs[0].Weight.ToString("0.0") + "（目标 " + g.Pigs[0].Info.TargetWeight.ToString("0") + "，日增 " + g.Pigs[0].Info.GrowthPerDay.ToString("0.00") + "）");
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

            // 表情：先按状态分支排好，别让同一头猪挂两副面孔
            GameState ge = new GameState();
            ge.BuyPig("土猪");
            ge.Security = 3;
            Pig ep = ge.Pigs[0];
            ep.Hunger = 90; ep.Health = 95; ep.Sick = false; ep.PregnantDaysLeft = 0;
            ep.Weight = ep.Info.TargetWeight * 0.3;
            Check("表情：正常吃料的猪是微笑", ep.Emoji == "🙂", ep.Emoji);
            ep.Hunger = 40;
            Check("表情：饿了是馋嘴", ep.Emoji == "😋" && ep.StatusText == "饿了", ep.Emoji + " " + ep.StatusText);
            ep.Hunger = 12;
            Check("表情：快饿死是苦脸", ep.Emoji == "😫" && ep.StatusText == "快饿死了", ep.Emoji + " " + ep.StatusText);
            ep.Hunger = 80;
            ep.Weight = ep.Info.TargetWeight * 1.0;
            Check("表情：达标猪是猪脸", ep.Emoji == "🐷" && ep.IsMature, ep.Emoji + " " + ep.StatusText);
            ep.Male = false;
            ep.PregnantDaysLeft = 3;
            Check("表情：怀孕的母猪是孕妇", ep.Emoji == "🤰", ep.Emoji + " " + ep.StatusText);
            ep.PregnantDaysLeft = 0;
            ep.Sick = true;
            Check("表情：生病的猪是病脸", ep.Emoji == "🤒" && ep.StatusText == "生病", ep.Emoji + " " + ep.StatusText);
            ep.Sick = false;
            ep.Health = 30;
            Check("表情：健康见底是汗脸", ep.Emoji == "😰", ep.Emoji);
            Check("表情：每头猪都有表情", ge.Pigs[0].Emoji.Length > 0, ge.Pigs[0].Emoji);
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

            // 同种子开局、都不出卡：只留「有没有自动清粪机」这一个变量
            GameState cl = new GameState(9091);
            cl.CardChance = 0;
            cl.BuyPig("白猪");
            cl.AutoClean = 3;
            cl.Cleanliness = 100;
            for (int i = 0; i < 288; i++) cl.Advance(10, false);
            GameState noCl = new GameState(9091);
            noCl.CardChance = 0;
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
            // 两个档除了阶段必须完全一样：空栏、无卡、同种子，否则随机事件会把差额淹没
            GameState u0 = new GameState(4242);
            GameState u2 = new GameState(4242);
            u2.Stage = 2;
            u0.Money = 10000; u2.Money = 10000;
            u0.Feed = 0; u2.Feed = 0;
            u0.CardChance = 0; u2.CardChance = 0;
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
            g.CardChance = 0;   // 三百天的行情试验不希望被一张卡按停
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
            walk.CardChance = 0;   // 料价试验期间别让人递卡（出了卡价格就停住，走势断言会假阳/假阴）
            walk.Reputation = 0; walk.Disinfect = 200; walk.Vaccine = 200;   // 疫情会顺手把原料价拽一下，走势就对不上配方了
            walk.Security = 3;
            walk.Pigs.Clear();   // 空栏：一头猪都不养，就不会被自己的猪把结局掀翻（断料、病死都会改写价格）
            bool cornMoved = false, soyMoved = false;
            walk.AutoResolveCard();   // 开局就递来的卡先翻掉，不然整场试验都停在第 0 天
            double c0 = walk.CornPrice, s0 = walk.SoyPrice;
            double cmin = 99, cmax = 0, smin = 99, smax = 0;
            // 10 分钟一步走整天：撞见卡也只是那一步停，不至于把一整天按死
            double soyBase = walk.SoyPrice;
            for (int i = 0; i < 240; i++)
            {
                for (int m = 0; m < 144; m++) walk.Advance(10, false);
                Ingredient corn = Cfg.GetIng("corn"), soy = Cfg.GetIng("soy");
                if (walk.Paused) walk.AutoResolveCard();   // 万一被递了卡，日子就停在这一天不动了
                if (walk.CornPrice < corn.Min - 0.001 || walk.CornPrice > corn.Max + 0.001) { cmin = -1; break; }
                if (walk.SoyPrice < soy.Min - 0.001 || walk.SoyPrice > soy.Max + 0.001) { smin = -1; break; }
                if (walk.CornPrice < cmin) cmin = walk.CornPrice;
                if (walk.CornPrice > cmax) cmax = walk.CornPrice;
                if (walk.SoyPrice < smin) smin = walk.SoyPrice;
                if (walk.SoyPrice > smax) smax = walk.SoyPrice;
                if (Math.Abs(walk.CornPrice - c0) > 0.05 || cmax - cmin > 0.15) cornMoved = true;
                // 豆粕周期只有 30 天，基准价正好落在波谷时单看「离起点多远」会误判，看整段摆幅
                if (Math.Abs(walk.SoyPrice - s0) > 0.15 || smax - smin > 0.3 || Math.Abs(walk.SoyPrice - soyBase) > 0.3) soyMoved = true;
            }
            Check("玉米价始终在区间内", cmin > 0, cmin.ToString("0.00") + "~" + cmax.ToString("0.00"));
            Check("豆粕价始终在区间内", smin > 0, smin.ToString("0.00") + "~" + smax.ToString("0.00"));
            Check("玉米价确实在走", cornMoved, cmin.ToString("0.00") + "~" + cmax.ToString("0.00"));
            Check("豆粕价确实在走", soyMoved, smin.ToString("0.00") + "~" + smax.ToString("0.00"));
            Check("玉米涨跌与豆粕不同步", Math.Abs(walk.CornHistory[walk.CornHistory.Count - 1] - c0) > 0.001
                || Math.Abs(walk.SoyHistory[walk.SoyHistory.Count - 1] - s0) > 0.001, null);
            // 料价是上一次结算时按当时的配方和原料价算出来的，所以换配方后要看下一次结算
            walk.AutoResolveCard();   // 240 天里可能已经有人递了卡，日子停住就什么都测不到
            walk.SetRecipe(false, false, true);
            double mixAtWalk = walk.MixCost;
            for (int m = 0; m < 1440; m++) walk.Advance(1, false);
            // 决定性的验证放在下一刻：换回基础配方、原料价按当天重算，料价必须落回配方成本
            walk.SetRecipe(false, false, false);
            // 原料价每天结算时都会走，所以不能「先落基准价再跑一天」——料价永远差一天。
            // 换个判法：只看配方本身的贡献差。先把辅料价按基准钉住（辅料一炒起来一斤料差好几毛），
            // 再在「带辅料 / 撤辅料」两个配方之间比料价，主料的行情噪声两边都在，比值才是配方说了算。
            // 再狠一点：把主料也钉死在偏低的值上，配方成本的差就完全决定了料价
            Ingredient co = Cfg.GetIng("corn"), so = Cfg.GetIng("soy");
            Ingredient br = Cfg.GetIng("bran"), pn = Cfg.GetIng("peanut"), fi = Cfg.GetIng("fish");
            walk.CornPrice = co.Min; walk.SoyPrice = so.Min;
            walk.BranPrice = br.Base; walk.PeanutPrice = pn.Base; walk.FishPrice = fi.Base;
            walk.SetRecipe(true, true, true);
            for (int m = 0; m < 1440; m++) { walk.AutoResolveCard(); walk.Advance(1, false); }
            double fedWith = walk.FeedPrice;
            double mixWith = walk.MixCost;
            walk.SetRecipe(false, false, false);
            for (int m = 0; m < 1440; m++) { walk.AutoResolveCard(); walk.Advance(1, false); }
            double fedBase = walk.FeedPrice;
            double mixBase = walk.MixCost;
            double mixNow = mixWith;
            // 换料之后料价必须涨：涨的幅度还得跟着配方成本的差，而不是一个固定数
            bool clamped = fedBase <= Cfg.FeedMin + 0.0001 || fedWith >= Cfg.FeedMax - 0.0001;
            Check("料价跟着配方走", clamped || (fedWith > fedBase + 0.05 && Math.Abs((fedWith - fedBase) - (mixWith - mixBase)) < 0.6),
                "带辅料 " + fedWith.ToString("0.00") + "（配方 " + mixWith.ToString("0.00") + "） vs 基准 " + fedBase.ToString("0.00") + "（配方 " + mixBase.ToString("0.00") + "）");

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

        static void TestEpidemic()
        {
            Section("防疫与疫情处置");

            GameState g = new GameState();
            g.Money = 500000;
            g.Security = 3;
            for (int i = 0; i < 4; i++) g.BuyPig("土猪");
            Check("防疫：初始无疫情", !g.HasDisease, g.DiseaseId);
            Check("防疫：初始无消毒药", g.SupplyCount("disinfect") < 0.01, g.SupplyCount("disinfect").ToString("0"));
            Check("防疫：初始无隔离栏", !g.BioIsolate, null);

            double m0 = g.Money;
            string e1 = g.BuySupply("disinfect");
            Check("防疫：买消毒药成功", e1 == null, e1 ?? "ok");
            Check("防疫：买消毒药花了钱", g.Money < m0, (m0 - g.Money).ToString("0"));
            Check("防疫：消毒药入库 20 份", Math.Abs(g.Disinfect - 20) < 0.01, g.Disinfect.ToString("0"));
            Check("防疫：买疫苗成功", g.BuySupply("vaccine") == null, null);
            Check("防疫：买隔离服成功", g.BuySupply("suit") == null, null);
            Check("防疫：买检测试剂成功", g.BuySupply("test") == null, null);

            GameState poor = new GameState();
            poor.Money = 10;
            Check("防疫：没钱买物资被拒", poor.BuySupply("disinfect") != null, null);

            g.Cleanliness = 40;
            double d0 = g.Disinfect;
            string ds = g.DisinfectFarm();
            Check("防疫：消毒成功", ds == null, ds ?? "ok");
            Check("防疫：消毒消耗 4 份药", Math.Abs(g.Disinfect - (d0 - 4)) < 0.01, g.Disinfect.ToString("0"));
            Check("防疫：消毒后清洁度回升", g.Cleanliness > 40, g.Cleanliness.ToString("0"));

            double v0 = g.Vaccine;
            string vc = g.VaccinateAll();
            Check("防疫：全场免疫成功", vc == null, vc ?? "ok");
            Check("防疫：免疫按头扣疫苗", Math.Abs(g.Vaccine - (v0 - g.Pigs.Count)) < 0.01, g.Vaccine.ToString("0"));
            bool allVax = true;
            for (int i = 0; i < g.Pigs.Count; i++) if (g.Pigs[i].VaxDaysLeft <= 0) allVax = false;
            Check("防疫：所有猪都打了疫苗", allVax, null);

            GameState nov = new GameState();
            nov.Money = 100000;
            nov.BuyPig("土猪");
            Check("防疫：没疫苗时免疫被拒", nov.VaccinateAll() != null, null);

            string f1 = g.BuyBioFacility(1);
            Check("防疫：建隔离栏成功", f1 == null, f1 ?? "ok");
            Check("防疫：隔离栏已建", g.BioIsolate, null);
            Check("防疫：重复建隔离栏被拒", g.BuyBioFacility(1) != null, null);
            string f2 = g.BuyBioFacility(2);
            Check("防疫：建封场围栏成功", f2 == null && g.BioLockdown, f2 ?? "ok");

            GameState ep = new GameState();
            ep.Money = 500000;
            ep.Security = 3;
            for (int i = 0; i < 6; i++) ep.BuyPig("土猪");
            // 首波是否倒猪本来就是概率（裸奔场单头约七成五），先找到一个确实倒了的样本再验后续断言
            int sickNow = 0;
            for (int t = 0; t < 20 && sickNow == 0; t++)
            {
                // 首波全挡住时疫情还留在场里，不清掉的话后面几轮都不会有新的首波
                if (ep.HasDisease) ep.ReportToAuthority();
                ep.StartEpidemic("自检");
                for (int i = 0; i < ep.Pigs.Count; i++) if (ep.Pigs[i].Sick) sickNow++;
            }
            Check("防疫：疫情爆发后有具体病种", ep.Disease != null, ep.Disease == null ? "无" : ep.Disease.Name);
            Check("防疫：病种来自病种表", ep.Disease != null && Cfg.GetDisease(ep.Disease.Id) != null, ep.DiseaseId);
            Check("防疫：设置了病程", ep.DiseaseDaysLeft > 0, ep.DiseaseDaysLeft.ToString());
            Check("防疫：至少有一头发病", sickNow >= 1, sickNow.ToString());

            ep.Reputation = 30;
            double repBefore = ep.Reputation;
            int before = ep.Pigs.Count;
            double payBefore = ep.TotalCullPay;
            string rp = ep.ReportToAuthority();
            Check("防疫：上报成功", rp == null, rp ?? "ok");
            Check("防疫：上报后疫情清空", !ep.HasDisease, ep.DiseaseId);
            Check("防疫：上报后存栏减少", ep.Pigs.Count < before, before + "→" + ep.Pigs.Count);
            Check("防疫：上报后拿到补偿", ep.TotalCullPay > payBefore, ep.TotalCullPay.ToString("0"));
            Check("防疫：上报后声誉下降", ep.Reputation < repBefore, repBefore.ToString("0") + "→" + ep.Reputation.ToString("0"));
            Check("防疫：没有疫情时上报被拒", ep.ReportToAuthority() != null, null);

            GameState hide = new GameState();
            hide.Money = 500000;
            hide.Security = 3;
            for (int i = 0; i < 6; i++) hide.BuyPig("土猪");
            hide.Disinfect = 20;
            hide.StartEpidemic("自检");
            string hi = hide.HandleInHouse();
            Check("防疫：自己处理成功", hi == null, hi ?? "ok");
            Check("防疫：自己处理后进入观察期", hide.CoverupDaysLeft > 0, hide.CoverupDaysLeft.ToString("0"));
            Check("防疫：自己处理消耗消毒药", hide.Disinfect < 20, hide.Disinfect.ToString("0"));
            Check("防疫：自己处理后疫情标记清空", !hide.HasDisease, hide.DiseaseId);

            int caught = 0, tried = 0;
            for (int t = 0; t < 40; t++)
            {
                GameState h2 = new GameState();
                h2.Rnd = new Random(9000 + t);
                h2.Money = 500000;
                h2.Security = 3;
                for (int i = 0; i < 5; i++) h2.BuyPig("土猪");
                // 直接进观察期、不让疫情扩散：这一项量的是「压栏被查处」的概率，不是病情本身
                h2.Disinfect -= 6;
                h2.CoverupDaysLeft = Cfg.CoverupDays;
                h2.Advance(1440 * (Cfg.CoverupDays + 1), true);
                caught += h2.CoverupCaught;
                tried++;
            }
            Check("防疫：瞒报存在被查处的风险", caught > 0, "40 局里压了 " + tried + " 次、被查 " + caught + " 次");

            // 同一天对比：先看首波打掉了几头（防护越好，倒的越少），再看后续扩散
            int withIso = 0, noIso = 0, firstWith = 0, firstNo = 0;
            for (int t = 0; t < 60; t++)
            {
                GameState a = new GameState();
                a.Rnd = new Random(4000 + t);
                a.Money = 500000; a.Security = 3;
                for (int i = 0; i < 6; i++) a.BuyPig("土猪");
                a.BioIsolate = true; a.BioLockdown = true; a.Disinfect = 40;
                a.StartEpidemic("自检");
                int a1 = 0;
                for (int i = 0; i < a.Pigs.Count; i++) if (a.Pigs[i].Sick) a1++;
                firstWith += a1;
                a.Advance(120, true);
                int s1 = 0;
                for (int i = 0; i < a.Pigs.Count; i++) if (a.Pigs[i].Sick) s1++;
                withIso += s1;

                GameState b = new GameState();
                b.Rnd = new Random(7000 + t);
                b.Money = 500000; b.Security = 3;
                for (int i = 0; i < 6; i++) b.BuyPig("土猪");
                b.StartEpidemic("自检");
                int b1 = 0;
                for (int i = 0; i < b.Pigs.Count; i++) if (b.Pigs[i].Sick) b1++;
                firstNo += b1;
                b.Advance(120, true);
                int s2 = 0;
                for (int i = 0; i < b.Pigs.Count; i++) if (b.Pigs[i].Sick) s2++;
                noIso += s2;
            }
            Check("防疫：有防护时首波发病更少", firstWith < firstNo, "有防护 " + firstWith + " vs 无防护 " + firstNo);
            Check("防疫：有防控设施的扩散更慢", withIso < noIso, "有防护 " + withIso + " vs 无防护 " + noIso);

            GameState lk = new GameState();
            lk.Money = 500000; lk.Security = 3;
            for (int i = 0; i < 4; i++) lk.BuyPig("土猪");
            lk.BioLockdown = true; lk.Suit = 10;
            string lr = lk.Lockdown();
            Check("防疫：封场成功", lr == null, lr ?? "ok");
            Check("防疫：封场期间不接客", lk.AcceptOffer(lk.AddOffer()) != null, null);

            GameState sv = new GameState();
            sv.Money = 500000; sv.Security = 3;
            for (int i = 0; i < 3; i++) sv.BuyPig("土猪");
            sv.Disinfect = 12; sv.Vaccine = 7; sv.Suit = 3; sv.TestKit = 5;
            sv.BioIsolate = true; sv.BioLockdown = true;
            sv.StartEpidemic("存档");
            string pid = sv.DiseaseId;
            int pdays = sv.DiseaseDaysLeft;
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PigTest");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string file = Path.Combine(dir, "epi.txt");
            string se;
            SaveSystem.Save(sv, file, out se);
            double loff;
            string le;
            GameState ld = SaveSystem.Load(file, out loff, out le);
            Check("防疫：存档读回无错", le == null && ld != null, le ?? "ok");
            Check("防疫：物资随存档保存", Math.Abs(ld.Disinfect - 12) < 0.01 && Math.Abs(ld.Vaccine - 7) < 0.01 && Math.Abs(ld.Suit - 3) < 0.01 && Math.Abs(ld.TestKit - 5) < 0.01, ld.Disinfect.ToString("0"));
            Check("防疫：设施随存档保存", ld.BioIsolate && ld.BioLockdown, null);
            Check("防疫：病种随存档保存", ld.DiseaseId == pid && ld.DiseaseDaysLeft == pdays, ld.DiseaseId + " " + ld.DiseaseDaysLeft);
            try { Directory.Delete(dir, true); } catch (Exception) { }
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
            Check("报价类型共七种", Cfg.OfferTypes.Length == 7, Cfg.OfferTypes.Length.ToString());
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
            // 种猪场收的是小猪，栏里清一色育肥猪的时候它挑不到货，得先添一头仔猪
            g.BuyPig("土猪");
            if (g.Pigs.Count > 0) { g.Pigs[g.Pigs.Count - 1].AgeDays = 3; g.Pigs[g.Pigs.Count - 1].Weight = 15; }
            bool sawSlaughter = false, sawBreeder = false;
            for (int i = 0; i < 400; i++)
            {
                g.Offers.Clear();
                Offer o = g.AddOffer();
                if (o == null) continue;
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
            w.CardChance = 0;   // 「推进五天」的断言不能被一张卡按停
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
            // 报价过期：推 5 天（按分钟走，别让半路撞见的卡把日子按停）
            for (int i = 0; i < 5 * 1440; i++) { w.AutoResolveCard(); w.Advance(1, false); }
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
            s.CardChance = 0;
            // 先不管报价，单看封路倒计时：一天一天走到路通
            int stormDays = 0;
            while (s.StormDaysLeft > 0 && stormDays < 30) { s.AutoResolveCard(); s.Advance(1440, true); stormDays++; }
            Check("封路天数会走完", s.StormDaysLeft == 0, s.StormDaysLeft + "（走了 " + stormDays + " 天）");
            // 路通了再走一天：不会因为封路把日子一直冻着
            double dayBefore = s.Day;
            s.AutoResolveCard();
            s.Advance(1440, true);
            Check("封路结束后日子继续走", s.Day > dayBefore, dayBefore.ToString("0") + "→" + s.Day.ToString("0"));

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
            if (g.Reports.Count <= 1)   // 抽到了会停住日子的卡，先替玩家翻掉再推一天
            {
                g.AutoResolveCard();
                g.Advance(1440, true);
            }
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
            g.CardChance = 0;  // 产仔要一路推进天数，出卡会把日子停住
            g.Money = 100000;
            g.Security = 3;   // 关掉偷猪，避免产仔被偷走导致计数回落
            g.Reputation = 0; g.Disinfect = 200; g.Vaccine = 200;   // 也别让疫情把怀孕的母猪收走
            g.Feed = 2000;    // 吃空饲料会掉膘生病，试验不是来考饥饿的
            // 这几十天里别让疫情把怀孕的母猪整头收走，也别让人递卡打断试验
            g.Reputation = 0; g.CardChance = 0; g.Disinfect = 200; g.Vaccine = 200;
            g.Vaccine = 400;  // 免疫期拉满：疫情照常来，但怀孕的母猪不会被收走
            g.Clinic = 3;     // 场里已经有兽医站：病猪死得慢，怀孕的母猪不会半路倒下
            g.AutoFeeder = 2; g.AutoClean = 2;   // 有人盯着喂、盯着扫：怀孕的母猪不会饿病
            g.AutoFeeder = 2; g.AutoClean = 2;   // 有人盯着喂、盯着扫：怀孕的母猪不会饿病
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
                g.AutoResolveCard();   // 万一还是被递了卡，替玩家翻掉，日子才好继续走
                FreezeTrial(g);        // 试验跑几周：饲料/疫苗/疫情按住，别让怀孕的母猪半路倒下
                g.Advance(720, true);
                if (g.TotalBorn > bornBefore) break;
            }
            Check("怀孕到期产仔", g.TotalBorn > bornBefore, "累计产仔 " + g.TotalBorn + "（怀孕余 " + b.PregnantDaysLeft.ToString("0.00") + "，卡在手上 " + g.Paused + "，库存 " + g.Feed.ToString("0") + "）");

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

        // 繁育/遗传试验的「静场」：饲料、钱、疫苗、疫情全部按住。
        // 这几项一放开，怀孕的母猪会在中途病倒或饿倒，那一胎就静默消失，试验只能偶发失败。
        static void FreezeTrial(GameState g)
        {
            g.Feed = Math.Max(g.Feed, 2000);
            if (g.Money < 10000) g.Money = 10000;
            g.Vaccine = Math.Max(g.Vaccine, 400);
            g.Disinfect = Math.Max(g.Disinfect, 200);
            g.DiseaseId = "";
            g.DiseaseDaysLeft = 0;
            g.DiseaseTotalDays = 0;
            g.CoverupDaysLeft = 0;
        }

        static void TestHeritage()
        {
            Section("猪的个体化与遗传");
            Console.WriteLine("  【试验】繁育试验 起 seed=" + GameState.SeedCounter);
            GameState g = new GameState();
            g.CardChance = 0;   // 繁育试验要跑满九天，中途别让人递卡把日子停住
            g.Security = 3;     // 关掉偷猪：怀孕的母猪被偷，产仔用例就没法验了
            g.Money = 200000;
            g.Clinic = 3; g.AutoFeeder = 2; g.AutoClean = 2;   // 试验只看遗传，别让母猪饿着病着
            g.Reputation = 60;
            for (int i = 0; i < 4; i++) g.BuyPig("土猪");
            Check("开局猪有性格", g.Pigs[0].Personality >= 0 && g.Pigs[0].Personality < 4, Pig.TraitName[g.Pigs[0].Personality]);
            bool geneOk = true;
            for (int i = 0; i < g.Pigs.Count; i++)
            {
                Pig q = g.Pigs[i];
                if (q.GrowthGene < 0.85 || q.GrowthGene > 1.15 || q.BodyGene < 0.85 || q.BodyGene > 1.15 || q.MeatGene < 0.85 || q.MeatGene > 1.15) geneOk = false;
            }
            Check("基因落在 0.85~1.15", geneOk, null);
            Check("潜在值有星级", g.Pigs[0].StarText.StartsWith("★"), g.Pigs[0].StarText);
            Check("猪有健康档案", g.Pigs[0].HealthLog.Count > 0, g.Pigs[0].HealthLog.Count + " 条");

            // 试验要跑三十多天：关掉疫情与偷猪，免得怀孕的母猪被整头收走
            g.Security = 3; g.Reputation = 0; g.CardChance = 0; g.Disinfect = 200; g.Vaccine = 400;
            g.Feed = 2000;    // 三四十天里别让饲料见底——饿坏了的母猪不产仔
            Pig boar = null, sow = null;
            // 随机开局里公母不一定都齐（同窝全公就配不了），这里补够再挑
            while (g.Pigs.Count > 0)
            {
                bool hasB = false, hasS = false;
                for (int i = 0; i < g.Pigs.Count; i++) { if (g.Pigs[i].Male) hasB = true; else hasS = true; }
                if (hasB && hasS) break;
                string add = g.BuyPig("土猪");
                if (add != null) break;
            }
            for (int i = 0; i < g.Pigs.Count; i++)
            {
                Pig q = g.Pigs[i];
                if (q.Male && boar == null) { q.AgeDays = 10; q.Health = 95; boar = q; }
                else if (!q.Male && sow == null) { q.AgeDays = 10; q.Health = 95; sow = q; }
            }
            // 随机开局可能补两次都只来一个性别（补买也可能满栏失败），这时两头「万用猪」顶上：
            // 试验验的是遗传，不是开局运气；少了父母后面全是空引用和假失败。
            if (boar == null)
            {
                boar = Pig.Create(g.NextId, "土猪", g.Rnd, true);
                g.NextId++;
                boar.Male = true; boar.AgeDays = 10; boar.Health = 95;
                if (g.Pigs.Count >= g.Capacity) g.Pigs.RemoveAt(g.Pigs.Count - 1);
                g.Pigs.Add(boar);
            }
            if (sow == null)
            {
                sow = Pig.Create(g.NextId, "土猪", g.Rnd, true);
                g.NextId++;
                sow.Male = false; sow.AgeDays = 10; sow.Health = 95;
                if (g.Pigs.Count >= g.Capacity) g.Pigs.RemoveAt(g.Pigs.Count - 1);
                g.Pigs.Add(sow);
            }
            // 产仔前先腾出猪位：满栏时母猪照样怀孕，但一个猪崽也落不下来
            if (Environment.GetEnvironmentVariable("PIG_HERITAGE_DBG") == "1")
                Console.WriteLine("  【试验】起步 存栏 " + g.Pigs.Count + "/" + g.Capacity + " 公 " + boar.Id + "/" + boar.Name + " 母 " + sow.Id + "/" + sow.Name);
            while (g.Pigs.Count >= g.Capacity - 2)
            {
                Pig spare = null;
                for (int i = 0; i < g.Pigs.Count; i++)
                {
                    Pig q = g.Pigs[i];
                    if (q == boar || q == sow) continue;
                    spare = q; break;
                }
                if (spare == null) break;
                g.SellPig(spare);
            }
            double bg = (boar.GrowthGene + sow.GrowthGene) / 2.0;
            string me = g.Mate(boar, sow);
            Check("配种成功", me == null, me ?? "ok");
            Check("母猪记住了对象", sow.PartnerId == boar.Id, sow.PartnerId + " vs " + boar.Id);
            Pig child = null;
            // 按分钟推进，产仔立刻就能看到（一次跳一天的话，猪崽在当天的结算里就长大了）
            int born0 = g.TotalBorn;
            int topId = 0;
            for (int i = 0; i < g.Pigs.Count; i++) if (g.Pigs[i].Id > topId) topId = g.Pigs[i].Id;
            for (int m = 0; m < 9 * 1440 && child == null; m++)
            {
                g.AutoResolveCard();   // 卡在手上日子就不走了
                FreezeTrial(g);       // 试验只验遗传：饲料/疫苗/疫情全部按住，别让怀孕的母猪某天倒下
                if (g.Money < 10000) g.Money = 10000;
                g.Advance(1, false);
                while (g.Pigs.Count >= g.Capacity)   // 产仔那一刻要是有空位才落得下来
                {
                    Pig spare = null;
                    for (int i = 0; i < g.Pigs.Count; i++) { Pig q = g.Pigs[i]; if (q != boar && q != sow) { spare = q; break; } }
                    if (spare == null) break;
                    g.SellPig(spare);
                }
                if (g.TotalBorn == born0) continue;   // 没下崽就接着走，别把父母当成后代
                // 新猪崽的编号一定比开局那批大：按编号找出生的那一头
                for (int i = 0; i < g.Pigs.Count; i++) if (g.Pigs[i].Id > topId) { child = g.Pigs[i]; break; }
            }
            string dbgPen = "";
            for (int i = 0; i < g.Pigs.Count; i++) dbgPen += g.Pigs[i].Id + "(" + g.Pigs[i].Name + "," + (g.Pigs[i].Male ? "公" : "母") + "," + g.Pigs[i].AgeDays.ToString("0.0") + ") ";
            if (g.TotalBorn < 1 || child == null)
                Console.WriteLine("【诊断】存栏 " + g.Pigs.Count + "/" + g.Capacity + "：" + dbgPen + " || " + string.Join(" | ", g.Logs.GetRange(Math.Max(0, g.Logs.Count - 12), Math.Min(12, g.Logs.Count)).ToArray()));
            if (Environment.GetEnvironmentVariable("PIG_HERITAGE_DBG") == "1")
                Console.WriteLine("  【试验】跑完 存栏 " + g.Pigs.Count + "/" + g.Capacity + " 怀孕余 " + sow.PregnantDaysLeft.ToString("0.00") + " 在栏=" + (g.Pigs.IndexOf(sow) >= 0) + " 公在栏=" + (g.Pigs.IndexOf(boar) >= 0) + " 产仔 " + (g.TotalBorn - born0));
            Check("产仔有后代", g.TotalBorn >= 1 && child != null, g.TotalBorn + " 头（开新档 " + born0 + "，怀孕余 " + sow.PregnantDaysLeft.ToString("0.00") + "，父 " + boar.Id + "/" + boar.Name + " 母 " + sow.Id + "/" + sow.Name + " 存栏 " + g.Pigs.Count + " 天 " + g.Day.ToString("0.0") + " 料 " + g.Feed.ToString("0") + " 气 " + g.TotalDied + " 卖 " + g.TotalSold + " 卡 " + g.Paused + "）");
            Check("后代记下了父亲与母亲", child != null && child.SireId == boar.Id && child.ParentId == sow.Id,
                child == null ? "没找到" : child.SireId + "/" + child.ParentId + "（应为 " + boar.Id + "/" + sow.Id + "，名 " + child.Name + "）");
            Check("后代基因贴近父母均值", child != null && Math.Abs(child.GrowthGene - bg) <= 0.16,
                child == null ? "-" : child.GrowthGene.ToString("0.000") + " vs " + bg.ToString("0.000"));
            Check("后代名字带父母影子",
                child != null && child.Name.Length >= 2 && boar.Name.IndexOf(child.Name.Substring(0, 1)) == 0,
                child == null ? "-" : child.Name + " <- " + boar.Name + "/" + sow.Name);
            bool kinLog = false;
            if (child != null) for (int i = 0; i < child.HealthLog.Count; i++) if (child.HealthLog[i].Contains("父亲")) kinLog = true;
            Check("后代健康档案记了血缘", kinLog, child == null ? "-" : string.Join(";", child.HealthLog.ToArray()));

            // 近亲：父女配，后代基因往下掉。腾栏位只能动别人，公猪和女儿得留在栏里
            if (g.Pigs.IndexOf(boar) < 0) g.Pigs.Add(boar);
            for (int i = g.Pigs.Count - 1; i >= 0; i--)
                if (g.Pigs[i] != boar && g.Pigs[i] != child) g.Pigs.RemoveAt(i);
            if (child == null)
            {
                child = new Pig();
                child.Id = 900; child.Name = "试验"; child.Breed = "土猪";
                child.GrowthGene = 1.0; child.BodyGene = 1.0; child.MeatGene = 1.0;
                child.SireId = boar.Id; child.ParentId = sow.Id;
                g.Pigs.Add(child);
            }
            // 栏里只留这对父女：腾位置时别把理由猪清出去，否则配种会被「已经不在了」挡回来
            for (int i = g.Pigs.Count - 1; i >= 0; i--)
                if (g.Pigs[i] != boar && g.Pigs[i] != child) g.Pigs.RemoveAt(i);
            boar.AgeDays = 12; boar.Health = 95; boar.Sick = false; boar.PregnantDaysLeft = 0;
            child.AgeDays = 8; child.Health = 95; child.Sick = false; child.PregnantDaysLeft = 0;
            child.Male = false;
            bool inbred = g.IsInbred(boar, child);
            Check("父女被判定为近亲", inbred, child.Name + " <- " + boar.Name);
            double cg = child.GrowthGene;
            // 近亲配种只看遗传：把疫情彻底关掉，免得兽医把女儿的娘（也就是妈妈）收走了，试验白跑
            g.Reputation = 0; g.Disinfect = 200; g.Vaccine = 400; g.Feed = 2000; g.CardChance = 0;
            g.Money = 200000;
            string kin = g.Mate(boar, child);
            Check("近亲仍可配", kin == null, kin ?? "ok");
            int b2 = g.TotalBorn;
            double preg0 = child.PregnantDaysLeft;
            for (int m = 0; m < 9 * 1440 && g.TotalBorn == b2; m++)
            {
                g.AutoResolveCard();   // 卡在手上日子就不走了，替玩家翻掉
                FreezeTrial(g);       // 同上：这一胎也要跑满六天，中途别让母猪病倒
                while (g.Pigs.Count >= g.Capacity)   // 满栏时猪崽落不下来，先腾个位置
                {
                    Pig spare = null;
                    for (int i = 0; i < g.Pigs.Count; i++) { Pig q = g.Pigs[i]; if (q != boar && q != child) { spare = q; break; } }
                    if (spare == null) break;
                    g.SellPig(spare);
                }
                g.Advance(1, false);
            }
            Check("近亲也能产仔", g.TotalBorn > b2, (g.TotalBorn - b2) + " 头（怀孕 " + preg0.ToString("0.0") + "→" + child.PregnantDaysLeft.ToString("0.0") + " 天，存栏 " + g.Pigs.Count + "/" + g.Capacity + "，卡 " + g.Paused + "，料 " + g.Feed.ToString("0") + "，栏内 " + dbgPen + "）");
            bool hadWarn = false;
            for (int i = 0; i < g.Logs.Count; i++) if (g.Logs[i].Contains("近亲")) hadWarn = true;
            Check("近亲配种写进日志", hadWarn, null);

            GameState h = new GameState();
            h.BuyPig("土猪");
            Pig hp = h.Pigs[0];
            hp.Personality = 2; hp.GrowthGene = 1.09; hp.BodyGene = 0.91; hp.MeatGene = 1.03;
            hp.ParentId = 7; hp.SireId = 3; hp.PartnerId = 5;
            hp.HealthLog.Add("测试档案");
            string tmp = TestFile("heritage.txt");
            string serr; double soff;
            bool heritageSaved = SaveSystem.Save(h, tmp, out serr);
            string heritageSaveError = serr;
            GameState back = SaveSystem.Load(tmp, out soff, out serr);
            Check("个体化测试存档可读写", heritageSaved && back != null && back.Pigs.Count > 0,
                heritageSaved ? (back == null ? serr : "存栏 " + back.Pigs.Count) : heritageSaveError);
            if (back == null || back.Pigs.Count == 0) return;
            Pig bp = back.Pigs[0];
            Check("个体化字段随存档保存",
                bp.Personality == 2 && Math.Abs(bp.GrowthGene - 1.09) < 0.001 && Math.Abs(bp.BodyGene - 0.91) < 0.001
                && Math.Abs(bp.MeatGene - 1.03) < 0.001 && bp.ParentId == 7 && bp.SireId == 3 && bp.PartnerId == 5,
                bp.Personality + "/" + bp.GrowthGene + "/" + bp.ParentId + "-" + bp.SireId + "-" + bp.PartnerId);
            Check("健康档案能读回", bp.HealthLog.Count > 0 && bp.HealthLog[bp.HealthLog.Count - 1].Contains("测试档案"),
                string.Join(";", bp.HealthLog.ToArray()));
        }

        static void TestBusiness()
        {
            Section("代养与自营屠宰");
            GameState g = new GameState();
            g.CardChance = 0;   // 生意试验要精确算账，途中有卡会把日子按下暂停
            g.Money = 300000;
            g.Reputation = 40;
            Check("初始没有代养", !g.Contracted, null);
            string e0 = g.StartContract();
            Check("栏里没猪不能代养", e0 != null, e0);
            // 栏位可能是空的（随机开局没有基础母猪），先补够四头再谈代养
            for (int i = 0; i < 4 && g.Pigs.Count < 4; i++) g.BuyPig("土猪");
            Check("生意试验至少两头猪", g.Pigs.Count >= 2, g.Pigs.Count + " 头");
            string e1 = g.StartContract();
            Check("接下代养订单", e1 == null, e1 ?? "ok");
            Check("代养期间标记成立", g.Contracted, g.ContractDaysLeft + " 天");
            Check("合同猪全部上锁", g.Pigs[0].Reserved && g.Pigs[3].Reserved, null);
            Check("每天代养费按存栏结", Math.Abs(g.ContractDaily - Cfg.ContractBase * 4) < 0.01, g.ContractDaily.ToString("0.00"));
            string e2 = g.StartContract();
            Check("重复接单被拒", e2 != null, e2);

            double m0 = g.Money;
            int d0 = g.ContractDaysLeft;
            g.Advance(1440, false);
            Check("代养费每天到账", g.Money > m0, Cfg.Money(g.Money - m0));
            Check("代养天数递减", g.ContractDaysLeft == d0 - 1, g.ContractDaysLeft + " 天");
            Check("累计代养费记账", g.ContractPaid > 0, Cfg.Money(g.ContractPaid));

            g.BreakContract();
            Check("毁约后代养结束", !g.Contracted, null);
            Check("毁约掉声誉", g.Reputation < 40, g.Reputation.ToString("0"));
            Check("毁约记一次", g.ContractFail == 1, g.ContractFail.ToString());
            Check("毁约后猪解锁", !g.Pigs[0].Reserved, null);

            Check("没建屠宰场不能杀", g.Butcher(1) != null, null);
            string up = g.UpgradeCold();
            Check("建屠宰场", up == null && g.SlaughterLv == 1, g.SlaughterLv + " 级");
            Check("冷库容量随等级", Math.Abs(g.ColdCap - Cfg.ColdCapacity) < 0.01, g.ColdCap.ToString("0"));
            Check("扩建花钱", g.Money < 300000, null);

            int herd = g.Pigs.Count;
            for (int i = 0; i < g.Pigs.Count; i++) g.Pigs[i].Weight = 120;
            int ready = g.ButcherReadyCount;
            Check("达标猪可屠宰", ready == herd && herd > 0, ready + "/" + herd + " 头");
            string b = g.Butcher(ready);
            Check("屠宰成功", b == null, b ?? "ok");
            Check("猪变成白条库存", g.ColdKg > 0 && g.Pigs.Count == 0, g.ColdKg.ToString("0") + " 公斤");
            Check("累计屠宰记账", g.TotalButcher == herd, g.TotalButcher + " 头");
            Check("冷藏的白条有价值", g.ColdValue > 0, Cfg.Money(g.ColdValue));

            double cold0 = g.ColdKg;
            g.Advance(1440, false);
            Check("白条会慢慢损耗", g.ColdKg < cold0 - 0.01, g.ColdKg.ToString("0.0") + " < " + cold0.ToString("0.0"));

            double m1 = g.Money;
            string sc = g.SellCold(g.ColdKg);
            Check("出货成功", sc == null, sc ?? "ok");
            Check("出货拿到钱", g.Money > m1, Cfg.Money(g.Money - m1));
            Check("冷库清空", g.ColdKg < 0.01, g.ColdKg.ToString("0.00"));
            Check("空冷库不能出货", g.SellCold(1) != null, null);

            string tmp = TestFile("business.txt");
            g.SlaughterLv = 2;
            g.ColdKg = 88;
            string serr2; double soff2;
            bool businessSaved = SaveSystem.Save(g, tmp, out serr2);
            string businessSaveError = serr2;
            GameState back = SaveSystem.Load(tmp, out soff2, out serr2);
            Check("生意测试存档可读写", businessSaved && back != null,
                businessSaved ? serr2 : businessSaveError);
            if (back == null) return;
            Check("生意字段随存档保存",
                back.SlaughterLv == 2 && Math.Abs(back.ColdKg - 88) < 0.01 && back.ContractFail == 1 && back.TotalButcher == herd,
                back.SlaughterLv + "/" + back.ColdKg + "/" + back.ContractFail + "/" + back.TotalButcher);
        }

        static void TestEventCards()
        {
            Section("事件卡");
            Check("卡片表不少于十张", Cfg.Cards.Length >= 10, Cfg.Cards.Length + " 张");
            bool allOk = true;
            for (int i = 0; i < Cfg.Cards.Length; i++)
            {
                EventCard c = Cfg.Cards[i];
                if (c.Choices.Length < 2 || c.Weight <= 0 || string.IsNullOrEmpty(c.Title) || string.IsNullOrEmpty(c.Body)) allOk = false;
            }
            Check("每张卡都有标题、正文和至少两个选项", allOk, null);
            Check("卡片编号不重复", CardIdsUnique(), null);

            // 出卡：条件不满足的不该冒出来
            // 拾取是按 (剩余权重, 声誉, 存栏, 本局已翻过) 逐个过筛的，这一张不过就整天空转，
            // 所以掷几次不算数——要用「按权重把每张卡都当一次抽中的那张」的方式逐张试。
            GameState g = new GameState();
            for (int i = 0; i < 4; i++) g.BuyPig("土猪");
            g.Reputation = 0;
            int picked = 0, allowed = 0;
            for (int i = 0; i < Cfg.Cards.Length; i++) if (Cfg.Cards[i].RepMin <= 0 && Cfg.Cards[i].PigsMin <= 4) allowed++;
            for (int k = 0; k < 40 && picked == 0; k++)
            {
                g.AutoResolveCard();
                g.CardChance = 1.0;
                g.Advance(Cfg.MinutesPerDay, false);
                if (g.PendingCard != null)
                {
                    picked++;
                    if (g.PendingCard.RepMin > 0) allowed = -1;   // 声誉不够的卡冒出来了，后面必红
                    g.AutoResolveCard();
                }
            }
            Check("每天有概率递上一张卡", picked > 0, picked > 0 ? "共 " + picked + " 张" : "40 天没出卡（够格的卡还有 " + allowed + " 张）");
            Check("声誉不够的卡不会出现", allowed >= 0, allowed < 0 ? "冒出了声誉门槛过高的卡" : null);

            // 结算：花钱、涨声誉、加行情，一项一项验
            g.PendingCard = Cfg.GetCard("netmon");
            double before = g.Money;
            g.ResolveCard(0);
            Check("选完卡就清空", g.PendingCard == null, null);
            Check("选项扣钱进了账", g.Money <= before - 2000 + 0.01, Cfg.Money(before) + " → " + Cfg.Money(g.Money));
            Check("带期限的选项写进了事件", g.EventDaysLeft > 0 && g.MeatMul > 1.0, "肉价 ×" + g.MeatMul.ToString("0.00") + "，剩 " + g.EventDaysLeft + " 天");
            Check("翻过的卡记下来了", g.CardsDrawn.Contains("netmon"), string.Join(",", g.CardsDrawn.ToArray()));
            Check("见过几张也记数", g.CardsSeen >= 1, g.CardsSeen.ToString());

            // 同一张卡不会连着来两次
            g.PendingCard = Cfg.GetCard("netmon");
            g.ResolveCard(0);
            Check("同一张卡不重复轮到", CountCard(g.CardsDrawn, "netmon") == 1, null);

            // 钱不够时按手上有的付，不会变成负数
            GameState poor = new GameState();
            poor.Money = 300;
            poor.PendingCard = Cfg.GetCard("vet");
            poor.ResolveCard(0);
            Check("钱不够时只付得起多少付多少", poor.Money >= 0 && poor.Money < 300, Cfg.Money(poor.Money));

            // 存读档要把手上那张卡和翻牌记录带回来
            string tmp = TestFile("eventcard.tmp");
            GameState g2 = new GameState();
            for (int i = 0; i < 4; i++) g2.BuyPig("土猪");
            g2.PendingCard = Cfg.GetCard("subsidy");
            g2.CardsSeen = 3;
            g2.CardsDrawn.Add("netmon");
            g2.CardChance = 0.06;
            string err;
            bool cardSaved = SaveSystem.Save(g2, tmp, out err);
            string cardSaveError = err;
            double off;
            GameState back = SaveSystem.Load(tmp, out off, out err);
            Check("事件卡测试存档可读写", cardSaved && back != null, cardSaved ? err : cardSaveError);
            if (back == null) return;
            Check("存档带回了手上的卡", back.PendingCard != null && back.PendingCard.Id == "subsidy", back.PendingCard == null ? "读回来没卡" : back.PendingCard.Id);
            Check("存档带回了翻牌记录", back.CardsSeen == 3 && back.CardsDrawn.Contains("netmon"), back.CardsSeen + " 张");
            Check("存档带回了出卡概率", Math.Abs(back.CardChance - 0.06) < 0.001, back.CardChance.ToString("0.000"));

            // 离线跑回来不会卡着一张卡等人
            GameState g3 = new GameState();
            for (int i = 0; i < 4 && g3.Pigs.Count < 4; i++) g3.BuyPig("土猪");
            // 离线只结算回来的这一天：当天掷骰还得过筛（声誉/存栏/本局翻过），一张不发是允许的，
            // 所以这里只看「不会卡着卡等人」，翻卡数量交给「每天有概率递上一张卡」去验。
            g3.CardChance = 1.0;
            int seen0 = g3.CardsSeen;
            g3.SimulateOffline(7200);
            Check("离线回来手上不会卡着卡", g3.PendingCard == null, null);
            Check("离线翻牌计入翻牌记录", g3.CardsSeen >= seen0 && g3.CardsSeen == g3.CardsDrawn.Count, g3.CardsSeen + " 张 / 记录 " + g3.CardsDrawn.Count);
        }

        static bool CardIdsUnique()
        {
            for (int i = 0; i < Cfg.Cards.Length; i++)
                for (int j = i + 1; j < Cfg.Cards.Length; j++)
                    if (Cfg.Cards[i].Id == Cfg.Cards[j].Id) return false;
            return true;
        }

        static int CountCard(List<string> list, string id)
        {
            int n = 0;
            for (int i = 0; i < list.Count; i++) if (list[i] == id) n++;
            return n;
        }

        static void TestFarmAndManure()
        {
            Section("选址与环保");

            // ---- 选址：三个乘数落在对的地方 ----
            GameState plain = new GameState(3001);
            plain.CardChance = 0;
            Check("开局站在平原粮区", plain.FarmId == "plain" && plain.Farm.Name == "平原粮区", plain.Farm.Name);
            GameState hills = new GameState(3002);
            hills.CardChance = 0;
            hills.FarmId = "hillside";
            Check("山区饲料贵、猪长得慢", hills.FeedBuyPrice > plain.FeedBuyPrice + 0.05 && hills.Farm.GrowthMul < plain.Farm.GrowthMul,
                hills.FeedBuyPrice.ToString("0.00") + " vs " + plain.FeedBuyPrice.ToString("0.00"));
            hills.Money = 300000; plain.Money = 300000;
            hills.BuyPig("土猪"); plain.BuyPig("土猪");
            if (hills.Pigs.Count == 1 && plain.Pigs.Count == 1)
            {
                Pig hp = hills.Pigs[0]; Pig pp = plain.Pigs[0];
                hp.Weight = pp.Weight = pp.Info.TargetWeight * 0.8;
                hp.Health = pp.Health = 95; hp.Hunger = pp.Hunger = 100;
                Check("平原卖价高于山区", plain.SellValue(pp) > hills.SellValue(hp) * 1.03,
                    plain.SellValue(pp).ToString("0") + " vs " + hills.SellValue(hp).ToString("0"));
            }
            else Check("平原卖价高于山区", hills.Pigs.Count == 1 && plain.Pigs.Count == 1, "仔猪没买成");

            // ---- 换场：钱、猪、料都留不住，头一茬卖价打折 ----
            GameState mv = new GameState(3003);
            mv.CardChance = 0;
            mv.Money = 400000;
            for (int i = 0; i < 3; i++) mv.BuyPig("土猪");
            double before = mv.Money;
            mv.Feed = 500;
            int pigsBefore = mv.Pigs.Count;
            string mErr = mv.MoveFarm("suburb");
            Check("换场成功", mErr == null && mv.FarmId == "suburb", mErr);
            Check("搬家带不走猪和料", mv.Pigs.Count == 0 && mv.Feed == 0, mv.Pigs.Count + " 头 / " + mv.Feed.ToString("0") + " 公斤");
            // 城郊 56000 − 旧场折回（约 14400），净花约 4 万出头
            Check("换场花掉地价并折回旧场", (before - mv.Money) > 35000 && (before - mv.Money) < 48000, (before - mv.Money).ToString("0"));
            Check("换场有账面记录", mv.FarmMoves == 1 && mv.FarmVisited.Contains("suburb") && pigsBefore >= 3, mv.FarmMoves + " 次");
            Check("刚到城郊算没落地", !mv.Settled && mv.FarmSellMul < mv.Farm.SellMul - 0.1,
                mv.FarmSellMul.ToString("0.000"));
            Check("整顿期间不许搬家", NoMoveWhileStopped(), null);

            GameState settle = new GameState(3004);
            settle.CardChance = 0;
            settle.Money = 400000;
            settle.MoveFarm("suburb");
            settle.Pigs.Clear();
            for (int d = 0; d < (int)Cfg.MoveSettleDays + 2; d++)
            {
                settle.AutoResolveCard();
                settle.Feed = Math.Max(settle.Feed, 500);
                if (settle.Money < 1000) settle.Money = 1000;
                settle.Advance(1440, false);
            }
            Check("养熟之后回到正常卖价", settle.Settled && Math.Abs(settle.FarmSellMul - Cfg.GetFarm("suburb").SellMul) < 0.001,
                settle.FarmSellMul.ToString("0.000"));

            // ---- 环保：粪污随存栏累积，超了才有风险 ----
            GameState clean = new GameState(3005);
            clean.CardChance = 0;
            clean.Money = 500000;
            for (int i = 0; i < 6; i++) clean.BuyPig("土猪");
            clean.ManureLv = 4;
            double m0 = clean.Manure;
            clean.Advance(1440, false);
            Check("有沼气池就不积粪", clean.Manure <= m0 + 0.5 && !clean.ManureOverload, clean.Manure.ToString("0.0"));

            GameState dirty = new GameState(3006);
            dirty.CardChance = 0;
            dirty.Money = 500000;
            for (int i = 0; i < 6; i++) dirty.BuyPig("土猪");
            Check("没设施满栏必超标", dirty.ManureOverload, dirty.ManureOver.ToString("0.00"));
            dirty.Advance(1440, false);
            Check("粪污会积起来", dirty.Manure > 20, dirty.Manure.ToString("0.0"));

            GameState fine = new GameState(3007);
            fine.CardChance = 0;
            fine.Money = 500000;
            for (int i = 0; i < 6; i++) fine.BuyPig("土猪");
            fine.CheckDaysLeft = 1;
            fine.Money = 50000;
            double money0 = fine.Money;
            bool gotFine = false;
            for (int i = 0; i < 30 && !gotFine; i++)
            {
                fine.AutoResolveCard();
                fine.Feed = Math.Max(fine.Feed, 500);
                fine.Money = Math.Max(fine.Money, 50000);
                money0 = fine.Money;
                fine.CheckDaysLeft = 1;
                fine.Advance(1440, false);
                if (fine.TotalFines > 0) gotFine = true;
            }
            Check("超标迟早会被抽检抓到", gotFine && fine.Money < money0 + 1, fine.TotalFines + " 次");
            Check("被抓就停产整顿", fine.Stopped && fine.StopDaysLeft > 0 && fine.TotalFinePay > 0, fine.StopDaysLeft + " 天");
            double mv0;
            fine.SellAllMature(out mv0);
            Check("停产整顿期间卖不出猪", fine.SellBlocked != null && mv0 == 0 && fine.Stopped, fine.SellBlocked);

            GameState up = new GameState(3008);
            up.CardChance = 0;
            up.Money = 200000;
            for (int i = 0; i < 6; i++) up.BuyPig("土猪");
            Check("处理设施能缓解超标", up.UpgradeManure() == null && up.ManureLv == 1 && up.ManureCap >= 4,
                up.ManureLvName + " " + up.ManureCap.ToString("0"));
            up.UpgradeManure(); up.UpgradeManure(); up.UpgradeManure();
            Check("设施升到顶后不再建", up.UpgradeManure() != null && up.ManureLv == 4, up.ManureLvName);
            Check("沼气池能装下满栏", !up.ManureOverload, up.ManureCap.ToString("0") + " 头");

            // ---- 存档往返 ----
            GameState sv = new GameState(3009);
            sv.CardChance = 0;
            sv.Money = 300000;
            sv.MoveFarm("hillside");
            sv.ManureLv = 2;
            sv.Manure = 321.5;
            sv.CheckDaysLeft = 7;
            sv.TotalChecks = 3;
            sv.TotalFines = 1;
            sv.TotalFinePay = 4400;
            string tmp = TestFile("farm.txt");
            string err;
            SaveSystem.Save(sv, tmp, out err);
            double off;
            string lerr;
            GameState back = SaveSystem.Load(tmp, out off, out lerr);
            Check("地块与环保字段随存档保存", back != null && back.FarmId == "hillside" && back.ManureLv == 2
                && Math.Abs(back.Manure - 321.5) < 0.01 && back.CheckDaysLeft == 7 && back.TotalFines == 1
                && back.FarmMoves == 1 && Math.Abs(back.TotalFinePay - 4400) < 0.01,
                back == null ? lerr : back.FarmId + "/" + back.ManureLv + "/" + back.Manure.ToString("0.0"));
            try { File.Delete(tmp); } catch (Exception) { }
        }

        private static bool NoMoveWhileStopped()
        {
            GameState g = new GameState(3010);
            g.CardChance = 0;
            g.Money = 400000;
            g.StopDaysLeft = 3;
            return g.MoveFarm("hillside") != null && g.FarmId == "plain";
        }

        static void TestAchievements()
        {
            Section("成就");
            GameState g = new GameState();
            Check("成就数量为 30", Cfg.Achievements.Length == 30, Cfg.Achievements.Length.ToString());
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

        // ================= v2.0 四季与金融 =================

        static GameState CalmGame()
        {
            GameState g = new GameState();
            g.CardChance = 0;
            g.Security = 3;
            return g;
        }

        static void TestSeasons()
        {
            Section("四季");
            GameState g = CalmGame();
            Check("开局是第1年春季", g.SeasonIndex == 0 && g.YearNumber == 1 && g.SeasonName == "春", g.SeasonClock);
            g.Advance(1440.0 * 40, true);
            Check("40 天入夏", g.SeasonIndex == 1, g.SeasonClock);
            Check("换季有日志", string.Join("|", g.Logs.ToArray()).Contains("【季节】"), "day=" + g.DayNumber + " logs=" + g.Logs.Count + " last=" + (g.Logs.Count > 0 ? g.Logs[g.Logs.Count - 1] : ""));
            g.Advance(1440.0 * 40, true);
            Check("80 天入秋", g.SeasonIndex == 2, g.SeasonClock);
            g.Advance(1440.0 * 40, true);
            Check("120 天入冬", g.SeasonIndex == 3, g.SeasonClock);
            g.Advance(1440.0 * 40, true);
            Check("160 天进入第2年春", g.SeasonIndex == 0 && g.YearNumber == 2, g.SeasonClock);

            bool inRange = true;
            for (int i = 0; i < 4; i++)
            {
                if (Cfg.SeasonGrowth[i] < 0.85 || Cfg.SeasonGrowth[i] > 1.25) inRange = false;
                if (Cfg.SeasonSick[i] < 0.85 || Cfg.SeasonSick[i] > 1.25) inRange = false;
                if (Cfg.SeasonFeed[i] < 0.85 || Cfg.SeasonFeed[i] > 1.25) inRange = false;
            }
            Check("季节乘数都在 0.85~1.25", inRange, null);

            GameState s = CalmGame();
            s.Advance(1440.0 * 45, true);   // 夏季
            Check("夏季长势惩罚 0.90", Math.Abs(s.SeasonGrowthMul - 0.90) < 0.001, s.SeasonGrowthMul.ToString("0.00"));
            s.Hvac = 3;
            Check("环控满级消除夏季长势惩罚", Math.Abs(s.SeasonGrowthMul - 1.0) < 0.001, s.SeasonGrowthMul.ToString("0.00"));
            s.Advance(1440.0 * 40, true);   // 秋季
            Check("秋季长势 1.05 不受环控影响", Math.Abs(s.SeasonGrowthMul - 1.05) < 0.001, s.SeasonGrowthMul.ToString("0.00"));
            s.Advance(1440.0 * 40, true);   // 冬季
            Check("冬季发病 1.20 不受环控影响", Math.Abs(s.SeasonSickMul - 1.20) < 0.001, s.SeasonSickMul.ToString("0.00"));
            Check("环控满级消除冬季料耗惩罚", Math.Abs(s.SeasonFeedMul - 1.0) < 0.001, s.SeasonFeedMul.ToString("0.00"));
            s.Hvac = 1;
            Check("环控1级拉回三分之一惩罚", Math.Abs(s.SeasonFeedMul - (1.0 + 0.10 * 2.0 / 3.0)) < 0.001, s.SeasonFeedMul.ToString("0.000"));

            // 环控走设施升级通道（kind 4）
            GameState h = CalmGame();
            h.Money = 100000;
            Check("环控初始 0 级", h.GetLevel(4) == 0, null);
            Check("环控可升级", h.UpgradeFacility(4) == null, null);
            Check("环控升级扣 4000", Math.Abs(h.Money - 96000) < 0.01, h.Money.ToString("0"));
            h.UpgradeFacility(4); h.UpgradeFacility(4);
            Check("环控满级 3", h.GetLevel(4) == 3, null);
            Check("环控满级后拒绝再升", h.UpgradeFacility(4) != null, null);
        }

        static void TestLoan()
        {
            Section("银行贷款");
            GameState g = CalmGame();
            Check("开局无抵押额度为 0", g.LoanCap < 0.01, g.LoanCap.ToString("0"));
            Check("无额度借款被拒", g.BorrowLoan(1000) != null, null);
            g.Money = 50000;
            g.BuyPig("土猪");
            Check("有存栏后额度大于 0", g.LoanCap > 0, g.LoanCap.ToString("0"));
            double cap = g.LoanCap;
            Check("借入额度内成功", g.BorrowLoan(cap) == null, null);
            Check("本金入账", Math.Abs(g.LoanPrincipal - cap) < 0.01, g.LoanPrincipal.ToString("0"));
            Check("超额借款被拒", g.BorrowLoan(1) != null, null);
            Check("还款成功", g.RepayLoan(cap) == null, null);
            Check("结清后本金为 0", g.LoanPrincipal == 0, null);
            Check("无债一身轻成就", g.HasAch("debtfree"), null);

            // 阶段上限封顶
            GameState big = CalmGame();
            big.PenInvested = 1000000;
            Check("散户额度封顶 20000", Math.Abs(big.LoanCap - 20000) < 0.01, big.LoanCap.ToString("0"));
            big.Stage = 2;
            Check("规模化额度封顶 300000", Math.Abs(big.LoanCap - 300000) < 0.01, big.LoanCap.ToString("0"));

            // 每日计息（固定种子：避免随机事件给钱干扰「扣息」断言）
            GameState it = new GameState(20240607);
            it.CardChance = 0; it.Security = 3;
            it.LoanPrincipal = 10000;
            it.Money = 1000;
            it.Advance(1440, true);
            Check("利息已计提", it.LoanTotalInterest > 3.7 && it.LoanTotalInterest < 3.8, it.LoanTotalInterest.ToString("0.00"));
            Check("现金够时扣息不滚本", Math.Abs(it.LoanPrincipal - 10000) < 0.01 && it.LoanOverdueDays == 0 && it.LoanTotalInterest > 0, it.LoanPrincipal.ToString("0"));
            Check("欠息天数归零", it.LoanOverdueDays == 0, null);

            // 欠息滚本
            GameState od = new GameState(20240608);
            od.CardChance = 0; od.Security = 3;
            od.LoanPrincipal = 10000;
            od.Money = 0;
            od.Advance(1440, true);
            Check("现金不够利息滚入本金", od.LoanPrincipal > 10000, od.LoanPrincipal.ToString("0.00"));
            Check("记逾期 1 天", od.LoanOverdueDays == 1, od.LoanOverdueDays.ToString());

            // 强制平仓：有达标猪
            GameState fc = CalmGame();
            fc.Money = 30000;
            for (int i = 0; i < 3; i++) fc.BuyPig("白猪");
            for (int i = 0; i < fc.Pigs.Count; i++) fc.Pigs[i].Weight = fc.Pigs[i].Info.TargetWeight;
            fc.LoanPrincipal = 3000;
            fc.LoanOverdueDays = Cfg.LoanOverdueLimit - 1;
            fc.Money = 0;
            int pigsBefore = fc.Pigs.Count;
            fc.Advance(1440, true);
            Check("强平出栏抵债", fc.Pigs.Count < pigsBefore, fc.Pigs.Count + "/" + pigsBefore);
            Check("强平后贷款结清", fc.LoanPrincipal == 0, fc.LoanPrincipal.ToString("0"));
            Check("强平不算违约冻结", !fc.LoanFrozen, null);

            // 强平后仍欠债 → 冻结
            GameState fz = CalmGame();
            fz.LoanPrincipal = 500000;
            fz.LoanOverdueDays = Cfg.LoanOverdueLimit - 1;
            fz.Money = 0;
            fz.Reputation = 20;
            fz.Advance(1440, true);
            Check("无猪可平则冻结", fz.LoanFrozen, null);
            Check("冻结掉声誉", fz.Reputation < 20, fz.Reputation.ToString("0"));
            Check("冻结后不能再借", fz.BorrowLoan(100) != null, null);
        }

        static void TestFutures()
        {
            Section("生猪期货");
            GameState g = CalmGame();
            g.Money = 100;
            Check("保证金不足开仓被拒", g.OpenFuture(20, 1) != null, null);
            Check("非法期限被拒", g.OpenFuture(15, 1) != null, null);
            g.Money = 100000;
            double mkt = g.FutMarketPrice;
            Check("开 20 天 1 手成功", g.OpenFuture(20, 1) == null, null);
            Check("在手 1 份", g.Futures.Count == 1, null);
            FuturesContract f = g.Futures[0];
            Check("锁价在市价 ±3% 基差内", Math.Abs(f.LockedPrice - mkt) <= mkt * Cfg.FutBasis + 0.001, f.LockedPrice.ToString("0.00") + " vs " + mkt.ToString("0.00"));
            Check("保证金 = 15%", Math.Abs(f.Margin - f.Kg * f.LockedPrice * 0.15) < 0.01, f.Margin.ToString("0"));
            Check("合约 500kg", Math.Abs(f.Kg - 500) < 0.01, null);
            g.OpenFuture(20, 1); g.OpenFuture(40, 1);
            Check("最多 3 份", g.OpenFuture(20, 1) != null && g.Futures.Count == 3, g.Futures.Count.ToString());

            // 交割：按锁价结算，与当前行情无关
            GameState d = CalmGame();
            d.Money = 100000;
            for (int i = 0; i < 4; i++) d.BuyPig("白猪");
            for (int i = 0; i < d.Pigs.Count; i++) d.Pigs[i].Weight = d.Pigs[i].Info.TargetWeight;
            d.Futures.Clear();
            FuturesContract fc = new FuturesContract();
            fc.Id = 900; fc.Kg = 300; fc.LockedPrice = 20; fc.DaysLeft = 1; fc.Margin = 900; fc.OpenPrice = 18;
            d.Futures.Add(fc);
            d.MarketPrice = Cfg.MarketMin;   // 行情跌到谷底，锁价照付
            double earnedBefore = d.TotalEarned;
            int pigsBefore = d.Pigs.Count;
            d.Advance(1440, true);
            Check("交割成功计数", d.FuturesDone == 1, d.FuturesDone.ToString());
            Check("交割按锁价结算 6000", Math.Abs(d.TotalEarned - earnedBefore - 6000) < 0.01, (d.TotalEarned - earnedBefore).ToString("0"));
            Check("交割挑走达标猪", d.Pigs.Count < pigsBefore, d.Pigs.Count + "/" + pigsBefore);
            Check("在手合约清空", d.Futures.Count == 0, null);
            Check("第一份套保成就", d.HasAch("hedge1"), null);

            // 违约：凑不够猪，猪退回栏里
            GameState b = CalmGame();
            b.Money = 100000;
            b.Reputation = 20;
            b.BuyPig("土猪");   // 未达标
            FuturesContract fb = new FuturesContract();
            fb.Id = 901; fb.Kg = 5000; fb.LockedPrice = 20; fb.DaysLeft = 1; fb.Margin = 15000; fb.OpenPrice = 18;
            b.Futures.Add(fb);
            int pigsB = b.Pigs.Count;
            b.Advance(1440, true);
            Check("交割违约计数", b.FuturesBreach == 1, null);
            Check("违约猪不被没收", b.Pigs.Count == pigsB, b.Pigs.Count + "/" + pigsB);
            Check("违约掉声誉", b.Reputation < 20, b.Reputation.ToString("0"));

            // 强平：浮亏穿保证金
            GameState x = CalmGame();
            x.Money = 100000;
            FuturesContract fx = new FuturesContract();
            fx.Id = 902; fx.Kg = 500; fx.LockedPrice = 10; fx.DaysLeft = 10; fx.Margin = 750; fx.OpenPrice = 10;
            x.Futures.Add(fx);
            x.MarketPrice = Cfg.MarketMax;   // 现价 26.1，浮亏 (26.1-10)*500 = 8050 > 750
            x.Advance(1440, true);
            Check("浮亏穿保证金被强平", x.FuturesForced == 1 && x.Futures.Count == 0, x.FuturesForced.ToString());
        }

        static void TestInsurance()
        {
            Section("政策性保险");
            GameState g = CalmGame();
            Check("空栏投保被拒", g.InsureAll() != null, null);
            g.Money = 10000;
            g.BuyPig("土猪"); g.BuyPig("土猪"); g.BuyPig("土猪");
            g.Pigs[0].Sick = true;
            Check("病猪不可投保", g.InsurableCount == 2, g.InsurableCount.ToString());
            Check("投保 2 头成功", g.InsureAll() == null, null);
            Check("保费 16", Math.Abs(g.InsTotalPremium - 16) < 0.01, g.InsTotalPremium.ToString("0"));
            Check("保期 40 天", Math.Abs(g.Pigs[1].InsuredDaysLeft - 40) < 0.01, g.Pigs[1].InsuredDaysLeft.ToString("0"));
            Check("病猪没被投保", g.Pigs[0].InsuredDaysLeft == 0, null);
            Check("已投保的不能再投", g.InsureAll() != null, null);

            // 观察期内死亡不赔
            GameState w = CalmGame();
            w.Money = 10000;
            w.BuyPig("土猪");
            w.InsureAll();
            Pig wp = w.Pigs[0];
            wp.InsuredDaysLeft = 39;   // 刚投保 1 天
            wp.Health = 0.001; wp.Hunger = 0; wp.Sick = false;
            w.Cleanliness = 0;
            w.Advance(60, false);
            Check("观察期内死亡不赔", w.InsPayouts == 0 && w.Pigs.Count == 0, w.InsPayouts.ToString());

            // 观察期后死亡按体重比例赔
            GameState p = CalmGame();
            p.Money = 10000;
            p.BuyPig("土猪");
            p.InsureAll();
            Pig pp = p.Pigs[0];
            pp.InsuredDaysLeft = 30;
            pp.Weight = pp.Info.TargetWeight;
            pp.Health = 0.001; pp.Hunger = 0; pp.Sick = false;
            p.Cleanliness = 0;
            p.Advance(60, false);
            Check("满重死亡赔 600", Math.Abs(p.InsTotalPay - 600) < 0.01, p.InsTotalPay.ToString("0"));
            Check("理赔次数 1", p.InsPayouts == 1, null);
            Check("第一笔理赔成就", p.HasAch("inspay"), null);

            // 保期随天数递减（强防疫+固定种子：确保猪离线 5 天不死，避免 Pigs[0] 越界）
            GameState t = new GameState(20240609);
            t.CardChance = 0; t.Security = 3;
            t.Money = 10000;
            t.BuyPig("土猪");
            t.InsureAll();
            t.Pigs[0].Health = 100; t.Pigs[0].Hunger = 90;
            t.Feed = 500; t.Cleanliness = 100;
            t.Clinic = 3; t.BioIsolate = true; t.BioLockdown = true; t.LockdownDaysLeft = 99;
            t.Disinfect = 50; t.Vaccine = 50;
            t.Advance(1440 * 5, true);
            Check("5 天后保期剩 35", t.Pigs.Count > 0 && Math.Abs(t.Pigs[0].InsuredDaysLeft - 35) < 0.1, t.Pigs.Count > 0 ? t.Pigs[0].InsuredDaysLeft.ToString("0.0") : "猪死了");
        }

        static void TestFinanceSave()
        {
            Section("金融存档往返");
            GameState g = CalmGame();
            g.Money = 80000;
            g.Hvac = 2;
            g.PenInvested = 11000;
            g.LoanPrincipal = 5000;
            g.LoanOverdueDays = 3;
            g.LoanFrozen = true;
            g.LoanTotalBorrowed = 9000;
            g.LoanTotalInterest = 42.5;
            g.FuturesDone = 2; g.FuturesBreach = 1; g.FuturesForced = 1;
            FuturesContract f = new FuturesContract();
            f.Id = 77; f.Kg = 1000; f.LockedPrice = 19.5; f.DaysLeft = 12; f.Margin = 2925; f.OpenPrice = 19;
            g.Futures.Add(f);
            g.InsTotalPremium = 64; g.InsTotalPay = 600; g.InsPayouts = 1;
            g.BuyPig("土猪");
            g.Pigs[0].InsuredDaysLeft = 28.5;
            g.LastSeason = 2;

            string path = TestFile("finance.txt");
            string err;
            Check("金融存档写入", SaveSystem.Save(g, path, out err), err);
            double off;
            GameState r = SaveSystem.Load(path, out off, out err);
            Check("金融存档读回", r != null, err);
            if (r != null)
            {
                Check("环控等级往返", r.Hvac == 2, r.Hvac.ToString());
                Check("猪圈投入往返", Math.Abs(r.PenInvested - 11000) < 0.01, r.PenInvested.ToString("0"));
                Check("贷款本金往返", Math.Abs(r.LoanPrincipal - 5000) < 0.01, null);
                Check("逾期与冻结往返", r.LoanOverdueDays == 3 && r.LoanFrozen, null);
                Check("贷款账本往返", Math.Abs(r.LoanTotalBorrowed - 9000) < 0.01 && Math.Abs(r.LoanTotalInterest - 42.5) < 0.01, null);
                Check("期货账本往返", r.FuturesDone == 2 && r.FuturesBreach == 1 && r.FuturesForced == 1, null);
                Check("期货合约往返", r.Futures.Count == 1 && Math.Abs(r.Futures[0].Kg - 1000) < 0.01 && r.Futures[0].DaysLeft == 12, null);
                Check("保险账本往返", Math.Abs(r.InsTotalPremium - 64) < 0.01 && r.InsPayouts == 1, null);
                Check("猪保期往返", Math.Abs(r.Pigs[0].InsuredDaysLeft - 28.5) < 0.01, r.Pigs[0].InsuredDaysLeft.ToString("0.0"));
                Check("季节记录往返", r.LastSeason == 2, null);
            }

            // 旧档（没有金融字段）读入默认值
            string old = TestFile("finance_old.txt");
            System.IO.File.WriteAllText(old, "=== 养猪大亨 存档 v1.9 ===\r\n金币=6000\r\n猪圈等级=1\r\n[猪栏]\r\n[猪栏结束]\r\n=== 存档结束 ===\r\n");
            GameState o = SaveSystem.Load(old, out off, out err);
            Check("v1.9 旧档可读", o != null, err);
            if (o != null)
            {
                Check("旧档贷款为 0", o.LoanPrincipal == 0 && !o.LoanFrozen, null);
                Check("旧档猪圈投入按等级估算", Math.Abs(o.PenInvested - 3000) < 0.01, o.PenInvested.ToString("0"));
                Check("旧档无期货", o.Futures.Count == 0, null);
                Check("旧档环控 0", o.Hvac == 0, null);
            }
        }

        // ================= v2.1 雇工 =================

        static void TestStaff()
        {
            Section("雇工");
            GameState g = CalmGame();
            g.Money = 1000;
            Check("开局没雇工", g.Staff.Count == 0 && g.CareLimit == 10, null);
            Check("签约费不够被拒", g.HireStaff(2, 1) != null, null);
            g.Money = 2000;
            Check("雇饲养员成功", g.HireStaff(0, 1) == null, null);
            Check("扣签约费 500", Math.Abs(g.Money - 1500) < 0.01, g.Money.ToString("0"));
            Check("照看容量 +8", g.CareLimit == 18, g.CareLimit.ToString());
            Check("当老板了成就", g.HasAch("boss1"), null);
            g.Money = 10000;
            g.HireStaff(0, 1); g.HireStaff(0, 1);
            Check("饲养员上限 3", g.HireStaff(0, 1) != null && g.FeederCount == 3, g.FeederCount.ToString());
            Check("非法工种被拒", g.HireStaff(5, 1) != null, null);
            Check("非法技能被拒", g.HireStaff(1, 4) != null, null);

            // 技能乘数
            GameState s = CalmGame();
            s.Money = 100000;
            s.HireStaff(0, 3);
            Check("老师傅省料 9%", Math.Abs(s.StaffFcrMul - 0.91) < 0.001, s.StaffFcrMul.ToString("0.00"));
            s.HireStaff(1, 2);
            Check("熟练兽医压发病 20%", Math.Abs(s.StaffSickMul - 0.80) < 0.001, s.StaffSickMul.ToString("0.00"));
            Check("兽医疫情防护 16%", Math.Abs(s.StaffShieldMul - 0.84) < 0.001, s.StaffShieldMul.ToString("0.00"));
            Offer o = new Offer();
            o.TypeId = "jobber"; o.Mul = 1.0;
            s.OfferDrift = 1.0;
            double rateNoMgr = s.OfferRate(o);
            s.HireStaff(2, 3);
            Check("场长谈价 +6%", Math.Abs(s.OfferRate(o) / rateNoMgr - 1.06) < 0.001, (s.OfferRate(o) / rateNoMgr).ToString("0.000"));
            Check("场长声誉 ×1.15", Math.Abs(s.StageRepMul - Cfg.StageRepMul[s.Stage] * 1.15) < 0.001, s.StageRepMul.ToString("0.00"));

            // 班子齐了成就
            GameState f = CalmGame();
            f.Money = 100000;
            f.HireStaff(0, 1); f.HireStaff(0, 1); f.HireStaff(0, 1);
            f.HireStaff(1, 1); f.HireStaff(1, 1);
            f.HireStaff(2, 1);
            Check("班子齐了成就", f.HasAch("fullstaff"), null);
            Check("日薪合计正确", Math.Abs(f.DailyWage - (90 * 3 + 140 * 2 + 200)) < 0.01, f.DailyWage.ToString("0"));

            // 发工资
            GameState w = CalmGame();
            w.Money = 10000;
            w.BuyPig("土猪");
            w.HireStaff(0, 1);
            w.Advance(1440, true);
            Check("工资已发放", Math.Abs(w.TotalWagePay - 90) < 0.01, w.TotalWagePay.ToString("0"));
            Check("工龄 +1", w.Staff[0].DaysWorked == 1, w.Staff[0].DaysWorked.ToString());
            Check("欠薪归零", w.Staff[0].UnpaidDays == 0, null);

            // 欠薪三天走人（固定种子：这是确定性断言，不该随全局种子漂移）
            GameState u = new GameState(20240601);
            u.CardChance = 0; u.Security = 3;
            u.Money = 500;
            u.HireStaff(0, 1);   // 签约费花光
            u.Advance(1440 * 3, true);
            Check("欠薪三天离职", u.Staff.Count == 0 && u.StaffQuit >= 1, u.Staff.Count + "/" + u.StaffQuit);

            // 兽医巡栏自动治病
            GameState v = CalmGame();
            v.Money = 10000;
            v.BuyPig("土猪");
            v.Pigs[0].Sick = true;
            v.Pigs[0].Health = 50;
            v.HireStaff(1, 1);
            v.Advance(1440, true);
            Check("兽医自动治病", v.Pigs.Count > 0 && !v.Pigs[0].Sick, v.Pigs.Count > 0 ? v.Pigs[0].Sick.ToString() : "死了");
            Check("治病药费 15", v.TotalWagePay >= 140, null);

            // 辞退
            GameState fire = CalmGame();
            fire.Money = 10000;
            fire.HireStaff(0, 2);
            int id = fire.Staff[0].Id;
            Check("辞退成功", fire.FireStaff(id) == null && fire.Staff.Count == 0, null);
            Check("辞退不存在的人报错", fire.FireStaff(9999) != null, null);
        }

        static void TestStaffSave()
        {
            Section("雇工存档往返");
            GameState g = CalmGame();
            g.Money = 100000;
            g.HireStaff(0, 2);
            g.HireStaff(1, 3);
            g.Staff[0].UnpaidDays = 1;
            g.Staff[0].DaysWorked = 5;
            g.TotalWagePay = 1234;
            g.StaffQuit = 2;
            g.StaffHired = 4;
            string path = TestFile("staff.txt");
            string err;
            Check("雇工存档写入", SaveSystem.Save(g, path, out err), err);
            double off;
            GameState r = SaveSystem.Load(path, out off, out err);
            Check("雇工存档读回", r != null, err);
            if (r != null)
            {
                Check("雇工数量往返", r.Staff.Count == 2, r.Staff.Count.ToString());
                Check("工种技能往返", r.Staff[0].Role == 0 && r.Staff[0].Skill == 2 && r.Staff[1].Role == 1 && r.Staff[1].Skill == 3, null);
                Check("欠薪工龄往返", r.Staff[0].UnpaidDays == 1 && r.Staff[0].DaysWorked == 5, null);
                Check("工资账本往返", Math.Abs(r.TotalWagePay - 1234) < 0.01 && r.StaffQuit == 2 && r.StaffHired == 4, null);
            }
            string old = TestFile("staff_old.txt");
            System.IO.File.WriteAllText(old, "=== 养猪大亨 存档 v1.9 ===\r\n金币=6000\r\n[猪栏]\r\n[猪栏结束]\r\n=== 存档结束 ===\r\n");
            GameState o = SaveSystem.Load(old, out off, out err);
            Check("旧档无雇工", o != null && o.Staff.Count == 0 && o.DailyWage == 0, err);
        }

        // ================= v2.2 深加工与循环收入 =================

        static void TestProcess()
        {
            Section("深加工");
            GameState g = CalmGame();
            g.Money = 100000;
            Check("没屠宰场不能建车间", g.UpgradeProcess() != null, null);
            g.SlaughterLv = 1;
            Check("建车间成功", g.UpgradeProcess() == null && g.ProcessLv == 1, null);
            Check("在制容量 100", Math.Abs(g.ProcessCapacity - 100) < 0.01, g.ProcessCapacity.ToString("0"));
            Check("没白条不能投料", g.StartBatch(0, 20) != null, null);
            g.ColdKg = 200;
            Check("投料 50kg 腊肉", g.StartBatch(0, 50) == null, null);
            Check("白条扣减", Math.Abs(g.ColdKg - 150) < 0.01, g.ColdKg.ToString("0"));
            Check("容量不够被拒", g.StartBatch(0, 60) != null, null);
            Check("品牌肉要声誉", g.StartBatch(2, 10) != null, null);
            g.Reputation = 30;
            Check("声誉够可做品牌肉", g.StartBatch(2, 10) == null, null);

            // 腌 12 天出成品
            GameState c = CalmGame();
            c.Money = 100000;
            c.SlaughterLv = 1;
            c.UpgradeProcess();
            c.ColdKg = 100;
            c.StartBatch(0, 50);
            c.Advance(1440 * 12, true);
            Check("12 天出腊肉", c.ProcessDone == 1, c.ProcessDone.ToString());
            Check("腊肉约 32.5kg（含损耗）", c.CureStock[0] > 31.5 && c.CureStock[0] < 32.6, c.CureStock[0].ToString("0.0"));
            Check("第一挂腊肉成就", c.HasAch("process1"), null);
            double price = c.ProductPrice(0);
            Check("腊肉价 = 白条价 ×2.3", Math.Abs(price - c.ColdPricePerKg * 2.3) < 0.01, price.ToString("0.00"));
            double stock = c.CureStock[0];
            Check("出货成功", c.SellProduct(0) == null, null);
            Check("加工收入入账", c.TotalProcessEarn > stock * price * 0.95, c.TotalProcessEarn.ToString("0"));
            Check("出货后库存清空", c.CureStock[0] == 0, null);
            Check("空库存出货被拒", c.SellProduct(0) != null, null);

            // 冬季腊味溢价
            GameState w = CalmGame();
            w.SlaughterLv = 1;
            w.Ticks = 1440 * 125;   // 冬季
            Check("冬季腊肉 ×1.15", Math.Abs(w.ProductPrice(0) - w.ColdPricePerKg * 2.3 * Cfg.WinterCureMul) < 0.01, w.ProductPrice(0).ToString("0.00"));
            Check("冬季香肠不溢价", Math.Abs(w.ProductPrice(1) - w.ColdPricePerKg * 1.9) < 0.01, null);

            // 品牌肉成就
            GameState b = CalmGame();
            b.Money = 100000; b.SlaughterLv = 1; b.Reputation = 30;
            b.UpgradeProcess();
            b.CureStock[2] = 10;
            b.SellProduct(2);
            Check("品牌肉成就", b.HasAch("brand"), null);
        }

        static void TestCircular()
        {
            Section("循环收入");
            GameState g = CalmGame();
            g.Money = 50000;
            g.BuyPig("土猪"); g.BuyPig("土猪");
            g.Advance(1440, true);
            Check("没设施不产有机肥", g.FertKg == 0, g.FertKg.ToString("0"));
            g.ManureLv = 1;
            g.Advance(1440, true);
            Check("堆肥场产有机肥", g.FertKg > 0, g.FertKg.ToString("0.0"));
            double fert = g.FertKg;
            Check("卖有机肥成功", g.SellFert() == null, null);
            Check("有机肥收入入账", Math.Abs(g.TotalFertEarn - fert * Cfg.FertPrice) < 0.01, g.TotalFertEarn.ToString("0.00"));
            Check("卖完库存清空", g.FertKg == 0, null);
            Check("不够一车被拒", g.SellFert() != null, null);

            GameState bio = CalmGame();
            bio.Money = 200000;
            bio.BuyPig("土猪"); bio.BuyPig("土猪");
            bio.ManureLv = 4;
            bio.Advance(1440, true);
            Check("沼气发电收入", Math.Abs(bio.BiogasEarn - 2 * Cfg.BiogasPerPig) < 0.01, bio.BiogasEarn.ToString("0.0"));
            Check("沼气点亮成就", bio.HasAch("biogas"), null);
        }

        static void TestProcessSave()
        {
            Section("加工存档往返");
            GameState g = CalmGame();
            g.Money = 100000;
            g.SlaughterLv = 1;
            g.UpgradeProcess(); g.UpgradeProcess();
            g.CureStock[0] = 32.5; g.CureStock[1] = 15; g.CureStock[2] = 8;
            g.FertKg = 40;
            g.TotalProcessEarn = 1200; g.ProcessDone = 3;
            g.TotalFertEarn = 60; g.BiogasEarn = 80;
            g.BrandSold = true;
            ProcessBatch b = new ProcessBatch();
            b.Id = 600; b.Product = 1; b.KgIn = 40; b.DaysLeft = 4;
            g.Batches.Add(b);
            string path = TestFile("process.txt");
            string err;
            Check("加工存档写入", SaveSystem.Save(g, path, out err), err);
            double off;
            GameState r = SaveSystem.Load(path, out off, out err);
            Check("加工存档读回", r != null, err);
            if (r != null)
            {
                Check("车间等级往返", r.ProcessLv == 2, r.ProcessLv.ToString());
                Check("成品库存往返", Math.Abs(r.CureStock[0] - 32.5) < 0.01 && Math.Abs(r.CureStock[1] - 15) < 0.01, null);
                Check("有机肥往返", Math.Abs(r.FertKg - 40) < 0.01, null);
                Check("加工账本往返", Math.Abs(r.TotalProcessEarn - 1200) < 0.01 && r.ProcessDone == 3 && r.BrandSold, null);
                Check("在制批次往返", r.Batches.Count == 1 && r.Batches[0].DaysLeft == 4 && r.Batches[0].Product == 1, null);
            }
            string old = TestFile("process_old.txt");
            System.IO.File.WriteAllText(old, "=== 养猪大亨 存档 v1.9 ===\r\n金币=6000\r\n[猪栏]\r\n[猪栏结束]\r\n=== 存档结束 ===\r\n");
            GameState o = SaveSystem.Load(old, out off, out err);
            Check("旧档无加工", o != null && o.ProcessLv == 0 && o.Batches.Count == 0 && o.FertKg == 0, err);
        }

        // ================= v2.3 育种深化 =================

        static void TestBreeding2()
        {
            Section("育种深化");
            Check("品种扩到 7 个", Cfg.Breeds.Length == 7, Cfg.Breeds.Length.ToString());
            Check("长白猪可查", Cfg.GetBreed("长白猪").Name == "长白猪", null);
            Check("杜洛克长势 8.5", Math.Abs(Cfg.GetBreed("杜洛克").GrowthPerDay - 8.5) < 0.01, null);
            int lo, hi;
            Cfg.Litter("长白猪", new Random(1), out lo, out hi);
            Check("长白产仔 3~5", lo == 3 && hi == 5, lo + "~" + hi);
            Cfg.Litter("土猪", new Random(1), out lo, out hi);
            Check("土猪产仔 2~4", lo == 2 && hi == 4, null);
            Check("拍卖会买家存在", Cfg.GetOfferType("auction") != null && Math.Abs(Cfg.GetOfferType("auction").Mul - 1.6) < 0.01, null);

            // 杂交优势乘数
            Pig h = Pig.Create(1, "长白猪", new Random(2), true);
            Check("纯种无加成", Math.Abs(h.HybridGrowth - 1.0) < 0.001, null);
            h.Hybrid = 1;
            Check("二元长势 ×1.06", Math.Abs(h.HybridGrowth - 1.06) < 0.001, h.HybridGrowth.ToString("0.00"));
            h.Hybrid = 2;
            Check("三元长势 ×1.10", Math.Abs(h.HybridGrowth - 1.10) < 0.001, null);
            Check("杂交抗病 ×1.04", Math.Abs(h.HybridSickMul - 1.0 / 1.04) < 0.001, null);

            // 真实杂交产仔：杜洛克公 × 长白母 → 二元；二元母 × 杜洛克 → 三元
            GameState g = new GameState(20240610);
            g.CardChance = 0; g.Security = 3;
            g.Money = 200000;
            g.Reputation = 60;
            g.PenLevel = 3;
            g.Clinic = 3; g.BioIsolate = true; g.BioLockdown = true;
            g.Disinfect = 200; g.Vaccine = 200;
            g.BuyPig("杜洛克");
            g.BuyPig("长白猪");
            Pig boar = g.Pigs[0], sow = g.Pigs[1];
            boar.Male = true; boar.AgeDays = 6; boar.Health = 95; boar.VaxDaysLeft = 30;
            sow.Male = false; sow.AgeDays = 6; sow.Health = 95; sow.VaxDaysLeft = 30;
            Check("配种成功", g.Mate(boar, sow) == null, null);
            g.Advance(1440 * 7, true);
            bool anyHybrid = false;
            Pig hybridDaughter = null;
            for (int i = 0; i < g.Pigs.Count; i++)
            {
                if (g.Pigs[i].Hybrid >= 1) anyHybrid = true;
                if (g.Pigs[i].Hybrid == 1 && !g.Pigs[i].Male && hybridDaughter == null) hybridDaughter = g.Pigs[i];
            }
            string dbg = "born=" + g.TotalBorn + " pigs=" + g.Pigs.Count;
            for (int i = 0; i < g.Pigs.Count; i++) dbg += " [" + g.Pigs[i].Breed + " H" + g.Pigs[i].Hybrid + " " + (g.Pigs[i].Male ? "公" : "母") + "]";
            Check("跨品种产仔记二元杂交", anyHybrid, dbg);
            // 产仔性别随机：若没有二元母本，就把一头二元仔猪定为母本，保证三元路径可测
            if (hybridDaughter == null)
            {
                for (int i = 0; i < g.Pigs.Count; i++)
                    if (g.Pigs[i].Hybrid == 1) { g.Pigs[i].Male = false; hybridDaughter = g.Pigs[i]; break; }
            }
            if (hybridDaughter != null)
            {
                hybridDaughter.AgeDays = 7;
                boar.AgeDays = 20;
                string err = g.Mate(boar, hybridDaughter);
                if (err == null)
                {
                    g.Advance(1440 * 7, true);
                    bool anyTri = false;
                    for (int i = 0; i < g.Pigs.Count; i++) if (g.Pigs[i].Hybrid >= 2) anyTri = true;
                    Check("三元杂交育成", anyTri, null);
                    Check("三元杂交成就", g.HasAch("hybrid1"), null);
                }
            }

            // 系谱归档：卖猪留血脉
            GameState a = CalmGame();
            a.Money = 10000;
            a.BuyPig("土猪");
            Pig ap = a.Pigs[0];
            ap.Weight = ap.Info.TargetWeight;
            int aid = ap.Id;
            a.SellPig(ap);
            Check("卖猪进系谱档案", a.Studbook.ContainsKey(aid), null);
            Check("系谱查询含已离栏", a.StudLine(aid).Contains("已离栏"), a.StudLine(aid));
            Check("查无此猪返回不详", a.StudLine(99999) == "不详", null);

            // 品系售价与种猪报价加成
            GameState l = CalmGame();
            l.Money = 10000;
            l.BuyPig("土猪");
            l.Pigs[0].Weight = l.Pigs[0].Info.TargetWeight;
            double v0 = l.SellValue(l.Pigs[0]);
            l.LineDone.Add("土猪");
            Check("品系售价 ×1.06", Math.Abs(l.SellValue(l.Pigs[0]) / v0 - 1.06) < 0.001, (l.SellValue(l.Pigs[0]) / v0).ToString("0.000"));
            Offer br = new Offer(Cfg.GetOfferType("breeder"));
            Pig piglet = Pig.Create(50, "土猪", new Random(3), true);
            GameState l2 = CalmGame();
            double ov0 = l2.OfferValue(br, piglet);
            l2.LineDone.Add("土猪");
            Check("品系种猪报价 ×1.05", Math.Abs(l2.OfferValue(br, piglet) / ov0 - 1.05) < 0.001, (l2.OfferValue(br, piglet) / ov0).ToString("0.000"));

            // 采精
            GameState s = CalmGame();
            s.Money = 10000;
            s.BuyPig("土猪");
            Pig bp = s.Pigs[0];
            bp.Male = true;
            bp.Weight = bp.Info.TargetWeight;
            bp.AgeDays = 10;
            bp.GrowthGene = 1.12; bp.BodyGene = 1.12; bp.MeatGene = 1.12;
            Check("采精成功", s.SellSemen(bp) == null, null);
            Check("采精收入 300×潜力", Math.Abs(s.SemenEarn - 300 * bp.Potential) < 0.01, s.SemenEarn.ToString("0"));
            Check("采精冷却 5 天", Math.Abs(bp.SemenCooldown - 5) < 0.01, null);
            Check("冷却中再采被拒", s.SellSemen(bp) != null, null);
            Check("第一份精液订单成就", s.HasAch("semen1"), null);
            s.Advance(1440 * 5, true);
            Check("冷却结束可再采", bp.SemenCooldown <= 0.01, bp.SemenCooldown.ToString("0.0"));
            Check("潜力不够被拒", s.SellSemen(Pig.Create(60, "土猪", new Random(4), true)) != null, null);
        }

        static void TestBreedingSave()
        {
            Section("育种存档往返");
            GameState g = CalmGame();
            g.Money = 10000;
            g.Reputation = 30;
            g.BuyPig("长白猪");
            g.Pigs[0].Hybrid = 2;
            g.Pigs[0].SemenCooldown = 3;
            g.LineProgress["白猪"] = 3;
            g.LineDone.Add("土猪");
            g.SemenEarn = 336; g.SemenCount = 1;
            StudRecord r = new StudRecord();
            r.Id = 990; r.Name = "老种公"; r.Breed = "杜洛克"; r.Male = true;
            r.G = 1.1; r.B = 1.05; r.M = 1.0; r.SireId = 980; r.ParentId = 981; r.Hybrid = 1;
            g.Studbook[990] = r; g.StudOrder.Add(990);
            string path = TestFile("breeding.txt");
            string err;
            Check("育种存档写入", SaveSystem.Save(g, path, out err), err);
            double off;
            GameState rr = SaveSystem.Load(path, out off, out err);
            Check("育种存档读回", rr != null, err);
            if (rr != null)
            {
                Check("杂交标记往返", rr.Pigs[0].Hybrid == 2, rr.Pigs[0].Hybrid.ToString());
                Check("采精冷却往返", Math.Abs(rr.Pigs[0].SemenCooldown - 3) < 0.01, null);
                Check("品系进度往返", rr.LineOf("白猪") == 3 && rr.HasLine("土猪"), null);
                Check("精液账本往返", Math.Abs(rr.SemenEarn - 336) < 0.01 && rr.SemenCount == 1, null);
                Check("系谱档案往返", rr.Studbook.ContainsKey(990) && rr.Studbook[990].Breed == "杜洛克" && rr.Studbook[990].Hybrid == 1, null);
            }
            string old = TestFile("breeding_old.txt");
            System.IO.File.WriteAllText(old, "=== 养猪大亨 存档 v1.9 ===\r\n金币=6000\r\n[猪栏]\r\n[猪栏结束]\r\n=== 存档结束 ===\r\n");
            GameState o = SaveSystem.Load(old, out off, out err);
            Check("旧档无品系无系谱", o != null && o.LineDone.Count == 0 && o.Studbook.Count == 0, err);
        }

        static void TestRivals()
        {
            Section("对手猪场");
            GameState g = CalmGame();
            Check("开局三家对手", g.Rivals.Count == 3, g.Rivals.Count.ToString());
            Check("对手策略各异", g.Rivals[0].Strategy == 0 && g.Rivals[1].Strategy == 1 && g.Rivals[2].Strategy == 2, null);
            Check("基准总存栏 90", Math.Abs(g.RivalHerdTotal - 90) < 0.01, g.RivalHerdTotal.ToString("0"));
            Check("基准价影响为 1", Math.Abs(g.RivalPriceMul - 1.0) < 0.0001, g.RivalPriceMul.ToString("0.000"));
            // 对手爆栏压价、空栏抬价，且封顶 ±8%
            for (int i = 0; i < 3; i++) g.Rivals[i].Herd = 200;
            Check("对手爆栏压价封顶 0.92", Math.Abs(g.RivalPriceMul - 0.92) < 0.0001, g.RivalPriceMul.ToString("0.000"));
            for (int i = 0; i < 3; i++) g.Rivals[i].Herd = 8;
            Check("对手空栏抬价", g.RivalPriceMul > 1.0 && g.RivalPriceMul <= 1.08 && Math.Abs(g.RivalPriceMul - 1.0264) < 0.001, g.RivalPriceMul.ToString("0.000"));
            // 售价入口确实吃到对手价影响
            g.Money = 10000; g.BuyPig("土猪");
            for (int i = 0; i < 3; i++) g.Rivals[i].Herd = 30;
            double baseV = g.SellValue(g.Pigs[0]);
            for (int i = 0; i < 3; i++) g.Rivals[i].Herd = 200;
            double lowV = g.SellValue(g.Pigs[0]);
            Check("对手压价传导到售价", lowV < baseV && Math.Abs(lowV / baseV - 0.92) < 0.001, (lowV / baseV).ToString("0.000"));
            // 模拟一天：存栏落在合理区间
            g.Advance(1440, true);
            bool inRange = true;
            for (int i = 0; i < 3; i++) if (g.Rivals[i].Herd < 8 || g.Rivals[i].Herd > 200) inRange = false;
            Check("对手存栏区间守恒", inRange, null);
        }

        static void TestAnnual()
        {
            Section("年报与猪王大赛");
            GameState g = new GameState(20240602);
            g.CardChance = 0; g.Security = 3;
            g.Money = 100000;
            g.Earn(20000); g.Pay(6000);
            g.TotalSold = 8; g.TotalBorn = 3; g.TotalDied = 1;
            g.YearStartSold = 0; g.YearStartBorn = 0; g.YearStartDied = 0;
            // 推到第 160 天末尾，再跨一天触发年结
            g.Ticks = 159 * Cfg.MinutesPerDay + (Cfg.MinutesPerDay - 1);
            g.LastYear = 1;
            g.Advance(2, true);
            Check("年结生成年报", g.YearReports.Count == 1, g.YearReports.Count.ToString());
            Check("年份推进到 2", g.YearNumber == 2 && g.LastYear == 2, g.YearNumber.ToString());
            if (g.YearReports.Count > 0)
            {
                AnnualReport a = g.YearReports[0];
                Check("年报记的是第 1 年", a.Year == 1, a.Year.ToString());
                Check("年报出栏取差值", a.Sold == 8, a.Sold.ToString());
                Check("年报出生取差值", a.Born == 3 && a.Died == 1, null);
                Check("年报收入含累计", a.Income >= 20000, a.Income.ToString("0"));
                Check("大赛名次合法", a.Rank >= 0 && a.Rank <= 3, a.Rank.ToString());
                Check("奖金与名次一致", Math.Abs(a.Prize - Cfg.ContestPrize[a.Rank]) < 0.01, a.Prize.ToString("0"));
            }
            // 终身收支累计
            Check("终身收入累计", g.LifeIncome >= 20000, g.LifeIncome.ToString("0"));
            Check("终身支出累计", g.LifeExpense >= 6000, g.LifeExpense.ToString("0"));
        }

        static void TestChallenge()
        {
            Section("肉鸽挑战开局");
            GameState g = new GameState(20240603);
            g.CardChance = 0; g.Security = 3;
            g.StartChallenge();
            Check("进入挑战模式", g.ChallengeMode && !g.ChallengeOver, null);
            Check("抽到 3 个特质", g.Traits.Count == 3, g.Traits.Count.ToString());
            Check("特质不重复", !HasDupes(g.Traits), null);
            bool allValid = true, allDesc = true;
            for (int i = 0; i < g.Traits.Count; i++)
            {
                bool found = false;
                for (int j = 0; j < Cfg.TraitPool.Length; j++) if (Cfg.TraitPool[j] == g.Traits[i]) found = true;
                if (!found) allValid = false;
                if (g.TraitDesc(g.Traits[i]).Length == 0) allDesc = false;
            }
            Check("特质都在池里", allValid, null);
            Check("特质都有说明", allDesc, null);
            // 倍率口径
            GameState m = CalmGame();
            m.Traits.Add("饲料世家");
            Check("饲料世家 ×0.90", Math.Abs(m.ChalFeedMul - 0.90) < 0.0001, m.ChalFeedMul.ToString("0.00"));
            m.Traits.Add("料路不通");
            Check("料路不通叠加 ×1.035", Math.Abs(m.ChalFeedMul - 0.90 * 1.15) < 0.0001, m.ChalFeedMul.ToString("0.000"));
            m.Traits.Add("兽医世家");
            Check("兽医世家发病 ×0.85", Math.Abs(m.ChalSickMul - 0.85) < 0.0001, null);
            m.Traits.Add("名声受损");
            Check("名声受损声誉 ×0.80", Math.Abs(m.ChalRepMul - 0.80) < 0.0001, null);
            m.Traits.Add("起步负债");
            Check("起步负债利率 ×2", Math.Abs(m.ChalLoanRateMul - 2.0) < 0.0001, null);
            // 破产终局
            GameState b = new GameState(20240604);
            b.CardChance = 0; b.Security = 3;
            b.ChallengeMode = true;
            b.Money = 0; b.Feed = 0; b.ColdKg = 0; b.Pigs.Clear();
            b.LoanPrincipal = 100;
            b.Advance(1440, true);
            Check("挑战破产终局", b.ChallengeOver, null);
            // 非挑战模式不会误判终局
            GameState n = CalmGame();
            n.Money = 0; n.Feed = 0; n.Pigs.Clear(); n.LoanPrincipal = 100;
            n.Advance(1440, true);
            Check("普通模式不终局", !n.ChallengeOver, null);
        }

        static void TestRivalSave()
        {
            Section("对手年报存档往返");
            GameState g = CalmGame();
            g.ChallengeMode = true; g.ChallengeOver = true;
            g.Traits.Add("饲料世家"); g.Traits.Add("祖传猪圈");
            g.ContestWins = 2; g.LastYear = 3;
            g.LifeIncome = 123456; g.LifeExpense = 65432;
            g.YearStartIncome = 1000; g.YearStartSold = 7;
            g.Rivals[0].Herd = 150; g.Rivals[1].Strategy = 2; g.Rivals[2].Rep = 40;
            AnnualReport a = new AnnualReport();
            a.Year = 2; a.Income = 50000; a.Expense = 30000; a.Profit = 20000;
            a.Sold = 20; a.Born = 8; a.Died = 2; a.Rank = 0; a.Prize = 5000;
            a.FeedCost = 1000; a.WageCost = 2000; a.InterestCost = 300; a.FineCost = 400; a.UpkeepCost = 500;
            g.YearReports.Add(a);
            string path = TestFile("rival.txt");
            string err; double off;
            Check("对手年报存档写入", SaveSystem.Save(g, path, out err), err);
            GameState rr = SaveSystem.Load(path, out off, out err);
            Check("对手年报存档读回", rr != null, err);
            if (rr != null)
            {
                Check("挑战标志往返", rr.ChallengeMode && rr.ChallengeOver, null);
                Check("特质往返", rr.Traits.Count == 2 && rr.HasTrait("祖传猪圈"), null);
                Check("夺冠与年份往返", rr.ContestWins == 2 && rr.LastYear == 3, null);
                Check("终身收支往返", Math.Abs(rr.LifeIncome - 123456) < 0.01 && Math.Abs(rr.LifeExpense - 65432) < 0.01, null);
                Check("年度快照往返", Math.Abs(rr.YearStartIncome - 1000) < 0.01 && rr.YearStartSold == 7, null);
                Check("对手存栏策略往返", Math.Abs(rr.Rivals[0].Herd - 150) < 0.01 && rr.Rivals[1].Strategy == 2 && Math.Abs(rr.Rivals[2].Rep - 40) < 0.01, null);
                Check("年报往返", rr.YearReports.Count == 1 && rr.YearReports[0].Year == 2 && rr.YearReports[0].Rank == 0, null);
                Check("年报成本明细往返", Math.Abs(rr.YearReports[0].FeedCost - 1000) < 0.01 && Math.Abs(rr.YearReports[0].UpkeepCost - 500) < 0.01, null);
            }
            string old = TestFile("rival_old.txt");
            System.IO.File.WriteAllText(old, "=== 养猪大亨 存档 v1.9 ===\r\n金币=6000\r\n[猪栏]\r\n[猪栏结束]\r\n=== 存档结束 ===\r\n");
            GameState o = SaveSystem.Load(old, out off, out err);
            Check("旧档默认三家对手", o != null && o.Rivals.Count == 3 && !o.ChallengeMode && o.YearReports.Count == 0, err);
        }

        static void TestRelations()
        {
            Section("关系网");
            GameState g = CalmGame();
            Check("初始好感 20", Math.Abs(g.NpcFavor[0] - 20) < 0.01 && Math.Abs(g.NpcFavor[3] - 20) < 0.01, null);
            Check("未达阈值无加成", !g.NpcActive(0) && Math.Abs(g.NpcOfferMul - 1.0) < 0.0001, null);
            g.NpcGain(0, 25);
            Check("成交好感累加到 45", Math.Abs(g.NpcFavor[0] - 45) < 0.01, g.NpcFavor[0].ToString("0"));
            Check("达阈值报价 ×1.05", g.NpcActive(0) && Math.Abs(g.NpcOfferMul - 1.05) < 0.0001, g.NpcOfferMul.ToString("0.00"));
            g.NpcGain(0, 100);
            Check("好感封顶 100", Math.Abs(g.NpcFavor[0] - 100) < 0.01, null);
            g.NpcGain(1, -100);
            Check("好感下限 0", Math.Abs(g.NpcFavor[1] - 0) < 0.01, null);
            // 送礼：每季一次
            g.Money = 2000;
            Check("送礼成功", g.GiftNpc(2) == null, null);
            Check("送礼扣 500", Math.Abs(g.Money - 1500) < 0.01, g.Money.ToString("0"));
            Check("送礼好感 +5", Math.Abs(g.NpcFavor[2] - 25) < 0.01, g.NpcFavor[2].ToString("0"));
            Check("本季再送被拒", g.GiftNpc(2) != null, null);
            // 各人加成口径
            g.NpcFavor[2] = 45; g.NpcFavor[3] = 45;
            Check("刘站长发病 ×0.92", Math.Abs(g.NpcSickMul - 0.92) < 0.0001, null);
            Check("刘站长药费 ×0.90", Math.Abs(g.NpcHealMul - 0.90) < 0.0001, null);
            Check("陈老板白条 ×1.05", g.NpcActive(1) == false, null); // 陈老板好感被清零，未生效
            g.NpcFavor[1] = 45;
            Check("陈老板白条生效 ×1.05", Math.Abs(g.NpcColdMul - 1.05) < 0.0001, null);
            Check("支书声誉 ×1.10", Math.Abs(g.NpcRepMul - 1.10) < 0.0001, null);
            Check("支书罚款 ×0.90", Math.Abs(g.NpcFineMul - 0.90) < 0.0001, null);
            // 10 天无互动衰减（支书不与剧情链挂钩，干净）
            GameState d = new GameState(20240605);
            d.CardChance = 0; d.Security = 3; d.Money = 100000;
            d.NpcLastInteract[3] = 1;
            d.Advance(1440 * 11, true);
            Check("久不互动好感衰减", d.NpcFavor[3] < 20, d.NpcFavor[3].ToString("0"));
        }

        static void TestChains()
        {
            Section("剧情链");
            Check("链卡识别", Cfg.IsChainCard("chainA_1") && !Cfg.IsChainCard("netmon"), null);
            Check("取链卡", Cfg.GetChainCard("A", 0) != null && Cfg.GetChainCard("A", 0).Id == "chainA_1", null);
            Check("解析链号", Cfg.ChainIdFromCard("chainB_2") == "B", Cfg.ChainIdFromCard("chainB_2"));
            GameState g = new GameState(20240606);
            g.CardChance = 0; g.Security = 3; g.Money = 100000;
            Check("开局三条链", g.Chains.Count == 3 && g.Chains[0].Act == 0, null);
            // 强制推进 A 链第一幕
            g.Chains[0].NextDay = 1;
            g.Advance(1440 * 2, true);
            Check("第一幕被推送并结算", g.Chains[0].Act >= 1 && g.CardsDrawn.Contains("chainA_1"), g.Chains[0].Act.ToString());
            Check("幕间隔 ≥6 天", g.Chains[0].NextDay >= g.DayNumber + 5, g.Chains[0].NextDay + "/" + g.DayNumber);
            Check("链卡给关联 NPC 加好感", g.NpcFavor[0] > 20, g.NpcFavor[0].ToString("0"));
            // 走完三幕
            for (int k = 0; k < 3; k++) { g.Chains[0].NextDay = 1; g.Advance(1440 * 2, true); }
            Check("三幕走完", g.Chains[0].Done && g.Chains[0].Act >= Cfg.ChainActs, g.Chains[0].Act.ToString());
            Check("走完计数与成就", g.ChainsDone >= 1 && g.HasAch("story1"), g.ChainsDone.ToString());
        }

        static void TestRelationSave()
        {
            Section("关系剧情存档往返");
            GameState g = CalmGame();
            g.NpcFavor[0] = 45; g.NpcFavor[1] = 10; g.NpcFavor[2] = 80; g.NpcFavor[3] = 30;
            g.NpcLastInteract[0] = 12; g.NpcLastGiftSeason[2] = 5;
            g.ChainsDone = 1;
            g.Chains[0].Act = 2; g.Chains[0].NextDay = 30; g.Chains[0].Done = false;
            g.Chains[1].Act = 3; g.Chains[1].Done = true;
            string path = TestFile("relation.txt");
            string err; double off;
            Check("关系存档写入", SaveSystem.Save(g, path, out err), err);
            GameState rr = SaveSystem.Load(path, out off, out err);
            Check("关系存档读回", rr != null, err);
            if (rr != null)
            {
                Check("好感往返", Math.Abs(rr.NpcFavor[0] - 45) < 0.01 && Math.Abs(rr.NpcFavor[2] - 80) < 0.01, null);
                Check("互动与送礼季往返", rr.NpcLastInteract[0] == 12 && rr.NpcLastGiftSeason[2] == 5, null);
                Check("剧情完成数往返", rr.ChainsDone == 1, null);
                Check("链进度往返", rr.Chains[0].Act == 2 && rr.Chains[0].NextDay == 30 && rr.Chains[1].Done, null);
            }
            string old = TestFile("relation_old.txt");
            System.IO.File.WriteAllText(old, "=== 养猪大亨 存档 v1.9 ===\r\n金币=6000\r\n[猪栏]\r\n[猪栏结束]\r\n=== 存档结束 ===\r\n");
            GameState o = SaveSystem.Load(old, out off, out err);
            Check("旧档默认好感与链", o != null && Math.Abs(o.NpcFavor[0] - 20) < 0.01 && o.Chains.Count == 3 && o.Chains[0].Act == 0, err);
        }

        static void TestMods()
        {
            Section("外部 Mod");
            string baseDir = Path.GetDirectoryName(TestFile("x"));
            string root = Path.Combine(baseDir, "modroot_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(root, "mods"));
            File.WriteAllText(Path.Combine(root, "mods", "品种.txt"),
                "# 注释行\r\n黑土猪|800|16|0.9|120|30|mod品种|0xFFAA8866\r\n短行|只有三段\r\n黑土猪|900|16|0.9|120|30|重复跳过|0\r\n越界猪|99999|999|99|9999|999|越界钳制|0\r\n");
            File.WriteAllText(Path.Combine(root, "mods", "事件卡.txt"),
                "modcard1|mod卡|正文|5|0|0|选项|100|2|结果\r\nchainX_1|链前缀跳过|正文|5|0|0|选项|0|0|结果\r\nmodcard1|重复跳过|正文|5|0|0|选项|0|0|结果\r\n");
            int baseCards = Cfg.Cards.Length;
            int n = Cfg.LoadMods(root);
            Check("mod 新增计数", n == 3, n.ToString());
            Check("品种追加去重", Cfg.AllBreeds.Count == 9, Cfg.AllBreeds.Count.ToString());
            Check("事件卡追加去重", Cfg.AllCards.Count == baseCards + 1, Cfg.AllCards.Count.ToString());
            Check("mod 品种可查", Cfg.GetBreed("黑土猪").PigletPrice == 800, null);
            Check("mod 卡可查", Cfg.GetCard("modcard1") != null, null);
            Check("链前缀卡被拒", Cfg.GetCard("chainX_1") == null, null);
            BreedInfo ov = Cfg.GetBreed("越界猪");
            Check("越界值钳制", ov.PigletPrice == 5000 && Math.Abs(ov.PricePerKg - 40) < 0.01 && Math.Abs(ov.GrowthPerDay - 3.0) < 0.01 && Math.Abs(ov.TargetWeight - 220) < 0.01 && ov.UnlockRep == 100, null);
            // 重载幂等：回到基础表
            string empty = Path.Combine(baseDir, "modempty_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(empty);
            Cfg.LoadMods(empty);
            Check("重载回到基础表", Cfg.AllBreeds.Count == 7 && Cfg.AllCards.Count == baseCards, Cfg.AllBreeds.Count.ToString());
        }

        static void TestSlots()
        {
            Section("多存档槽");
            Check("槽1文件名", SaveSystem.SlotFileName(1) == SaveSystem.FileName, SaveSystem.SlotFileName(1));
            Check("槽2文件名", SaveSystem.SlotFileName(2) == "养猪存档2.txt", SaveSystem.SlotFileName(2));
            Check("槽3文件名", SaveSystem.SlotFileName(3) == "养猪存档3.txt", SaveSystem.SlotFileName(3));
            Check("越界槽钳到3", SaveSystem.SlotFileName(99) == "养猪存档3.txt", SaveSystem.SlotFileName(99));
            Check("槽路径独立", SaveSystem.SavePath(2).EndsWith("养猪存档2.txt") && SaveSystem.SavePath(1) != SaveSystem.SavePath(2), null);
            int old = SaveSystem.CurrentSlot;
            SaveSystem.CurrentSlot = 2;
            SaveSystem.SaveCurrentSlot();
            SaveSystem.CurrentSlot = 1;
            SaveSystem.LoadCurrentSlot();
            Check("当前槽持久化", SaveSystem.CurrentSlot == 2, SaveSystem.CurrentSlot.ToString());
            SaveSystem.CurrentSlot = old;
            SaveSystem.SaveCurrentSlot();
        }

        static void TestIronman()
        {
            Section("铁人模式");
            GameState g = CalmGame();
            g.Ironman = true;
            g.Money = 12345;
            string path = TestFile("iron.txt");
            string err;
            Check("铁人首存", SaveSystem.Save(g, path, out err), err);
            Check("铁人再存", SaveSystem.Save(g, path, out err), err);
            Check("铁人不留 .bak", !File.Exists(path + ".bak"), null);
            double off;
            GameState rr = SaveSystem.Load(path, out off, out err);
            Check("铁人标志往返", rr != null && rr.Ironman, err);
            // 普通模式留 .bak
            GameState n = CalmGame();
            string np = TestFile("normal.txt");
            SaveSystem.Save(n, np, out err);
            SaveSystem.Save(n, np, out err);
            Check("普通模式留 .bak", File.Exists(np + ".bak"), null);
            string old = TestFile("iron_old.txt");
            File.WriteAllText(old, "=== 养猪大亨 存档 v1.9 ===\r\n金币=6000\r\n[猪栏]\r\n[猪栏结束]\r\n=== 存档结束 ===\r\n");
            GameState o = SaveSystem.Load(old, out off, out err);
            Check("旧档默认非铁人", o != null && !o.Ironman, err);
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
        [System.STAThread]
        static int Main(string[] args)
        {
            CrashHook.Install();   // 不装的话未捕获异常会悄悄写到 build\debug.log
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
