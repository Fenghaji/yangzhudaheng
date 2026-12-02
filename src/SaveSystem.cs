using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace PigTycoon
{
    public static class SaveSystem
    {
        public const string FileName = "养猪存档.txt";

        public static string ResolveDir()
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            try
            {
                string probe = Path.Combine(dir, ".write_test.tmp");
                File.WriteAllText(probe, "x");
                File.Delete(probe);
                return dir;
            }
            catch
            {
            }
            string app = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PigTycoon");
            if (!Directory.Exists(app)) Directory.CreateDirectory(app);
            return app;
        }

        public static string SavePath()
        {
            return Path.Combine(ResolveDir(), FileName);
        }

        public static bool Exists()
        {
            return File.Exists(SavePath());
        }

        public static long NowUnix()
        {
            return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
        }

        public static bool Save(GameState g, string path, out string error)
        {
            error = null;
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("=== 养猪大亨 存档 v" + Cfg.Version + " ===");
                sb.AppendLine("# 这是一份纯文本存档，可以用记事本打开查看；请勿改动格式，否则可能读档失败");
                sb.AppendLine("存盘时间=" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                sb.AppendLine("时间戳=" + NowUnix().ToString());
                sb.AppendLine("游戏分钟=" + g.Ticks.ToString("0.###", CultureInfo.InvariantCulture));
                sb.AppendLine("金币=" + g.Money.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("饲料=" + g.Feed.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("清洁度=" + g.Cleanliness.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("声誉=" + g.Reputation.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("农场阶段=" + g.Stage.ToString());
                sb.AppendLine("猪圈等级=" + g.PenLevel.ToString());
                sb.AppendLine("自动喂料机=" + g.AutoFeeder.ToString());
                sb.AppendLine("自动清粪机=" + g.AutoClean.ToString());
                sb.AppendLine("兽医站=" + g.Clinic.ToString());
                sb.AppendLine("防盗监控=" + g.Security.ToString());
                sb.AppendLine("饲料价=" + g.FeedPrice.ToString("0.###", CultureInfo.InvariantCulture));
            sb.AppendLine("饲料倍率=" + g.FeedMul.ToString("0.###", CultureInfo.InvariantCulture));
            sb.AppendLine("周期相位=" + g.CyclePhase.ToString("0.######", CultureInfo.InvariantCulture));
            sb.AppendLine("疫情剩余=" + g.OutbreakDaysLeft.ToString());
            // 原料行情与配方：旧存档没有这些行，读回时按默认配方补
            sb.AppendLine("玉米价=" + g.CornPrice.ToString("0.####", CultureInfo.InvariantCulture));
            sb.AppendLine("豆粕价=" + g.SoyPrice.ToString("0.####", CultureInfo.InvariantCulture));
            sb.AppendLine("麦麸价=" + g.BranPrice.ToString("0.####", CultureInfo.InvariantCulture));
            sb.AppendLine("花生粕价=" + g.PeanutPrice.ToString("0.####", CultureInfo.InvariantCulture));
            sb.AppendLine("鱼粉价=" + g.FishPrice.ToString("0.####", CultureInfo.InvariantCulture));
            sb.AppendLine("配方=" + (g.UseBran ? "1" : "0") + (g.UsePeanut ? "1" : "0") + (g.UseFish ? "1" : "0"));
                sb.AppendLine("肉价系数=" + g.MeatMul.ToString("0.###", CultureInfo.InvariantCulture));
                sb.AppendLine("仔猪系数=" + g.PigletMul.ToString("0.###", CultureInfo.InvariantCulture));
                sb.AppendLine("事件名=" + g.EventName);
                sb.AppendLine("事件类型=" + g.EventKind.ToString());
                sb.AppendLine("事件剩余天数=" + g.EventDaysLeft.ToString());
                sb.AppendLine("累计出栏=" + g.TotalSold.ToString());
                sb.AppendLine("累计收入=" + g.TotalEarned.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("累计饲料=" + g.TotalFeedUsed.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("最佳日利润=" + g.BestDayProfit.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("累计出生=" + g.TotalBorn.ToString());
                sb.AppendLine("累计死亡=" + g.TotalDied.ToString());
                sb.AppendLine("累计生病=" + g.TotalSickEver.ToString());
                sb.AppendLine("下一个编号=" + g.NextId.ToString());
                sb.AppendLine("肉价行情=" + g.MarketPrice.ToString("0.######", CultureInfo.InvariantCulture));
                StringBuilder hist = new StringBuilder();
                for (int i = 0; i < g.MarketHistory.Count; i++)
                {
                    if (i > 0) hist.Append(',');
                    hist.Append(g.MarketHistory[i].ToString("0.######", CultureInfo.InvariantCulture));
                }
                sb.AppendLine("肉价历史=" + hist.ToString());
                sb.AppendLine("已达成成就=" + string.Join(",", g.AchDone.ToArray()));
                // 上门的生意：报价、采购单、封路、合同账本
                sb.AppendLine("封路剩余=" + g.StormDaysLeft.ToString());
                sb.AppendLine("采购类型=" + g.PurchaseTypeId);
                sb.AppendLine("采购剩余=" + g.PurchaseDaysLeft.ToString());
                sb.AppendLine("采购总天数=" + g.PurchaseMaxDays.ToString());
                sb.AppendLine("合同成交=" + g.ContractDeals.ToString());
                sb.AppendLine("合同黄了=" + g.ContractBroken.ToString());
                sb.AppendLine("[报价]");
                sb.AppendLine("# 类型|买家|收什么|位掩码|倍率|剩余天|总天数|最少头数|保底价");
                if (g.Offers != null)
                {
                    for (int i = 0; i < g.Offers.Count; i++)
                    {
                        Offer o = g.Offers[i];
                        sb.AppendLine(o.TypeId + "|" + o.BuyerName + "|" + o.KindName + "|" + o.Kinds.ToString() + "|" +
                            o.Mul.ToString("0.####", CultureInfo.InvariantCulture) + "|" +
                            o.DaysLeft.ToString() + "|" + o.MaxDays.ToString() + "|" + o.MinCount.ToString() + "|" +
                            o.TargetPrice.ToString("0.####", CultureInfo.InvariantCulture));
                    }
                }
                sb.AppendLine("[报价结束]");
                sb.AppendLine("[猪栏]");
                sb.AppendLine("# 编号|名字|品种|体重kg|健康|饥饿|日龄|公猪|生病|怀孕剩余天|购入价");
                for (int i = 0; i < g.Pigs.Count; i++)
                {
                    Pig p = g.Pigs[i];
                    sb.AppendLine(p.Id.ToString() + "|" + p.Name + "|" + p.Breed + "|" +
                        p.Weight.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                        p.Health.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                        p.Hunger.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                        p.AgeDays.ToString("0.###", CultureInfo.InvariantCulture) + "|" +
                        (p.Male ? "1" : "0") + "|" + (p.Sick ? "1" : "0") + "|" +
                        p.PregnantDaysLeft.ToString("0.###", CultureInfo.InvariantCulture) + "|" +
                        p.BoughtPrice.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                        p.VaxDaysLeft.ToString("0.###", CultureInfo.InvariantCulture) + "|" +
                        (p.Reserved ? "1" : "0"));
                }
                sb.AppendLine("[猪栏结束]");
                sb.AppendLine("[日报]");
                sb.AppendLine("# 天数|收入|支出|出栏|产仔|存栏|现金");
                for (int i = 0; i < g.Reports.Count; i++)
                {
                    DayReport r = g.Reports[i];
                    sb.AppendLine(r.Day.ToString() + "|" +
                        r.Income.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                        r.Expense.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                        r.Sold.ToString() + "|" + r.Born.ToString() + "|" +
                        r.Pigs.ToString() + "|" +
                        r.Money.ToString("0.##", CultureInfo.InvariantCulture));
                }
                sb.AppendLine("[日报结束]");
                sb.AppendLine("[日志]");
                int from = g.Logs.Count - 120;
                if (from < 0) from = 0;
                for (int i = from; i < g.Logs.Count; i++) sb.AppendLine(g.Logs[i]);
                sb.AppendLine("[日志结束]");
                sb.AppendLine("=== 存档结束 ===");

                if (File.Exists(path)) File.Copy(path, path + ".bak", true);
                File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public static double Num(Dictionary<string, string> d, string key, double def)
        {
            string v;
            if (!d.TryGetValue(key, out v)) return def;
            double r;
            if (double.TryParse(v, NumberStyles.Any, CultureInfo.InvariantCulture, out r)) return r;
            return def;
        }

        // 原料价读回来要落在自己的区间里：手改过的存档不该把行情做得离谱
        private static double Num2(string raw, double def)
        {
            double v;
            if (double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out v)) return v;
            return def;
        }

        private static int Int2(string raw, int def)
        {
            int v;
            if (int.TryParse(raw, out v)) return v;
            return def;
        }

        private static double ClampIng(Dictionary<string, string> d, string key, string id)
        {
            Ingredient ing = Cfg.GetIng(id);
            double v = Num(d, key, ing.Base);
            if (v < ing.Min) v = ing.Min;
            if (v > ing.Max) v = ing.Max;
            return v;
        }

        public static int Int(Dictionary<string, string> d, string key, int def)
        {
            string v;
            if (!d.TryGetValue(key, out v)) return def;
            int r;
            if (int.TryParse(v, out r)) return r;
            return def;
        }

        public static GameState Load(string path, out double offlineSeconds, out string error)
        {
            offlineSeconds = 0;
            error = null;
            try
            {
                if (!File.Exists(path))
                {
                    error = "存档文件不存在";
                    return null;
                }

                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                Dictionary<string, string> d = new Dictionary<string, string>();
                List<string> pigLines = new List<string>();
                List<string> logLines = new List<string>();
                List<string> reportLines = new List<string>();
                List<string> offerLines = new List<string>();
                int section = 0;

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (line == null) continue;
                    string t = line.Trim();
                    if (t.Length == 0) continue;
                    if (t == "[猪栏]") { section = 1; continue; }
                    if (t == "[猪栏结束]") { section = 0; continue; }
                    if (t == "[日报]") { section = 3; continue; }
                    if (t == "[日报结束]") { section = 0; continue; }
                    if (t == "[报价]") { section = 4; continue; }
                    if (t == "[报价结束]") { section = 0; continue; }
                    if (t == "[日志]") { section = 2; continue; }
                    if (t == "[日志结束]") { section = 0; continue; }
                    if (t.StartsWith("#")) continue;
                    if (t.StartsWith("===")) continue;
                    if (section == 1) { pigLines.Add(t); continue; }
                    if (section == 2) { logLines.Add(t); continue; }
                    if (section == 3) { reportLines.Add(t); continue; }
                    if (section == 4) { offerLines.Add(t); continue; }
                    int eq = t.IndexOf('=');
                    if (eq > 0)
                    {
                        string k = t.Substring(0, eq).Trim();
                        string v = t.Substring(eq + 1).Trim();
                        d[k] = v;
                    }
                }

                GameState g = new GameState();
                g.Ticks = Num(d, "游戏分钟", 0);
                g.Money = Num(d, "金币", Cfg.StartMoney);
                g.Feed = Num(d, "饲料", Cfg.StartFeed);
                g.Cleanliness = Num(d, "清洁度", 100);
                g.Reputation = Num(d, "声誉", 0);
                g.PenLevel = Int(d, "猪圈等级", 0);
                g.AutoFeeder = Int(d, "自动喂料机", 0);
                g.AutoClean = Int(d, "自动清粪机", 0);
                g.Clinic = Int(d, "兽医站", 0);
                g.Security = Int(d, "防盗监控", 0);
                g.FeedPrice = Num(d, "饲料价", Cfg.BaseFeedPrice);
                g.MeatMul = Num(d, "肉价系数", 1.0);
                g.PigletMul = Num(d, "仔猪系数", 1.0);
                string ev;
                if (d.TryGetValue("事件名", out ev)) g.EventName = ev;
                g.EventKind = Int(d, "事件类型", 0);
                g.EventDaysLeft = Int(d, "事件剩余天数", 0);
                g.TotalSold = Int(d, "累计出栏", 0);
                g.TotalEarned = Num(d, "累计收入", 0);
                g.TotalFeedUsed = Num(d, "累计饲料", 0);
                g.BestDayProfit = Num(d, "最佳日利润", 0);
                g.TotalBorn = Int(d, "累计出生", 0);
                g.TotalDied = Int(d, "累计死亡", 0);
                g.TotalSickEver = Int(d, "累计生病", 0);
                g.NextId = Int(d, "下一个编号", 1);

                if (g.PenLevel < 0) g.PenLevel = 0;
                if (g.PenLevel >= Cfg.PenCapacity.Length) g.PenLevel = Cfg.PenCapacity.Length - 1;

                // 阶段自洽：老存档没有「农场阶段」，或被手改过，都按猪圈等级往上补，最后把猪圈夹回阶段上限
                g.Stage = Int(d, "农场阶段", -1);
                if (g.Stage < 0) g.Stage = 0;
                if (g.Stage >= Cfg.StageName.Length) g.Stage = Cfg.StageName.Length - 1;
                while (g.Stage < Cfg.StageName.Length - 1 && g.PenLevel > Cfg.StageMaxPen[g.Stage]) g.Stage++;
                if (g.PenLevel > Cfg.StageMaxPen[g.Stage]) g.PenLevel = Cfg.StageMaxPen[g.Stage];

                for (int i = 0; i < pigLines.Count; i++)
                {
                    string[] parts = pigLines[i].Split('|');
                    if (parts.Length < 10) continue;
                    Pig p = new Pig();
                    int id;
                    if (int.TryParse(parts[0], out id)) p.Id = id; else p.Id = g.NextId;
                    p.Name = parts[1];
                    p.Breed = parts[2];
                    double w, hp, hg, ag, pr;
                    double.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out w);
                    double.TryParse(parts[4], NumberStyles.Any, CultureInfo.InvariantCulture, out hp);
                    double.TryParse(parts[5], NumberStyles.Any, CultureInfo.InvariantCulture, out hg);
                    double.TryParse(parts[6], NumberStyles.Any, CultureInfo.InvariantCulture, out ag);
                    p.Weight = w;
                    p.Health = hp;
                    p.Hunger = hg;
                    p.AgeDays = ag;
                    p.Male = parts[7] == "1";
                    p.Sick = parts[8] == "1";
                    double.TryParse(parts[9], NumberStyles.Any, CultureInfo.InvariantCulture, out pr);
                    p.PregnantDaysLeft = pr;
                    if (parts.Length > 10)
                    {
                        double bp;
                        double.TryParse(parts[10], NumberStyles.Any, CultureInfo.InvariantCulture, out bp);
                        p.BoughtPrice = bp;
                    }
                    if (parts.Length > 11)
                    {
                        double vd;
                        double.TryParse(parts[11], NumberStyles.Any, CultureInfo.InvariantCulture, out vd);
                        p.VaxDaysLeft = vd;
                    }
                    if (parts.Length > 12) p.Reserved = parts[12] == "1";
                    g.Pigs.Add(p);
                }

                g.MarketPrice = Num(d, "肉价行情", 1.0);
                if (g.MarketPrice < Cfg.MarketMin) g.MarketPrice = Cfg.MarketMin;
                if (g.MarketPrice > Cfg.MarketMax) g.MarketPrice = Cfg.MarketMax;
                g.FeedMul = Num(d, "饲料倍率", 1.0);
                if (g.FeedMul <= 0) g.FeedMul = 1.0;
                g.CyclePhase = Num(d, "周期相位", 0.30);
            g.CornPrice = ClampIng(d, "玉米价", "corn");
            g.SoyPrice = ClampIng(d, "豆粕价", "soy");
            g.BranPrice = ClampIng(d, "麦麸价", "bran");
            g.PeanutPrice = ClampIng(d, "花生粕价", "peanut");
            g.FishPrice = ClampIng(d, "鱼粉价", "fish");
            string recipe;
            if (d.TryGetValue("配方", out recipe) && recipe != null && recipe.Length >= 3)
                g.SetRecipe(recipe[0] == '1', recipe[1] == '1', recipe[2] == '1');

            // 上门的生意：旧存档没有这些字段，读出来就是「没人上门」
            g.StormDaysLeft = Int(d, "封路剩余", 0);
            if (g.StormDaysLeft < 0) g.StormDaysLeft = 0;
            g.PurchaseDaysLeft = Int(d, "采购剩余", 0);
            if (g.PurchaseDaysLeft < 0) g.PurchaseDaysLeft = 0;
            g.PurchaseMaxDays = Int(d, "采购总天数", 0);
            g.ContractDeals = Int(d, "合同成交", 0);
            g.ContractBroken = Int(d, "合同黄了", 0);
            string ptype;
            if (d.TryGetValue("采购类型", out ptype) && ptype != null && ptype.Length > 0 && Cfg.GetPurchaseType(ptype) != null)
                g.PurchaseTypeId = ptype;
            else
                g.PurchaseDaysLeft = 0;
            for (int i = 0; i < offerLines.Count; i++)
            {
                string[] op = offerLines[i].Split('|');
                if (op.Length < 6) continue;
                OfferType ot = Cfg.GetOfferType(op[0]);
                if (ot == null || g.Offers.Count >= Cfg.MaxOffers) continue;
                Offer o = new Offer(ot);
                if (op[1].Length > 0) o.BuyerName = op[1];
                if (op[2].Length > 0) o.KindName = op[2];
                int kinds; if (int.TryParse(op[3], out kinds)) o.Kinds = kinds;
                o.Mul = Num2(op[4], ot.Mul);
                o.DaysLeft = Int2(op[5], ot.MinDays);
                o.MaxDays = op.Length > 6 ? Int2(op[6], o.DaysLeft) : o.DaysLeft;
                o.MinCount = op.Length > 7 ? Int2(op[7], ot.MinCount) : ot.MinCount;
                o.TargetPrice = op.Length > 8 ? Num2(op[8], 0) : 0;
                if (o.DaysLeft <= 0) continue;
                g.Offers.Add(o);
            }
                if (g.CyclePhase < 0 || g.CyclePhase >= 1.0) g.CyclePhase = 0.30;
                {
                    string obRaw;
                    int ob = 0;
                    if (d.TryGetValue("疫情剩余", out obRaw) && int.TryParse(obRaw, out ob)) g.OutbreakDaysLeft = ob < 0 ? 0 : ob;
                }
                string histRaw;
                if (d.TryGetValue("肉价历史", out histRaw))
                {
                    string[] hs = histRaw.Split(',');
                    for (int i = 0; i < hs.Length; i++)
                    {
                        double hv;
                        if (double.TryParse(hs[i], NumberStyles.Any, CultureInfo.InvariantCulture, out hv)) g.MarketHistory.Add(hv);
                    }
                    while (g.MarketHistory.Count > Cfg.MarketHistoryLen) g.MarketHistory.RemoveAt(0);
                }
                string achRaw;
                if (d.TryGetValue("已达成成就", out achRaw))
                {
                    string[] ar = achRaw.Split(',');
                    for (int i = 0; i < ar.Length; i++)
                    {
                        string id = ar[i].Trim();
                        if (id.Length > 0 && Cfg.GetAch(id) != null && g.AchDone.IndexOf(id) < 0) g.AchDone.Add(id);
                    }
                }

                for (int i = 0; i < reportLines.Count; i++)
                {
                    string[] rp = reportLines[i].Split('|');
                    if (rp.Length < 7) continue;
                    DayReport r = new DayReport();
                    int day;
                    if (!int.TryParse(rp[0], out day)) continue;
                    r.Day = day;
                    double.TryParse(rp[1], NumberStyles.Any, CultureInfo.InvariantCulture, out r.Income);
                    double.TryParse(rp[2], NumberStyles.Any, CultureInfo.InvariantCulture, out r.Expense);
                    int.TryParse(rp[3], out r.Sold);
                    int.TryParse(rp[4], out r.Born);
                    int.TryParse(rp[5], out r.Pigs);
                    double.TryParse(rp[6], NumberStyles.Any, CultureInfo.InvariantCulture, out r.Money);
                    g.Reports.Add(r);
                }
                while (g.Reports.Count > Cfg.ReportKeepDays) g.Reports.RemoveAt(0);

                for (int i = 0; i < logLines.Count; i++) g.Logs.Add(logLines[i]);

                long saved = (long)Num(d, "时间戳", 0);
                if (saved > 0)
                {
                    long now = NowUnix();
                    double diff = now - saved;
                    if (diff < 0) diff = 0;
                    offlineSeconds = diff;
                }
                return g;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return null;
            }
        }
    }
}
