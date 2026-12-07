using System;
using System.Diagnostics;
using System.Text;
using System.Windows.Forms;

namespace PigTycoon
{
    // 端到端联调：真实启动 MainForm、操作、存档、退出、重读
    internal static class E2E
    {
        [STAThread]
        static int Main(string[] args)
        {
            CrashHook.Install();   // 不装的话未捕获异常会悄悄写到 build\debug.log
            StringBuilder sb = new StringBuilder();
            int pass = 0, fail = 0;
            Action<string, bool, string> C = delegate(string n, bool ok, string d)
            {
                if (ok) { pass++; sb.AppendLine("  PASS  " + n + (d == null ? "" : "  [" + d + "]")); }
                else { fail++; sb.AppendLine("  FAIL  " + n + (d == null ? "" : "  [" + d + "]")); }
            };

            sb.AppendLine("养猪大亨 端到端联调");
            sb.AppendLine("存档路径: " + SaveSystem.SavePath());
            sb.AppendLine();

            // 清掉旧档，保证从零开始
            SaveSystem.CurrentSlot = 1;
            try { System.IO.File.Delete(SaveSystem.SavePath()); } catch { }
            try { System.IO.File.Delete(SaveSystem.SavePath() + ".bak"); } catch { }

            MainForm f1 = new MainForm();
            f1.CreateControl(); f1.Show(); Application.DoEvents();
            GameState g1 = (GameState)typeof(MainForm).GetField("g", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(f1);
            C("首启无存档自动新开局", f1.IsHandleCreated && g1 != null, null);
            C("首启无猪", g1.Pigs.Count == 0, g1.Pigs.Count.ToString());

            g1.Money = 50000;
            g1.BuyPig("土猪"); g1.BuyPig("白猪"); g1.BuyPig("土猪");
            Application.DoEvents();
            C("买 3 头成功", g1.Pigs.Count == 3, g1.Pigs.Count.ToString());

            string locked = g1.BuyPig("藏香猪");
            C("未解锁品种被拒绝", locked != null && g1.Pigs.Count == 3, locked == null ? "竟然买到了" : locked);

            for (int i = 0; i < 40; i++) { g1.Advance(10, false); Application.DoEvents(); }

            // 阶段闸门：散户扩不到 Lv2，升阶后能扩
            C("开局是散户", g1.Stage == 0, g1.StageName);
            g1.ExpandPen(); g1.ExpandPen();
            C("散户扩不到 Lv2", g1.PenLevel == 1, "Lv." + g1.PenLevel);
            C("散户上限 10 头", g1.Capacity == 10, g1.Capacity + " 头");
            C("条件不足时升阶被拒", g1.UpgradeStage() != null, null);
            C("被拒后仍是散户", g1.Stage == 0, g1.StageName);
            string hint = g1.StageHint();
            C("左栏目标提示含下一阶段", hint.Contains("合作社"), hint.Replace("\r\n", " / "));

            // 直接把条件补齐，验证升阶链路
            g1.Reputation = 20; g1.Money = 30000;
            while (g1.Pigs.Count < 8) g1.BuyPig("土猪");
            C("条件齐备后升阶就绪", g1.StageReady, g1.StageHint().Replace("\r\n", " / "));
            C("升阶成功", g1.UpgradeStage() == null, g1.StageName);
            C("现在是合作社", g1.Stage == 1 && g1.StageName == "合作社", g1.StageName);
            Application.DoEvents();
            typeof(MainForm).GetMethod("RefreshAll", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(f1, null);
            Application.DoEvents();
            C("升阶后能扩到 Lv2", g1.ExpandPen() == null && g1.PenLevel >= 2, "Lv." + g1.PenLevel);

            // 行情与日报：推进一天，确认价格走动、日报落账
            C("开局肉价基准为 1.00", Math.Abs(g1.MarketPrice - 1.0) < 0.0001, g1.MarketPrice.ToString("0.000"));
            C("首日尚未结算", g1.Reports.Count == 0, g1.Reports.Count + " 条");
            for (int i = 0; i < 150; i++) { g1.Advance(10, false); Application.DoEvents(); }
            C("肉价仍在区间内", g1.MarketPrice >= Cfg.MarketMin - 0.0001 && g1.MarketPrice <= Cfg.MarketMax + 0.0001, g1.MarketPrice.ToString("0.000"));
            C("行情历史已累积", g1.MarketHistory.Count > 0 && g1.MarketHistory.Count <= Cfg.MarketHistoryLen, g1.MarketHistory.Count + " 个点");
            C("跨天生成日报", g1.Reports.Count >= 1, g1.Reports.Count + " 条");
            C("日报记了收支", g1.Reports.Count > 0 && g1.Reports[0].Income >= 0 && g1.Reports[0].Expense >= 0,
                g1.Reports.Count > 0 ? ("收 " + g1.Reports[0].Income.ToString("0") + " / 支 " + g1.Reports[0].Expense.ToString("0")) : null);
            C("买猪解锁首个成就", g1.HasAch("first_pig"), g1.AchCount + " 个成就");

            // 配方与原料价：换成花生粕+鱼粉，确认能存能读（推进一天让料价按配方重算）
            g1.Reputation = 60;
            g1.SetRecipe(false, true, true);
            g1.Advance(1440, true);

            // 收猪报价与采购单：造一份报价、签一张合同、留一张采购单，确认都能存能读
            g1.Offers.Clear();
            Offer job = new Offer(Cfg.GetOfferType("jobber"));
            job.DaysLeft = 2; job.MaxDays = 3; job.MinCount = 1;
            g1.Offers.Add(job);
            Offer con = new Offer(Cfg.GetOfferType("contract"));
            con.DaysLeft = 4; con.MaxDays = 5; con.MinCount = 1; con.TargetPrice = 21.5;
            g1.Offers.Add(con);
            g1.PurchaseTypeId = "sow";
            g1.PurchaseDaysLeft = 4;
            g1.PurchaseMaxDays = 10;
            g1.StormDaysLeft = 2;
            g1.Disinfect = 14.5;
            g1.Vaccine = 6;
            g1.Suit = 2;
            g1.TestKit = 3;
            g1.BioIsolate = true;
            g1.BioLockdown = false;
            g1.DiseaseId = "fmd";
            g1.DiseaseDaysLeft = 3;
            g1.DiseaseTotalDays = 5;
            // v2.0 金融：环控 / 贷款 / 期货 / 保险，确认都能存能读
            g1.Hvac = 2;
            g1.PenInvested = 11000;
            g1.LoanPrincipal = 4000;
            g1.LoanOverdueDays = 2;
            g1.LoanTotalBorrowed = 6000;
            g1.LoanTotalInterest = 12.5;
            FuturesContract e2f = new FuturesContract();
            e2f.Id = 800; e2f.Kg = 500; e2f.LockedPrice = 19.8; e2f.DaysLeft = 15; e2f.Margin = 1485; e2f.OpenPrice = 19.5;
            g1.Futures.Add(e2f);
            g1.InsTotalPremium = 24; g1.InsTotalPay = 600; g1.InsPayouts = 1;
            g1.Pigs[0].InsuredDaysLeft = 30;
            // v2.1 雇工
            g1.HireStaff(0, 2);
            g1.HireStaff(1, 3);
            g1.Staff[0].DaysWorked = 6;
            g1.TotalWagePay = 880;
            // v2.2 深加工
            g1.ProcessLv = 1;
            g1.CureStock[1] = 15;
            g1.FertKg = 30;
            g1.TotalProcessEarn = 500;
            g1.BrandSold = true;
            ProcessBatch e2b = new ProcessBatch();
            e2b.Id = 850; e2b.Product = 0; e2b.KgIn = 40; e2b.DaysLeft = 8;
            g1.Batches.Add(e2b);
            // v2.3 育种深化
            g1.Pigs[0].Hybrid = 1;
            g1.Pigs[0].SemenCooldown = 2;
            g1.LineProgress["白猪"] = 3;
            g1.LineDone.Add("土猪");
            g1.SemenEarn = 336; g1.SemenCount = 1;
            StudRecord e2r = new StudRecord();
            e2r.Id = 990; e2r.Name = "老种公"; e2r.Breed = "杜洛克"; e2r.Male = true;
            e2r.G = 1.1; e2r.B = 1.05; e2r.M = 1.0; e2r.SireId = 0; e2r.ParentId = 0; e2r.Hybrid = 0;
            g1.Studbook[990] = e2r; g1.StudOrder.Add(990);
            // v2.4 对手 / 年报 / 肉鸽
            g1.Rivals[0].Herd = 120; g1.Rivals[1].Strategy = 2;
            g1.ContestWins = 1; g1.LastYear = 2;
            g1.LifeIncome = 90000; g1.LifeExpense = 40000;
            AnnualReport e2a = new AnnualReport();
            e2a.Year = 1; e2a.Income = 90000; e2a.Expense = 40000; e2a.Profit = 50000;
            e2a.Sold = 30; e2a.Born = 10; e2a.Died = 2; e2a.Rank = 0; e2a.Prize = 5000;
            e2a.FeedCost = 1000; e2a.WageCost = 2000; e2a.InterestCost = 300; e2a.FineCost = 0; e2a.UpkeepCost = 500;
            g1.YearReports.Add(e2a);
            // v2.5 关系网 + 剧情链
            g1.NpcFavor[0] = 45; g1.NpcFavor[2] = 80;
            g1.NpcLastInteract[0] = 12; g1.NpcLastGiftSeason[2] = 5;
            g1.ChainsDone = 1;
            g1.Chains[0].Act = 2; g1.Chains[0].NextDay = 30;
            g1.Chains[1].Act = 3; g1.Chains[1].Done = true;

            double priceBefore = g1.MarketPrice;
            int reportsBefore = g1.Reports.Count;
            double cornBefore = g1.CornPrice;
            double soyBefore = g1.SoyPrice;
            string recipeBefore = g1.RecipeName;
            int offersBefore = g1.Offers.Count;
            double floorBefore = con.TargetPrice;
            string purchaseBefore = g1.PurchaseTypeId;

            string savedPath = SaveSystem.SavePath();
            typeof(MainForm).GetMethod("DoSave", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(f1, new object[] { false });
            Application.DoEvents();
            C("存档文件已生成", System.IO.File.Exists(savedPath), savedPath);
            string txt = System.IO.File.ReadAllText(savedPath, Encoding.UTF8);
            C("存档是纯文本", !txt.Contains("\0"), txt.Length + " 字符");
            C("存档含猪栏段", txt.Contains("[猪栏]"), null);
            C("存档含日志段", txt.Contains("[日志]"), null);
            C("存档含时间戳", txt.Contains("时间戳"), null);
            C("存档含农场阶段", txt.Contains("农场阶段=1"), null);
            C("存档含日报段", txt.Contains("[日报]"), null);
            C("存档含肉价行情", txt.Contains("肉价行情="), null);
            C("存档含成就记录", txt.Contains("已达成成就="), null);
            C("存档含玉米价", txt.Contains("玉米价="), null);
            C("存档含配方", txt.Contains("配方="), null);
            C("存档含收猪报价段", txt.Contains("[报价]"), null);
            C("存档含封路剩余", txt.Contains("封路剩余="), null);
            C("存档含采购单", txt.Contains("采购类型="), null);
            C("存档含消毒药", txt.Contains("消毒药=14.5"), null);
            C("存档含疫苗", txt.Contains("疫苗=6"), null);
            C("存档含隔离栏", txt.Contains("隔离栏=1"), null);
            C("存档含疫病病种", txt.Contains("疫病=fmd"), null);
            C("存档含疫病天数", txt.Contains("疫病剩余=3"), null);
            C("存档含环控", txt.Contains("环控=2"), null);
            C("存档含贷款本金", txt.Contains("贷款本金=4000"), null);
            C("存档含期货段", txt.Contains("[期货]"), null);
            C("存档含保险账本", txt.Contains("保险累计保费=24"), null);
            C("存档含雇工段", txt.Contains("[雇工]"), null);
            C("存档含加工段", txt.Contains("[加工]"), null);
            C("存档含系谱段", txt.Contains("[系谱]"), null);
            C("存档含对手段", txt.Contains("[对手]"), null);
            C("存档含年报段", txt.Contains("[年报]"), null);
            C("存档含挑战模式键", txt.Contains("挑战模式="), null);
            C("存档含剧情段", txt.Contains("[剧情]"), null);
            C("存档含好感键", txt.Contains("好感="), null);
            C("存档含铁人键", txt.Contains("铁人模式="), null);

            int pigsBefore = g1.Pigs.Count;
            string firstPig = g1.Pigs[0].Name;
            double moneyBefore = g1.Money;
            f1.Close(); f1.Dispose();
            Application.DoEvents();

            // 手工编辑 txt：确认玩家能改（离线单机存档应可读可改）
            string edited = txt.Replace("[日志]", "[日志]");
            System.IO.File.WriteAllText(savedPath, edited, new UTF8Encoding(true));

            MainForm f2 = new MainForm();
            f2.CreateControl(); f2.Show(); Application.DoEvents();
            GameState g2 = (GameState)typeof(MainForm).GetField("g", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(f2);
            C("重开后读到存档", g2 != null, null);
            C("猪只数量一致", g2.Pigs.Count == pigsBefore, g2.Pigs.Count + " vs " + pigsBefore);
            C("猪名一致", g2.Pigs.Count > 0 && g2.Pigs[0].Name == firstPig, g2.Pigs.Count > 0 ? g2.Pigs[0].Name : "none");
            C("现金接近一致", Math.Abs(g2.Money - moneyBefore) < 1.0, g2.Money.ToString("0.00") + " vs " + moneyBefore.ToString("0.00"));
            C("日志被恢复", g2.Logs.Count > 0, g2.Logs.Count + " 条");
            C("农场阶段被恢复", g2.Stage == 1, g2.StageName);
            C("肉价被恢复", Math.Abs(g2.MarketPrice - priceBefore) < 0.0001, g2.MarketPrice.ToString("0.000") + " vs " + priceBefore.ToString("0.000"));
            C("日报被恢复", g2.Reports.Count == reportsBefore && reportsBefore > 0, g2.Reports.Count + " vs " + reportsBefore);
            C("成就被恢复", g2.HasAch("first_pig") && g2.AchCount >= 1, g2.AchCount + " 个");
            C("原料价被恢复", Math.Abs(g2.CornPrice - cornBefore) < 0.0001 && Math.Abs(g2.SoyPrice - soyBefore) < 0.0001,
                g2.CornPrice.ToString("0.000") + "/" + g2.SoyPrice.ToString("0.000") + " vs " + cornBefore.ToString("0.000") + "/" + soyBefore.ToString("0.000"));
            C("配方被恢复", g2.RecipeName == recipeBefore, g2.RecipeName + " vs " + recipeBefore);
            C("收猪报价被恢复", g2.Offers.Count == offersBefore, g2.Offers.Count + " vs " + offersBefore);
            C("合同保底价被恢复", g2.Offers.Count >= 2 && Math.Abs(g2.Offers[1].TargetPrice - floorBefore) < 0.0001,
                g2.Offers.Count >= 2 ? g2.Offers[1].TargetPrice.ToString("0.00") : "null");
            C("采购单被恢复", g2.PurchaseTypeId == purchaseBefore && g2.CurrentPurchaseType != null, g2.PurchaseTypeId);
            C("封路天数被恢复", g2.StormDaysLeft == 2, g2.StormDaysLeft + " 天");
            C("防疫物资被恢复", Math.Abs(g2.Disinfect - 14.5) < 0.01 && Math.Abs(g2.Vaccine - 6) < 0.01 && Math.Abs(g2.Suit - 2) < 0.01 && Math.Abs(g2.TestKit - 3) < 0.01,
                g2.Disinfect.ToString("0.#") + "/" + g2.Vaccine.ToString("0.#") + "/" + g2.Suit.ToString("0.#") + "/" + g2.TestKit.ToString("0.#"));
            C("防控设施被恢复", g2.BioIsolate && !g2.BioLockdown, null);
            C("疫病状态被恢复", g2.DiseaseId == "fmd" && g2.DiseaseDaysLeft == 3 && g2.Disease != null, g2.DiseaseId + " " + g2.DiseaseDaysLeft);
            C("环控被恢复", g2.Hvac == 2, g2.Hvac.ToString());
            C("贷款被恢复", Math.Abs(g2.LoanPrincipal - 4000) < 0.01 && g2.LoanOverdueDays == 2, g2.LoanPrincipal.ToString("0"));
            C("猪圈投入被恢复", Math.Abs(g2.PenInvested - 11000) < 0.01, g2.PenInvested.ToString("0"));
            C("期货合约被恢复", g2.Futures.Count == 1 && g2.Futures[0].DaysLeft == 15 && Math.Abs(g2.Futures[0].LockedPrice - 19.8) < 0.001,
                g2.Futures.Count + " 份");
            C("保险账本被恢复", g2.InsPayouts == 1 && Math.Abs(g2.InsTotalPay - 600) < 0.01, g2.InsPayouts.ToString());
            C("猪保期被恢复", g2.Pigs.Count > 0 && Math.Abs(g2.Pigs[0].InsuredDaysLeft - 30) < 0.01,
                g2.Pigs.Count > 0 ? g2.Pigs[0].InsuredDaysLeft.ToString("0.0") : "none");
            C("雇工被恢复", g2.Staff.Count == 2 && g2.Staff[0].Skill == 2 && g2.Staff[1].Role == 1, g2.Staff.Count + " 人");
            C("工资账本被恢复", Math.Abs(g2.TotalWagePay - 880) < 0.01, g2.TotalWagePay.ToString("0"));
            C("加工车间被恢复", g2.ProcessLv == 1 && g2.Batches.Count == 1 && g2.Batches[0].DaysLeft == 8, g2.ProcessLv.ToString());
            C("成品与有机肥被恢复", Math.Abs(g2.CureStock[1] - 15) < 0.01 && Math.Abs(g2.FertKg - 30) < 0.01 && g2.BrandSold, null);
            C("杂交与冷却被恢复", g2.Pigs.Count > 0 && g2.Pigs[0].Hybrid == 1 && Math.Abs(g2.Pigs[0].SemenCooldown - 2) < 0.01, null);
            C("品系被恢复", g2.HasLine("土猪") && g2.LineOf("白猪") == 3, null);
            C("系谱档案被恢复", g2.Studbook.ContainsKey(990) && g2.Studbook[990].Name == "老种公", null);
            C("对手被恢复", g2.Rivals.Count == 3 && Math.Abs(g2.Rivals[0].Herd - 120) < 0.01 && g2.Rivals[1].Strategy == 2, g2.Rivals.Count + " 家");
            C("年报被恢复", g2.YearReports.Count >= 1 && g2.YearReports[0].Rank == 0 && Math.Abs(g2.YearReports[0].Prize - 5000) < 0.01, g2.YearReports.Count + " 份");
            C("夺冠与年份被恢复", g2.ContestWins == 1 && g2.LastYear == 2, g2.ContestWins + "/" + g2.LastYear);
            C("终身收支被恢复", Math.Abs(g2.LifeIncome - 90000) < 0.01 && Math.Abs(g2.LifeExpense - 40000) < 0.01, g2.LifeIncome.ToString("0"));
            C("好感被恢复", Math.Abs(g2.NpcFavor[0] - 45) < 0.01 && Math.Abs(g2.NpcFavor[2] - 80) < 0.01, g2.NpcFavor[0].ToString("0"));
            C("互动送礼季被恢复", g2.NpcLastInteract[0] == 12 && g2.NpcLastGiftSeason[2] == 5, null);
            C("剧情进度被恢复", g2.ChainsDone == 1 && g2.Chains[0].Act == 2 && g2.Chains[0].NextDay == 30 && g2.Chains[1].Done, g2.ChainsDone.ToString());
            f2.Close(); f2.Dispose();
            Application.DoEvents();

            // 篡改时间戳制造离线时长，验证离线结算
            txt = System.IO.File.ReadAllText(savedPath, Encoding.UTF8);
            long stamp = SaveSystem.NowUnix() - 3 * 3600;
            string[] lines = txt.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].StartsWith("时间戳=")) lines[i] = "时间戳=" + stamp;
            }
            System.IO.File.WriteAllText(savedPath, string.Join("\r\n", lines), new UTF8Encoding(true));

            double off;
            string err;
            GameState g3 = SaveSystem.Load(savedPath, out off, out err);
            C("离线时长被识别", off > 9000, off.ToString("0") + " 秒");
            if (g3 != null)
            {
                int logsBefore = g3.Logs.Count;
                OfflineResult r = g3.SimulateOffline(off);
                C("离线结算有结果", r != null, r == null ? "null" : (r.Days + "天 / 现金 " + r.MoneyBefore.ToString("0") + " -> " + r.MoneyAfter.ToString("0") + " / 产仔 " + r.Born + " / 亡 " + r.Died));
                C("离线结算写入日志", g3.Logs.Count > logsBefore, g3.Logs.Count + " vs " + logsBefore);
            }

            sb.AppendLine();
            sb.AppendLine("==================================");
            sb.AppendLine("通过 " + pass + " 项，失败 " + fail + " 项");
            sb.AppendLine(fail == 0 ? "结论：全部通过" : "结论：存在失败项");
            Console.WriteLine(sb.ToString());
            if (args.Length > 0) System.IO.File.WriteAllText(args[0], sb.ToString(), new UTF8Encoding(true));
            return fail == 0 ? 0 : 1;
        }
    }
}
