using System;
using System.Collections.Generic;

namespace PigTycoon
{
    public class OfflineResult
    {
        public double Minutes;
        public int Days;
        public double MoneyBefore;
        public double MoneyAfter;
        public int Born;
        public int Died;
        public int Sick;
        public double CleanBefore;
        public double CleanAfter;
        public bool Capped;
        public List<string> Notes = new List<string>();
    }

    public class DayReport
    {
        public int Day;
        public double Income;
        public double Expense;
        public int Sold;
        public int Born;
        public int Pigs;
        public double Money;

        public double Net { get { return Income - Expense; } }
    }

    public class GameState
    {
        public double Ticks;
        public double Money;
        public double Feed;
        public double Cleanliness;
        public double Reputation;
        public int PenLevel;
        public int Stage;
        public int AutoFeeder;
        public int AutoClean;
        public int Clinic;
        public int Security;
        // ---- 饲料原料行情：三种主料行情各自游走，配方决定料肉比和长势 ----
        public double CornPrice;
        public double SoyPrice;
        public double BranPrice;
        public double PeanutPrice;
        public double FishPrice;
        public bool UseBran;
        public bool UsePeanut;
        public bool UseFish;
        public double CornW;
        public double SoyW;
        public List<double> CornHistory;
        public List<double> SoyHistory;
        public double FeedPrice;
        public double MeatMul;
        public double PigletMul;
        public string EventName;
        public int EventKind;
        public int EventDaysLeft;

        public int TotalSold;
        public double TotalEarned;
        public double TotalFeedUsed;
        public double TotalBoughtFeed;
        public double BestDayProfit;
        public int TotalBorn;
        public int TotalDied;
        public int TotalSickEver;

        // 没买喂料机时，人手最多照看这么多头（超过就得靠机器，否则吃不上料）
        public const int ManualCareLimit = 10;

        public double MarketPrice;
        public List<double> MarketHistory;
        // 临时事件对饲料价的倍率，恢复后回到 1.0；FeedPrice 本身是按行情走的长趋势
        public double FeedMul;
        // 猪周期相位（0 = 谷底，0.5 = 峰顶）与持续几天的疫情
        public double CyclePhase;
        public int OutbreakDaysLeft;
        public List<DayReport> Reports;
        public List<string> AchDone;
        public List<string> AchNew;

        public int NextId;
        public List<Pig> Pigs;
        public List<string> Logs;
        public Random Rnd;

        private double dayIncome;
        private double dayExpense;
        private int daySold;
        private int dayBorn;

        private double dayProfit { get { return dayIncome - dayExpense; } }

        public GameState()
        {
            Rnd = new Random();
            Pigs = new List<Pig>();
            Logs = new List<string>();
            NextId = 1;
            Money = Cfg.StartMoney;
            Feed = Cfg.StartFeed;
            Cleanliness = 100;
            Reputation = 0;
            Stage = 0;
            FeedPrice = Cfg.BaseFeedPrice;
            FeedMul = 1.0;
            CornPrice = Cfg.GetIng("corn").Base;
            SoyPrice = Cfg.GetIng("soy").Base;
            BranPrice = Cfg.GetIng("bran").Base;
            PeanutPrice = Cfg.GetIng("peanut").Base;
            FishPrice = Cfg.GetIng("fish").Base;
            UseBran = false;
            UsePeanut = false;
            UseFish = false;
            CornW = Cfg.BaseCornW;
            SoyW = Cfg.BaseSoyW;
            CornHistory = new List<double>();
            SoyHistory = new List<double>();
            MeatMul = 1.0;
            PigletMul = 1.0;
            EventName = "";
            EventKind = 0;
            EventDaysLeft = 0;
            MarketPrice = 1.0;
            MarketHistory = new List<double>();
            CyclePhase = 0.30;
            OutbreakDaysLeft = 0;
            Reports = new List<DayReport>();
            AchDone = new List<string>();
            AchNew = new List<string>();
        }

        public int Capacity { get { return Cfg.PenCapacity[PenLevel]; } }

        // ---- 农场阶段 ----
        public string StageName { get { return Cfg.StageName[Stage]; } }
        public string StageDesc { get { return Cfg.StageDesc[Stage]; } }
        public int StageMaxPen { get { return Cfg.StageMaxPen[Stage]; } }
        public bool StageMaxed { get { return Stage >= Cfg.StageName.Length - 1; } }
        public bool PenCapped { get { return PenLevel >= StageMaxPen; } }
        public double StageSellMul { get { return Cfg.StageSellMul[Stage]; } }
        public double StageRepMul { get { return Cfg.StageRepMul[Stage]; } }
        public double StageUpkeepMul { get { return Cfg.StageUpkeepMul[Stage]; } }

        public bool StageReady
        {
            get
            {
                if (StageMaxed) return false;
                return Reputation >= Cfg.StageNeedRep[Stage]
                    && Pigs.Count >= Cfg.StageNeedPigs[Stage]
                    && Money >= Cfg.StageNeedMoney[Stage];
            }
        }

        // 下一阶还差什么，一行字，够窄了还能塞进左栏
        public string StageHint()
        {
            if (StageMaxed) return "已是最高阶段，专心把生意做大";
            string s = "升「" + Cfg.StageName[Stage + 1] + "」  ";
            s += "声誉 " + Reputation.ToString("0") + "/" + Cfg.StageNeedRep[Stage];
            s += " · 存栏 " + Pigs.Count + "/" + Cfg.StageNeedPigs[Stage] + "\r\n";
            s += "现金 " + Cfg.Money(Money) + " / " + Cfg.Money(Cfg.StageNeedMoney[Stage]);
            return s;
        }

        public string UpgradeStage()
        {
            if (StageMaxed) return "已经是规模化猪场，走到了这条路的尽头";
            if (Reputation < Cfg.StageNeedRep[Stage]) return "声誉还不够，至少要 " + Cfg.StageNeedRep[Stage] + " 点";
            if (Pigs.Count < Cfg.StageNeedPigs[Stage]) return "存栏不够，至少要养 " + Cfg.StageNeedPigs[Stage] + " 头";
            if (Money < Cfg.StageNeedMoney[Stage]) return "现金不够，至少要 " + Cfg.Money(Cfg.StageNeedMoney[Stage]);
            Stage++;
            AddLog("【荣誉】猪场升级为「" + StageName + "」，现在最多能扩到 " + Cfg.PenCapacity[StageMaxPen] + " 头猪圈");
            CheckAchievements();
            return null;
        }

        public double Day { get { return Ticks / Cfg.MinutesPerDay; } }
        public int DayNumber { get { return (int)(Ticks / Cfg.MinutesPerDay) + 1; } }

        public void AddLog(string text)
        {
            Logs.Add("[" + Cfg.DayTime(Ticks) + "] " + text);
            if (Logs.Count > 400) Logs.RemoveAt(0);
        }

        public double TodayIncome { get { return dayIncome; } }
        public double TodayExpense { get { return dayExpense; } }
        public int TodaySold { get { return daySold; } }
        public int TodayBorn { get { return dayBorn; } }

        // ---- 现金进出：所有收支都走这里，日报才有账可算 ----
        public void Earn(double v)
        {
            if (v <= 0) return;
            Money += v;
            dayIncome += v;
        }

        public void Pay(double v)
        {
            if (v <= 0) return;
            Money -= v;
            dayExpense += v;
            if (Money < 0) Money = 0;
        }

        public bool HasMatureBoar()
        {
            for (int i = 0; i < Pigs.Count; i++)
            {
                if (Pigs[i].IsBoarReady) return true;
            }
            return false;
        }

        public int SickCount()
        {
            int n = 0;
            for (int i = 0; i < Pigs.Count; i++) if (Pigs[i].Sick) n++;
            return n;
        }

        public int MatureCount()
        {
            int n = 0;
            for (int i = 0; i < Pigs.Count; i++) if (Pigs[i].IsMature) n++;
            return n;
        }

        public string PigletCost(string breed)
        {
            BreedInfo b = Cfg.GetBreed(breed);
            return Cfg.Money(Math.Round(b.PigletPrice * PigletMul));
        }

        public string BuyPig(string breed)
        {
            BreedInfo b = Cfg.GetBreed(breed);
            if (Reputation < b.UnlockRep)
                return "声誉不足：养「" + b.Name + "」需要 " + b.UnlockRep + " 点声誉（当前 " + Reputation.ToString("N0") + "）";
            if (Pigs.Count >= Capacity)
                return "猪圈已满（" + Pigs.Count + "/" + Capacity + "），先扩建猪圈吧";
            int price = (int)Math.Round(b.PigletPrice * PigletMul);
            if (Money < price)
                return "金币不足，还差 " + Cfg.Money(price - Money);

            Pay(price);
            Pig p = Pig.Create(NextId, breed, Rnd, false);
            NextId++;
            Pigs.Add(p);
            AddLog("买入仔猪「" + p.Name + "」（" + breed + "，" + p.Weight.ToString("0.0") + "kg），花费 " + Cfg.Money(price));
            CheckAchievements();
            return null;
        }

        public string FeedAll()
        {
            if (Pigs.Count == 0) return "猪圈里一头猪都没有";
            double need = 0;
            for (int i = 0; i < Pigs.Count; i++)
            {
                double gap = 100.0 - Pigs[i].Hunger;
                if (gap > 0) need += gap * 0.025;
            }
            if (need < 0.05) return "猪都吃得饱饱的，暂时不用喂";
            if (Feed < need)
                return "饲料不足：需要 " + need.ToString("0.0") + " 公斤，库存只有 " + Feed.ToString("0.0") + " 公斤";

            Feed -= need;
            TotalFeedUsed += need;
            for (int i = 0; i < Pigs.Count; i++)
            {
                Pigs[i].Hunger = 100;
            }
            AddLog("投喂饲料 " + need.ToString("0.0") + " 公斤，全栏吃饱");
            return null;
        }

        public double CleanCost()
        {
            return 20 + 8 * Pigs.Count;
        }

        public string CleanPen()
        {
            if (Cleanliness >= 99.5) return "猪圈已经很干净了";
            double cost = CleanCost();
            if (Money < cost) return "请清洁工要 " + Cfg.Money(cost) + "，金币不够";
            Pay(cost);
            Cleanliness = 100;
            AddLog("花 " + Cfg.Money(cost) + " 请人冲洗猪圈，焕然一新");
            CheckAchievements();
            return null;
        }

        public const double VaxCost = 25.0;
        public const double VaxDays = 30.0;

        public string Vaccinate()
        {
            if (Pigs.Count == 0) return "栏里还没有猪";
            double cost = VaxCost * Pigs.Count;
            if (Money < cost) return "请疫苗需要 " + Cfg.Money(cost) + "，钱不够";
            Pay(cost);
            for (int i = 0; i < Pigs.Count; i++) Pigs[i].VaxDaysLeft = VaxDays;
            AddLog("全场打了疫苗，" + Pigs.Count + " 头猪 30 天内不易被疫情放倒");
            return null;
        }

        public double HealCostPerPig()
        {
            double c = 220 - Clinic * 24;
            if (c < 70) c = 70;
            return c;
        }

        public string HealSick()
        {
            int n = SickCount();
            if (n == 0) return "没有生病的猪";
            double cost = n * HealCostPerPig();
            if (Money < cost) return "请兽医要 " + Cfg.Money(cost) + "，金币不够";
            Pay(cost);
            for (int i = 0; i < Pigs.Count; i++)
            {
                Pig p = Pigs[i];
                if (p.Sick)
                {
                    p.Sick = false;
                    p.Health += 45;
                    if (p.Health > 100) p.Health = 100;
                }
            }
            AddLog("兽医上门，治好 " + n + " 头病猪，花费 " + Cfg.Money(cost));
            return null;
        }

        public double SellValue(Pig p)
        {
            return p.MarketValue(Reputation, MeatMul * MarketPrice) * StageSellMul * OverweightMul(p.Weight, p.Info.TargetWeight);
        }

        // 超过 130 公斤还在压栏，猪长得慢、屠宰场还不爱收，卖价打折
        public static double OverweightMul(double weight, double target)
        {
            double limit = 130.0 > target ? 130.0 : target;
            if (weight <= limit) return 1.0;
            double over = weight - limit;
            double mul = 1.0 - over * 0.012;
            return mul < 0.78 ? 0.78 : mul;
        }

        public double SellPig(Pig p)
        {
            double v = SellValue(p);
            Earn(v);
            TotalSold++;
            TotalEarned += v;
            daySold++;
            Reputation += 0.6 * StageRepMul;
            Pigs.Remove(p);
            AddLog("出栏「" + p.Name + "」" + p.Weight.ToString("0.0") + "kg，卖得 " + Cfg.Money(v));
            CheckAchievements();
            return v;
        }

        public int SellAllMature(out double total)
        {
            total = 0;
            int n = 0;
            List<Pig> list = new List<Pig>();
            for (int i = 0; i < Pigs.Count; i++) if (Pigs[i].IsMature) list.Add(Pigs[i]);
            for (int i = 0; i < list.Count; i++)
            {
                total += SellValue(list[i]);
                n++;
            }
            if (n > 0)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    Earn(SellValue(list[i]));
                    TotalSold++;
                    TotalEarned += SellValue(list[i]);
                    Pigs.Remove(list[i]);
                }
                daySold += n;
                Reputation += 0.6 * StageRepMul * n;
                AddLog("批量出栏 " + n + " 头，合计收入 " + Cfg.Money(total));
                CheckAchievements();
            }
            return n;
        }

        // 买料时按「行情价 × 事件倍率」结账
        public double FeedBuyPrice
        {
            get { return FeedPrice * FeedMul; }
        }

        // ---- 饲料原料：价格、解锁、配方 ----
        public double IngPrice(string id)
        {
            if (id == "corn") return CornPrice;
            if (id == "soy") return SoyPrice;
            if (id == "bran") return BranPrice;
            if (id == "peanut") return PeanutPrice;
            if (id == "fish") return FishPrice;
            return 0;
        }

        private void SetIngPrice(string id, double v)
        {
            if (id == "corn") CornPrice = v;
            else if (id == "soy") SoyPrice = v;
            else if (id == "bran") BranPrice = v;
            else if (id == "peanut") PeanutPrice = v;
            else if (id == "fish") FishPrice = v;
        }

        public bool IngUsed(Ingredient ing)
        {
            if (!ing.Energy && ing.Id == "soy") return SoyW > 0.005;
            if (ing.Id == "bran") return UseBran;
            if (ing.Id == "peanut") return UsePeanut;
            if (ing.Id == "fish") return UseFish;
            return ing.Id == "corn";
        }

        // 没配进配方也要打开行情面板查看：看得到价差，才知道该不该调配方
        public bool IngVisible(Ingredient ing)
        {
            if (ing.RepNeed > 0 && Reputation < ing.RepNeed) return false;
            if (ing.UnlockFeedUsed > 0 && TotalFeedUsed < ing.UnlockFeedUsed) return false;
            if (ing.UnlockSick > 0 && TotalSickEver < ing.UnlockSick) return false;
            return true;
        }

        // 还得让纯玉米 + 豆粕的底配方永远是合法配方
        public bool CanUseExtra(int kind)
        {
            int n = 0;
            if (UseBran) n++;
            if (UsePeanut) n++;
            if (UseFish) n++;
            if (kind == 0 ? UseBran : (kind == 1 ? UsePeanut : UseFish)) return true;
            return n < Cfg.MaxExtraKinds;
        }

        // 辅料顶掉一部分玉米或豆粕，总权重仍是 1.0
        public void SetRecipe(bool bran, bool peanut, bool fish)
        {
            if ((bran ? 1 : 0) + (peanut ? 1 : 0) + (fish ? 1 : 0) > Cfg.MaxExtraKinds) return;
            UseBran = bran; UsePeanut = peanut; UseFish = fish;
            // 撤掉一种辅料可能露出第三种：按固定顺序把超出的那种撤掉，避免配方里偷偷多出料
            int extra = (UseBran ? 1 : 0) + (UsePeanut ? 1 : 0) + (UseFish ? 1 : 0);
            if (extra > Cfg.MaxExtraKinds) UseFish = false;
            extra = (UseBran ? 1 : 0) + (UsePeanut ? 1 : 0) + (UseFish ? 1 : 0);
            if (extra > Cfg.MaxExtraKinds) UsePeanut = false;
            double rest = Cfg.BaseCornW + Cfg.BaseSoyW - BranW - PeanutW - FishW;
            if (UseFish) { SoyW = rest * 0.30; CornW = rest - SoyW; }
            else if (UsePeanut) { SoyW = rest * 0.33; CornW = rest - SoyW; }
            else if (UseBran) { SoyW = rest * 0.35; CornW = rest - SoyW; }
            else { CornW = Cfg.BaseCornW; SoyW = Cfg.BaseSoyW; }
        }

        public double BranW { get { return UseBran ? 0.18 : 0.0; } }
        public double PeanutW { get { return UsePeanut ? 0.14 : 0.0; } }
        public double FishW { get { return UseFish ? 0.07 : 0.0; } }
        public double PreMixW { get { return 0.20; } }

        // 配方的料肉比乘数（对基准配方 1.00 的偏离）
        public double RecipeFcr
        {
            get
            {
                double f = 1.0;
                if (UseBran) f += Cfg.GetIng("bran").Fcr - 1.0;
                if (UsePeanut) f += Cfg.GetIng("peanut").Fcr - 1.0;
                if (UseFish) f += Cfg.GetIng("fish").Fcr - 1.0;
                return f;
            }
        }

        // 配方对日增重的乘数
        public double RecipeGrowth
        {
            get
            {
                double f = 1.0;
                if (UseBran) f += Cfg.GetIng("bran").Growth - 1.0;
                if (UsePeanut) f += Cfg.GetIng("peanut").Growth - 1.0;
                if (UseFish) f += Cfg.GetIng("fish").Growth - 1.0;
                return f;
            }
        }

        // 自己配料每公斤需要多少钱：按权重把原料价加进来
        public double MixCost
        {
            get
            {
                double c = CornW * CornPrice + SoyW * SoyPrice + PreMixW * Cfg.PreMixCost;
                if (UseBran) c += BranW * BranPrice;
                if (UsePeanut) c += PeanutW * PeanutPrice;
                if (UseFish) c += FishW * FishPrice;
                return c;
            }
        }

        public string RecipeName
        {
            get
            {
                string s = "玉米 " + (CornW * 100).ToString("0") + "% + 豆粕 " + (SoyW * 100).ToString("0") + "%";
                if (UseBran) s += " + 麦麸 " + (BranW * 100).ToString("0") + "%";
                if (UsePeanut) s += " + 花生粕 " + (PeanutW * 100).ToString("0") + "%";
                if (UseFish) s += " + 鱼粉 " + (FishW * 100).ToString("0") + "%";
                return s;
            }
        }

        // 卡片上用的一行缩写：玉60 豆20 麸18
        public string RecipeShort
        {
            get
            {
                string s = "玉" + (CornW * 100).ToString("0") + " 豆" + (SoyW * 100).ToString("0");
                if (UseBran) s += " 麸" + (BranW * 100).ToString("0");
                if (UsePeanut) s += " 花" + (PeanutW * 100).ToString("0");
                if (UseFish) s += " 鱼" + (FishW * 100).ToString("0");
                return s;
            }
        }

        public string BuyFeed(double kg)
        {
            double cost = kg * FeedBuyPrice;
            if (Money < cost) return "金币不足，买 " + kg.ToString("0") + " 公斤饲料需要 " + Cfg.Money(cost);
            if (Feed + kg > 9999) return "料仓放不下了";
            Pay(cost);
            Feed += kg;
            TotalBoughtFeed += kg;
            AddLog("购入饲料 " + kg.ToString("0") + " 公斤（单价 " + FeedBuyPrice.ToString("0.00") + "），花费 " + Cfg.Money(cost));
            return null;
        }

        public string ExpandPen()
        {
            if (PenLevel >= Cfg.PenCapacity.Length - 1) return "猪圈已经扩建到顶了";
            if (PenCapped)
            {
                if (StageMaxed) return "猪圈已经扩建到顶了";
                return "「" + StageName + "」最多只能扩到 " + Capacity + " 头，先把猪场升到「" + Cfg.StageName[Stage + 1] + "」";
            }
            int price = Cfg.PenPrice[PenLevel];
            if (Money < price) return "扩建需要 " + Cfg.Money(price) + "，金币不足";
            Pay(price);
            PenLevel++;
            AddLog("猪圈扩建完成，现在能养 " + Capacity + " 头猪");
            return null;
        }

        public int[] PriceTable(int kind)
        {
            if (kind == 0) return Cfg.FeederPrice;
            if (kind == 1) return Cfg.CleanerPrice;
            if (kind == 2) return Cfg.ClinicPrice;
            return Cfg.SecurityPrice;
        }

        public int GetLevel(int kind)
        {
            if (kind == 0) return AutoFeeder;
            if (kind == 1) return AutoClean;
            if (kind == 2) return Clinic;
            return Security;
        }

        public string UpgradeFacility(int kind)
        {
            int[] prices = PriceTable(kind);
            int lv = GetLevel(kind);
            if (lv >= prices.Length) return "该设施已经满级";
            int price = prices[lv];
            if (Money < price) return "升级需要 " + Cfg.Money(price) + "，金币不足";
            Pay(price);
            if (kind == 0) AutoFeeder++;
            else if (kind == 1) AutoClean++;
            else if (kind == 2) Clinic++;
            else Security++;
            string nm = FacilityName(kind);
            AddLog(nm + " 升到 Lv." + GetLevel(kind) + "（花费 " + Cfg.Money(price) + "）");
            return null;
        }

        public static string FacilityName(int kind)
        {
            if (kind == 0) return "自动喂料机";
            if (kind == 1) return "自动清粪机";
            if (kind == 2) return "兽医站";
            return "防盗监控";
        }

        public void Advance(double minutes, bool offline)
        {
            double left = minutes;
            double step = offline ? 10.0 : 2.0;
            int guard = 0;
            while (left > 0.0001 && guard < 400000)
            {
                double d = Math.Min(step, left);
                Step(d, offline);
                left -= d;
                guard++;
            }
        }

        private void Step(double dt, bool offline)
        {
            int dayBefore = (int)(Ticks / Cfg.MinutesPerDay);
            Ticks += dt;
            int dayAfter = (int)(Ticks / Cfg.MinutesPerDay);

            List<Pig> deaths = null;
            List<Pig> births = null;

            for (int i = 0; i < Pigs.Count; i++)
            {
                Pig p = Pigs[i];
                BreedInfo b = p.Info;

                p.Hunger -= 0.028 * dt;
                if (p.Hunger < 0) p.Hunger = 0;

                // 自动喂料机按等级维持饥饿度；没有机器时靠人手，只在栏里人盯得住的数量内自动喂。
                // 离线期间按有料即喂处理：挂机游戏不该因为玩家关掉窗口而饿死猪。
                int feederLv = AutoFeeder;
                bool manual = false;
                if (offline) feederLv = Math.Max(AutoFeeder, 1);
                else if (feederLv == 0 && Pigs.Count <= ManualCareLimit) { feederLv = 1; manual = true; }
                // 买的自动喂料机只喂到设定档位；没机器时人手只管「别饿坏」，不追求喂饱
                if (feederLv > 0 && p.Hunger < (manual ? 45.0 : 96.0))
                {
                    double target = 55.0 + feederLv * 8.0;
                    if (target > 96) target = 96;
                    if (p.Hunger < target)
                    {
                        double need = (target - p.Hunger) * 0.25;
                        // 料肉比：越往育肥后期，长同样的肉越费料；配方越差越费料
                        double ratio = b.GrowthPerDay / 7.0;
                        if (ratio < 0.6) ratio = 0.6;
                        if (ratio > 1.4) ratio = 1.4;
                        need *= Cfg.FeedPerGain(ratio) * RecipeFcr * (manual ? 0.34 : 0.34 / ManualCareLimit);
                        if (Feed >= need)
                        {
                            Feed -= need;
                            TotalFeedUsed += need;
                            p.Hunger = target;
                        }
                    }
                }

                double f = 1.0;
                if (p.Hunger < 15) f *= 0.25;
                else if (p.Hunger < 45) f *= 0.7;
                if (p.Sick) f *= 0.08;
                if (Cleanliness < 50) f *= 0.85;
                if (p.Health < 50) f *= 0.7;
                if (p.PregnantDaysLeft > 0) f *= 1.1;

                // 猪越大越占地方，猪圈越挤长得越慢、越容易生病
                double dens = DensityMul();
                f *= dens;
                // 配方里的鱼粉、花生粕能实实在在换来长势
                double phaseMul = Cfg.GrowthMul(p.Weight / b.TargetWeight) * RecipeGrowth;
                if (p.Weight > b.TargetWeight * 1.15) phaseMul = 0;
                p.Weight += b.GrowthPerDay / Cfg.MinutesPerDay * dt * f * phaseMul;
                double cap = b.TargetWeight * 1.15;
                if (p.Weight > cap) p.Weight = cap;
                p.AgeDays += dt / Cfg.MinutesPerDay;
                if (p.VaxDaysLeft > 0) p.VaxDaysLeft -= dt / Cfg.MinutesPerDay;

                if (p.Sick && p.Health < 45)
                {
                    // 病得久了才真的掉膘：一头猪染病几天，之前喂的料就白喂了一大截
                    p.Weight -= b.GrowthPerDay / Cfg.MinutesPerDay * dt * 0.30;
                    double floor = b.TargetWeight * 0.16;
                    if (p.Weight < floor) p.Weight = floor;
                }
                if (p.Sick)
                {
                    // 兽医站等级越高，病猪退烧越快；不加它，一场病能把整栏拖死
                    double nurse = Clinic * 0.00100;
                    p.Health += (nurse - 0.0018) * dt;
                }
                else if (p.Hunger < 15 || Cleanliness < 20)
                {
                    p.Health -= 0.0022 * dt;
                }
                else
                {
                    p.Health += 0.006 * dt;
                }
                if (p.Health > 100) p.Health = 100;

                if (p.Health <= 0)
                {
                    if (offline)
                    {
                        // 离线不判死：留一口气并转为生病，玩家回来还能救
                        p.Health = 4;
                        if (!p.Sick)
                        {
                            p.Sick = true;
                            TotalSickEver++;
                            AddLog("「" + p.Name + "」在你离开时病倒了，回来请尽快请兽医");
                        }
                        continue;
                    }
                    if (deaths == null) deaths = new List<Pig>();
                    deaths.Add(p);
                    continue;
                }

                if (!p.Sick)
                {
                    // 每天发病概率：脏圈会成倍放大，兽医站和疫苗往下压
                    double pDay = 0.015 + (100.0 - Cleanliness) / 100.0 * 0.300;
                    if (p.Hunger < 30) pDay += 0.012;
                    pDay -= Clinic * 0.004;
                    if (p.VaxDaysLeft > 0) pDay *= 0.35;
                    if (pDay < 0.002) pDay = 0.002;
                    // 概率按天给，步长只有几分钟，这里按 dt 折算成这一步的概率
                    double pStep = pDay * (dt / Cfg.MinutesPerDay);
                    if (Rnd.NextDouble() < pStep)
                    {
                        p.Sick = true;
                        TotalSickEver++;
                        AddLog("「" + p.Name + "」出现了病症，需要请兽医");
                    }
                }

                if (p.PregnantDaysLeft > 0)
                {
                    p.PregnantDaysLeft -= dt / Cfg.MinutesPerDay;
                    if (p.PregnantDaysLeft <= 0)
                    {
                        p.PregnantDaysLeft = 0;
                        int n = 2 + Rnd.Next(3);
                        if (births == null) births = new List<Pig>();
                        for (int k = 0; k < n; k++)
                        {
                            if (Pigs.Count + births.Count >= Capacity) break;
                            Pig baby = Pig.Create(NextId, RagBabyBreed(p.Breed), Rnd, true);
                            NextId++;
                            births.Add(baby);
                            TotalBorn++;
                        }
                    }
                }
            }

            if (deaths != null)
            {
                for (int i = 0; i < deaths.Count; i++)
                {
                    Pigs.Remove(deaths[i]);
                    TotalDied++;
                    AddLog("「" + deaths[i].Name + "」没能挺过来，损失一头 " + deaths[i].Breed);
                }
            }

            if (births != null)
            {
                for (int i = 0; i < births.Count; i++) Pigs.Add(births[i]);
                dayBorn += births.Count;
                AddLog("母猪产仔，新增 " + births.Count + " 头小猪崽");
                CheckAchievements();
            }

            // 清粪机没升级时，人手每天能维持基本卫生；升级后才是净收益
            // 人手每天能维持一段基本卫生，超过自动照看上限就得靠清粪机
            double cleanDrop = (1.8 + 1.1 * Pigs.Count) / Cfg.MinutesPerDay * dt;
            Cleanliness -= cleanDrop;
            // 人手能维持的基础卫生比自流的脏得快，机器才是净收益
            if (Pigs.Count <= ManualCareLimit) Cleanliness += 1.4 / Cfg.MinutesPerDay * dt;
            Cleanliness += AutoClean * 4.0 / Cfg.MinutesPerDay * dt;
            if (Cleanliness > 100) Cleanliness = 100;
            if (Cleanliness < 0) Cleanliness = 0;

            if (dayAfter != dayBefore)
            {
                NewDay();
            }
        }

        // ---- 配种：玩家手动指定公猪与母猪，成功率和成本都是确定性的 ----
        public List<Pig> Boars()
        {
            List<Pig> list = new List<Pig>();
            for (int i = 0; i < Pigs.Count; i++) if (Pigs[i].IsBoarReady) list.Add(Pigs[i]);
            return list;
        }

        public List<Pig> Sows()
        {
            List<Pig> list = new List<Pig>();
            for (int i = 0; i < Pigs.Count; i++)
            {
                Pig p = Pigs[i];
                if (!p.Male && !p.Sick && p.PregnantDaysLeft <= 0 && p.AgeDays > 5) list.Add(p);
            }
            return list;
        }

        public double BreedCostNow { get { return Cfg.BreedCost; } }

        public string Mate(Pig boar, Pig sow)
        {
            if (boar == null || sow == null) return "先选一头公猪和一头母猪";
            if (Pigs.IndexOf(boar) < 0 || Pigs.IndexOf(sow) < 0) return "这两头猪已经不在栏里了";
            if (!boar.IsBoarReady) return "「" + boar.Name + "」还不能配种（公猪需满 4 日龄、健康 50 以上且没生病）";
            if (sow.Male) return "母猪那边选成公猪了";
            if (sow.Sick) return "「" + sow.Name + "」正在生病，先请兽医";
            if (sow.PregnantDaysLeft > 0) return "「" + sow.Name + "」已经在怀孕了";
            if (sow.AgeDays <= 5) return "「" + sow.Name + "」还太小，满 5 日龄再配";
            double cost = BreedCostNow;
            if (Money < cost) return "配种需要 " + Cfg.Money(cost) + "，金币不足";

            Pay(cost);
            sow.PregnantDaysLeft = 6.0;
            AddLog("【配种】「" + boar.Name + "」×「" + sow.Name + "」，6 天后产仔（花费 " + Cfg.Money(cost) + "）");
            Unlock("breed1");
            CheckAchievements();
            return null;
        }

        // ---- 成就 ----
        public bool HasAch(string id) { return AchDone.IndexOf(id) >= 0; }

        public int AchCount { get { return AchDone.Count; } }

        public void CheckAchievements()
        {
            if (Pigs.Count >= 1) Unlock("first_pig");
            if (TotalSold >= 1) Unlock("sold1");
            if (TotalSold >= 10) Unlock("sold10");
            if (TotalSold >= 50) Unlock("sold50");
            if (Money >= 10000) Unlock("rich1");
            if (Money >= 100000) Unlock("rich2");
            if (Stage >= 1) Unlock("stage1");
            if (Stage >= 2) Unlock("stage2");
            if (Pigs.Count >= Capacity && Pigs.Count >= 6) Unlock("full");
            if (Reputation >= 30) Unlock("rep30");
            if (Cleanliness >= 95 && Pigs.Count >= 5) Unlock("clean");
            if (TotalBorn >= 5) Unlock("born5");
            if (TotalSold >= 20 && TotalDied == 0) Unlock("steady");
            for (int i = 0; i < Pigs.Count; i++)
            {
                if (Pigs[i].Breed == "藏香猪") { Unlock("rare"); break; }
            }
        }

        private void Unlock(string id)
        {
            if (AchDone.IndexOf(id) >= 0) return;
            AchInfo a = Cfg.GetAch(id);
            if (a == null) return;
            AchDone.Add(id);
            AchNew.Add(id);
            AddLog("【成就】" + a.Name + " —— " + a.Desc);
        }

        private string RagBabyBreed(string motherBreed)
        {
            int roll = Rnd.Next(100);
            if (roll < 70) return motherBreed;
            List<string> pool = new List<string>();
            for (int i = 0; i < Cfg.Breeds.Length; i++)
            {
                if (Reputation >= Cfg.Breeds[i].UnlockRep) pool.Add(Cfg.Breeds[i].Name);
            }
            if (pool.Count == 0) return motherBreed;
            return pool[Rnd.Next(pool.Count)];
        }

        private void NewDay()
        {
            double upkeep = (2.0 + Cfg.UpkeepPerPig * Pigs.Count) * StageUpkeepMul;
            if (upkeep > Money) upkeep = Money;
            Pay(upkeep);

            if (dayProfit > BestDayProfit) BestDayProfit = dayProfit;
            CloseDayReport();

            WalkMarket();
            WalkFeed();

            if (OutbreakDaysLeft > 0)
            {
                OutbreakDaysLeft--;
                SpreadOutbreak();
                if (OutbreakDaysLeft <= 0) AddLog("【疫情】这一轮疫情终于压下去了，猪场恢复正常");
            }

            if (EventDaysLeft > 0)
            {
                EventDaysLeft--;
                if (EventDaysLeft <= 0) EndEvent();
            }
            else
            {
                if (OutbreakDaysLeft <= 0 && Rnd.NextDouble() < 0.6) TriggerEvent();
            }

            if (HasMatureBoar())
            {
                for (int i = 0; i < Pigs.Count; i++)
                {
                    Pig p = Pigs[i];
                    if (!p.Male && p.PregnantDaysLeft <= 0 && !p.Sick && p.AgeDays > 5 && Rnd.NextDouble() < 0.05)
                    {
                        p.PregnantDaysLeft = 6.0;
                        AddLog("「" + p.Name + "」配种成功，6 天后产仔");
                    }
                }
            }

            CheckAchievements();
        }

        // 真实猪价走的是三四年一轮的周期：散户看涨价就补栏，一年后集中出栏把价格砸下去。
        // 这里用一条 160 天的正弦曲线当地基，再叠一点噪声，让峰谷来得有节奏而不是天天乱跳。
        private void WalkMarket()
        {
            CyclePhase += 1.0 / Cfg.CycleDays;
            if (CyclePhase >= 1.0) CyclePhase -= 1.0;

            double mid = (Cfg.MarketMin + Cfg.MarketMax) / 2.0;
            double amp = (Cfg.MarketMax - Cfg.MarketMin) / 2.0;
            double phase = CyclePhase - 0.25;
            if (phase < 0) phase += 1.0;
            double wave = mid + amp * Math.Sin(2.0 * Math.PI * phase);
            double noise = (Rnd.NextDouble() - 0.5) * Cfg.MarketSwing;

            MarketPrice = Clamp(wave + noise, Cfg.MarketMin, Cfg.MarketMax);

            MarketHistory.Add(MarketPrice);
            while (MarketHistory.Count > Cfg.MarketHistoryLen) MarketHistory.RemoveAt(0);
        }

        private static double Clamp(double v, double lo, double hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }

        // 原料各有各的节奏：玉米看收成，豆粕看进口，鱼粉看远洋捕捞，都不跟肉价同步。
        // upsert：同一天被事件（比如「豆粕到港」）拨过的价，游走不能把它抹平。
        private void WalkFeed()
        {
            CyclePhase += 1.0 / Cfg.CycleDays;   // 借用肉价周期的相位当作「一年里的第几天」
            CyclePhase -= Math.Floor(CyclePhase);
            WalkIng("corn");
            WalkIng("soy");
            WalkIng("bran");
            WalkIng("peanut");
            WalkIng("fish");
            FeedPrice = Clamp(CornW * CornPrice + SoyW * SoyPrice + PreMixW * Cfg.PreMixCost
                + BranW * BranPrice + PeanutW * PeanutPrice + FishW * FishPrice, Cfg.FeedMin, Cfg.FeedMax);
            Push(CornHistory, CornPrice);
            Push(SoyHistory, SoyPrice);
        }

        private static void Push(List<double> list, double v)
        {
            list.Add(v);
            while (list.Count > Cfg.IngHistoryLen) list.RemoveAt(0);
        }

        private void WalkIng(string id)
        {
            Ingredient ing = Cfg.GetIng(id);
            double cur = IngPrice(id);
            // 只留极弱的回归：太强的话价格永远贴着基准价，行情就白做了
            double drift = (ing.Base - cur) * 0.012;
            double noise = (Rnd.NextDouble() - 0.5) * Cfg.IngSwing * ing.Max / ing.Base;
            double cycle = 0;
            double days = Cfg.CornCycleDays;
            if (id == "soy") days = Cfg.SoyCycleDays;
            else if (id == "fish") days = Cfg.FishCycleDays;
            else if (id == "bran" || id == "peanut") days = Cfg.CornCycleDays * 1.4;
            // 辅料只占小份额，价格摆幅收敛到主料的一半，免得玫瑰色数字太跳
            // 主料行情摆到区间的 2/3，辅料摆小一点，免得出现「鱼粉比平时贵一倍」这种离谱数字
            double amp = (ing.Max - ing.Min) / 2.0 * (ing.Id == "corn" || ing.Id == "soy" ? 0.66 : 0.34);
            double mid = (ing.Max + ing.Min) / 2.0;
            double shift = 0.0;
            if (id == "soy") shift = 0.35;
            else if (id == "fish") shift = 0.60;
            else if (id == "bran") shift = 0.20;
            else if (id == "peanut") shift = 0.75;
            double ph = CyclePhase + shift;
            ph = ph - Math.Floor(ph);
            cycle = amp * Math.Sin(2.0 * Math.PI * ph) + (mid - ing.Base) * 0.6;
            // 让周期只负责「该往哪走」，价格慢慢跟过去，才有连续的走势
            double target = Clamp(ing.Base + cycle, ing.Min, ing.Max);
            double pull = (target - cur) * (1.0 / days);
            SetIngPrice(id, Clamp(cur + pull + drift + noise, ing.Min, ing.Max));
        }

        // 猪粮比：一斤毛猪能换几斤饲料。行业公认 6:1 是盈亏线
        // 拥挤度惩罚：满栏勉强，超过 80% 开始明显拖慢生长
        public double DensityMul()
        {
            int cap = Cfg.PenCapacity[PenLevel];
            if (cap <= 0) return 1.0;
            double ratio = (double)Pigs.Count / cap;
            if (ratio <= 0.8) return 1.0;
            if (ratio <= 1.0) return 0.9;
            return 0.75;
        }

        public double PigCornRatio()
        {
            return Cfg.PricePerKgBase * MarketPrice / FeedPrice;
        }

        public bool BreakEven
        {
            get { return PigCornRatio() >= Cfg.RatioBreakEven; }
        }

        private void CloseDayReport()
        {
            DayReport r = new DayReport();
            r.Day = DayNumber > 1 ? DayNumber - 1 : 1;
            r.Income = dayIncome;
            r.Expense = dayExpense;
            r.Sold = daySold;
            r.Born = dayBorn;
            r.Pigs = Pigs.Count;
            r.Money = Money;
            Reports.Add(r);
            while (Reports.Count > Cfg.ReportKeepDays) Reports.RemoveAt(0);
            dayIncome = 0;
            dayExpense = 0;
            daySold = 0;
            dayBorn = 0;
        }

        private void EndEvent()
        {
            if (EventKind != 0) AddLog("【结束】" + EventName + " 的影响已经平息");
            MeatMul = 1.0;
            FeedMul = 1.0;
            PigletMul = 1.0;
            EventName = "";
            EventKind = 0;
            EventDaysLeft = 0;
        }

        // 疫情不是一天拍死，而是连着几天在栏里扩散：兽医站和清洁度决定扩散速度
        private void SpreadOutbreak()
        {
            double baseP = 0.12 + (100.0 - Cleanliness) / 100.0 * 0.12;
            double guard = 1.0 - Clinic * 0.15;
            if (guard < 0.35) guard = 0.35;
            double p = baseP * guard;
            int hit = 0;
            for (int i = 0; i < Pigs.Count; i++)
            {
                Pig p2 = Pigs[i];
                if (p2.Sick) continue;
                if (p2.VaxDaysLeft > 0) continue;
                if (Rnd.NextDouble() < p)
                {
                    p2.Sick = true;
                    TotalSickEver++;
                    hit++;
                }
            }
            if (hit > 0) AddLog("【疫情】又有 " + hit + " 头猪被传染，防疫得跟上");
        }

        private void TriggerEvent()
        {
            int roll = Rnd.Next(100);
            if (roll < 10)
            {
                EventKind = 1;
                MeatMul = 1.25 + Rnd.NextDouble() * 0.35;
                EventDaysLeft = 1 + Rnd.Next(3);
                EventName = "猪价大涨 ×" + MeatMul.ToString("0.00");
                AddLog("【行情】城里办喜事，猪肉抢手，收购价大涨！");
            }
            else if (roll < 20)
            {
                EventKind = 2;
                MeatMul = 0.62 + Rnd.NextDouble() * 0.18;
                EventDaysLeft = 1 + Rnd.Next(3);
                EventName = "猪价低迷 ×" + MeatMul.ToString("0.00");
                AddLog("【行情】外地冻肉大量入市，收购价被压低了");
            }
            else if (roll < 28)
            {
                // 原料端的真实冲击：便宜了囤货，贵了只能熬或者换配方
                EventKind = 3;
                double dip = 0.82 + Rnd.NextDouble() * 0.10;
                CornPrice = Clamp(CornPrice * dip, Cfg.GetIng("corn").Min, Cfg.GetIng("corn").Max);
                EventName = "玉米丰收 ×" + dip.ToString("0.00");
                EventDaysLeft = 0;
                AddLog("【市场】新玉米集中上市，收粮价跌了，玉米降到 " + CornPrice.ToString("0.00") + "/kg");
            }
            else if (roll < 36)
            {
                EventKind = 4;
                double spike = 1.22 + Rnd.NextDouble() * 0.16;
                SoyPrice = Clamp(SoyPrice * spike, Cfg.GetIng("soy").Min, Cfg.GetIng("soy").Max);
                EventName = "豆粕涨价 ×" + spike.ToString("0.00");
                EventDaysLeft = 0;
                AddLog("【市场】进口大豆到港价上调，豆粕一天一个价，涨到 " + SoyPrice.ToString("0.00") + "/kg");
            }
            else if (roll < 44)
            {
                EventKind = 5;
                double inc = 600 + Rnd.Next(1600) + Pigs.Count * 80;
                Earn(inc);
                Reputation += 3;
                EventDaysLeft = 0;
                EventName = "";
                AddLog("【喜事】城里观光团来参观生态猪场，门票收入 " + Cfg.Money(inc) + "，声誉 +3");
            }
            else if (roll < 51)
            {
                EventKind = 6;
                PigletMul = 0.5;
                EventDaysLeft = 1 + Rnd.Next(2);
                EventName = "仔猪半价";
                AddLog("【市场】隔壁猪场清栏，仔猪一律半价！");
            }
            else if (roll < 58)
            {
                EventKind = 0;
                int hit = 0;
                for (int i = 0; i < Pigs.Count; i++)
                {
                    if (!Pigs[i].Sick && Rnd.NextDouble() < 0.20)
                    {
                        Pigs[i].Sick = true;
                        hit++;
                        TotalSickEver++;
                    }
                }
                OutbreakDaysLeft = 2 + Rnd.Next(3);
                EventDaysLeft = 0;
                EventName = "";
                AddLog("【疫情】邻村爆出疫情，本场 " + hit + " 头猪出现症状，接下来几天还会扩散！");
            }
            else if (roll < 65)
            {
                Cleanliness -= 30;
                if (Cleanliness < 0) Cleanliness = 0;
                EventDaysLeft = 0;
                EventName = "";
                AddLog("【天气】暴雨冲垮排水沟，猪圈一片泥泞，清洁度大降");
            }
            else if (roll < 69)
            {
                EventDaysLeft = 0;
                EventName = "";
                int guardLv = Security;
                if (guardLv >= 3 || Pigs.Count == 0)
                {
                    AddLog("【治安】半夜有人摸进猪场，被监控拍下后落荒而逃");
                }
                else
                {
                    int idx = Rnd.Next(Pigs.Count);
                    Pig lost = Pigs[idx];
                    Pigs.RemoveAt(idx);
                    AddLog("【治安】偷猪贼翻墙而入，「" + lost.Name + "」被偷走了！");
                }
            }
            else if (roll < 74)
            {
                EventDaysLeft = 0;
                EventName = "";
                if (Reputation >= 25)
                {
                    double bonus = 2000 + Reputation * 60;
                    Earn(bonus);
                    AddLog("【荣誉】评上镇级示范养殖户，奖金 " + Cfg.Money(bonus));
                }
                else
                {
                    AddLog("【评比】镇里来检查，说咱场子还差点意思（声誉需 25）");
                }
            }
        }

        public OfflineResult SimulateOffline(double realSeconds)
        {
            OfflineResult res = new OfflineResult();
            double capSeconds = Cfg.MaxOfflineHours * 3600.0;
            double used = realSeconds;
            if (used > capSeconds)
            {
                used = capSeconds;
                res.Capped = true;
            }
            if (used < 60) return null;

            res.Minutes = used * Cfg.GameMinutesPerRealSecond;
            res.MoneyBefore = Money;
            res.CleanBefore = Cleanliness;
            int bornBefore = TotalBorn;
            int diedBefore = TotalDied;
            int sickBefore = TotalSickEver;
            res.Days = (int)(res.Minutes / Cfg.MinutesPerDay);

            int logMark = Logs.Count;
            Advance(res.Minutes, true);

            res.MoneyAfter = Money;
            res.CleanAfter = Cleanliness;
            res.Born = TotalBorn - bornBefore;
            res.Died = TotalDied - diedBefore;
            res.Sick = TotalSickEver - sickBefore;
            for (int i = logMark; i < Logs.Count; i++) res.Notes.Add(Logs[i]);
            if (res.Notes.Count > 40)
            {
                List<string> keep = new List<string>();
                for (int i = res.Notes.Count - 40; i < res.Notes.Count; i++) keep.Add(res.Notes[i]);
                res.Notes = keep;
            }
            return res;
        }
    }
}
