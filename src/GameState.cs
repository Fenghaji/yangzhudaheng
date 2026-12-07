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

    // 一份生猪期货空单：锁价锁量，到期交猪；保证金穿仓就强平
    public class FuturesContract
    {
        public int Id;
        public double Kg;            // 合约毛猪公斤数
        public double LockedPrice;   // 锁定结算价 ¥/kg
        public int DaysLeft;         // 距交割天数
        public double Margin;        // 已交保证金
        public double OpenPrice;     // 开仓时市价（算浮亏用）
    }

    // 一名雇工：角色决定干什么，技能决定干多好，欠薪三天就走人
    public class Employee
    {
        public int Id;
        public int Role;          // 0 饲养员 / 1 兽医 / 2 场长
        public string Name;
        public int Skill;         // 1 初级 / 2 熟练 / 3 老师傅
        public int UnpaidDays;
        public int DaysWorked;
        public double Wage { get { return Cfg.StaffWage[Role][Skill - 1]; } }
    }

    // 一批在制深加工品：白条进去，腊味出来
    public class ProcessBatch
    {
        public int Id;
        public int Product;     // 0 腊肉 / 1 香肠 / 2 品牌冷鲜肉
        public double KgIn;     // 投入的白条公斤
        public int DaysLeft;
    }

    // 系谱档案：离栏猪的血脉记录，供三代系谱树查询
    public class StudRecord
    {
        public int Id;
        public string Name;
        public string Breed;
        public bool Male;
        public double G, B, M;
        public int SireId, ParentId;
        public int Hybrid;
    }

    // 县里的对手猪场：抽象模拟，不养个体，只跟行情扩栏出栏
    public class Rival
    {
        public string Name;
        public double Herd;
        public int Strategy;   // 0 激进 / 1 稳健 / 2 保守
        public double Rep;
        public double LastScore;
    }

    // 一年的经营总结
    public class AnnualReport
    {
        public int Year;
        public double Income, Expense, Profit;
        public int Sold, Born, Died;
        public int Rank;
        public double Prize;
        public double FeedCost, WageCost, InterestCost, FineCost, UpkeepCost;
    }

    // 剧情链进度：第几幕、下一幕哪天推、是否走完
    public class ChainState
    {
        public string Id;
        public int Act;
        public int NextDay;
        public bool Done;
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

        // ---- 收猪报价与采购单：上门的生意，过期就没了 ----
        public List<Offer> Offers;
        public string PurchaseTypeId;   // 空 = 没有采购单
        public int PurchaseDaysLeft;
        public int PurchaseMaxDays;
        // 暴雪封路：挡住了外面的买家，也挡住了饲料车
        public int StormDaysLeft;
        public int ContractDeals;
        public int ContractBroken;
        public List<string> OfferHistory;

        public double OfferDrift;

        // ---- 防疫：物资库存、场区设施、疫情账本 ----
        public double Disinfect;      // 消毒药 公斤
        public double Vaccine;        // 疫苗 支
        public double Suit;           // 隔离服 套
        public double TestKit;        // 检测试剂 份
        public bool BioIsolate;       // 隔离栏
        public bool BioLockdown;      // 封场围栏与洗消通道
        public int LockdownDaysLeft;  // 封场还能撑几天
        public string DiseaseId;      // 正在爆发的病，空 = 没疫情
        public int DiseaseDaysLeft;
        public int DiseaseTotalDays;
        public double CoverupDaysLeft;  // 私自处理 → 0 = 已了结
        public int ReportedCount;
        public int CulledCount;
        public int CoverupCaught;
        public double TotalCullPay;
        public double TotalFine;

        // ---- 代养订单 / 自营屠宰与冷链 ----
        public int ContractDaysLeft;      // 代养合同还剩几天到期
        public double ContractPaid;       // 代养累计收了多少
        public int ContractFail;          // 中途毁掉的代养合同
        public int ContractDone;          // 到期的代养合同数
        public List<int> ContractPigs;    // 压给合同、不许随便卖的猪
        public int SlaughterLv;           // 屠宰场等级，0 = 没建
        public double ColdKg;             // 冷库里白条的库存公斤数
        public int TotalButcher;          // 累计屠宰头数

        // 事件卡：手上那张还没做决定的卡，和已经翻过的卡（同一张不会连着来）
        public EventCard PendingCard;
        public List<string> CardsDrawn;
        public int CardsSeen;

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
        public List<DayReport> Reports;
        public List<string> AchDone;
        public List<string> AchNew;

        // ---- 选址：这一局站在哪块地上 ----
        public string FarmId = "plain";
        public bool Settled = true;      // 换过场之后要重新「落地」
        public double SettleDays = 0;
        public int FarmMoves;
        public List<string> FarmVisited = new List<string>();

        // ---- 环保：粪污库存、处理设施、抽检倒计时 ----
        public double Manure;
        public int ManureLv;             // 0 = 没建，1..4 对应 Cfg.ManureName
        public int CheckDaysLeft;
        public int StopDaysLeft;         // 停产整顿剩余天数
        public int TotalChecks;
        public int TotalFines;
        public double TotalFinePay;
        public int CleanInspections;

        // ---- v2.0 四季与金融 ----
        public int Hvac;                 // 环控设备等级 0~3（通风+保温）
        public double PenInvested;       // 猪圈累计投入（贷款抵押物之一）
        public double LoanPrincipal;     // 贷款本金
        public int LoanOverdueDays;      // 连续欠息天数
        public bool LoanFrozen;          // 强平后仍欠债：冻结新借款
        public double LoanTotalBorrowed; // 累计借过多少
        public double LoanTotalInterest; // 累计付过多少利息（含滚入本金的）
        public List<FuturesContract> Futures;   // 在手的期货空单
        public int FuturesDone;          // 交割成功的合约数
        public int FuturesBreach;        // 交割违约数
        public int FuturesForced;        // 浮亏穿保证金被强平的合约数
        public double InsTotalPremium;   // 保险累计自缴保费
        public double InsTotalPay;       // 保险累计赔付
        public int InsPayouts;           // 理赔次数
        public int LastSeason;           // 上一次的季节索引，用来打换季日志

        // ---- v2.1 雇工 ----
        public List<Employee> Staff;
        public double TotalWagePay;      // 累计发出去的工资
        public int StaffQuit;            // 离职/欠薪走掉的人数
        public int StaffHired;           // 累计雇过多少人

        // ---- v2.2 深加工与循环收入 ----
        public int ProcessLv;            // 加工车间等级 0~3
        public List<ProcessBatch> Batches;
        public double[] CureStock = new double[3];   // 腊肉/香肠/冷鲜肉 成品库存 kg
        public double FertKg;            // 有机肥库存 kg
        public double TotalProcessEarn;  // 深加工累计收入
        public int ProcessDone;          // 完成批数
        public double TotalFertEarn;     // 有机肥累计收入
        public double BiogasEarn;        // 沼气发电累计收入
        public bool BrandSold;           // 卖过品牌肉（成就用）

        // ---- v2.3 育种深化 ----
        public Dictionary<int, StudRecord> Studbook = new Dictionary<int, StudRecord>();
        public List<int> StudOrder = new List<int>();      // 档案淘汰顺序
        public Dictionary<string, int> LineProgress = new Dictionary<string, int>();
        public List<string> LineDone = new List<string>();
        public double SemenEarn;
        public int SemenCount;

        // ---- v2.4 对手 / 年报 / 肉鸽 ----
        public List<Rival> Rivals = new List<Rival>();
        public List<AnnualReport> YearReports = new List<AnnualReport>();
        public double LifeIncome, LifeExpense;       // 终身收支（年报取差值）
        public double YearStartIncome, YearStartExpense;
        public int YearStartSold, YearStartBorn, YearStartDied;
        public double YearFeedCost, YearWageCost, YearInterestCost, YearFineCost, YearUpkeepCost;
        public int LastYear = 1;
        public int ContestWins;
        public bool ChallengeMode;
        public List<string> Traits = new List<string>();
        public bool ChallengeOver;
        public bool Ironman;   // 铁人：禁手动存档/切槽/.bak，一旦开启不可关

        // ---- v2.5 关系网 + 剧情链 ----
        public double[] NpcFavor = new double[4];
        public int[] NpcLastInteract = new int[4];
        public int[] NpcLastGiftSeason = new int[4];
        public List<ChainState> Chains = new List<ChainState>();
        public int ChainsDone;

        public int NextId;
        public List<Pig> Pigs;
        public List<string> Logs;
        public Random Rnd;

        private double dayIncome;
        private double dayExpense;
        private int daySold;
        private int dayBorn;

        private double dayProfit { get { return dayIncome - dayExpense; } }

        // 自检/E2E 跑的时候关掉系统时间播种：整套测试在同一秒里连开几十个档，
        // 同样的时间种子会让不同用例拿到一模一样的随机流，失败因此「不可复现」
        public static bool DeterministicSeeds = false;
        public static int SeedCounter = 0;

        // 种子统一按时间生成并显式记下来：.NET Framework 的 new Random() 时间种子只有秒级精度，
        // 测试里几十个 new GameState() 落在同一秒就会拿到完全一样的随机流，偶发失败会变得「不可复现」
        private static int NextSeed()
        {
            SeedCounter++;
            if (DeterministicSeeds) return SeedCounter * 104729;
            return unchecked((int)(DateTime.Now.Ticks + SeedCounter * 7919));
        }

        public GameState() : this(-1) { }

        public GameState(int seed)
        {
            Rnd = seed < 0 ? new Random(NextSeed()) : new Random(seed);
            Pigs = new List<Pig>();
            Logs = new List<string>();
            CardsDrawn = new List<string>();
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
            ContractPigs = new List<int>();
            Offers = new List<Offer>();
            PurchaseTypeId = "";
            PurchaseDaysLeft = 0;
            PurchaseMaxDays = 0;
            StormDaysLeft = 0;
            ContractDeals = 0;
            ContractBroken = 0;
            OfferHistory = new List<string>();
            OfferDrift = 1.0;
            Disinfect = 0;
            Vaccine = 0;
            Suit = 0;
            TestKit = 0;
            BioIsolate = false;
            BioLockdown = false;
            LockdownDaysLeft = 0;
            DiseaseId = "";
            DiseaseDaysLeft = 0;
            DiseaseTotalDays = 0;
            CoverupDaysLeft = 0;
            MarketPrice = 1.0;
            MarketHistory = new List<double>();
            CyclePhase = 0.30;
            Reports = new List<DayReport>();
            ManureLv = 0;
            CheckDaysLeft = Cfg.ManureCheckEvery;
            Hvac = 0;
            PenInvested = 0;
            LoanPrincipal = 0;
            LoanOverdueDays = 0;
            LoanFrozen = false;
            Futures = new List<FuturesContract>();
            LastSeason = 0;
            Staff = new List<Employee>();
            Batches = new List<ProcessBatch>();
            for (int i = 0; i < 3; i++)
            {
                Rival rv = new Rival();
                rv.Name = Cfg.RivalName[i];
                rv.Herd = 30;
                rv.Strategy = i;
                rv.Rep = 20;
                Rivals.Add(rv);
            }
            for (int i = 0; i < 4; i++)
            {
                NpcFavor[i] = Cfg.NpcStartFavor;
                NpcLastInteract[i] = 1;
                NpcLastGiftSeason[i] = -1;
            }
            for (int i = 0; i < Cfg.ChainId.Length; i++)
            {
                ChainState cs = new ChainState();
                cs.Id = Cfg.ChainId[i];
                cs.Act = 0;
                cs.NextDay = Cfg.ChainStartDay[i];
                cs.Done = false;
                Chains.Add(cs);
            }
            FarmVisited.Add("plain");
            AchDone = new List<string>();
            AchNew = new List<string>();
        }

        public int Capacity { get { return Cfg.PenCapacity[PenLevel]; } }

        // ---- 选址 ----
        public FarmInfo Farm { get { return Cfg.GetFarm(FarmId); } }
        public double FarmSellMul
        {
            get
            {
                double settle = 1.0 - Cfg.MoveSellPenalty;
                if (Settled) settle = 1.0;
                else
                {
                    double k = SettleDays / Cfg.MoveSettleDays;
                    if (k > 1) k = 1;
                    settle = 1.0 - Cfg.MoveSellPenalty * (1.0 - k);
                }
                return Farm.SellMul * settle;
            }
        }

        // ---- 环保：每头猪每天排的粪，减去设施能处理的量 ----
        public double ManureCap
        {
            get
            {
                if (ManureLv <= 0) return 0;
                if (ManureLv == 1) return Cfg.ManureCapDump;
                if (ManureLv == 2) return Cfg.ManureCapCompost;
                if (ManureLv == 3) return Cfg.ManureCapSeparate;
                return Cfg.ManureCapBiogas;
            }
        }

        // 超标倍数：0 表示还装得下，>0 就是排不掉的量相对处理能力的比例
        public double ManureOver
        {
            get
            {
                double cap = ManureCap;
                if (Pigs.Count <= 0) return 0;
                if (cap <= 0) return 1.0;
                double over = Pigs.Count - cap;
                return over > 0 ? over / cap : 0;
            }
        }

        public bool ManureOverload { get { return ManureOver > 0; } }
        public bool ManureWarning { get { return ManureOver > 0 && CheckDaysLeft <= Cfg.ManureWarnDays; } }
        public bool Stopped { get { return StopDaysLeft > 0; } }

        public string ManureLvName
        {
            get { return ManureLv <= 0 ? "露天堆放（未处理）" : Cfg.ManureName[ManureLv - 1]; }
        }

        public double ManurePriceNow
        {
            get { return ManureLv >= Cfg.ManurePrice.Length ? 0 : Cfg.ManurePrice[ManureLv]; }
        }

        public string UpgradeManure()
        {
            if (ManureLv >= Cfg.ManurePrice.Length) return "粪污处理已经建到顶了";
            int price = Cfg.ManurePrice[ManureLv];
            if (Money < price) return "要 " + Cfg.Money(price) + "，金币不足";
            Pay(price);
            ManureLv++;
            AddLog("【环保】" + ManureLvName + "建好了，现在能处理 " + ManureCap.ToString("0") + " 头猪的粪污");
            CheckAchievements();
            return null;
        }

        // ---- 农场阶段 ----
        public string StageName { get { return Cfg.StageName[Stage]; } }
        public string StageDesc { get { return Cfg.StageDesc[Stage]; } }
        public int StageMaxPen { get { return Cfg.StageMaxPen[Stage]; } }
        public bool StageMaxed { get { return Stage >= Cfg.StageName.Length - 1; } }
        public bool PenCapped { get { return PenLevel >= StageMaxPen; } }
        public double StageSellMul { get { return Cfg.StageSellMul[Stage]; } }
        public double StageRepMul { get { return Cfg.StageRepMul[Stage] * (ManagerSkill > 0 ? Cfg.ManagerRepMul : 1.0) * ChalRepMul * NpcRepMul; } }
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
            LifeIncome += v;
        }

        public void Pay(double v)
        {
            if (v <= 0) return;
            Money -= v;
            dayExpense += v;
            LifeExpense += v;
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

        // 老接口保留：没有库存疫苗时按单价现场采买（疫苗点拿货），有库存就先扣库存
        public string Vaccinate()
        {
            if (Pigs.Count == 0) return "栏里还没有猪";
            if (Vaccine >= Pigs.Count) return VaccinateAll();
            double need = Pigs.Count - Vaccine;
            double cost = need * VaxCost;
            if (Money < cost) return "请疫苗需要 " + Cfg.Money(cost) + "，钱不够";
            Pay(cost);
            for (int i = 0; i < Pigs.Count; i++) Pigs[i].VaxDaysLeft = VaxDays;
            Vaccine = 0;
            AddLog("全场打了疫苗，" + Pigs.Count + " 头猪 " + VaxDays.ToString("0") + " 天内不易被疫情放倒");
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
            double v = p.MarketValue(Reputation, MeatMul * MarketPrice) * StageSellMul * OverweightMul(p.Weight, p.Info.TargetWeight) * FarmSellMul * RivalPriceMul;
            if (HasLine(p.Breed)) v *= Cfg.LineSellMul;
            return v;
        }

        // ---- 门路生意的两条线：替集团代养（稳但薄），或自己屠宰压着等肉价（险但厚） ----
        public bool Contracted { get { return ContractDaysLeft > 0; } }

        public int ContractedCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Pigs.Count; i++) if (Pigs[i].Reserved) n++;
                return n;
            }
        }

        // 代养费按栏里的头数每天结，空栏就一分没有
        public double ContractDaily { get { return Contracted ? Cfg.ContractBase * Pigs.Count : 0; } }

        public double ColdCap { get { return Cfg.ColdCapacity * SlaughterLv; } }

        public double ColdLeft { get { double r = ColdCap - ColdKg; return r > 0 ? r : 0; } }

        // 白条出厂价：在毛猪行情的骨架上再加一道加工利润和一道冷链溢价
        public double ColdPricePerKg
        {
            get
            {
                double meat = Cfg.PricePerKgBase * (1.0 + Reputation * 0.005) * MarketPrice * StageSellMul * 1.35 * RivalPriceMul * NpcColdMul;
                return meat * (1.0 + 0.3 * SlaughterLv / Cfg.ColdPrice.Length) * Cfg.MeatKg;
            }
        }

        public double ColdValue { get { return ColdKg * ColdPricePerKg * 0.9; } }

        public double ColdUpgradePrice
        {
            get { return SlaughterLv >= Cfg.ColdPrice.Length ? 0 : Cfg.ColdPrice[SlaughterLv]; }
        }

        // 冻肉放旧了卖不动，出货价要打折
        public double ColdFreshMul { get { return ColdKg > ColdCap * 0.8 ? 0.92 : 1.0; } }

        public string StartContract()
        {
            if (Contracted) return "已经有一单代养在身了，先把手上的活干完";
            if (Pigs.Count <= 0) return "栏里一头猪都没有，集团不敢把苗猪放给你";
            if (Reputation < Cfg.ContractRepMin) return "声誉还不够，要 " + Cfg.ContractRepMin + " 点，集团才肯把猪托给你养";
            ContractDaysLeft = Cfg.ContractDays;
            ContractPigs.Clear();
            for (int i = 0; i < Pigs.Count; i++)
            {
                Pigs[i].Reserved = true;
                ContractPigs.Add(Pigs[i].Id);
            }
            AddLog("【生意】接下集团代养订单：栏里 " + ContractPigs.Count + " 头，每头每天 " + Cfg.Money2(Cfg.ContractBase)
                + "，共 " + Cfg.ContractDays + " 天");
            CheckAchievements();
            return null;
        }

        // 毁约：猪还回来，声誉掉一截，钱一分不给
        public void BreakContract()
        {
            if (!Contracted) return;
            FreeContractPigs(false);
            ContractDaysLeft = 0;
            ContractFail++;
            Reputation -= 6;
            if (Reputation < 0) Reputation = 0;
            AddLog("【生意】代养合同毁约了，声誉 -6");
        }

        private void FreeContractPigs(bool butcher)
        {
            for (int i = Pigs.Count - 1; i >= 0; i--)
            {
                Pig p = Pigs[i];
                if (!p.Reserved) continue;
                p.Reserved = false;
                // 合同猪长到均重，集团直接拉走，不经过玩家的收猪渠道
                if (butcher && p.IsMature) { ArchivePig(p); Pigs.Remove(p); }
            }
            ContractPigs.Clear();
        }

        public int ButcherReadyCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Pigs.Count; i++) if (Pigs[i].IsMature) n++;
                return n;
            }
        }

        // 自己杀，赚的是加工那道钱；但白条进冷库，卖不卖得掉看行情
        public string Butcher(int n)
        {
            if (SlaughterLv <= 0) return "还没建屠宰场，先去「生意」里投一处";
            if (n <= 0) return "至少杀一头";
            List<Pig> list = new List<Pig>();
            for (int i = 0; i < Pigs.Count && list.Count < n; i++)
            {
                Pig p = Pigs[i];
                if (!p.IsMature || p.Reserved) continue;
                list.Add(p);
            }
            if (list.Count < n) return "达标能杀的只有 " + list.Count + " 头";
            double meat = 0;
            int k = 0;
            while (k < list.Count && meat + list[k].Weight * Cfg.MeatKg <= ColdLeft)
            {
                meat += list[k].Weight * Cfg.MeatKg;
                k++;
            }
            if (k <= 0) return "冷库装不下，还能进 " + ColdLeft.ToString("0") + " 公斤白条";
            if (k < list.Count) list.RemoveRange(k, list.Count - k);
            for (int i = 0; i < list.Count; i++)
            {
                ArchivePig(list[i]);
                Pigs.Remove(list[i]);
                ColdKg += list[i].Weight * Cfg.MeatKg;
                TotalButcher++;
                daySold++;
            }
            Reputation -= 0.3 * list.Count;
            if (Reputation < 0) Reputation = 0;
            NpcGain(1, Cfg.NpcDealGain);
            AddLog("【屠宰】宰了 " + list.Count + " 头，入库白条 " + meat.ToString("0") + " 公斤，等肉价出货");
            CheckAchievements();
            return null;
        }

        public string SellCold(double kg)
        {
            if (ColdKg <= 0) return "冷库是空的，先杀几头放进去";
            if (kg <= 0) return "至少卖 1 公斤";
            if (kg > ColdKg) kg = ColdKg;
            double v = kg * ColdPricePerKg * 0.9 * ColdFreshMul;
            ColdKg -= kg;
            if (ColdKg < 0.001) ColdKg = 0;
            Earn(v);
            TotalEarned += v;
            AddLog("【冷链】出货白条 " + kg.ToString("0") + " 公斤，收入 " + Cfg.Money(v));
            CheckAchievements();
            return null;
        }

        public string UpgradeCold()
        {
            if (SlaughterLv >= Cfg.ColdPrice.Length) return "屠宰场已经建到最大，冷链能装下的都装下了";
            double price = Cfg.ColdPrice[SlaughterLv];
            if (Money < price) return "差 " + Cfg.Money(price - Money) + "，钱不够";
            Pay(price);
            SlaughterLv++;
            AddLog("【车间】屠宰场扩到 Lv." + SlaughterLv + "，冷库容量 " + ColdCap.ToString("0") + " 公斤");
            CheckAchievements();
            return null;
        }

        // 上门报价的每公斤价：品种基价 × 声誉 × 猪周期行情 × 报价倍率 × 当日浮动。不乘性格/健康，
        // 因为每一头还要按体重、健康、生病各自压一次价
        public double OfferRate(Offer o)
        {
            double mul = o.Contract ? 1.0 : (o.Mul * OfferDrift);
            return Cfg.PricePerKgBase * (1.0 + Reputation * 0.005) * MarketPrice * mul * (1.0 + Cfg.ManagerOfferPerSkill * ManagerSkill) * RivalPriceMul * NpcOfferMul;
        }

        private void RefreshEligible()
        {
            if (Offers == null) return;
            for (int i = Offers.Count - 1; i >= 0; i--)
            {
                Offer o = Offers[i];
                o.Eligible = 0;
                for (int j = 0; j < Pigs.Count; j++) if (o.Accepts(Pigs[j])) o.Eligible++;
                // 挑不到猪的买家不会干等：当天就撤
                if (o.Eligible <= 0 && Pigs.Count > 0)
                {
                    AddLog("【收猪】" + o.BuyerName + " 看了看没有合适的猪，空车走了");
                    Offers.RemoveAt(i);
                }
            }
        }

        // 这头猪在这份报价下值多少钱
        public double OfferValue(Offer o, Pig p)
        {
            if (o == null || p == null) return 0;
            double kg = OfferRate(o);
            // 合同价是签单那天定死的，行情怎么跌都按这个数收
            if (o.Contract && o.TargetPrice > 0) kg = o.TargetPrice;
            if (o.IsBreeder && HasLine(p.Breed)) kg *= Cfg.LineOfferMul;
            double rate = p.Weight / p.Info.TargetWeight;
            return Math.Max(0, p.Weight * kg * Cfg.WeightMul(rate, p.Health, p.Sick));
        }

        public List<Pig> OfferPigs(Offer o)
        {
            List<Pig> list = new List<Pig>();
            for (int i = 0; i < Pigs.Count; i++)
            {
                if (o.Accepts(Pigs[i])) list.Add(Pigs[i]);
            }
            return list;
        }

        public int OfferMinimum(Offer o)
        {
            if (o == null || o.Info == null) return 1;
            return o.Info.MinCount;
        }

        // 合同价：签单那天按当天行情定死，之后压栏多久都不跟着跌
        public double ContractPrice(Offer o)
        {
            if (o == null || !o.Contract || o.TargetPrice > 0) return o == null ? 0 : o.TargetPrice;
            return Cfg.PricePerKgBase * (1.0 + Reputation * 0.005) * MarketPrice * (o.Mul * OfferDrift);
        }

        // ---- 和上门的买家成交 ----
        // 合同格式：企业只拉「已经签了合同的那几头」，所以先签后拉；其余报价是当场一手交钱一手交货
        // 合同单挑猪：默认挑合同里已经锁住的；还没签就挑长得最壮的
        public List<Pig> OfferPicks(Offer o)
        {
            List<Pig> list = new List<Pig>();
            if (o == null) return list;
            if (o.Contract)
            {
                for (int i = 0; i < Pigs.Count; i++) if (Pigs[i].Reserved) list.Add(Pigs[i]);
                if (list.Count > 0) return list;
            }
            List<Pig> pool = OfferPigs(o);
            pool.Sort(delegate(Pig a, Pig b) { return b.Weight.CompareTo(a.Weight); });
            int take = OfferMinimum(o);
            for (int i = 0; i < pool.Count && i < take; i++) list.Add(pool[i]);
            return list;
        }

        public bool NeedsContractSigning(Offer o)
        {
            if (o == null || !o.Contract) return false;
            for (int i = 0; i < Pigs.Count; i++)
            {
                if (Pigs[i].Reserved) return false;
            }
            return true;
        }

        public string SignContract(Offer o, List<Pig> pigs)
        {
            if (o == null || !o.Contract) return "这不是合同单";
            if (pigs == null || pigs.Count == 0) return "至少要挑一头猪";
            if (pigs.Count < OfferMinimum(o)) return o.BuyerName + " 至少要 " + OfferMinimum(o) + " 头才肯签";
            for (int i = 0; i < pigs.Count; i++)
            {
                if (!o.Accepts(pigs[i])) return "「" + pigs[i].Name + "」不符合这笔合同的要求";
                if (pigs[i].Reserved) return "「" + pigs[i].Name + "」已经压在别的合同里了";
            }
            for (int i = 0; i < pigs.Count; i++) pigs[i].Reserved = true;
            AddLog("【合同】和 " + o.BuyerName + " 签下 " + pigs.Count + " 头，保底每公斤 "
                + Cfg.Money2(ContractPrice(o)) + "，压在栏里等企业来拉");
            return null;
        }

        // 交货：只收已经锁进合同、又长到均重的猪。压栏天数不到只是扣点钱，不是不收
        public string DeliverContract(Offer o)
        {
            if (o == null || !o.Contract) return "这不是合同单";
            List<Pig> ready = new List<Pig>();
            for (int i = 0; i < Pigs.Count; i++)
            {
                if (Pigs[i].Reserved && Pigs[i].Weight >= Pigs[i].Info.TargetWeight * 0.85) ready.Add(Pigs[i]);
            }
            if (ready.Count == 0) return "还没有压在合同里、且长到 " + (85).ToString() + "% 均重的猪";
            double total = 0;
            for (int i = 0; i < ready.Count; i++)
            {
                double v = OfferValue(o, ready[i]);
                total += v;
                Earn(v);
                TotalSold++;
                TotalEarned += v;
                daySold++;
                ArchivePig(ready[i]);
                Pigs.Remove(ready[i]);
            }
            ContractDeals++;
            Reputation += o.RepPerPig * ready.Count;
            AddLog("【合同】" + o.BuyerName + " 来拉猪，交 " + ready.Count + " 头，收 " + Cfg.Money(total));
            Offers.Remove(o);
            CheckAchievements();
            return null;
        }

        public string AcceptOffer(Offer o)
        {
            if (o == null) return "这笔报价已经过期了";
            if (StormDaysLeft > 0) return "暴雪封路，车进不来";
            if (LockdownDaysLeft > 0) return "正在封场，外面的车进不来";
            if (o.Contract) return DeliverContract(o);
            List<Pig> pool = OfferPigs(o);
            if (pool.Count == 0) return "栏里没有 " + o.BuyerName + " 看得上的猪";
            int need = OfferMinimum(o);
            if (pool.Count < need) return o.BuyerName + " 至少要 " + need + " 头才来，栏里只够 " + pool.Count + " 头";
            // 整批出栏的买家：凑够一批就一次拉走，不会给你挑三拣四的余地
            double total = 0;
            for (int i = 0; i < pool.Count; i++)
            {
                double v = OfferValue(o, pool[i]);
                total += v;
                Earn(v);
                TotalSold++;
                TotalEarned += v;
                daySold++;
                ArchivePig(pool[i]);
                Pigs.Remove(pool[i]);
            }
            Reputation += o.RepPerPig * pool.Count;
            NpcGain(0, Cfg.NpcDealGain);
            AddLog("【收猪】" + o.BuyerName + " 拉走 " + pool.Count + " 头" + o.KindName + "，收入 " + Cfg.Money(total));
            Offers.Remove(o);
            OfferDrift = 1.0;
            CheckAchievements();
            return null;
        }

        public string DeclineOffer(Offer o)
        {
            if (o == null) return "这笔报价已经过期了";
            Offers.Remove(o);
            AddLog("【收猪】婉拒了 " + o.BuyerName + "，再等等看行情");
            return null;
        }

        // ---- 采购单：别人上门买小猪 / 种公猪 / 后备母猪 ----
        public PurchaseType CurrentPurchaseType
        {
            get
            {
                if (string.IsNullOrEmpty(PurchaseTypeId)) return null;
                if (PurchaseDaysLeft <= 0) return null;
                return Cfg.GetPurchaseType(PurchaseTypeId);
            }
        }

        public List<Pig> PurchasePigs()
        {
            List<Pig> list = new List<Pig>();
            PurchaseType t = CurrentPurchaseType;
            if (t == null) return list;
            for (int i = 0; i < Pigs.Count; i++)
            {
                if (t.Accepts(Pigs[i])) list.Add(Pigs[i]);
            }
            return list;
        }

        public string SellToPurchase(Pig p)
        {
            PurchaseType t = CurrentPurchaseType;
            if (t == null) return "没有正在等货的采购单";
            if (!t.Accepts(p)) return "「" + p.Name + "」人家看不上";
            double v = t.Value(p);
            Earn(v);
            ArchivePig(p);
            Pigs.Remove(p);
            TotalSold++;
            TotalEarned += v;
            daySold++;
            Reputation += 0.5;
            AddLog("【求购】" + t.Buyer + " 挑走「" + p.Name + "」，收 " + Cfg.Money(v));
            PurchaseDaysLeft = 0;
            PurchaseTypeId = "";
            CheckAchievements();
            return null;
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

        // ---- 选址：卖猪换一块地 ----
        public double FarmMoveCost
        {
            get
            {
                double f = Farm.SellMul;
                double settleBase = 1.0;
                if (!Settled)
                {
                    double k = SettleDays / Cfg.MoveSettleDays;
                    if (k > 1) k = 1;
                    settleBase = 1.0 - Cfg.MoveSellPenalty * (1.0 - k);
                }
                f /= settleBase;
                double refund = Cfg.MoveSalvage * (Cfg.Farms[Cfg.FarmIndex(FarmId)].Price + PenLevel * 8000);
                return refund * f;
            }
        }

        public string MoveFarm(string id)
        {
            if (Stopped) return "整顿期间不许动，先把排污口处理干净";
            if (id == FarmId) return "你已经在这块地上了";
            FarmInfo f = Cfg.GetFarm(id);
            double refund = Math.Round(FarmMoveCost);
            double need = f.Price - refund;
            if (need < 0) need = 0;
            if (Money < need) return "换到「" + f.Name + "」还差 " + Cfg.Money(need - Money);

            Money -= f.Price;
            Money += refund;

            // 猪、饲料、设施都搬不过去：新场从一栏仔猪重新开始
            double lostPigs = Pigs.Count;
            Pigs.Clear();
            ContractPigs.Clear();
            Feed = 0;
            ColdKg = 0;
            CornPrice = Cfg.GetIng("corn").Base;
            SoyPrice = Cfg.GetIng("soy").Base;
            Manure = 0;
            FarmId = f.Id;
            Settled = false;
            SettleDays = 0;
            FarmMoves++;
            if (FarmVisited.IndexOf(FarmId) < 0) FarmVisited.Add(FarmId);

            AddLog("【选址】全家搬到「" + f.Name + "」：地价 " + Cfg.Money(f.Price) + "，旧场折回 " + Cfg.Money(refund)
                + "，" + lostPigs.ToString("0") + " 头猪和料仓留在了老地方");
            AddLog("【选址】" + f.Desc + " 头一茬猪卖不上老价，养熟这 40 天就好了");
            CheckAchievements();
            return null;
        }

        // 卖猪入口都先看生产：环保整顿期间猪拉不出去，收猪的车也不许进场
        public string SellBlocked { get { return Stopped ? MovePen : null; } }

        public double SellPig(Pig p)
        {
            if (Stopped) return 0;
            double v = SellValue(p);
            Earn(v);
            TotalSold++;
            TotalEarned += v;
            daySold++;
            Reputation += 0.6 * StageRepMul;
            ArchivePig(p);
            Pigs.Remove(p);
            ContractPigs.Remove(p.Id);
            AddLog("出栏「" + p.Name + "」" + p.Weight.ToString("0.0") + "kg，卖得 " + Cfg.Money(v));
            CheckAchievements();
            return v;
        }

        public int SellAllMature(out double total)
        {
            total = 0;
            int n = 0;
            if (Stopped) return 0;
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
                    ArchivePig(list[i]);
                    Pigs.Remove(list[i]);
                    ContractPigs.Remove(list[i].Id);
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
            get { return FeedPrice * FeedMul * Farm.FeedMul * ChalFeedMul; }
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
            YearFeedCost += cost;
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
            PenInvested += price;
            AddLog("猪圈扩建完成，现在能养 " + Capacity + " 头猪");
            return null;
        }

        public int[] PriceTable(int kind)
        {
            if (kind == 0) return Cfg.FeederPrice;
            if (kind == 1) return Cfg.CleanerPrice;
            if (kind == 2) return Cfg.ClinicPrice;
            if (kind == 4) return Cfg.HvacPrice;
            return Cfg.SecurityPrice;
        }

        public int GetLevel(int kind)
        {
            if (kind == 0) return AutoFeeder;
            if (kind == 1) return AutoClean;
            if (kind == 2) return Clinic;
            if (kind == 4) return Hvac;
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
            else if (kind == 4) Hvac++;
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
            if (kind == 4) return "环控设备";
            return "防盗监控";
        }

        // 最近落栏的猪崽（只有界面用得到）：产仔发生在一个 tick 里，界面上不一定正好看到那一帧
        public List<string> LastNursery = new List<string>();

        // ================= v2.0 四季 =================
        // 季节由总天数推导，不依赖 CyclePhase（它被肉价与料价共用，一天走两格）
        public int SeasonIndex { get { return ((DayNumber - 1) / Cfg.SeasonDays) % 4; } }
        public string SeasonName { get { return Cfg.SeasonName[SeasonIndex]; } }
        public int YearNumber { get { return (DayNumber - 1) / (Cfg.SeasonDays * 4) + 1; } }
        public string SeasonClock { get { return "第" + YearNumber + "年 · " + SeasonName + "季"; } }

        // 环控每级把夏/冬的惩罚拉回 1/3：长势惩罚是 <1，料耗/饥饿惩罚是 >1，都往 1 拉；
        // 春秋的红利（>1 的长势）不动——环控管的是冷热应激，不是催长
        public double HvacKeep { get { double k = 1.0 - Hvac / 3.0; return k < 0 ? 0 : k; } }
        private double HvacFix(double m)
        {
            int s = SeasonIndex;
            if (s != 1 && s != 3) return m;
            return 1.0 + (m - 1.0) * HvacKeep;
        }
        public double SeasonGrowthMul { get { return HvacFix(Cfg.SeasonGrowth[SeasonIndex]); } }
        public double SeasonFeedMul { get { return HvacFix(Cfg.SeasonFeed[SeasonIndex]); } }
        public double SeasonHungerMul { get { return HvacFix(Cfg.SeasonHunger[SeasonIndex]); } }
        public double SeasonSickMul { get { return Cfg.SeasonSick[SeasonIndex]; } }
        public double SeasonCleanMul { get { return Cfg.SeasonClean[SeasonIndex]; } }

        public string SeasonHint()
        {
            int s = SeasonIndex;
            if (s == 0) return "春季疫病活跃，发病 ×1.15，防疫别松";
            if (s == 1) return "夏季热应激：长势 ×0.90、饿得快，环控能缓解";
            if (s == 2) return "秋季贴膘：长势 ×1.05，新粮上市料价下探";
            return "冬季冷应激：发病 ×1.20、料耗 ×1.10，环控能缓解";
        }

        // ================= v2.0 银行贷款 =================
        public double HerdValue
        {
            get
            {
                double v = 0;
                for (int i = 0; i < Pigs.Count; i++) v += SellValue(Pigs[i]);
                return v;
            }
        }

        // 额度 = min(阶段上限, 猪圈投入×0.6 + 存栏市值×0.5)：抵押物决定能借多少
        public double LoanCap
        {
            get
            {
                double collateral = PenInvested * Cfg.LoanCollateralPen + HerdValue * Cfg.LoanCollateralHerd;
                double cap = Cfg.LoanStageCap[Stage];
                return Math.Min(cap, collateral);
            }
        }

        public double LoanAvailable
        {
            get
            {
                if (LoanFrozen) return 0;
                double left = LoanCap - LoanPrincipal;
                return left > 0 ? left : 0;
            }
        }

        public string BorrowLoan(double amount)
        {
            if (LoanFrozen) return "贷款被冻结：先把本金还到额度以内";
            if (amount <= 0) return "借款金额要大于 0";
            if (amount > LoanAvailable + 0.01) return "额度不够：当前最多还能借 " + Cfg.Money(LoanAvailable);
            LoanPrincipal += amount;
            LoanTotalBorrowed += amount;
            Money += amount;   // 借款不是经营收入，不进日报收入
            AddLog("【金融】银行放款 " + Cfg.Money(amount) + "，年化 " + (Cfg.LoanYearRate * 100).ToString("0") + "%，当前欠 " + Cfg.Money(LoanPrincipal));
            return null;
        }

        public string RepayLoan(double amount)
        {
            if (LoanPrincipal <= 0) return "没有欠银行的贷款";
            if (amount <= 0) return "还款金额要大于 0";
            if (amount > Money) return "现金不够还款";
            if (amount > LoanPrincipal) amount = LoanPrincipal;
            Money -= amount;   // 还本不是经营支出
            LoanPrincipal -= amount;
            if (LoanPrincipal <= 0.01)
            {
                LoanPrincipal = 0;
                LoanOverdueDays = 0;
                LoanFrozen = false;
                AddLog("【金融】贷款结清，无债一身轻");
            }
            else
            {
                AddLog("【金融】还款 " + Cfg.Money(amount) + "，还欠 " + Cfg.Money(LoanPrincipal));
                if (LoanFrozen && LoanPrincipal <= LoanCap) LoanFrozen = false;
            }
            CheckAchievements();
            return null;
        }

        // 每日计息：现金够就扣息；不够就利滚利记逾期；连欠 30 天银行强平出栏抵债
        private void WalkLoan()
        {
            if (LoanPrincipal <= 0) return;
            double interest = LoanPrincipal * Cfg.LoanDailyRate * ChalLoanRateMul;
            LoanTotalInterest += interest;
            if (Money >= interest)
            {
                Pay(interest);
                YearInterestCost += interest;
                LoanOverdueDays = 0;
            }
            else
            {
                LoanPrincipal += interest;
                LoanOverdueDays++;
                if (LoanOverdueDays == 10) AddLog("【金融】利息已滚入本金，连续欠息 " + LoanOverdueDays + " 天，满 " + Cfg.LoanOverdueLimit + " 天银行会强制出栏抵债");
            }
            if (LoanOverdueDays < Cfg.LoanOverdueLimit) return;

            // 强制平仓：按市价 85% 出栏达标猪（不受环保整顿限制，银行有处置权）
            double got = 0;
            int n = 0;
            for (int i = Pigs.Count - 1; i >= 0; i--)
            {
                Pig p = Pigs[i];
                if (!p.IsMature || p.Reserved) continue;
                double v = SellValue(p) * Cfg.LoanForceMul;
                ArchivePig(p);
                Pigs.RemoveAt(i);
                ContractPigs.Remove(p.Id);
                got += v;
                n++;
                TotalSold++;
                daySold++;
                if (LoanPrincipal - got <= 0) break;
            }
            if (got > 0)
            {
                Earn(got);
                TotalEarned += got;
                double repay = Math.Min(got, LoanPrincipal);
                LoanPrincipal -= repay;
                // 强平所得超出欠款的部分留在现金里（Earn 已全额入账），这里只冲本金
            }
            LoanOverdueDays = 0;
            if (LoanPrincipal <= 0.01)
            {
                LoanPrincipal = 0;
                LoanFrozen = false;
                AddLog("【金融】银行强制出栏 " + n + " 头抵债，贷款结清");
            }
            else
            {
                LoanFrozen = true;
                Reputation -= Cfg.LoanDefaultRep;
                if (Reputation < 0) Reputation = 0;
                AddLog("【金融】强制出栏 " + n + " 头仍不够抵债，还欠 " + Cfg.Money(LoanPrincipal) + "，声誉 -" + Cfg.LoanDefaultRep.ToString("0") + "，新借款被冻结");
            }
            CheckAchievements();
        }

        // ================= v2.0 生猪期货（卖出套保） =================
        // 期货市场价不含声誉议价：匿名市场，只跟行情走
        public double FutMarketPrice { get { return Cfg.PricePerKgBase * MarketPrice; } }

        public double FutFloatLoss(FuturesContract f)
        {
            double loss = (FutMarketPrice - f.LockedPrice) * f.Kg;
            return loss > 0 ? loss : 0;
        }

        public string OpenFuture(int days, int lots)
        {
            if (lots <= 0) return "手数要大于 0";
            bool valid = false;
            for (int i = 0; i < Cfg.FutDays.Length; i++) if (Cfg.FutDays[i] == days) valid = true;
            if (!valid) return "只有 20 天和 40 天两种合约";
            if (Futures.Count >= Cfg.FutMaxPositions) return "在手合约最多 " + Cfg.FutMaxPositions + " 份";
            double kg = lots * Cfg.FutKgPerLot;
            double basis = (Rnd.NextDouble() - 0.5) * 2.0 * Cfg.FutBasis;
            double locked = FutMarketPrice * (1.0 + basis);
            double margin = kg * locked * Cfg.FutMarginRate;
            if (Money < margin) return "保证金不够：这份合约要 " + Cfg.Money(margin);
            Pay(margin);
            FuturesContract f = new FuturesContract();
            f.Id = NextId++;
            f.Kg = kg;
            f.LockedPrice = locked;
            f.DaysLeft = days;
            f.Margin = margin;
            f.OpenPrice = FutMarketPrice;
            Futures.Add(f);
            AddLog("【金融】卖出套保 " + lots + " 手（" + kg.ToString("0") + "kg），锁价 " + Cfg.Money2(locked) + "/kg，" + days + " 天后交割，保证金 " + Cfg.Money(margin));
            return null;
        }

        // 每日盯市：浮亏穿保证金就强平；到期交割凑不够猪算违约
        private void WalkFutures()
        {
            for (int i = Futures.Count - 1; i >= 0; i--)
            {
                FuturesContract f = Futures[i];
                if (FutFloatLoss(f) >= f.Margin)
                {
                    Futures.RemoveAt(i);
                    FuturesForced++;
                    AddLog("【金融】行情涨破保证金，套保合约被强平，亏掉保证金 " + Cfg.Money(f.Margin) + "（锁价 " + Cfg.Money2(f.LockedPrice) + "，现价 " + Cfg.Money2(FutMarketPrice) + "）");
                    continue;
                }
                f.DaysLeft--;
                if (f.DaysLeft > 0) continue;

                Futures.RemoveAt(i);
                // 交割：挑达标且未被合同锁定的猪凑公斤数；凑不够就违约，猪退回栏里
                double need = f.Kg;
                double got = 0;
                List<Pig> picked = new List<Pig>();
                for (int j = Pigs.Count - 1; j >= 0; j--)
                {
                    Pig p = Pigs[j];
                    if (!p.IsMature || p.Reserved) continue;
                    got += p.Weight;
                    picked.Add(p);
                    if (got >= need) break;
                }
                if (got >= need)
                {
                    for (int j = 0; j < picked.Count; j++)
                    {
                        ArchivePig(picked[j]);
                        Pigs.Remove(picked[j]);
                        ContractPigs.Remove(picked[j].Id);
                        TotalSold++;
                        daySold++;
                    }
                    double pay = f.Kg * f.LockedPrice;
                    Earn(pay);
                    TotalEarned += pay;
                    Money += f.Margin;   // 退保证金不是经营收入
                    FuturesDone++;
                    Reputation += 0.5 * StageRepMul;
                    AddLog("【金融】期货交割 " + picked.Count + " 头（" + got.ToString("0") + "kg），按锁价 " + Cfg.Money2(f.LockedPrice) + " 结算 " + Cfg.Money(pay) + "，退回保证金 " + Cfg.Money(f.Margin));
                }
                else
                {
                    double shortfall = need - got;
                    double penalty = shortfall * f.LockedPrice * Cfg.FutBreachRate;
                    if (penalty > Money) penalty = Money;
                    Pay(penalty);
                    Money += f.Margin;
                    FuturesBreach++;
                    Reputation -= Cfg.FutBreachRep;
                    if (Reputation < 0) Reputation = 0;
                    AddLog("【金融】交割违约：只凑出 " + got.ToString("0") + "kg（需 " + need.ToString("0") + "kg），猪退回栏里，赔违约金 " + Cfg.Money(penalty) + "，声誉 -" + Cfg.FutBreachRep.ToString("0"));
                }
                CheckAchievements();
            }
        }

        // ================= v2.0 政策性保险 =================
        public int InsuredCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Pigs.Count; i++) if (Pigs[i].InsuredDaysLeft > 0) n++;
                return n;
            }
        }

        public int InsurableCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Pigs.Count; i++) if (Pigs[i].InsuredDaysLeft <= 0 && !Pigs[i].Sick) n++;
                return n;
            }
        }

        public string InsureAll()
        {
            int n = InsurableCount;
            if (n == 0) return "没有可投保的猪（病猪与已投保的不能投）";
            double cost = n * Cfg.InsPremium;
            if (Money < cost) return "保费要 " + Cfg.Money(cost) + "（" + n + " 头 × " + Cfg.Money(Cfg.InsPremium) + "），钱不够";
            Pay(cost);
            InsTotalPremium += cost;
            for (int i = 0; i < Pigs.Count; i++)
                if (Pigs[i].InsuredDaysLeft <= 0 && !Pigs[i].Sick) Pigs[i].InsuredDaysLeft = Cfg.InsDays;
            AddLog("【金融】投保育肥猪 " + n + " 头，自缴保费 " + Cfg.Money(cost) + "，保额 " + Cfg.Money(Cfg.InsCover) + "/头，保期 " + Cfg.InsDays.ToString("0") + " 天（头 " + Cfg.InsWaitDays.ToString("0") + " 天观察期不赔）");
            return null;
        }

        // 死亡赔付：保额按体重比例折算；观察期内不赔；扑杀不赔（已有国家补偿）
        private void InsurePay(Pig p, string cause)
        {
            if (p.InsuredDaysLeft <= 0) return;
            if (p.InsuredDaysLeft > Cfg.InsDays - Cfg.InsWaitDays)
            {
                AddLog("【金融】「" + p.Name + "」在投保观察期内死亡（" + cause + "），保险不赔");
                return;
            }
            double ratio = p.Weight / p.Info.TargetWeight;
            if (ratio < Cfg.InsMinRatio) ratio = Cfg.InsMinRatio;
            if (ratio > 1.0) ratio = 1.0;
            double pay = Cfg.InsCover * ratio;
            Earn(pay);
            InsTotalPay += pay;
            InsPayouts++;
            AddLog("【金融】保险理赔：「" + p.Name + "」" + cause + "，赔付 " + Cfg.Money(pay));
            CheckAchievements();
        }

        // ================= v2.1 雇工 =================
        public int RoleCount(int role)
        {
            int n = 0;
            for (int i = 0; i < Staff.Count; i++) if (Staff[i].Role == role) n++;
            return n;
        }

        public int BestSkill(int role)
        {
            int s = 0;
            for (int i = 0; i < Staff.Count; i++) if (Staff[i].Role == role && Staff[i].Skill > s) s = Staff[i].Skill;
            return s;
        }

        public int FeederCount { get { return RoleCount(0); } }
        public int VetCount { get { return RoleCount(1); } }
        public int ManagerSkill { get { return BestSkill(2); } }
        public int BestFeederSkill { get { return BestSkill(0); } }
        public int BestVetSkill { get { return BestSkill(1); } }

        // 人工照看容量：底子 10 头，每名饲养员 +8；与喂料机取较大档位，不重复叠
        public int CareLimit { get { return ManualCareLimit + Cfg.FeederCareBonus * FeederCount; } }
        public double StaffFcrMul { get { return 1.0 - Cfg.StaffFcrPerSkill * BestFeederSkill; } }
        public double StaffSickMul { get { return 1.0 - Cfg.StaffSickPerSkill * BestVetSkill; } }
        public double StaffShieldMul { get { return 1.0 - Cfg.StaffShieldPerSkill * BestVetSkill; } }

        public double DailyWage
        {
            get
            {
                double w = 0;
                for (int i = 0; i < Staff.Count; i++) w += Staff[i].Wage;
                return w;
            }
        }

        private static readonly string[][] StaffNames = new string[][]
        {
            new string[] { "老张", "李婶", "王二哥", "赵大姐", "孙师傅", "周小弟" },
            new string[] { "刘兽医", "陈大夫", "黄医师", "吴站长" },
            new string[] { "钱场长", "郑经理", "冯管家" },
        };

        public string HireStaff(int role, int skill)
        {
            if (role < 0 || role > 2) return "没有这个工种";
            if (skill < 1 || skill > 3) return "技能等级不对";
            if (RoleCount(role) >= Cfg.StaffCap[role]) return Cfg.StaffRoleName[role] + "最多雇 " + Cfg.StaffCap[role] + " 名";
            int fee = Cfg.StaffSignFee[role];
            if (Money < fee) return "签约费要 " + Cfg.Money(fee) + "，钱不够";
            Pay(fee);
            string[] pool = StaffNames[role];
            string name = pool[Rnd.Next(pool.Length)];
            for (int tries = 0; tries < 6; tries++)
            {
                bool used = false;
                for (int i = 0; i < Staff.Count; i++) if (Staff[i].Name == name) used = true;
                if (!used) break;
                name = pool[Rnd.Next(pool.Length)];
            }
            Employee e = new Employee();
            e.Id = NextId++;
            e.Role = role;
            e.Skill = skill;
            e.Name = name;
            Staff.Add(e);
            StaffHired++;
            AddLog("【雇工】" + name + "（" + Cfg.StaffSkillName[skill - 1] + Cfg.StaffRoleName[role] + "）来上工了，日薪 " + Cfg.Money(e.Wage) + "，签约费 " + Cfg.Money(fee));
            CheckAchievements();
            return null;
        }

        public string FireStaff(int id)
        {
            for (int i = 0; i < Staff.Count; i++)
            {
                if (Staff[i].Id != id) continue;
                Employee e = Staff[i];
                Staff.RemoveAt(i);
                AddLog("【雇工】辞退了 " + e.Name + "（" + Cfg.StaffRoleName[e.Role] + "）");
                return null;
            }
            return "找不到这名员工";
        }

        // 每日：发工资（不够就记欠薪）→ 离职判定 → 兽医巡栏自动治病
        private void WalkStaff()
        {
            if (Staff.Count == 0) return;
            double wage = DailyWage;
            if (Money >= wage)
            {
                Pay(wage);
                TotalWagePay += wage;
                YearWageCost += wage;
                for (int i = 0; i < Staff.Count; i++) { Staff[i].UnpaidDays = 0; Staff[i].DaysWorked++; }
            }
            else
            {
                if (Money > 0) { TotalWagePay += Money; Pay(Money); }
                for (int i = 0; i < Staff.Count; i++) Staff[i].UnpaidDays++;
                AddLog("【雇工】账上不够发工资（需 " + Cfg.Money(wage) + "），欠薪 " + Staff[0].UnpaidDays + "/" + Cfg.StaffUnpaidLimit + " 天，再欠就走人了");
            }

            for (int i = Staff.Count - 1; i >= 0; i--)
            {
                Employee e = Staff[i];
                bool unpaidOut = e.UnpaidDays >= Cfg.StaffUnpaidLimit;
                double quitP = Cfg.StaffQuitChance * (ManagerSkill > 0 && e.Role != 2 ? 0.5 : 1.0);
                if (unpaidOut || Rnd.NextDouble() < quitP)
                {
                    Staff.RemoveAt(i);
                    StaffQuit++;
                    AddLog(unpaidOut
                        ? "【雇工】" + e.Name + " 被欠薪 " + e.UnpaidDays + " 天，收拾东西走了"
                        : "【雇工】" + e.Name + "（" + Cfg.StaffRoleName[e.Role] + "）辞职了");
                }
            }

            int healCap = VetCount * Cfg.VetHealPerDay;
            int healed = 0;
            double healCost = Cfg.VetAutoHealCost * NpcHealMul;
            for (int i = 0; i < Pigs.Count && healCap > 0; i++)
            {
                Pig p = Pigs[i];
                if (!p.Sick) continue;
                if (Money < healCost) break;
                Pay(healCost);
                p.Sick = false;
                p.Health += 35;
                if (p.Health > 100) p.Health = 100;
                healCap--;
                healed++;
            }
            if (healed > 0)
            {
                NpcGain(2, Cfg.NpcDealGain);
                AddLog("【雇工】兽医巡栏治好 " + healed + " 头病猪（药费 " + Cfg.Money(healed * healCost) + "）");
            }
        }

        // ================= v2.2 深加工与循环收入 =================
        public double ProcessCapacity { get { return ProcessLv > 0 ? Cfg.ProcessCap[ProcessLv - 1] : 0; } }

        public double InProcessKg
        {
            get
            {
                double kg = 0;
                for (int i = 0; i < Batches.Count; i++) kg += Batches[i].KgIn;
                return kg;
            }
        }

        public string UpgradeProcess()
        {
            if (SlaughterLv < 1) return "得先建屠宰场——深加工的原料是白条";
            if (ProcessLv >= Cfg.ProcessPrice.Length) return "加工车间已经满级";
            int price = Cfg.ProcessPrice[ProcessLv];
            if (Money < price) return "扩建要 " + Cfg.Money(price) + "，钱不够";
            Pay(price);
            ProcessLv++;
            AddLog("【加工】车间扩到 Lv." + ProcessLv + "，在制容量 " + ProcessCapacity.ToString("0") + "kg");
            return null;
        }

        public string StartBatch(int product, double kg)
        {
            if (ProcessLv < 1) return "还没建加工车间";
            if (product < 0 || product > 2) return "没有这种产品";
            if (Reputation < Cfg.ProductRep[product]) return Cfg.ProductName[product] + " 要声誉 " + Cfg.ProductRep[product].ToString("0") + " 才能做";
            if (kg <= 0) return "投料要大于 0";
            if (kg > ColdKg) return "冷库白条不够（只有 " + ColdKg.ToString("0") + "kg）";
            if (InProcessKg + kg > ProcessCapacity) return "在制容量不够（还能投 " + (ProcessCapacity - InProcessKg).ToString("0") + "kg）";
            ColdKg -= kg;
            ProcessBatch b = new ProcessBatch();
            b.Id = NextId++;
            b.Product = product;
            b.KgIn = kg;
            b.DaysLeft = Cfg.ProductDays[product];
            Batches.Add(b);
            AddLog("【加工】" + kg.ToString("0") + "kg 白条进车间做" + Cfg.ProductName[product] + "，" + b.DaysLeft + " 天后出成品");
            return null;
        }

        // 成品出厂价：白条出厂价 × 产品倍率；冬季腊味季腊肉再溢价
        public double ProductPrice(int product)
        {
            double p = ColdPricePerKg * Cfg.ProductMul[product];
            if (product == 0 && SeasonIndex == 3) p *= Cfg.WinterCureMul;
            return p;
        }

        private void WalkProcess()
        {
            for (int i = Batches.Count - 1; i >= 0; i--)
            {
                ProcessBatch b = Batches[i];
                b.DaysLeft--;
                if (b.DaysLeft > 0) continue;
                double outKg = b.KgIn * Cfg.ProductYield[b.Product];
                CureStock[b.Product] += outKg;
                Batches.RemoveAt(i);
                ProcessDone++;
                AddLog("【加工】一批" + Cfg.ProductName[b.Product] + "出车间：" + outKg.ToString("0.0") + "kg（得率 " + (Cfg.ProductYield[b.Product] * 100).ToString("0") + "%）");
                CheckAchievements();
            }
            // 成品压库会损耗：腊肉耐放，冷鲜肉最娇气
            for (int i = 0; i < 3; i++)
            {
                if (CureStock[i] <= 0) continue;
                CureStock[i] *= 1.0 - Cfg.ProductRot[i];
                if (CureStock[i] < 0.05) CureStock[i] = 0;
            }
        }

        public string SellProduct(int product)
        {
            if (product < 0 || product > 2) return "没有这种产品";
            double kg = CureStock[product];
            if (kg < 0.1) return Cfg.ProductName[product] + " 没有库存";
            double v = kg * ProductPrice(product);
            CureStock[product] = 0;
            Earn(v);
            TotalEarned += v;
            TotalProcessEarn += v;
            if (product == 2) BrandSold = true;
            Reputation += 0.3 * StageRepMul;
            AddLog("【加工】出货" + Cfg.ProductName[product] + " " + kg.ToString("0.0") + "kg，收入 " + Cfg.Money(v));
            CheckAchievements();
            return null;
        }

        public string SellFert()
        {
            if (FertKg < 1) return "有机肥不够一车（至少 1kg）";
            double v = FertKg * Cfg.FertPrice;
            double kg = FertKg;
            FertKg = 0;
            Earn(v);
            TotalEarned += v;
            TotalFertEarn += v;
            AddLog("【循环】卖出有机肥 " + kg.ToString("0") + "kg，收入 " + Cfg.Money(v));
            return null;
        }

        // ================= v2.3 育种深化 =================
        // 离栏猪进系谱档案：卖/死/扑杀/被偷都留血脉，最多 200 条
        public void ArchivePig(Pig p)
        {
            if (p == null || p.Id <= 0) return;
            if (Studbook.ContainsKey(p.Id)) return;
            StudRecord r = new StudRecord();
            r.Id = p.Id; r.Name = p.Name; r.Breed = p.Breed; r.Male = p.Male;
            r.G = p.GrowthGene; r.B = p.BodyGene; r.M = p.MeatGene;
            r.SireId = p.SireId; r.ParentId = p.ParentId; r.Hybrid = p.Hybrid;
            Studbook[p.Id] = r;
            StudOrder.Add(p.Id);
            while (StudOrder.Count > 200)
            {
                Studbook.Remove(StudOrder[0]);
                StudOrder.RemoveAt(0);
            }
        }

        public bool HasLine(string breed) { return LineDone.Contains(breed); }

        // 系谱查询：先查栏里，再查离栏档案
        public string StudLine(int id)
        {
            if (id <= 0) return "不详";
            for (int i = 0; i < Pigs.Count; i++)
                if (Pigs[i].Id == id) return Pigs[i].Name + "（" + Pigs[i].Breed + "·" + Pigs[i].HybridText + "）";
            StudRecord r;
            if (Studbook.TryGetValue(id, out r))
                return r.Name + "（" + r.Breed + "·" + (r.Hybrid >= 2 ? "三元杂交" : (r.Hybrid == 1 ? "二元杂交" : "纯种")) + "·已离栏）";
            return "不详";
        }

        public int LineOf(string breed)
        {
            int v;
            return LineProgress.TryGetValue(breed, out v) ? v : 0;
        }

        // 品系进度：纯种、非近亲、双亲可查、潜力达标的后代每头 +1，满 5 育成
        private void TrackLine(Pig baby, Pig sire, Pig dam, bool kin)
        {
            if (kin || sire == null || sire.Id <= 0) return;
            if (baby.Breed != dam.Breed || baby.Breed != sire.Breed) return;
            if (baby.Potential < Cfg.LinePotential) return;
            if (HasLine(baby.Breed)) return;
            int n = LineOf(baby.Breed) + 1;
            LineProgress[baby.Breed] = n;
            if (n >= Cfg.LineGoal)
            {
                LineDone.Add(baby.Breed);
                AddLog("【育种】" + baby.Breed + "品系育成！连续 " + n + " 头优质纯种后代，该品种售价 ×" + Cfg.LineSellMul.ToString("0.00") + "，种猪报价再 ×" + Cfg.LineOfferMul.ToString("0.00"));
                CheckAchievements();
            }
        }

        public string SellSemen(Pig p)
        {
            if (p == null) return "先选一头公猪";
            if (!p.Male || !p.IsMature) return "要成年公猪才能采精";
            if (p.Sick || p.Health < 50) return "公猪状态不好，不能采精";
            if (p.Potential < Cfg.SemenMinPotential) return "潜力要 ≥ " + Cfg.SemenMinPotential.ToString("0.00") + "（三星以上）才有人买精液";
            if (p.SemenCooldown > 0) return "这头公猪还在冷却（剩 " + p.SemenCooldown.ToString("0.0") + " 天）";
            double v = Cfg.SemenBase * p.Potential;
            p.SemenCooldown = Cfg.SemenCooldown;
            Earn(v);
            TotalEarned += v;
            SemenEarn += v;
            SemenCount++;
            Reputation += 0.2 * StageRepMul;
            p.Log("采精出售，收入 " + Cfg.Money(v));
            AddLog("【育种】「" + p.Name + "」采精出售 " + Cfg.Money(v) + "（潜力 " + p.Potential.ToString("0.00") + "），冷却 " + Cfg.SemenCooldown.ToString("0") + " 天");
            CheckAchievements();
            return null;
        }

        // ================= v2.4 对手 / 年报 / 肉鸽 =================
        public double RivalHerdTotal
        {
            get { double t = 0; for (int i = 0; i < Rivals.Count; i++) t += Rivals[i].Herd; return t; }
        }

        // 对手总存栏高于基准就压本地猪价，低于就抬价，封顶 ±8%
        public double RivalPriceMul
        {
            get
            {
                double m = 1.0 - (RivalHerdTotal - Cfg.RivalBaseHerd) * Cfg.RivalPriceK;
                double lo = 1.0 - Cfg.RivalPriceClamp, hi = 1.0 + Cfg.RivalPriceClamp;
                if (m < lo) m = lo;
                if (m > hi) m = hi;
                return m;
            }
        }

        private void WalkRivals()
        {
            for (int i = 0; i < Rivals.Count; i++)
            {
                Rival r = Rivals[i];
                double amp = r.Strategy == 0 ? 1.5 : (r.Strategy == 1 ? 1.0 : 0.6);
                if (MarketPrice > 1.08) r.Herd -= 2.0 * amp;        // 高位出栏
                else if (MarketPrice < 0.92) r.Herd += 2.5 * amp;   // 谷底补栏
                else r.Herd += (Rnd.NextDouble() - 0.5) * amp;
                if (r.Herd < 8) r.Herd = 8;
                if (r.Herd > 200) r.Herd = 200;
            }
            if (Rnd.NextDouble() < 0.012)
            {
                Rival r = Rivals[Rnd.Next(Rivals.Count)];
                double roll = Rnd.NextDouble();
                if (roll < 0.4) { r.Herd += 18; AddLog("【对手】" + r.Name + " 逆势扩栏，本地猪价承压"); }
                else if (roll < 0.7) { r.Herd -= 25; AddLog("【对手】" + r.Name + " 闹了疫情，本地猪价抬升"); }
                else { r.Herd -= 12; AddLog("【对手】" + r.Name + " 抛售存栏，本地猪价短时走低"); }
                if (r.Herd < 8) r.Herd = 8;
                if (r.Herd > 200) r.Herd = 200;
            }
        }

        // 年结：出年报 + 办猪王大赛
        private void CloseYear()
        {
            AnnualReport ar = new AnnualReport();
            ar.Year = LastYear;
            ar.Income = LifeIncome - YearStartIncome;
            ar.Expense = LifeExpense - YearStartExpense;
            ar.Profit = ar.Income - ar.Expense;
            ar.Sold = TotalSold - YearStartSold;
            ar.Born = TotalBorn - YearStartBorn;
            ar.Died = TotalDied - YearStartDied;
            ar.FeedCost = YearFeedCost; ar.WageCost = YearWageCost;
            ar.InterestCost = YearInterestCost; ar.FineCost = YearFineCost; ar.UpkeepCost = YearUpkeepCost;

            double playerScore = ar.Sold * 50.0 + Math.Max(0, ar.Profit) * 0.02 + Reputation * 2.0;
            int rank = 0;
            for (int i = 0; i < Rivals.Count; i++)
            {
                Rival r = Rivals[i];
                double sf = r.Strategy == 0 ? 1.2 : (r.Strategy == 1 ? 1.0 : 0.8);
                r.LastScore = r.Herd * sf * 30.0 + r.Rep * 2.0 + Rnd.NextDouble() * 300.0;
                if (r.LastScore > playerScore) rank++;
            }
            ar.Rank = rank;
            ar.Prize = Cfg.ContestPrize[rank];
            if (ar.Prize > 0) Earn(ar.Prize);
            Reputation += Cfg.ContestRep[rank] * StageRepMul;
            if (rank == 0) { ContestWins++; Unlock("contest1"); }
            YearReports.Add(ar);
            if (YearReports.Count > 20) YearReports.RemoveAt(0);
            AddLog("【年报】第 " + ar.Year + " 年：收入 " + Cfg.Money(ar.Income) + "，支出 " + Cfg.Money(ar.Expense) + "，净利 " + Cfg.Money(ar.Profit) + "，出栏 " + ar.Sold + " 头");
            AddLog("【猪王大赛】第 " + (rank + 1) + " 名" + (rank == 0 ? "（夺冠！）" : "") + "，奖金 " + Cfg.Money(ar.Prize) + "，声誉 +" + Cfg.ContestRep[rank].ToString("0"));

            YearStartIncome = LifeIncome; YearStartExpense = LifeExpense;
            YearStartSold = TotalSold; YearStartBorn = TotalBorn; YearStartDied = TotalDied;
            YearFeedCost = 0; YearWageCost = 0; YearInterestCost = 0; YearFineCost = 0; YearUpkeepCost = 0;
            LastYear = YearNumber;
            if (ChallengeMode && !ChallengeOver) Unlock("challenge1");
        }

        private void CheckChallengeOver()
        {
            if (!ChallengeMode || ChallengeOver) return;
            if (Money <= 0 && Pigs.Count == 0 && Feed <= 0 && ColdKg <= 0 && LoanPrincipal > 0)
            {
                ChallengeOver = true;
                AddLog("【挑战】现金归零、无猪无料还欠着银行——这一局走到头了。存活 " + DayNumber + " 天");
            }
        }

        // ---- 肉鸽特质 ----
        public bool HasTrait(string t) { return Traits.Contains(t); }
        public double ChalFeedMul
        {
            get
            {
                double m = 1.0;
                if (HasTrait("饲料世家")) m *= Cfg.ChalFeedGood;
                if (HasTrait("料路不通")) m *= Cfg.ChalFeedBad;
                return m;
            }
        }
        public double ChalSickMul { get { return HasTrait("兽医世家") ? Cfg.ChalSickGood : 1.0; } }
        public double ChalRepMul { get { return HasTrait("名声受损") ? Cfg.ChalRepBad : 1.0; } }
        public double ChalLoanRateMul { get { return HasTrait("起步负债") ? Cfg.ChalLoanRateMul : 1.0; } }

        public string TraitDesc(string t)
        {
            if (t == "饲料世家") return "饲料价 ×0.90";
            if (t == "兽医世家") return "发病 ×0.85";
            if (t == "祖传猪圈") return "开局自带 Lv.1 猪圈";
            if (t == "起步负债") return "开局欠银行 ¥5,000，利率 ×2";
            if (t == "料路不通") return "饲料价 ×1.15";
            if (t == "环保重点户") return "环保抽检 15 天一次";
            if (t == "老弱猪群") return "开局 2 头病弱土猪";
            if (t == "名声受损") return "声誉获取 ×0.80";
            return "";
        }

        // 挑战开局：随机 3 特质，破产即终局
        public void StartChallenge()
        {
            ChallengeMode = true;
            ChallengeOver = false;
            Traits.Clear();
            while (Traits.Count < 3)
            {
                string t = Cfg.TraitPool[Rnd.Next(Cfg.TraitPool.Length)];
                if (!Traits.Contains(t)) Traits.Add(t);
            }
            if (HasTrait("祖传猪圈")) { PenLevel = 1; PenInvested = Cfg.PenPrice[0]; }
            if (HasTrait("起步负债")) { LoanPrincipal = Cfg.ChalStartLoan; LoanTotalBorrowed = Cfg.ChalStartLoan; }
            if (HasTrait("老弱猪群"))
            {
                for (int i = 0; i < 2; i++)
                {
                    Pig p = Pig.Create(NextId++, "土猪", Rnd, true);
                    p.Sick = true; p.Health = 40;
                    Pigs.Add(p);
                }
            }
            string ts = "";
            for (int i = 0; i < Traits.Count; i++) ts += (i > 0 ? "、" : "") + Traits[i] + "（" + TraitDesc(Traits[i]) + "）";
            AddLog("【挑战】肉鸽开局：" + ts);
        }

        // ================= v2.5 关系网 + 剧情链 =================
        public bool NpcActive(int i) { return i >= 0 && i < 4 && NpcFavor[i] >= Cfg.NpcThreshold; }
        public double NpcOfferMul { get { return NpcActive(0) ? Cfg.NpcZhouOffer : 1.0; } }
        public double NpcColdMul { get { return NpcActive(1) ? Cfg.NpcChenCold : 1.0; } }
        public double NpcSickMul { get { return NpcActive(2) ? Cfg.NpcLiuSick : 1.0; } }
        public double NpcHealMul { get { return NpcActive(2) ? Cfg.NpcLiuHeal : 1.0; } }
        public double NpcRepMul { get { return NpcActive(3) ? Cfg.NpcSecRep : 1.0; } }
        public double NpcFineMul { get { return NpcActive(3) ? Cfg.NpcSecFine : 1.0; } }

        public void NpcGain(int i, double amt)
        {
            if (i < 0 || i >= 4) return;
            NpcFavor[i] += amt;
            if (NpcFavor[i] < 0) NpcFavor[i] = 0;
            if (NpcFavor[i] > 100) NpcFavor[i] = 100;
            NpcLastInteract[i] = DayNumber;
        }

        private int AbsSeason { get { return YearNumber * 4 + SeasonIndex; } }

        public string GiftNpc(int i)
        {
            if (i < 0 || i >= 4) return "没有这个人";
            if (NpcLastGiftSeason[i] == AbsSeason) return "这一季已经送过礼了，下季再来";
            if (Money < Cfg.NpcGiftCost) return "送礼要 " + Cfg.Money(Cfg.NpcGiftCost) + "，钱不够";
            Pay(Cfg.NpcGiftCost);
            NpcLastGiftSeason[i] = AbsSeason;
            NpcGain(i, Cfg.NpcGiftGain);
            AddLog("【关系】给" + Cfg.NpcName[i] + "送了份礼（" + Cfg.Money(Cfg.NpcGiftCost) + "），好感 +" + Cfg.NpcGiftGain.ToString("0"));
            return null;
        }

        private void WalkNpc()
        {
            for (int i = 0; i < 4; i++)
            {
                if (DayNumber - NpcLastInteract[i] >= Cfg.NpcDecayDays)
                {
                    NpcFavor[i] -= Cfg.NpcDecay;
                    if (NpcFavor[i] < 0) NpcFavor[i] = 0;
                    NpcLastInteract[i] = DayNumber;
                }
            }
        }

        private void WalkChains()
        {
            if (PendingCard != null || DiseaseDaysLeft > 0 || EventDaysLeft > 0) return;
            for (int i = 0; i < Chains.Count; i++)
            {
                ChainState cs = Chains[i];
                if (cs.Done || cs.Act >= Cfg.ChainActs || cs.NextDay > DayNumber) continue;
                EventCard c = Cfg.GetChainCard(cs.Id, cs.Act);
                if (c == null) continue;
                PendingCard = c;
                AddLog("【剧情】" + c.Title + "，得做个决定了");
                return;
            }
        }

        // 链卡结算后推进幕次；A/B/C 分别对应老周/陈老板/刘站长
        private void AdvanceChain(EventCard card)
        {
            string cid = Cfg.ChainIdFromCard(card.Id);
            for (int i = 0; i < Chains.Count; i++)
            {
                if (Chains[i].Id != cid) continue;
                ChainState cs = Chains[i];
                int npc = cid == "A" ? 0 : (cid == "B" ? 1 : 2);
                NpcGain(npc, 3);
                cs.Act++;
                cs.NextDay = DayNumber + Cfg.ChainGap;
                if (cs.Act >= Cfg.ChainActs)
                {
                    cs.Done = true;
                    ChainsDone++;
                    Reputation += 2;
                    Unlock("story1");
                    AddLog("【剧情】「" + Cfg.ChainName[System.Array.IndexOf(Cfg.ChainId, cid)] + "」告一段落，声誉 +2");
                }
                return;
            }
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

                p.Hunger -= 0.028 * dt * SeasonHungerMul;
                if (p.Hunger < 0) p.Hunger = 0;

                // 自动喂料机按等级维持饥饿度；没有机器时靠人手，只在栏里人盯得住的数量内自动喂。
                // 离线期间按有料即喂处理：挂机游戏不该因为玩家关掉窗口而饿死猪。
                int feederLv = AutoFeeder;
                bool manual = false;
                if (offline) feederLv = Math.Max(AutoFeeder, 1);
                else if (feederLv == 0 && Pigs.Count <= CareLimit) { feederLv = 1; manual = true; }
                // 买的自动喂料机只喂到设定档位；没机器时人手只管「别饿坏」，不追求喂饱
                if (feederLv > 0 && p.Hunger < (manual ? 45.0 : 96.0))
                {
                    double target = 55.0 + feederLv * 8.0;
                    if (manual && BestFeederSkill > 0) target = 60.0 + BestFeederSkill * 10.0;
                    if (target > 96) target = 96;
                    if (p.Hunger < target)
                    {
                        double need = (target - p.Hunger) * 0.25;
                        // 料肉比：越往育肥后期，长同样的肉越费料；配方越差越费料
                        double ratio = b.GrowthPerDay / 7.0;
                        if (ratio < 0.6) ratio = 0.6;
                        if (ratio > 1.4) ratio = 1.4;
                        need *= Cfg.FeedPerGain(ratio) * RecipeFcr * StaffFcrMul * (manual ? 0.34 : 0.34 / ManualCareLimit) * SeasonFeedMul;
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
                double phaseMul = Cfg.GrowthMul(p.Weight / b.TargetWeight) * RecipeGrowth * p.GrowthGene * p.TraitGrowth * Farm.GrowthMul * SeasonGrowthMul * p.HybridGrowth;
                if (p.Weight > b.TargetWeight * 1.15) phaseMul = 0;
                p.Weight += b.GrowthPerDay / Cfg.MinutesPerDay * dt * f * phaseMul;
                double cap = b.TargetWeight * 1.15;
                if (p.Weight > cap) p.Weight = cap;
                p.AgeDays += dt / Cfg.MinutesPerDay;
                if (p.VaxDaysLeft > 0) p.VaxDaysLeft -= dt / Cfg.MinutesPerDay;
                if (p.InsuredDaysLeft > 0) p.InsuredDaysLeft -= dt / Cfg.MinutesPerDay;
                if (p.SemenCooldown > 0) p.SemenCooldown -= dt / Cfg.MinutesPerDay;

                if (p.Sick && p.Health < 45)
                {
                    // 病得久了才真的掉膘：一头猪染病几天，之前喂的料就白喂了一大截
                    p.Weight -= b.GrowthPerDay / Cfg.MinutesPerDay * dt * 0.30 * p.TraitFatLoss;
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
                    InsurePay(p, "病弱死亡");
                    if (p.PregnantDaysLeft > 0) AddLog("怀胎的「" + p.Name + "」倒下了，这一胎没能保住");
                    continue;
                }

                if (!p.Sick)
                {
                    // 每天发病概率：脏圈会成倍放大，兽医站和疫苗往下压
                    double pDay = 0.015 + (100.0 - Cleanliness) / 100.0 * 0.300;
                    if (p.Hunger < 30) pDay += 0.012;
                    pDay -= Clinic * 0.004;
                    if (p.VaxDaysLeft > 0) pDay *= 0.35;
                    // 性格与体质基因：结实的扛病，急躁的爱闹毛病
                    pDay *= p.TraitSick * (2.0 - p.BodyGene) * SeasonSickMul * StaffSickMul * p.HybridSickMul * ChalSickMul * NpcSickMul;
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
                        int lo, hi;
                        Cfg.Litter(p.Breed, Rnd, out lo, out hi);
                        int n = lo + Rnd.Next(hi - lo + 1);
                        if (births == null) births = new List<Pig>();
                        for (int k = 0; k < n; k++)
                        {
                            if (Pigs.Count + births.Count >= Capacity) break;
                            string kidBreed = RagBabyBreed(p.Breed);
                            Pig baby = Pig.Create(NextId, kidBreed, Rnd, true);
                            NextId++;
                            // 先记下妈：不管爹找不找得到，血脉都不能是空的
                            baby.ParentId = p.Id;
                            // 血脉：她认定的那头公猪就是父亲（哪怕已经不在栏里），孩子的底子往父母身上靠，再带一点自己的运气
                            Pig sire = null;
                            for (int s = 0; s < Pigs.Count; s++) if (p.PartnerId > 0 && Pigs[s].Id == p.PartnerId) { sire = Pigs[s]; break; }
                            if (sire == null && p.PartnerId > 0)
                            {
                                // 爹可能已经被卖掉/偷走了：这时靠配种时留存的父系基因造一头「影子公猪」，
                                // 血脉和基因都不该因为一头猪离栏而凭空消失
                                double sg, sb, sm;
                                TakeSire(p.PartnerId, out sg, out sb, out sm);
                                Pig ghost = Pig.Create(0, p.Breed, Rnd, false);
                                string savedName;
                                ghost.Name = SireNames.TryGetValue(p.PartnerId, out savedName) ? savedName : "上任公猪";
                                ghost.GrowthGene = sg; ghost.BodyGene = sb; ghost.MeatGene = sm;
                                ghost.Id = p.PartnerId;
                                ghost.Male = true;
                                sire = ghost;
                            }
                            if (sire == null)
                                for (int s = 0; s < Pigs.Count; s++)
                                    if (Pigs[s].Id != p.Id && Pigs[s].Male && Pigs[s].IsBoarReady && (sire == null || Pigs[s].Id < sire.Id)) sire = Pigs[s];
                            Inherit(baby, sire, p);
                            // 杂交优势：父母不同品种记二元；杂交母猪配杜洛克出三元
                            if (sire != null && sire.Breed != p.Breed)
                            {
                                baby.Hybrid = (p.Hybrid >= 1 && sire.Breed == "杜洛克") ? 2 : 1;
                                if (baby.Hybrid >= 2) Unlock("hybrid1");
                            }
                            TrackLine(baby, sire, p, IsInbred(sire, p));
                            LastNursery.Add("「" + baby.Name + "」" + kidBreed + "，母亲「" + p.Name + "」");
                            if (LastNursery.Count > 6) LastNursery.RemoveAt(0);
                            p.Log("产下 " + baby.Name + "（潜力 " + baby.StarText + "）");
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
                    ArchivePig(deaths[i]);
                    Pigs.Remove(deaths[i]);
                    TotalDied++;
                    AddLog("「" + deaths[i].Name + "」没能挺过来，损失一头 " + deaths[i].Breed);
                }
            }

            // 猪崽下地要等「这一天」走完；卡在手上就先记账，翻完卡再落栏
            // 一有猪崽就先落栏：翻卡的时候猪崽也要在栏里，否则玩家看着空栏干等一天
            if (births != null)
            {
                dayBorn += births.Count;
                AddLog("母猪产仔，新增 " + births.Count + " 头小猪崽");
                for (int i = 0; i < births.Count; i++) Pigs.Add(births[i]);
                CheckAchievements();
            }

            // 卡在手上就等于全场等着：日子不往下走，脏圈和冷库损耗也一起停。
            // 但离线结算不能停——中途挂卡会把后面所有日子的利息/工资/季节全吞掉，
            // 所以离线时即时按「最稳」自动决策，让日子继续流。
            if (PendingCard != null)
            {
                if (!offline) return;
                AutoResolveCard();
                if (PendingCard != null) return;
            }

            // 清粪机没升级时，人手每天能维持基本卫生；升级后才是净收益
            // 人手每天能维持一段基本卫生，超过自动照看上限就得靠清粪机
            double cleanDrop = (1.8 + 1.1 * Pigs.Count) / Cfg.MinutesPerDay * dt * SeasonCleanMul;
            Cleanliness -= cleanDrop;
            // 人手能维持的基础卫生比自流的脏得快，机器才是净收益
            if (Pigs.Count <= CareLimit) Cleanliness += 1.4 / Cfg.MinutesPerDay * dt;
            Cleanliness += AutoClean * 4.0 / Cfg.MinutesPerDay * dt;
            if (Cleanliness > 100) Cleanliness = 100;
            if (Cleanliness < 0) Cleanliness = 0;

            // 冷库不是保险箱：机器一天不停在转，白条也在慢慢走味
            if (ColdKg > 0) ColdKg -= Cfg.ColdRot / Cfg.MinutesPerDay * dt;
            if (ColdKg < 0) ColdKg = 0;

            if (dayAfter != dayBefore) NewDay();
        }

        // 后代基因 = 父母均值 + ±0.05 的扰动，向中间回归，不会一代比一代疯涨
        private void Inherit(Pig child, Pig sire, Pig dam)
        {
            bool kin = IsInbred(sire, dam);
            double noise = kin ? 0.11 : 0.05;
            child.GrowthGene = Mix(sire == null ? 1.0 : sire.GrowthGene, dam.GrowthGene, noise);
            child.BodyGene = Mix(sire == null ? 1.0 : sire.BodyGene, dam.BodyGene, noise);
            child.MeatGene = Mix(sire == null ? 1.0 : sire.MeatGene, dam.MeatGene, noise);
            if (kin) { child.GrowthGene *= 0.93; child.BodyGene *= 0.93; }
            child.Personality = Rnd.Next(100) < 50 && sire != null ? sire.Personality : dam.Personality;
            child.Name = (sire == null ? child.Name : sire.Name.Substring(0, 1)) + dam.Name.Substring(dam.Name.Length - 1);
            child.ParentId = dam.Id;
            if (sire != null)
            {
                child.SireId = sire.Id;
                if (sire.Id > 0) KeepSire(sire);
                child.HealthLog.Add("父亲 " + sire.Name + "，母亲 " + dam.Name);
                dam.Log("与 " + sire.Name + " 生了 " + child.Name);
                sire.Log("与 " + dam.Name + " 生了 " + child.Name);
            }
            else child.HealthLog.Add("母亲 " + dam.Name + "，父系不详");
        }

        // 配过种的公猪记下基因：猪离栏（卖掉、被偷）之后，母猪肚子里这一胎照样认得它的爹
        public Dictionary<int, double[]> SireGenes = new Dictionary<int, double[]>();
        public Dictionary<int, string> SireNames = new Dictionary<int, string>();

        public void KeepSire(Pig boar)
        {
            if (boar == null || boar.Id <= 0) return;
            SireGenes[boar.Id] = new double[] { boar.GrowthGene, boar.BodyGene, boar.MeatGene };
            if (!string.IsNullOrEmpty(boar.Name)) SireNames[boar.Id] = boar.Name;
            if (SireGenes.Count > 64) SireGenes.Clear();   // 老账本别无限长，清掉重来最省事
        }

        public void TakeSire(int id, out double g, out double b, out double m)
        {
            double[] v;
            if (id > 0 && SireGenes.TryGetValue(id, out v) && v != null && v.Length >= 3) { g = v[0]; b = v[1]; m = v[2]; }
            else { g = 1.0; b = 1.0; m = 1.0; }
        }

        private double Mix(double a, double b, double jitter)
        {
            double v = (a + b) / 2.0 + (Rnd.NextDouble() - 0.5) * jitter * 2.0;
            if (v < 0.85) v = 0.85;
            if (v > 1.15) v = 1.15;
            return v;
        }

        // 近亲：同一个父亲或同一头母猪生的，再配上就往下掉
        public bool IsInbred(Pig boar, Pig sow)
        {
            if (boar == null || sow == null) return false;
            if (boar.Id == sow.Id) return true;
            if (boar.SireId == sow.Id || boar.ParentId == sow.Id) return true;             // 母猪是公猪的爹妈
            if (sow.SireId == boar.Id || sow.ParentId == boar.Id) return true;             // 公猪是母猪的爹妈
            if (boar.SireId > 0 && boar.SireId == sow.SireId) return true;                 // 同父
            if (sow.ParentId > 0 && sow.ParentId == boar.ParentId) return true;            // 同母
            return false;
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
            sow.PartnerId = boar.Id;
            KeepSire(boar);
            boar.Log("被拉去配种，对方 " + sow.Name);
            sow.Log("与 " + boar.Name + " 配上了");
            // 近亲不再一刀切：血缘太近也配得成，但后代底子会往下掉
            string warn = IsInbred(boar, sow) ? "（近亲，后代容易退化）" : "";
            AddLog("【配种】「" + boar.Name + "」×「" + sow.Name + "」" + warn + "，6 天后产仔（花费 " + Cfg.Money(cost) + "）");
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
            if (DayNumber > Cfg.SeasonDays * 4) Unlock("year1");
            if (FuturesDone >= 1) Unlock("hedge1");
            if (InsPayouts >= 1) Unlock("inspay");
            if (LoanTotalBorrowed > 0 && LoanPrincipal <= 0) Unlock("debtfree");
            if (StaffHired >= 1) Unlock("boss1");
            if (FeederCount >= 3 && VetCount >= 2 && ManagerSkill > 0) Unlock("fullstaff");
            if (ProcessDone >= 1) Unlock("process1");
            if (ManureLv >= 4) Unlock("biogas");
            if (BrandSold) Unlock("brand");
            if (LineDone.Count >= 1) Unlock("line1");
            if (SemenCount >= 1) Unlock("semen1");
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
            for (int i = 0; i < Cfg.AllBreeds.Count; i++)
            {
                if (Reputation >= Cfg.AllBreeds[i].UnlockRep) pool.Add(Cfg.AllBreeds[i].Name);
            }
            if (pool.Count == 0) return motherBreed;
            return pool[Rnd.Next(pool.Count)];
        }

        // 每天推一次报价：日子往后走，价格往下掉；暴雪封路时一辆车都不会来
        private void WalkOffers()
        {
            if (Offers == null) Offers = new List<Offer>();
            if (OfferHistory == null) OfferHistory = new List<string>();
            // 行情每天小幅摆动：早卖不一定赚，但拖着不卖就是在赌
            OfferDrift = 1.0 + (Rnd.NextDouble() - 0.5) * Cfg.MagSwing * 2.0;

            for (int i = Offers.Count - 1; i >= 0; i--)
            {
                Offer o = Offers[i];
                o.DaysLeft--;
                if (o.DaysLeft <= 0)
                {
                    if (o.Contract)
                    {
                        // 合同到期没交货：猪白压了，声誉也跟着掉
                        int stuck = 0;
                        for (int j = 0; j < Pigs.Count; j++) { if (Pigs[j].Reserved) { Pigs[j].Reserved = false; stuck++; } }
                        ContractBroken++;
                        Reputation -= Cfg.ContractKillRep;
                        if (Reputation < 0) Reputation = 0;
                        AddLog("【合同】" + o.BuyerName + " 到期没等到货，合同黄了，声誉 -" + Cfg.ContractKillRep.ToString("0") + "，栏里 " + stuck + " 头解锁");
                    }
                    else
                    {
                        AddLog("【收猪】" + o.BuyerName + " 等不到猪，走了");
                    }
                    Offers.RemoveAt(i);
                    continue;
                }
                // 剩最后一天，人会往下砸价
                if (o.DaysLeft == 1) OfferDrift *= (1.0 - Cfg.MagDip);
            }

            RefreshEligible();

            if (StormDaysLeft > 0) return;
            if (LockdownDaysLeft > 0) return;
            if (Pigs.Count <= 0) return;
            if (Offers.Count >= Cfg.MaxOffers) return;
            if (Rnd.NextDouble() > Cfg.OfferChance) return;
            AddOffer();
        }

        // 按权重抽一个上门买家，声不够的先不露面
        public Offer AddOffer()
        {
            if (Offers == null) Offers = new List<Offer>();
            double total = 0;
            for (int i = 0; i < Cfg.OfferTypes.Length; i++)
            {
                if (Reputation >= Cfg.OfferTypes[i].Rep) total += Cfg.OfferTypes[i].Weight;
            }
            if (total <= 0) return null;

            double roll = Rnd.NextDouble() * total;
            OfferType pick = null;
            for (int i = 0; i < Cfg.OfferTypes.Length; i++)
            {
                OfferType t = Cfg.OfferTypes[i];
                if (Reputation < t.Rep) continue;
                roll -= t.Weight;
                if (roll <= 0) { pick = t; break; }
            }
            if (pick == null) pick = Cfg.OfferTypes[0];

            Offer o = new Offer(pick);
            o.Eligible = 0;
            for (int i = 0; i < Pigs.Count; i++) if (o.Accepts(Pigs[i])) o.Eligible++;
            if (o.Eligible <= 0) return null;
            o.MaxDays = pick.MinDays + Rnd.Next(pick.MaxDays - pick.MinDays + 1);
            o.DaysLeft = o.MaxDays;
            o.MinCount = pick.MinCount;
            // 合同保底价：签单当天按行情定死，之后行情跌了也照这个价收
            if (pick.Contract) o.TargetPrice = Cfg.PricePerKgBase * (1.0 + Reputation * 0.005) * MarketPrice * pick.Mul;

            Offers.Add(o);
            AddLog("【收猪】" + o.BuyerName + " 上门收" + o.KindName + "，每公斤 " + Cfg.Money2(OfferRate(o)) + "，留 " + o.DaysLeft + " 天");
            return o;
        }

        // 采购单：别人上门买小猪、种公猪、后备母猪
        private void WalkPurchase()
        {
            if (PurchaseDaysLeft > 0)
            {
                PurchaseDaysLeft--;
                if (PurchaseDaysLeft <= 0)
                {
                    AddLog("【求购】没人来拉货，这张采购单作废了");
                    PurchaseTypeId = "";
                }
                return;
            }
            if (StormDaysLeft > 0) return;
            if (LockdownDaysLeft > 0) return;
            if (Rnd.Next(100) >= Cfg.PurchaseChance) return;

            PurchaseType[] all = Cfg.PurchaseTypes;
            for (int i = 0; i < all.Length; i++)
            {
                PurchaseType t = all[i];
                if (Reputation < t.RepNeed) continue;
                int n = 0;
                for (int j = 0; j < Pigs.Count; j++) { if (t.Accepts(Pigs[j])) n++; }
                if (n <= 0) continue;
                if (Rnd.NextDouble() > 0.5) continue;
                PurchaseTypeId = t.Id;
                PurchaseMaxDays = Cfg.PurchaseKeep;
                PurchaseDaysLeft = PurchaseMaxDays;
                AddLog("【求购】" + t.Buyer + "，想买 " + t.Name + "，留下采购单 " + PurchaseMaxDays + " 天");
                return;
            }
        }

        private void NewDay()
        {
            double upkeep = (2.0 + Cfg.UpkeepPerPig * Pigs.Count) * StageUpkeepMul * Farm.UpkeepMul;
            upkeep *= 1.0 - Cfg.ManagerUpkeepPerSkill * ManagerSkill;
            if (upkeep > Money) upkeep = Money;
            Pay(upkeep);
            YearUpkeepCost += upkeep;

            if (dayProfit > BestDayProfit) BestDayProfit = dayProfit;
            CloseDayReport();

            // 暴雪封路的日子里，外面的车进不来，自家料车也出不去，猪圈跟着脏
            if (StormDaysLeft > 0)
            {
                StormDaysLeft--;
                Cleanliness -= 3.0;
                if (Cleanliness < 0) Cleanliness = 0;
                if (StormDaysLeft <= 0) AddLog("【天气】雪停了，路通了，收猪的车和料车都能进村了");
            }

            if (!Settled)
            {
                SettleDays += 1;
                if (SettleDays >= Cfg.MoveSettleDays)
                {
                    Settled = true;
                    AddLog("【选址】" + Farm.Name + "这地方算是熟人了，猪价回到正常水平");
                }
            }

            WalkManure();
            WalkContract();
            WalkMarket();
            WalkFeed();
            WalkOffers();
            WalkPurchase();
            WalkDisease();
            WalkCoverup();
            WalkLoan();
            WalkFutures();
            WalkStaff();
            WalkProcess();
            WalkRivals();

            // 年结：跨过 160 天就出年报、办猪王大赛
            if (YearNumber != LastYear) CloseYear();
            CheckChallengeOver();
            WalkNpc();
            WalkChains();

            // 换季日志：一年 160 天，四季各 40 天
            if (SeasonIndex != LastSeason)
            {
                LastSeason = SeasonIndex;
                AddLog("【季节】进入" + SeasonName + "季。" + SeasonHint());
            }
            if (LockdownDaysLeft > 0)
            {
                LockdownDaysLeft--;
                if (LockdownDaysLeft <= 0) AddLog("【防疫】解封了，收猪的车又能进村了");
            }

            if (EventDaysLeft > 0)
            {
                EventDaysLeft--;
                if (EventDaysLeft <= 0) EndEvent();
            }
            else
            {
                if (DiseaseDaysLeft <= 0 && Rnd.NextDouble() < 0.6) TriggerEvent();
            }

            // 事件卡：跟行情波动不是一回事，是有人递了张纸过来，要你当场挑一个
            if (PendingCard == null && DiseaseDaysLeft <= 0 && EventDaysLeft <= 0
                && CardChance > 0 && Rnd.NextDouble() < CardChance)
            {
                if (DrawCard()) AddLog("【事件】" + PendingCard.Title + "，得做个决定了");
            }
            else if (PendingCard == null)
            {
                CardChance = Math.Min(CardChance + 0.06, 1.0);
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

        // 代养订单按天结：付今天这份钱，然后倒计时，到期就续下一期
        // ---- 事件卡 ----
        // 每天出卡的概率：出了卡就降下来，连续空转就慢慢涨回去，免得几十天不见一张
        public double CardChance = 0.12;

        // 卡在手上时游戏是停住的：天数不往前走，猪也不长，等你把这一张翻完
        public bool Paused { get { return PendingCard != null; } }

        public bool CardWaiting { get { return PendingCard != null; } }

        // 出卡：条件够（声誉/存栏）且最近没翻过，先只写进 PendingCard，等玩家做决定
        private bool DrawCard()
        {
            EventCard[] all = Cfg.AllCards.ToArray();
            int total = 0;
            for (int i = 0; i < all.Length; i++) total += all[i].Weight;
            if (total <= 0) return false;
            int roll = Rnd.Next(total);
            EventCard pick = null;
            for (int i = 0; i < all.Length; i++)
            {
                roll -= all[i].Weight;
                if (roll < 0) { pick = all[i]; break; }
            }
            if (pick == null) return false;
            if (Reputation < pick.RepMin) return false;
            if (Pigs.Count < pick.PigsMin) return false;
            if (CardsDrawn.Contains(pick.Id)) return false;
            PendingCard = pick;
            CardChance = 0.06;
            return true;
        }

        // 调试/探针用：直接把某一张卡挂到手上（不掷骰子，不管门槛）
        public void ChooseCard(string id)
        {
            EventCard c = Cfg.GetCard(id);
            if (c != null) PendingCard = c;
        }

        public EventChoice Choice(int index)
        {
            if (PendingCard == null) return null;
            if (index < 0 || index >= PendingCard.Choices.Length) return null;
            return PendingCard.Choices[index];
        }

        // 这个选项实际要花多少钱（正数为花出去）
        public double ChoiceCost(EventChoice c)
        {
            if (c == null || c.Money >= 0) return 0;
            double pay = -c.Money;
            if (pay > Money) pay = Money;
            return pay;
        }

        // 这个选项最多能进多少钱（按存栏价值折算，随行就市）
        public double ChoiceGain(EventChoice c)
        {
            if (c == null || c.Money <= 0) return 0;
            double baseV = 0;
            for (int i = 0; i < Pigs.Count; i++) baseV += Pigs[i].Info.PigletPrice;
            return baseV * c.Money;
        }

        // 结算玩家挑的那一项：钱、声誉、行情、期限，一次性定下来
        public void ResolveCard(int index)
        {
            EventCard card = PendingCard;
            EventChoice c = Choice(index);
            if (card == null || c == null) return;
            PendingCard = null;

            CardsSeen++;
            if (!CardsDrawn.Contains(card.Id)) CardsDrawn.Add(card.Id);

            double gain = ChoiceGain(c);
            if (gain > 0) Earn(gain);
            double cost = ChoiceCost(c);
            if (cost > 0) Pay(cost);
            Reputation += c.Rep;
            if (Reputation < 0) Reputation = 0;

            if (c.MarketMul != 1.0) MarketPrice = Clamp(MarketPrice * c.MarketMul, Cfg.MarketMin, Cfg.MarketMax);
            if (c.MeatMul != 1.0 || c.PigletMul != 1.0)
            {
                EndEvent();
                MeatMul = c.MeatMul;
                PigletMul = c.PigletMul;
                EventDaysLeft = c.EventDays;
                if (EventDaysLeft < 1) EventDaysLeft = 1;
            }
            if (c.Clean != 0) Cleanliness = Math.Max(0, Math.Min(100, Cleanliness + c.Clean));
            if (c.Vaccine > 0) Vaccine += c.Vaccine;
            if (c.Epidemic != null) StartEpidemic(c.Epidemic);

            AddLog("【事件】" + card.Title + "：" + c.Label);
            if (!string.IsNullOrEmpty(c.Result)) AddLog("　　" + c.Result);
            if (Cfg.IsChainCard(card.Id)) AdvanceChain(card);
            CheckAchievements();
        }

        // 离线跑回来的第二天如果有人递卡，就替玩家选「最稳」的那一项，不然游戏会卡住等人
        public void AutoResolveCard()
        {
            if (PendingCard == null) return;
            int pick = 0;
            double best = double.MinValue;
            for (int i = 0; i < PendingCard.Choices.Length; i++)
            {
                EventChoice c = PendingCard.Choices[i];
                double v = c.Rep * 10 + (c.Money > 0 ? c.Money * 0.3 : c.Money * 0.05);
                if (v > best) { best = v; pick = i; }
            }
            ResolveCard(pick);
        }

        private void WalkContract()
        {
            if (!Contracted) return;
            double pay = ContractDaily;
            if (pay > 0)
            {
                Earn(pay);
                TotalEarned += pay;
                ContractPaid += pay;
            }
            ContractDaysLeft--;
            if (ContractDaysLeft > 0) return;

            int taken = 0;
            for (int i = Pigs.Count - 1; i >= 0; i--)
            {
                Pig p = Pigs[i];
                if (!p.Reserved) continue;
                p.Reserved = false;
                if (p.IsMature) { ArchivePig(p); Pigs.Remove(p); taken++; }
            }
            ContractPigs.Clear();
            ContractDone++;
            Reputation += 3;
            if (Pigs.Count > 0 && Reputation >= Cfg.ContractRepMin)
            {
                ContractDaysLeft = Cfg.ContractDays;
                for (int i = 0; i < Pigs.Count; i++)
                {
                    Pigs[i].Reserved = true;
                    ContractPigs.Add(Pigs[i].Id);
                }
                AddLog("【生意】代养交猪 " + taken + " 头，合同续上下一期，栏里 " + ContractPigs.Count + " 头继续替集团养");
            }
            else
            {
                AddLog("【生意】代养合同到期结清，集团把 " + taken + " 头达标猪拉走了");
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
            // 秋收新粮上市：玉米/麦麸的目标价下探（现实里新粮集中上市压价）
            if (SeasonIndex == 2 && (id == "corn" || id == "bran")) target *= Cfg.AutumnCornDip;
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

        // 疫情不是一天拍死，而是连着几天在栏里扩散。
        // 现实里决定扩散快慢的就这几件事：清洁度、兽医站、隔离、封场、消毒药够不够。
        private void SpreadOutbreak()
        {
            double baseP = 0.12 + (100.0 - Cleanliness) / 100.0 * 0.12;
            double guard = 1.0 - Clinic * 0.15;
            if (guard < 0.35) guard = 0.35;
            if (BioIsolate) guard *= 0.65;
            if (BioLockdown) guard *= 0.45;
            guard *= StaffShieldMul;   // 兽医在场，扩散再压一道
            // 消毒药库存见底，猪场就是在裸奔
            if (Disinfect > 0) { guard *= 0.60; Disinfect = Math.Max(0, Disinfect - 1.5); }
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

            // 没有隔离栏的散户做法：病猪和健康猪还挤在一起，额外再传一轮
            if (!BioIsolate && hit > 0)
            {
                int again = 0;
                for (int i = 0; i < Pigs.Count; i++)
                {
                    Pig p2 = Pigs[i];
                    if (p2.Sick || p2.VaxDaysLeft > 0) continue;
                    if (Rnd.NextDouble() < p * 0.40) { p2.Sick = true; TotalSickEver++; again++; }
                }
                if (again > 0) AddLog("【疫情】没有隔离栏，病猪和好猪挨着，又倒下 " + again + " 头");
            }
        }

        // ================= 环保：粪污、处理设施、抽检 =================

        // 粪是天天在产的：存栏越多、设施越差，积得越快；没超能力时慢慢消纳掉
        private void WalkManure()
        {
            double made = Pigs.Count * Cfg.ManurePerPig;
            double cap = ManureCap * Cfg.ManurePerPig;
            // v2.2 循环收入：设施每天消纳的粪转有机肥；沼气池额外发电（补贴性收入）
            if (ManureLv > 0)
            {
                double processed = Math.Min(made, cap);
                FertKg += processed * Cfg.FertYield * (ManureLv >= 4 ? 1.3 : 1.0);
                if (ManureLv >= 4)
                {
                    double biogas = Math.Min(Pigs.Count, Cfg.BiogasCap) * Cfg.BiogasPerPig;
                    if (biogas > 0) { Earn(biogas); BiogasEarn += biogas; }
                }
            }
            if (ManureLv > 0 && made <= cap)
            {
                // 装得下就当场消化掉，粪池只留一层底
                Manure *= 0.5;
                if (Manure < 1.0) Manure = 0;
            }
            else
            {
                double keep = cap * 0.5;
                Manure += made - cap;
                if (Manure < keep) Manure = keep;
            }
            if (Manure > 4000) Manure = 4000;

            // 排污口脏了，圈里也跟着脏：粪越积，清洁度自然掉得越快
            if (ManureOver > 0)
            {
                Cleanliness -= ManureOver * 0.8;
                if (Cleanliness < 0) Cleanliness = 0;
            }

            if (StopDaysLeft > 0)
            {
                StopDaysLeft--;
                if (StopDaysLeft <= 0) AddLog("【环保】整顿期满，复产了");
            }

            CheckDaysLeft--;
            if (CheckDaysLeft > 0)
            {
                if (CheckDaysLeft == Cfg.ManureWarnDays && ManureOver > 0)
                    AddLog("【环保】" + Cfg.ManureWarnDays + " 天后有人来抽查排污口，粪污现在处理不过来");
                return;
            }

            CheckDaysLeft = HasTrait("环保重点户") ? Cfg.ChalCheckEvery : Cfg.ManureCheckEvery;
            RunInspection();
        }

        // 抽检：超标越多越容易被抓；没设施又满栏，等于天天在赌
        private void RunInspection()
        {
            TotalChecks++;
            double over = ManureOver;
            if (over <= 0)
            {
                CleanInspections++;
                Manure *= 0.8;
                NpcGain(3, Cfg.NpcDealGain);
                AddLog("【环保】抽检通过，排污口干净，记录在册");
                CheckAchievements();
                return;
            }

            double risk = over * Cfg.ManureRiskPerUnit - 0.1;
            if (Cleanliness > 70) risk -= 0.1;
            if (risk < 0.15) risk = 0.15;
            if (risk > 0.95) risk = 0.95;

            if (Rnd.NextDouble() >= risk)
            {
                CleanInspections++;
                NpcGain(3, Cfg.NpcDealGain);
                AddLog("【环保】抽检勉强过关，可粪污已经处理不过来了，再接一次就不一定了");
                return;
            }

            double fine = Cfg.ManureFine + Pigs.Count * Cfg.ManureFinePerPig;
            fine = Math.Round(fine * (1.0 + over) / 100.0) * 100.0;
            fine *= NpcFineMul;
            if (fine > Money) fine = Money;
            Pay(fine);
            YearFineCost += fine;
            TotalFines++;
            TotalFinePay += fine;
            StopDaysLeft = Cfg.ManureStopDays;
            Reputation -= 3;
            if (Reputation < 0) Reputation = 0;
            Manure *= 0.35;
            AddLog("【环保】排污口被查，罚 " + Cfg.Money(fine) + "，停产整顿 " + Cfg.ManureStopDays + " 天，声誉受了影响");
        }

        // 停产整顿期间不许卖猪：猪在圈里照吃，钱进不来
        public string MovePen
        {
            get
            {
                if (Stopped) return "环保整顿还剩 " + StopDaysLeft + " 天，猪卖不出去";
                return null;
            }
        }

        // 疫情爆发：先抽一个病种，再按防疫水平决定第一波倒几头
        public void StartEpidemic(string reason)
        {
            if (Pigs.Count == 0) { DiseaseId = ""; DiseaseDaysLeft = 0; DiseaseTotalDays = 0; return; }
            DiseaseType d = Cfg.Diseases[Rnd.Next(Cfg.Diseases.Length)];
            DiseaseId = d.Id;
            DiseaseTotalDays = 3 + Rnd.Next(4);
            DiseaseDaysLeft = DiseaseTotalDays;

            // 防疫做得好的场子，只倒一两头；裸奔的场子一倒一片
            double shield = 0.35;
            if (BioIsolate) shield *= 0.7;
            if (BioLockdown) shield *= 0.6;
            if (Disinfect > 0) shield *= 0.65;
            if (Suit > 0) shield *= 0.85;
            // 选址带来的病风险：山区潮湿、城郊过路车多，防护墙就得薄一层
            shield /= Farm.DiseaseMul;
            shield *= StaffShieldMul;   // 兽医在场，中招率再压一道
            int hit = 0;
            for (int i = 0; i < Pigs.Count; i++)
            {
                Pig p = Pigs[i];
                if (p.VaxDaysLeft > 0) continue;
                double pr = (0.25 + (100.0 - p.Health) / 400.0) * shield * 3.0;
                // 卡还在手上等人做决定时，别让一场疫情先把人掏空
                if (p.IsMature) pr *= 0.5;
                if (Rnd.NextDouble() < pr) { p.Sick = true; TotalSickEver++; hit++; }
            }
            if (hit == 0)
            {
                // 疫苗筑起的墙挡住了第一波，但这病没走——病种已经落地，就看免疫期撑不撑得住
                AddLog("【防疫】打过疫苗的猪挡住了第一波" + d.Name + "，可这病还在场里没走");
                return;
            }

            AddLog("【疫情】" + d.Name + "！" + reason + "，本场 " + hit + " 头发病，预计拖 " + DiseaseDaysLeft + " 天");
            AddLog("【防疫】赶紧决定：上报防疫部门（按比例扑杀 + 补偿），还是自己用药压着（赌不被查到）");
        }

        // ================= 防疫：物资、设施、上报 / 压栏 =================

        public DiseaseType Disease { get { return Cfg.GetDisease(DiseaseId); } }
        public bool HasDisease { get { return Disease != null; } }

        public double SupplyCount(string id)
        {
            if (id == "disinfect") return Disinfect;
            if (id == "vaccine") return Vaccine;
            if (id == "suit") return Suit;
            if (id == "test") return TestKit;
            return 0;
        }

        public void AddSupply(string id, double n)
        {
            if (id == "disinfect") Disinfect += n;
            else if (id == "vaccine") Vaccine += n;
            else if (id == "suit") Suit += n;
            else if (id == "test") TestKit += n;
        }

        // 买一份物资：单价 × 一份的数量
        public string BuySupply(string id)
        {
            SupplyType s = Cfg.GetSupply(id);
            if (s == null) return "没有这种物资";
            double cost = s.Price * s.PackSize;
            if (Money < cost) return "买" + s.Name + "要 " + Cfg.Money(cost) + "，钱不够";
            Pay(cost);
            AddSupply(id, s.PackSize);
            AddLog("【防疫】买了 " + s.PackSize.ToString("0") + " 份" + s.Name + "，花了 " + Cfg.Money(cost));
            return null;
        }

        public string BuyBioFacility(int kind)
        {
            double cost = kind == 1 ? Cfg.BioIsolatePrice : Cfg.BioLockdownPrice;
            string name = kind == 1 ? "隔离栏" : "封场围栏";
            if (kind == 1 && BioIsolate) return "已经有隔离栏了";
            if (kind == 2 && BioLockdown) return "已经建有封场围栏";
            if (Money < cost) return "建" + name + "要 " + Cfg.Money(cost) + "，钱不够";
            Pay(cost);
            if (kind == 1) BioIsolate = true; else BioLockdown = true;
            AddLog("【防疫】" + name + "建好了，疫病扩散会明显慢下来");
            return null;
        }

        // 消毒：消耗消毒药，换来清洁度回升与几天的感染率下降
        public string DisinfectFarm()
        {
            if (Disinfect < 4) return "消毒药不够了（要 4 公斤），先去防疫物资买";
            if (Pigs.Count == 0) return "栏里还没有猪";
            Disinfect -= 4;
            Cleanliness += 25;
            if (Cleanliness > 100) Cleanliness = 100;
            for (int i = 0; i < Pigs.Count; i++)
            {
                if (!Pigs[i].Sick && Pigs[i].Health < 100) Pigs[i].Health += 4;
            }
            AddLog("【防疫】全场带猪消毒，用了 4 公斤消毒药，清洁度回到 " + Cleanliness.ToString("0") + "%");
            return null;
        }

        // 打疫苗：用库存里的疫苗，而不是凭空花钱
        public string VaccinateAll()
        {
            if (Pigs.Count == 0) return "栏里还没有猪";
            if (Vaccine < Pigs.Count) return "疫苗不够：还差 " + (Pigs.Count - (int)Vaccine) + " 支";
            Vaccine -= Pigs.Count;
            for (int i = 0; i < Pigs.Count; i++) Pigs[i].VaxDaysLeft = VaxDays;
            AddLog("【防疫】全场免疫，" + Pigs.Count + " 头猪打了疫苗，" + VaxDays.ToString("0") + " 天内不易感染");
            return null;
        }

        // 封场：停止一切外来车辆与人进出，扩散骤降，但这几天没人收猪
        public string Lockdown()
        {
            if (LockdownDaysLeft > 0) return "已经在封场了（还剩 " + LockdownDaysLeft + " 天）";
            if (!BioLockdown) return "还没建封场围栏（设施里可以建）";
            if (Suit < 4) return "隔离服不够（要 4 套），封场期间进出都得穿";
            Suit -= 4;
            LockdownDaysLeft = 5;
            StampEpidemic();
            AddLog("【防疫】封场 5 天：外来车人一律不进，收猪的也别来了");
            return null;
        }

        // 发现第一头病猪时，留下一天让你决定：上报还是自己处理
        private void StampEpidemic()
        {
            if (DiseaseDaysLeft <= 0) DiseaseDaysLeft = 1;
        }

        // 上报防疫部门：按比例扑杀 + 拿补偿，声誉掉一截但干净了断
        public string ReportToAuthority()
        {
            DiseaseType d = Disease;
            if (d == null) return "现在没有疫情需要上报";
            List<Pig> hit = new List<Pig>();
            for (int i = 0; i < Pigs.Count; i++) if (Pigs[i].Sick) hit.Add(Pigs[i]);

            // 一类疫病按比例扑杀：除了病猪，同栏的也要处理掉一部分
            double rate = d.Id == "asf" ? 1.0 : (d.Id == "fmd" ? 0.5 : 0.35);
            List<Pig> cull = new List<Pig>();
            for (int i = 0; i < hit.Count; i++) cull.Add(hit[i]);
            int extra = (int)((Pigs.Count - hit.Count) * rate * 0.4);
            for (int i = 0; i < Pigs.Count && extra > 0; i++)
            {
                Pig p = Pigs[i];
                if (p.Sick) continue;
                cull.Add(p);
                extra--;
            }

            double pay = cull.Count * d.PayPerPig;
            for (int i = 0; i < cull.Count; i++) { ArchivePig(cull[i]); Pigs.Remove(cull[i]); }
            Earn(pay);
            TotalCullPay += pay;
            CulledCount += cull.Count;
            ReportedCount++;
            Reputation -= Cfg.ReportRepLoss;
            if (Reputation < 0) Reputation = 0;

            DiseaseId = "";
            DiseaseDaysLeft = 0;
            DiseaseTotalDays = 0;
            CoverupDaysLeft = 0;
            Cleanliness += 20;
            if (Cleanliness > 100) Cleanliness = 100;

            AddLog("【防疫】上报防疫部门，扑杀 " + cull.Count + " 头，补偿 " + Cfg.Money(pay) + "，声誉 -" + Cfg.ReportRepLoss.ToString("0"));
            CheckAchievements();
            return null;
        }

        // 自己处理：不报，用药压着，赌它传不开也赌没人查
        public string HandleInHouse()
        {
            DiseaseType d = Disease;
            if (d == null) return "现在没有疫情";
            if (Disinfect < 6) return "消毒药不够（要 6 公斤），自己处理首先得能消毒";
            Disinfect -= 6;
            CoverupDaysLeft = Cfg.CoverupDays;
            DiseaseId = "";
            DiseaseDaysLeft = 0;
            DiseaseTotalDays = 0;
            AddLog("【防疫】疫情没上报，自己用药压着——这 4 天最好别让人看出异常");
            return null;
        }

        // 每天都可能被检疫人员查到：查到了就是罚款 + 声誉，猪照样得处理
        private void WalkCoverup()
        {
            if (CoverupDaysLeft <= 0) return;
            double risk = Cfg.CoverupRisk;
            if (Reputation > 30) risk += 0.10;   // 名声越大越招人盯
            bool lastDay = CoverupDaysLeft - 1 <= 0;
            if (Rnd.NextDouble() < risk)
            {
                double value = 0;
                for (int i = 0; i < Pigs.Count; i++) value += SellValue(Pigs[i]);
                double fine = Math.Max(1500.0, value * Cfg.CoverupFineMin);
                fine *= NpcFineMul;
                if (fine > Money) fine = Money;
                Pay(fine);
                YearFineCost += fine;
                TotalFine += fine;
                CoverupCaught++;
                Reputation -= 18;
                if (Reputation < 0) Reputation = 0;
                // 被抓之后照样扑杀
                int cut = 0;
                for (int i = Pigs.Count - 1; i >= 0; i--)
                {
                    if (Pigs[i].Sick) { ArchivePig(Pigs[i]); Pigs.RemoveAt(i); cut++; }
                }
                AddLog("【防疫】检疫人员突击抽查，查到瞒报，罚款 " + Cfg.Money(fine) + "，扑杀 " + cut + " 头，声誉 -18");
            }

            CoverupDaysLeft -= 1;
            if (CoverupDaysLeft <= 0)
            {
                if (!lastDay) AddLog("【防疫】这波压过去了，没被查到");
                CoverupDaysLeft = 0;
            }
        }

        // 病毒在栏里走一天：扩散 + 掉膘 + 病死
        private void WalkDisease()
        {
            DiseaseType d = Disease;
            if (d == null) return;
            DiseaseDaysLeft--;
            SpreadOutbreak();

            int died = 0;
            for (int i = Pigs.Count - 1; i >= 0; i--)
            {
                Pig p = Pigs[i];
                if (!p.Sick) continue;
                p.Health -= d.Lethal * 18.0;
                p.Weight -= p.Info.TargetWeight * 0.02;
                if (p.Health <= 0 || (Rnd.NextDouble() < d.KillRate * 0.25))
                {
                    InsurePay(p, "死于" + d.Name);
                    ArchivePig(p);
                    Pigs.RemoveAt(i);
                    died++;
                    TotalDied++;
                }
            }
            if (died > 0) AddLog("【疫情】" + d.Name + " 又收走了 " + died + " 头猪");

            if (DiseaseDaysLeft <= 0)
            {
                DiseaseId = "";
                DiseaseTotalDays = 0;
                Cleanliness -= 15;
                if (Cleanliness < 0) Cleanliness = 0;
                AddLog("【疫情】" + d.Name + " 这一轮过去了，猪圈得彻底消一遍毒");
                CheckAchievements();
            }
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
                // 邻村爆疫情：本场被带毒的车、人、料袋带进来，落成一种具体的大病
                EventKind = 0;
                EventDaysLeft = 0;
                EventName = "";
                StartEpidemic("邻村爆出疫情，带毒的车进了场");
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
                    ArchivePig(lost);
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
            else if (roll < 80)
            {
                // 暴雪封路：车进不来也出不去，这几天没人上门收猪，只能靠自家料仓顶着
                EventKind = 0;
                EventDaysLeft = 0;
                EventName = "";
                StormDaysLeft = 2 + Rnd.Next(3);
                Offers.Clear();
                AddLog("【天气】暴雪封路，收猪的车一辆也进不来，预计封 " + StormDaysLeft + " 天");
            }
            else if (roll < 87)
            {
                // 节日需求高峰：春节、中秋前后都是这个行情，撑不了几天但价确实好
                EventKind = 1;
                MeatMul = 1.30 + Rnd.NextDouble() * 0.25;
                EventDaysLeft = 1 + Rnd.Next(3);
                EventName = "节日需求高峰 ×" + MeatMul.ToString("0.00");
                AddLog("【行情】赶上节日备货，屠宰场抢猪，收购价一天一个价");
            }
            else if (roll < 92)
            {
                // 猪价暴跌：产区集中出栏、或是外省抛售，跌得快也恢复得慢
                EventKind = 2;
                EventDaysLeft = 2 + Rnd.Next(3);
                double cut = Cfg.CovidCut + Rnd.NextDouble() * 0.10;
                MarketPrice = Clamp(MarketPrice * (1.0 - cut), Cfg.MarketMin, Cfg.MarketMax);
                MeatMul = 1.0;
                EventName = "猪价暴跌 ×" + MarketPrice.ToString("0.00");
                AddLog("【行情】产区集中出栏，猪价砸下来了，这几天卖一头亏一头");
            }
            else
            {
                // 突发疫病：来势更快，病种更凶
                EventKind = 0;
                EventDaysLeft = 0;
                EventName = "";
                StartEpidemic("场里自己先出了问题");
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
            if (PendingCard != null) AutoResolveCard();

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
