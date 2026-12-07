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
        public const int MaxSlot = 3;
        public static int CurrentSlot = 1;

        public static string SlotFileName(int slot)
        {
            if (slot <= 1) return FileName;
            if (slot > MaxSlot) slot = MaxSlot;
            return "养猪存档" + slot.ToString() + ".txt";
        }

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
            return Path.Combine(ResolveDir(), SlotFileName(CurrentSlot));
        }

        public static string SavePath(int slot)
        {
            return Path.Combine(ResolveDir(), SlotFileName(slot));
        }

        public static string SlotMetaPath()
        {
            return Path.Combine(ResolveDir(), "当前槽位.txt");
        }

        public static void LoadCurrentSlot()
        {
            try
            {
                string p = SlotMetaPath();
                if (File.Exists(p))
                {
                    int v;
                    if (int.TryParse(File.ReadAllText(p).Trim(), out v) && v >= 1 && v <= MaxSlot) CurrentSlot = v;
                }
            }
            catch { }
        }

        public static void SaveCurrentSlot()
        {
            try { File.WriteAllText(SlotMetaPath(), CurrentSlot.ToString()); } catch { }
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
                // 代养订单与自营屠宰：旧存档没有这些行，读出来就是「没这门生意」
                sb.AppendLine("代养剩余=" + g.ContractDaysLeft.ToString());
                sb.AppendLine("代养累计=" + g.ContractPaid.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("代养到期=" + g.ContractDone.ToString());
                sb.AppendLine("代养毁约=" + g.ContractFail.ToString());
                sb.AppendLine("屠宰场等级=" + g.SlaughterLv.ToString());
                sb.AppendLine("冷库白条=" + g.ColdKg.ToString("0.###", CultureInfo.InvariantCulture));
                sb.AppendLine("累计屠宰=" + g.TotalButcher.ToString());
                // 事件卡：手上那张、出卡概率、翻过哪些、一共见过几张
                sb.AppendLine("事件卡=" + (g.PendingCard == null ? "" : g.PendingCard.Id));
                sb.AppendLine("出卡概率=" + g.CardChance.ToString("0.###", CultureInfo.InvariantCulture));
                sb.AppendLine("事件卡见过=" + g.CardsSeen.ToString());
                sb.AppendLine("事件卡翻过=" + string.Join(",", g.CardsDrawn.ToArray()));
                // 选址与环保：地块、搬过来的日子、粪污、处理设施、抽检倒计时
                sb.AppendLine("[选址]");
                sb.AppendLine("# 地块|落地天数|换场次数|去过的地块");
                sb.AppendLine(g.FarmId + "|" + g.SettleDays.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                    g.FarmMoves.ToString() + "|" + string.Join(",", g.FarmVisited.ToArray()));
                sb.AppendLine("[选址结束]");
                sb.AppendLine("[环保]");
                sb.AppendLine("# 粪污|设施|抽检倒计|停产剩余|抽检次数|过关次数|被罚|罚款合计");
                sb.AppendLine(g.Manure.ToString("0.###", CultureInfo.InvariantCulture) + "|" + g.ManureLv.ToString() + "|" +
                    g.CheckDaysLeft.ToString() + "|" + g.StopDaysLeft.ToString() + "|" + g.TotalChecks.ToString() + "|" +
                    g.CleanInspections.ToString() + "|" + g.TotalFines.ToString() + "|" +
                    g.TotalFinePay.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("[环保结束]");
            sb.AppendLine("消毒药=" + g.Disinfect.ToString("0.###", CultureInfo.InvariantCulture));
            sb.AppendLine("疫苗=" + g.Vaccine.ToString("0.###", CultureInfo.InvariantCulture));
            sb.AppendLine("隔离服=" + g.Suit.ToString("0.###", CultureInfo.InvariantCulture));
            sb.AppendLine("检测试剂=" + g.TestKit.ToString("0.###", CultureInfo.InvariantCulture));
            sb.AppendLine("隔离栏=" + (g.BioIsolate ? "1" : "0"));
            sb.AppendLine("封场围栏=" + (g.BioLockdown ? "1" : "0"));
            sb.AppendLine("封场剩余=" + g.LockdownDaysLeft.ToString());
            sb.AppendLine("疫病=" + (g.DiseaseId == null ? "" : g.DiseaseId));
            sb.AppendLine("疫病剩余=" + g.DiseaseDaysLeft.ToString());
            sb.AppendLine("疫病总天数=" + g.DiseaseTotalDays.ToString());
            sb.AppendLine("瞒报剩余=" + g.CoverupDaysLeft.ToString("0.###", CultureInfo.InvariantCulture));
            sb.AppendLine("上报次数=" + g.ReportedCount.ToString());
            sb.AppendLine("扑杀头数=" + g.CulledCount.ToString());
            sb.AppendLine("被查处=" + g.CoverupCaught.ToString());
                // v2.0 四季与金融：环控、猪圈投入、贷款、期货账本、保险账本
                sb.AppendLine("环控=" + g.Hvac.ToString());
                sb.AppendLine("猪圈投入=" + g.PenInvested.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("贷款本金=" + g.LoanPrincipal.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("贷款逾期=" + g.LoanOverdueDays.ToString());
                sb.AppendLine("贷款冻结=" + (g.LoanFrozen ? "1" : "0"));
                sb.AppendLine("贷款累计借=" + g.LoanTotalBorrowed.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("贷款累计息=" + g.LoanTotalInterest.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("期货交割=" + g.FuturesDone.ToString());
                sb.AppendLine("期货违约=" + g.FuturesBreach.ToString());
                sb.AppendLine("期货强平=" + g.FuturesForced.ToString());
                sb.AppendLine("保险累计保费=" + g.InsTotalPremium.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("保险累计赔付=" + g.InsTotalPay.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("保险赔付次数=" + g.InsPayouts.ToString());
                sb.AppendLine("季节记录=" + g.LastSeason.ToString());
                // v2.1 雇工账本
                sb.AppendLine("工资累计=" + g.TotalWagePay.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("员工离职=" + g.StaffQuit.ToString());
                sb.AppendLine("累计雇佣=" + g.StaffHired.ToString());
                // v2.2 深加工与循环收入
                sb.AppendLine("加工等级=" + g.ProcessLv.ToString());
                sb.AppendLine("腊肉库存=" + g.CureStock[0].ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("香肠库存=" + g.CureStock[1].ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("冷鲜肉库存=" + g.CureStock[2].ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("有机肥库存=" + g.FertKg.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("加工累计收入=" + g.TotalProcessEarn.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("加工完成批数=" + g.ProcessDone.ToString());
                sb.AppendLine("有机肥累计收入=" + g.TotalFertEarn.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("沼气累计收入=" + g.BiogasEarn.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("品牌肉已售=" + (g.BrandSold ? "1" : "0"));
                // v2.3 育种深化：品系进度与精液账本
                StringBuilder lp = new StringBuilder();
                foreach (KeyValuePair<string, int> kv in g.LineProgress)
                {
                    if (lp.Length > 0) lp.Append(";");
                    lp.Append(kv.Key + ":" + kv.Value.ToString());
                }
                sb.AppendLine("品系进度=" + lp.ToString());
                sb.AppendLine("已育成系=" + string.Join(";", g.LineDone.ToArray()));
                sb.AppendLine("精液累计收入=" + g.SemenEarn.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("精液次数=" + g.SemenCount.ToString());
                // v2.4 对手 / 年报 / 肉鸽开局
                sb.AppendLine("挑战模式=" + (g.ChallengeMode ? "1" : "0"));
                sb.AppendLine("特质=" + string.Join("|", g.Traits.ToArray()));
                sb.AppendLine("挑战结束=" + (g.ChallengeOver ? "1" : "0"));
                sb.AppendLine("铁人模式=" + (g.Ironman ? "1" : "0"));
                sb.AppendLine("夺冠次数=" + g.ContestWins.ToString());
                sb.AppendLine("上年记录=" + g.LastYear.ToString());
                sb.AppendLine("终身收入=" + g.LifeIncome.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("终身支出=" + g.LifeExpense.ToString("0.##", CultureInfo.InvariantCulture));
                sb.AppendLine("年度起点=" +
                    g.YearStartIncome.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                    g.YearStartExpense.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                    g.YearStartSold.ToString() + "|" + g.YearStartBorn.ToString() + "|" + g.YearStartDied.ToString() + "|" +
                    g.YearFeedCost.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                    g.YearWageCost.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                    g.YearInterestCost.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                    g.YearFineCost.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                    g.YearUpkeepCost.ToString("0.##", CultureInfo.InvariantCulture));
                // v2.5 关系网 + 剧情链
                sb.AppendLine("好感=" + JoinD(g.NpcFavor));
                sb.AppendLine("互动天=" + JoinI(g.NpcLastInteract));
                sb.AppendLine("送礼季=" + JoinI(g.NpcLastGiftSeason));
                sb.AppendLine("剧情完成数=" + g.ChainsDone.ToString());
                sb.AppendLine("[系谱]");
                sb.AppendLine("# 编号|名字|品种|公母|长势基因|体质基因|肉质基因|父|母|杂交");
                for (int i = 0; i < g.StudOrder.Count; i++)
                {
                    StudRecord r;
                    if (!g.Studbook.TryGetValue(g.StudOrder[i], out r)) continue;
                    sb.AppendLine(r.Id.ToString() + "|" + r.Name + "|" + r.Breed + "|" + (r.Male ? "1" : "0") + "|" +
                        r.G.ToString("0.###", CultureInfo.InvariantCulture) + "|" + r.B.ToString("0.###", CultureInfo.InvariantCulture) + "|" +
                        r.M.ToString("0.###", CultureInfo.InvariantCulture) + "|" + r.SireId.ToString() + "|" + r.ParentId.ToString() + "|" + r.Hybrid.ToString());
                }
                sb.AppendLine("[系谱结束]");
                sb.AppendLine("[加工]");
                sb.AppendLine("# 编号|产品|投料kg|剩余天");
                if (g.Batches != null)
                {
                    for (int i = 0; i < g.Batches.Count; i++)
                    {
                        ProcessBatch b = g.Batches[i];
                        sb.AppendLine(b.Id.ToString() + "|" + b.Product.ToString() + "|" +
                            b.KgIn.ToString("0.##", CultureInfo.InvariantCulture) + "|" + b.DaysLeft.ToString());
                    }
                }
                sb.AppendLine("[加工结束]");
                sb.AppendLine("[雇工]");
                sb.AppendLine("# 编号|工种|名字|技能|欠薪天|工龄");
                if (g.Staff != null)
                {
                    for (int i = 0; i < g.Staff.Count; i++)
                    {
                        Employee e = g.Staff[i];
                        sb.AppendLine(e.Id.ToString() + "|" + e.Role.ToString() + "|" + e.Name + "|" + e.Skill.ToString() + "|" +
                            e.UnpaidDays.ToString() + "|" + e.DaysWorked.ToString());
                    }
                }
                sb.AppendLine("[雇工结束]");
                sb.AppendLine("[期货]");
                sb.AppendLine("# 编号|公斤|锁价|剩余天|保证金|开仓价");
                if (g.Futures != null)
                {
                    for (int i = 0; i < g.Futures.Count; i++)
                    {
                        FuturesContract f = g.Futures[i];
                        sb.AppendLine(f.Id.ToString() + "|" + f.Kg.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                            f.LockedPrice.ToString("0.####", CultureInfo.InvariantCulture) + "|" + f.DaysLeft.ToString() + "|" +
                            f.Margin.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                            f.OpenPrice.ToString("0.####", CultureInfo.InvariantCulture));
                    }
                }
                sb.AppendLine("[期货结束]");
                sb.AppendLine("[对手]");
                sb.AppendLine("# 名字|存栏|策略|声誉|上次评分");
                if (g.Rivals != null)
                {
                    for (int i = 0; i < g.Rivals.Count; i++)
                    {
                        Rival r = g.Rivals[i];
                        sb.AppendLine(r.Name + "|" + r.Herd.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                            r.Strategy.ToString() + "|" + r.Rep.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                            r.LastScore.ToString("0.##", CultureInfo.InvariantCulture));
                    }
                }
                sb.AppendLine("[对手结束]");
                sb.AppendLine("[年报]");
                sb.AppendLine("# 年|收入|支出|出栏|出生|死亡|名次|奖金|料|工资|利息|罚款|维护");
                if (g.YearReports != null)
                {
                    for (int i = 0; i < g.YearReports.Count; i++)
                    {
                        AnnualReport a = g.YearReports[i];
                        sb.AppendLine(a.Year.ToString() + "|" +
                            a.Income.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                            a.Expense.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                            a.Sold.ToString() + "|" + a.Born.ToString() + "|" + a.Died.ToString() + "|" +
                            a.Rank.ToString() + "|" + a.Prize.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                            a.FeedCost.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                            a.WageCost.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                            a.InterestCost.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                            a.FineCost.ToString("0.##", CultureInfo.InvariantCulture) + "|" +
                            a.UpkeepCost.ToString("0.##", CultureInfo.InvariantCulture));
                    }
                }
                sb.AppendLine("[年报结束]");
                sb.AppendLine("[剧情]");
                sb.AppendLine("# 链|幕|下一幕天|完成");
                if (g.Chains != null)
                {
                    for (int i = 0; i < g.Chains.Count; i++)
                    {
                        ChainState c = g.Chains[i];
                        sb.AppendLine(c.Id + "|" + c.Act.ToString() + "|" + c.NextDay.ToString() + "|" + (c.Done ? "1" : "0"));
                    }
                }
                sb.AppendLine("[剧情结束]");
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
                        (p.Reserved ? "1" : "0") + "|" +
                        p.Personality.ToString() + "|" +
                        p.GrowthGene.ToString("0.###", CultureInfo.InvariantCulture) + "|" +
                        p.BodyGene.ToString("0.###", CultureInfo.InvariantCulture) + "|" +
                        p.MeatGene.ToString("0.###", CultureInfo.InvariantCulture) + "|" +
                        p.ParentId.ToString() + "|" + p.SireId.ToString() + "|" + p.PartnerId.ToString() + "|" +
                        string.Join("/", p.HealthLog.ToArray()) + "|" +
                        p.InsuredDaysLeft.ToString("0.###", CultureInfo.InvariantCulture) + "|" +
                        p.Hybrid.ToString() + "|" +
                        p.SemenCooldown.ToString("0.###", CultureInfo.InvariantCulture));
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

                if (File.Exists(path) && !g.Ironman) File.Copy(path, path + ".bak", true);
                File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static string JoinD(double[] a)
        {
            StringBuilder s = new StringBuilder();
            for (int i = 0; i < a.Length; i++)
            {
                if (i > 0) s.Append('|');
                s.Append(a[i].ToString("0.##", CultureInfo.InvariantCulture));
            }
            return s.ToString();
        }

        private static string JoinI(int[] a)
        {
            StringBuilder s = new StringBuilder();
            for (int i = 0; i < a.Length; i++)
            {
                if (i > 0) s.Append('|');
                s.Append(a[i].ToString());
            }
            return s.ToString();
        }

        private static void ParseD(string raw, double[] target, double def)
        {
            for (int i = 0; i < target.Length; i++) target[i] = def;
            if (string.IsNullOrEmpty(raw)) return;
            string[] p = raw.Split('|');
            for (int i = 0; i < target.Length && i < p.Length; i++) target[i] = Num2(p[i], def);
        }

        private static void ParseI(string raw, int[] target, int def)
        {
            for (int i = 0; i < target.Length; i++) target[i] = def;
            if (string.IsNullOrEmpty(raw)) return;
            string[] p = raw.Split('|');
            for (int i = 0; i < target.Length && i < p.Length; i++) target[i] = Int2(p[i], def);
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

        public static string Str(Dictionary<string, string> d, string key, string def)
        {
            string v;
            if (!d.TryGetValue(key, out v)) return def;
            if (v == null) return def;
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
                List<string> farmLines = new List<string>();
                List<string> manureLines = new List<string>();
                List<string> futLines = new List<string>();
                List<string> staffLines = new List<string>();
                List<string> procLines = new List<string>();
                List<string> studLines = new List<string>();
                List<string> rivalLines = new List<string>();
                List<string> yearLines = new List<string>();
                List<string> chainLines = new List<string>();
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
                    if (t == "[选址]") { section = 5; continue; }
                    if (t == "[选址结束]") { section = 0; continue; }
                    if (t == "[环保]") { section = 6; continue; }
                    if (t == "[环保结束]") { section = 0; continue; }
                    if (t == "[报价]") { section = 4; continue; }
                    if (t == "[报价结束]") { section = 0; continue; }
                    if (t == "[期货]") { section = 7; continue; }
                    if (t == "[期货结束]") { section = 0; continue; }
                    if (t == "[雇工]") { section = 8; continue; }
                    if (t == "[雇工结束]") { section = 0; continue; }
                    if (t == "[加工]") { section = 9; continue; }
                    if (t == "[加工结束]") { section = 0; continue; }
                    if (t == "[系谱]") { section = 10; continue; }
                    if (t == "[系谱结束]") { section = 0; continue; }
                    if (t == "[对手]") { section = 11; continue; }
                    if (t == "[对手结束]") { section = 0; continue; }
                    if (t == "[年报]") { section = 12; continue; }
                    if (t == "[年报结束]") { section = 0; continue; }
                    if (t == "[剧情]") { section = 13; continue; }
                    if (t == "[剧情结束]") { section = 0; continue; }
                    if (t == "[日志]") { section = 2; continue; }
                    if (t == "[日志结束]") { section = 0; continue; }
                    if (t.StartsWith("#")) continue;
                    if (t.StartsWith("===")) continue;
                    if (section == 1) { pigLines.Add(t); continue; }
                    if (section == 2) { logLines.Add(t); continue; }
                    if (section == 3) { reportLines.Add(t); continue; }
                    if (section == 4) { offerLines.Add(t); continue; }
                    if (section == 5) { farmLines.Add(t); continue; }
                    if (section == 6) { manureLines.Add(t); continue; }
                    if (section == 7) { futLines.Add(t); continue; }
                    if (section == 8) { staffLines.Add(t); continue; }
                    if (section == 9) { procLines.Add(t); continue; }
                    if (section == 10) { studLines.Add(t); continue; }
                    if (section == 11) { rivalLines.Add(t); continue; }
                    if (section == 12) { yearLines.Add(t); continue; }
                    if (section == 13) { chainLines.Add(t); continue; }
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
                    // 第 15 列起是个体化字段：性格、三条基因、父母、这次的对象、健康档案（/ 分隔）
                    if (parts.Length > 15)
                    {
                        int pers;
                        if (int.TryParse(parts[13], out pers)) p.Personality = pers;
                        p.GrowthGene = Num2(parts[14], 1.0);
                        p.BodyGene = Num2(parts[15], 1.0);
                        p.MeatGene = Num2(parts[16], 1.0);
                    }
                    if (parts.Length > 19)
                    {
                        int.TryParse(parts[17], out p.ParentId);
                        int.TryParse(parts[18], out p.SireId);
                        int.TryParse(parts[19], out p.PartnerId);
                    }
                    if (parts.Length > 20 && parts[20].Length > 0)
                    {
                        string[] hl = parts[20].Split('/');
                        for (int k = 0; k < hl.Length && p.HealthLog.Count < 8; k++)
                            if (hl[k].Trim().Length > 0) p.HealthLog.Add(hl[k].Trim());
                    }
                    // 第 22 列：政策性保险剩余天数（v2.0 起）
                    if (parts.Length > 21) p.InsuredDaysLeft = Num2(parts[21], 0);
                    if (p.InsuredDaysLeft < 0) p.InsuredDaysLeft = 0;
                    if (p.InsuredDaysLeft > Cfg.InsDays) p.InsuredDaysLeft = Cfg.InsDays;
                    // 第 23/24 列：杂交标记与采精冷却（v2.3 起）
                    if (parts.Length > 22) p.Hybrid = Int2(parts[22], 0);
                    if (p.Hybrid < 0 || p.Hybrid > 2) p.Hybrid = 0;
                    if (parts.Length > 23) p.SemenCooldown = Num2(parts[23], 0);
                    if (p.SemenCooldown < 0) p.SemenCooldown = 0;
                    if (p.SemenCooldown > Cfg.SemenCooldown) p.SemenCooldown = Cfg.SemenCooldown;
                    if (p.Personality < 0 || p.Personality >= Pig.TraitName.Length) p.Personality = 0;
                    if (p.GrowthGene <= 0) p.GrowthGene = 1.0;
                    if (p.BodyGene <= 0) p.BodyGene = 1.0;
                    if (p.MeatGene <= 0) p.MeatGene = 1.0;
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
            g.Disinfect = Num(d, "消毒药", 0);
            g.Vaccine = Num(d, "疫苗", 0);
            g.Suit = Num(d, "隔离服", 0);
            g.TestKit = Num(d, "检测试剂", 0);
            g.BioIsolate = d.ContainsKey("隔离栏") && d["隔离栏"] == "1";
            g.BioLockdown = d.ContainsKey("封场围栏") && d["封场围栏"] == "1";
            g.LockdownDaysLeft = Int(d, "封场剩余", 0);
            string dis = "";
            if (d.TryGetValue("疫病", out dis) && Cfg.GetDisease(dis) != null) g.DiseaseId = dis;
            g.DiseaseDaysLeft = Int(d, "疫病剩余", 0);
            g.DiseaseTotalDays = Int(d, "疫病总天数", 0);
            g.CoverupDaysLeft = Num(d, "瞒报剩余", 0);
            g.ReportedCount = Int(d, "上报次数", 0);
            g.CulledCount = Int(d, "扑杀头数", 0);
            g.CoverupCaught = Int(d, "被查处", 0);
                g.ContractBroken = Int(d, "合同黄了", 0);
                g.ContractDaysLeft = Int(d, "代养剩余", 0);
                if (g.ContractDaysLeft < 0) g.ContractDaysLeft = 0;
                g.ContractPaid = Num(d, "代养累计", 0);
                g.ContractDone = Int(d, "代养到期", 0);
                g.ContractFail = Int(d, "代养毁约", 0);
                g.SlaughterLv = Int(d, "屠宰场等级", 0);
                if (g.SlaughterLv < 0) g.SlaughterLv = 0;
                if (g.SlaughterLv > Cfg.ColdPrice.Length) g.SlaughterLv = Cfg.ColdPrice.Length;
                g.ColdKg = Num(d, "冷库白条", 0);
                if (g.ColdKg < 0) g.ColdKg = 0;
                if (g.ColdKg > g.ColdCap) g.ColdKg = g.ColdCap;
                g.TotalButcher = Int(d, "累计屠宰", 0);
                string cardId = Str(d, "事件卡", "");
                g.PendingCard = cardId == "" ? null : Cfg.GetCard(cardId);
                g.CardChance = Num(d, "出卡概率", 0.12);
                if (g.CardChance <= 0 || g.CardChance > 1) g.CardChance = 0.12;
                g.CardsSeen = Int(d, "事件卡见过", 0);
                string drawn = Str(d, "事件卡翻过", "");
                if (drawn != "")
                {
                    string[] dl = drawn.Split(',');
                    for (int i = 0; i < dl.Length; i++)
                    {
                        if (dl[i] != "" && !g.CardsDrawn.Contains(dl[i])) g.CardsDrawn.Add(dl[i]);
                    }
                }
                if (farmLines.Count > 0)
                {
                    string[] f = farmLines[0].Split('|');
                    if (f.Length >= 1) g.FarmId = Cfg.GetFarm(f[0]).Id;
                    if (f.Length >= 2) { g.SettleDays = Num2(f[1], 0); g.Settled = g.SettleDays >= Cfg.MoveSettleDays; }
                    if (f.Length >= 3) g.FarmMoves = Int2(f[2], 0);
                    g.FarmVisited.Clear();
                    if (f.Length >= 4)
                    {
                        string[] vs = f[3].Split(',');
                        for (int i = 0; i < vs.Length; i++)
                            if (vs[i] != "") g.FarmVisited.Add(Cfg.GetFarm(vs[i]).Id);
                    }
                    if (!g.FarmVisited.Contains(g.FarmId)) g.FarmVisited.Add(g.FarmId);
                }
                if (manureLines.Count > 0)
                {
                    string[] f = manureLines[0].Split('|');
                    if (f.Length >= 1) g.Manure = Num2(f[0], 0);
                    if (f.Length >= 2) g.ManureLv = Int2(f[1], 0);
                    if (f.Length >= 3) g.CheckDaysLeft = Int2(f[2], Cfg.ManureCheckEvery);
                    if (f.Length >= 4) g.StopDaysLeft = Int2(f[3], 0);
                    if (f.Length >= 5) g.TotalChecks = Int2(f[4], 0);
                    if (f.Length >= 6) g.CleanInspections = Int2(f[5], 0);
                    if (f.Length >= 7) g.TotalFines = Int2(f[6], 0);
                    if (f.Length >= 8) g.TotalFinePay = Num2(f[7], 0);
                    if (g.ManureLv < 0 || g.ManureLv > Cfg.ManurePrice.Length) g.ManureLv = 0;
                }
                // v2.0 四季与金融：旧档没有这些行，读出来就是「没这门生意」
                g.Hvac = Int(d, "环控", 0);
                if (g.Hvac < 0) g.Hvac = 0;
                if (g.Hvac > Cfg.HvacPrice.Length) g.Hvac = Cfg.HvacPrice.Length;
                if (d.ContainsKey("猪圈投入")) g.PenInvested = Num(d, "猪圈投入", 0);
                else
                {
                    // 旧档没记投入：按当前猪圈等级对应的扩建价累加估算
                    double est = 0;
                    for (int i = 0; i < g.PenLevel && i < Cfg.PenPrice.Length; i++) est += Cfg.PenPrice[i];
                    g.PenInvested = est;
                }
                if (g.PenInvested < 0) g.PenInvested = 0;
                g.LoanPrincipal = Num(d, "贷款本金", 0);
                if (g.LoanPrincipal < 0) g.LoanPrincipal = 0;
                g.LoanOverdueDays = Int(d, "贷款逾期", 0);
                if (g.LoanOverdueDays < 0) g.LoanOverdueDays = 0;
                g.LoanFrozen = d.ContainsKey("贷款冻结") && d["贷款冻结"] == "1";
                g.LoanTotalBorrowed = Num(d, "贷款累计借", 0);
                g.LoanTotalInterest = Num(d, "贷款累计息", 0);
                g.FuturesDone = Int(d, "期货交割", 0);
                g.FuturesBreach = Int(d, "期货违约", 0);
                g.FuturesForced = Int(d, "期货强平", 0);
                g.InsTotalPremium = Num(d, "保险累计保费", 0);
                g.InsTotalPay = Num(d, "保险累计赔付", 0);
                g.InsPayouts = Int(d, "保险赔付次数", 0);
                g.LastSeason = d.ContainsKey("季节记录") ? Int(d, "季节记录", 0) : g.SeasonIndex;
                if (g.LastSeason < 0 || g.LastSeason > 3) g.LastSeason = g.SeasonIndex;
                for (int i = 0; i < futLines.Count; i++)
                {
                    string[] fp = futLines[i].Split('|');
                    if (fp.Length < 5) continue;
                    if (g.Futures.Count >= Cfg.FutMaxPositions) continue;
                    FuturesContract f = new FuturesContract();
                    int fid; if (!int.TryParse(fp[0], out fid)) continue;
                    f.Id = fid;
                    f.Kg = Num2(fp[1], 0);
                    f.LockedPrice = Num2(fp[2], 0);
                    f.DaysLeft = Int2(fp[3], 0);
                    f.Margin = Num2(fp[4], 0);
                    f.OpenPrice = fp.Length > 5 ? Num2(fp[5], f.LockedPrice) : f.LockedPrice;
                    if (f.Kg <= 0 || f.LockedPrice <= 0 || f.DaysLeft <= 0 || f.Margin < 0) continue;
                    g.Futures.Add(f);
                }
                // v2.1 雇工：旧档没有就是没雇人
                g.TotalWagePay = Num(d, "工资累计", 0);
                g.StaffQuit = Int(d, "员工离职", 0);
                g.StaffHired = Int(d, "累计雇佣", 0);
                for (int i = 0; i < staffLines.Count; i++)
                {
                    string[] sp = staffLines[i].Split('|');
                    if (sp.Length < 4) continue;
                    Employee e = new Employee();
                    int eid; if (!int.TryParse(sp[0], out eid)) continue;
                    e.Id = eid;
                    e.Role = Int2(sp[1], 0);
                    e.Name = sp[2];
                    e.Skill = Int2(sp[3], 1);
                    e.UnpaidDays = sp.Length > 4 ? Int2(sp[4], 0) : 0;
                    e.DaysWorked = sp.Length > 5 ? Int2(sp[5], 0) : 0;
                    if (e.Role < 0 || e.Role > 2 || e.Skill < 1 || e.Skill > 3 || e.Name.Length == 0) continue;
                    if (e.UnpaidDays < 0) e.UnpaidDays = 0;
                    if (e.DaysWorked < 0) e.DaysWorked = 0;
                    int roleN = 0;
                    for (int j = 0; j < g.Staff.Count; j++) if (g.Staff[j].Role == e.Role) roleN++;
                    if (roleN >= Cfg.StaffCap[e.Role]) continue;
                    g.Staff.Add(e);
                }
                // v2.2 深加工：旧档没有就是没这门生意
                g.ProcessLv = Int(d, "加工等级", 0);
                if (g.ProcessLv < 0) g.ProcessLv = 0;
                if (g.ProcessLv > Cfg.ProcessPrice.Length) g.ProcessLv = Cfg.ProcessPrice.Length;
                g.CureStock[0] = Num(d, "腊肉库存", 0);
                g.CureStock[1] = Num(d, "香肠库存", 0);
                g.CureStock[2] = Num(d, "冷鲜肉库存", 0);
                for (int i = 0; i < 3; i++) if (g.CureStock[i] < 0) g.CureStock[i] = 0;
                g.FertKg = Num(d, "有机肥库存", 0);
                if (g.FertKg < 0) g.FertKg = 0;
                g.TotalProcessEarn = Num(d, "加工累计收入", 0);
                g.ProcessDone = Int(d, "加工完成批数", 0);
                g.TotalFertEarn = Num(d, "有机肥累计收入", 0);
                g.BiogasEarn = Num(d, "沼气累计收入", 0);
                g.BrandSold = d.ContainsKey("品牌肉已售") && d["品牌肉已售"] == "1";
                for (int i = 0; i < procLines.Count; i++)
                {
                    string[] bp = procLines[i].Split('|');
                    if (bp.Length < 4) continue;
                    ProcessBatch b = new ProcessBatch();
                    int bid; if (!int.TryParse(bp[0], out bid)) continue;
                    b.Id = bid;
                    b.Product = Int2(bp[1], 0);
                    b.KgIn = Num2(bp[2], 0);
                    b.DaysLeft = Int2(bp[3], 0);
                    if (b.Product < 0 || b.Product > 2 || b.KgIn <= 0 || b.DaysLeft <= 0) continue;
                    g.Batches.Add(b);
                }
                // v2.3 育种深化：品系与系谱
                string lineProg = d.ContainsKey("品系进度") ? d["品系进度"] : "";
                if (lineProg.Length > 0)
                {
                    string[] lps = lineProg.Split(';');
                    for (int i = 0; i < lps.Length; i++)
                    {
                        int colon = lps[i].IndexOf(':');
                        if (colon <= 0) continue;
                        string breed = lps[i].Substring(0, colon);
                        int cnt = Int2(lps[i].Substring(colon + 1), 0);
                        if (breed.Length > 0 && cnt > 0) g.LineProgress[breed] = cnt;
                    }
                }
                string lineDone = d.ContainsKey("已育成系") ? d["已育成系"] : "";
                if (lineDone.Length > 0)
                {
                    string[] lds = lineDone.Split(';');
                    for (int i = 0; i < lds.Length; i++)
                        if (lds[i].Length > 0 && !g.LineDone.Contains(lds[i])) g.LineDone.Add(lds[i]);
                }
                g.SemenEarn = Num(d, "精液累计收入", 0);
                g.SemenCount = Int(d, "精液次数", 0);
                for (int i = 0; i < studLines.Count; i++)
                {
                    string[] rp = studLines[i].Split('|');
                    if (rp.Length < 9) continue;
                    StudRecord r = new StudRecord();
                    int rid; if (!int.TryParse(rp[0], out rid)) continue;
                    r.Id = rid; r.Name = rp[1]; r.Breed = rp[2]; r.Male = rp[3] == "1";
                    r.G = Num2(rp[4], 1); r.B = Num2(rp[5], 1); r.M = Num2(rp[6], 1);
                    r.SireId = Int2(rp[7], 0); r.ParentId = Int2(rp[8], 0);
                    r.Hybrid = rp.Length > 9 ? Int2(rp[9], 0) : 0;
                    if (r.Name.Length == 0 || r.Breed.Length == 0) continue;
                    if (g.Studbook.ContainsKey(r.Id)) continue;
                    g.Studbook[r.Id] = r;
                    g.StudOrder.Add(r.Id);
                    if (g.StudOrder.Count > 200) { g.Studbook.Remove(g.StudOrder[0]); g.StudOrder.RemoveAt(0); }
                }
                // v2.4 对手 / 年报 / 肉鸽：旧档没有就按默认三家对手补
                g.ChallengeMode = d.ContainsKey("挑战模式") && d["挑战模式"] == "1";
                g.ChallengeOver = d.ContainsKey("挑战结束") && d["挑战结束"] == "1";
                g.Ironman = d.ContainsKey("铁人模式") && d["铁人模式"] == "1";
                g.Traits.Clear();
                string traitRaw = Str(d, "特质", "");
                if (traitRaw.Length > 0)
                {
                    string[] ts = traitRaw.Split('|');
                    for (int i = 0; i < ts.Length; i++)
                    {
                        string tt = ts[i].Trim();
                        if (tt.Length > 0 && !g.Traits.Contains(tt)) g.Traits.Add(tt);
                    }
                }
                g.ContestWins = Int(d, "夺冠次数", 0);
                g.LastYear = Int(d, "上年记录", 1);
                if (g.LastYear < 1) g.LastYear = 1;
                g.LifeIncome = Num(d, "终身收入", 0);
                g.LifeExpense = Num(d, "终身支出", 0);
                string ys = Str(d, "年度起点", "");
                if (ys.Length > 0)
                {
                    string[] yp = ys.Split('|');
                    if (yp.Length >= 10)
                    {
                        g.YearStartIncome = Num2(yp[0], 0); g.YearStartExpense = Num2(yp[1], 0);
                        g.YearStartSold = Int2(yp[2], 0); g.YearStartBorn = Int2(yp[3], 0); g.YearStartDied = Int2(yp[4], 0);
                        g.YearFeedCost = Num2(yp[5], 0); g.YearWageCost = Num2(yp[6], 0);
                        g.YearInterestCost = Num2(yp[7], 0); g.YearFineCost = Num2(yp[8], 0); g.YearUpkeepCost = Num2(yp[9], 0);
                    }
                }
                if (rivalLines.Count > 0)
                {
                    g.Rivals.Clear();
                    for (int i = 0; i < rivalLines.Count; i++)
                    {
                        string[] rp = rivalLines[i].Split('|');
                        if (rp.Length < 4) continue;
                        Rival r = new Rival();
                        r.Name = rp[0];
                        r.Herd = Num2(rp[1], 30);
                        r.Strategy = Int2(rp[2], 1);
                        r.Rep = Num2(rp[3], 20);
                        r.LastScore = rp.Length > 4 ? Num2(rp[4], 0) : 0;
                        if (r.Name.Length == 0) continue;
                        if (r.Strategy < 0 || r.Strategy > 2) r.Strategy = 1;
                        if (r.Herd < 8) r.Herd = 8;
                        if (r.Herd > 200) r.Herd = 200;
                        g.Rivals.Add(r);
                    }
                }
                for (int i = 0; i < yearLines.Count; i++)
                {
                    string[] ap = yearLines[i].Split('|');
                    if (ap.Length < 8) continue;
                    AnnualReport a = new AnnualReport();
                    a.Year = Int2(ap[0], 0);
                    a.Income = Num2(ap[1], 0); a.Expense = Num2(ap[2], 0);
                    a.Sold = Int2(ap[3], 0); a.Born = Int2(ap[4], 0); a.Died = Int2(ap[5], 0);
                    a.Rank = Int2(ap[6], 3); a.Prize = Num2(ap[7], 0);
                    if (ap.Length >= 13)
                    {
                        a.FeedCost = Num2(ap[8], 0); a.WageCost = Num2(ap[9], 0);
                        a.InterestCost = Num2(ap[10], 0); a.FineCost = Num2(ap[11], 0); a.UpkeepCost = Num2(ap[12], 0);
                    }
                    a.Profit = a.Income - a.Expense;
                    if (a.Year <= 0) continue;
                    if (a.Rank < 0 || a.Rank > 3) a.Rank = 3;
                    g.YearReports.Add(a);
                    if (g.YearReports.Count > 20) g.YearReports.RemoveAt(0);
                }
                // v2.5 关系网 + 剧情链：旧档没有就按默认好感/链进度补
                ParseD(Str(d, "好感", ""), g.NpcFavor, Cfg.NpcStartFavor);
                ParseI(Str(d, "互动天", ""), g.NpcLastInteract, 1);
                ParseI(Str(d, "送礼季", ""), g.NpcLastGiftSeason, -1);
                g.ChainsDone = Int(d, "剧情完成数", 0);
                if (chainLines.Count > 0)
                {
                    for (int i = 0; i < chainLines.Count; i++)
                    {
                        string[] cp = chainLines[i].Split('|');
                        if (cp.Length < 4) continue;
                        for (int j = 0; j < g.Chains.Count; j++)
                        {
                            if (g.Chains[j].Id != cp[0]) continue;
                            g.Chains[j].Act = Int2(cp[1], 0);
                            g.Chains[j].NextDay = Int2(cp[2], 1);
                            g.Chains[j].Done = cp[3] == "1";
                            if (g.Chains[j].Act < 0) g.Chains[j].Act = 0;
                            if (g.Chains[j].Act > Cfg.ChainActs) g.Chains[j].Act = Cfg.ChainActs;
                        }
                    }
                }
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
