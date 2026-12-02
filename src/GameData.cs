using System;
using System.Drawing;

namespace PigTycoon
{
    public class BreedInfo
    {
        public string Name;
        public int PigletPrice;
        public double PricePerKg;
        public double GrowthPerDay;
        public double TargetWeight;
        public int UnlockRep;
        public string Desc;
        public Color Tint;

        public BreedInfo(string name, int pigletPrice, double pricePerKg, double growthPerDay, double targetWeight, int unlockRep, string desc, int tint)
        {
            Name = name;
            PigletPrice = pigletPrice;
            PricePerKg = pricePerKg;
            GrowthPerDay = growthPerDay;
            TargetWeight = targetWeight;
            UnlockRep = unlockRep;
            Desc = desc;
            Tint = Color.FromArgb(tint);
        }
    }

    public class AchInfo
    {
        public string Id;
        public string Name;
        public string Desc;

        public AchInfo(string id, string name, string desc)
        {
            Id = id;
            Name = name;
            Desc = desc;
        }
    }

    // 原料：能量料（玉米/麦麸）、蛋白料（豆粕/花生粕/鱼粉）、矿物质预混料
    public class Ingredient
    {
        public string Id;
        public string Name;
        public bool Energy;
        public double Base;        // 基准价 ¥/kg
        public double Min;
        public double Max;
        public double Fcr;         // 掺进配方后对料肉比的乘数
        public double Growth;      // 对日增重的乘数
        public int RepNeed;        // 解锁需要的声誉
        public int UnlockFeedUsed; // 累计用掉多少公斤料才解锁（0 = 一开始就有）
        public int UnlockSick;     // 累计治过多少头病猪才解锁（0 = 不需要）
        public string Desc;
        public Color Tint;

        public Ingredient(string id, string name, bool energy, double basePrice, double min, double max,
                          double fcr, double growth, int repNeed, int unlockFeedUsed, int unlockSick,
                          string desc, int tint)
        {
            Id = id; Name = name; Energy = energy; Base = basePrice; Min = min; Max = max;
            Fcr = fcr; Growth = growth; RepNeed = repNeed;
            UnlockFeedUsed = unlockFeedUsed; UnlockSick = unlockSick;
            Desc = desc; Tint = Color.FromArgb(tint);
        }
    }

    // 上门的收猪报价：Kinds 位掩码决定收哪种猪（1=标猪 2=种猪 4=后备母猪）
    public class Offer
    {
        public const int KindHog = 1;
        public const int KindBreeder = 2;
        public const int KindSow = 4;

        public string TypeId;
        public string BuyerName;
        public string KindName;
        public int Kinds;
        public double Mul;
        public int DaysLeft;
        public int MaxDays;
        public int MinCount;
        public double MinRep;
        public double RepPerPig;
        public bool Contract;
        public double TargetPrice;

        public Offer() { }

        public Offer(OfferType t)
        {
            TypeId = t.Id;
            BuyerName = t.Buyer;
            KindName = t.KindName;
            Kinds = t.Kinds;
            Mul = t.Mul;
            MinRep = t.Rep;
            RepPerPig = t.RepPerPig;
            Contract = t.Contract;
        }

        public bool IsHog { get { return (Kinds & KindHog) != 0; } }
        public bool IsBreeder { get { return (Kinds & KindBreeder) != 0; } }
        public bool IsSow { get { return (Kinds & KindSow) != 0; } }

        public OfferType Info { get { return Cfg.GetOfferType(TypeId); } }

        // 这头猪够不够格上这份报价
        public bool Accepts(Pig p)
        {
            if (p == null) return false;
            if (IsHog && IsBreeder && IsSow) return true;
            if (IsHog && IsBreeder)
                return p.IsMature || p.AgeDays <= Cfg.BreederMaxAge;
            if (IsHog && IsSow)
                return p.IsMature || (!p.Male && p.PregnantDaysLeft <= 0 && p.AgeDays > 5 && !p.Sick);
            if (IsHog) return p.IsMature;
            if (IsBreeder) return p.AgeDays <= Cfg.BreederMaxAge;
            if (IsSow) return !p.Male && p.PregnantDaysLeft <= 0 && p.AgeDays > 5 && !p.Sick && !p.IsMature;
            return false;
        }

        // 集合报价比单卖贵在「省事」，但按实际体重秤斤算，超重照样打折
        public double PricePerKg(double marketBase)
        {
            return marketBase * Mul;
        }
    }

    // 采购单：别人上门来买小猪、种公猪、后备母猪。计价看品种仔猪价，不按肉重
    public class PurchaseType
    {
        public string Id;
        public string Name;
        public string Buyer;
        public int Kinds;      // 1=仔猪 2=小公猪 4=后备小母猪
        public double Ratio;   // 相对品种仔猪价的倍数
        public double RepNeed; // 上门需要的声誉
        public string Desc;

        public PurchaseType(string id, string name, string buyer, int kinds, double ratio, double repNeed, string desc)
        {
            Id = id; Name = name; Buyer = buyer; Kinds = kinds; Ratio = ratio; RepNeed = repNeed; Desc = desc;
        }

        public bool Accepts(Pig p)
        {
            if (p == null) return false;
            if (p.AgeDays > Cfg.BreederMaxAge) return false;
            if (p.Sick || p.PregnantDaysLeft > 0) return false;
            if (p.Weight > p.Info.TargetWeight * 0.55) return false;
            if (Kinds == 1) return true;
            if (Kinds == 2) return p.Male;
            if (Kinds == 4) return !p.Male;
            return false;
        }

        public double Value(Pig p)
        {
            return p.Info.PigletPrice * Ratio;
        }
    }

    public class OfferType
    {
        public string Id;
        public string Buyer;
        public string KindName;
        public int Kinds;
        public int Weight;
        public double Mul;
        public int MinDays;
        public int MaxDays;
        public int MinCount;
        public double Rep;
        public double RepPerPig;
        public bool Contract;
        public string Desc;

        public OfferType(string id, string buyer, string kindName, int kinds, int weight, double mul,
                         int minDays, int maxDays, int minCount, double rep, double repPerPig, bool contract, string desc)
        {
            Id = id; Buyer = buyer; KindName = kindName; Kinds = kinds; Weight = weight; Mul = mul;
            MinDays = minDays; MaxDays = maxDays; MinCount = minCount; Rep = rep; RepPerPig = repPerPig;
            Contract = contract; Desc = desc;
        }
    }

    public static class Cfg
    {
        public const double GameMinutesPerRealSecond = 6.0;
        public const double MinutesPerDay = 1440.0;
        public const double StartMoney = 6000.0;
        public const double StartFeed = 100.0;
        public const double BaseFeedPrice = 3.5;
        public const int MaxOfflineHours = 8;
        public const string Version = "1.5";

        // ---- 肉价行情：现在走「猪周期」，峰谷各约 40 天，整天数 160 天 ----
        public const double MarketMin = 0.55;
        public const double MarketMax = 1.45;
        public const double MarketSwing = 0.06;
        public const double CycleDays = 160.0;
        public const int MarketHistoryLen = 24;
        public const int ReportKeepDays = 12;
        public const double BreedCost = 180.0;

        // ---- 饲料：跟着玉米/豆粕一起涨跌，但不跑飞 ----
        public const double FeedMin = 2.0;
        public const double FeedMax = 6.0;
        // 单种原料日间波动：玉米稳、豆粕跳、鱼粉最野
        public const double IngSwing = 0.07;
        // 原料自己的周期长度：玉米看季，豆粕看进口船期，鱼粉看渔汛
        public const double CornCycleDays = 40.0;
        public const double SoyCycleDays = 30.0;
        public const double FishCycleDays = 22.0;
        public const int IngHistoryLen = 24;
        // 默认能量/蛋白双原料配方：玉米 60% + 豆粕 20% + 预混料 20%
        public const double BaseCornW = 0.60;
        public const double BaseSoyW = 0.20;
        public const double PreMixCost = 0.70;

        // ---- 猪粮比：一斤猪价能换几斤料。6 是行业公认的盈亏线 ----
        public const double PricePerKgBase = 18.0;
        public const double RatioBreakEven = 4.6;
        public const double RatioWarning = 3.8;
        public const double RatioHot = 6.4;
        public const double UpkeepPerPig = 0.45;


        // ---- 饲料原料：价格各自独立波动，掺进配方后影响料肉比和长势 ----
        public static readonly Ingredient[] Ingredients = new Ingredient[]
        {
            new Ingredient("corn", "玉米", true, 2.40, 1.60, 3.30, 1.00, 1.00, 0, 0, 0,
                "能量主料，占配方六成，价格最稳。", unchecked((int)0xFFE8C46A)),
            new Ingredient("soy", "豆粕", false, 4.30, 2.70, 6.60, 1.00, 1.00, 0, 0, 0,
                "蛋白主料，占配方两成，最贵也最善变。", unchecked((int)0xFFC8A87A)),
            new Ingredient("bran", "麦麸", true, 1.90, 1.25, 2.70, 1.08, 0.92, 8, 0, 0,
                "便宜的粗料，能顶一部分玉米，但猪长得慢些。", unchecked((int)0xFFB79A6E)),
            new Ingredient("peanut", "花生粕", false, 3.60, 2.40, 5.40, 1.04, 1.06, 20, 0, 0,
                "地方油料副产，比豆粕便宜，长势略胜一筹。", unchecked((int)0xFFD2B48C)),
            new Ingredient("fish", "鱼粉", false, 11.50, 7.00, 17.00, 0.86, 1.12, 45, 0, 0,
                "高档动物蛋白，料肉比明显改善，就是贵得肉疼。", unchecked((int)0xFF8FB4C8))
        };

        public static Ingredient GetIng(string id)
        {
            for (int i = 0; i < Ingredients.Length; i++)
            {
                if (Ingredients[i].Id == id) return Ingredients[i];
            }
            return null;
        }

        // 配方最多再加几种辅料（玉米、豆粕永远在配方里）
        public const int MaxExtraKinds = 2;

        // ---- 收猪报价：买家上门，价高价低各有人，早卖晚卖不一样 ----
        // 报价每天按 MagSwing 上下浮动，剩最后一天再额外 ListPriceDip
        public const int MaxOffers = 4;
        public const double OfferDays = 2.0;
        public const double OfferChance = 0.34;
        public const double MagSwing = 0.05;
        public const double MagDip = 0.10;
        public const int OfferHistoryLen = 12;
        public const double CovidCut = 0.25;
        public const double ContractKillRep = 8.0;
        public const double BreederMaxAge = 12.0;
        // 合同猪：预付款按头给，猪交不上就按合同价赔
        public const double ContractDeposit = 180.0;

        // 体重不达标就压价：每差 1 个百分点扣 1.2%，最多扣 25%
        public static double UnderweightMul(double rate)
        {
            if (rate >= 0.85) return 1.0;
            double miss = (0.85 - rate) / 0.85;
            double mul = 1.0 - miss * 1.2;
            return mul < 0.75 ? 0.75 : mul;
        }

        // 现实里卖猪看的是均重、等级和膘情，这里把「不达标压价 / 达标有奖 / 超重打折」折算成一个系数
        public static double WeightMul(double rate, double health, bool sick)
        {
            double mul = UnderweightMul(rate);
            if (rate >= 0.85 && rate <= 1.15) mul *= 1.02;
            if (health < 40) mul *= 0.8;
            if (sick) mul *= 0.45;
            return mul;
        }

        public static readonly OfferType[] OfferTypes = new OfferType[]
        {
            new OfferType("trader", "散户收猪贩子", "标猪", 1, 40, 0.94, 2, 3, 1, 0, 0.2, false,
                "骑三轮车上门的小贩，几头猪也收，就是压价最狠。"),
            new OfferType("jobber", "猪贩子", "标猪", 1, 26, 1.08, 2, 3, 2, 0, 0.4, false,
                "跑乡镇的二道贩子，愿意出点价钱，但收少了嫌亏本。"),
            new OfferType("slaughter", "屠宰场采购", "标猪", 1, 20, 1.18, 1, 2, 3, 10, 0.5, false,
                "冷链车一次拉走一整批，价钱最好，凑不够一批人不来。"),
            new OfferType("contract", "合同猪企业", "标猪", 1, 12, 0.97, 3, 5, 1, 20, 0.8, true,
                "公司+农户，保底价签单，但要压栏等它来拉，毁约要罚款。"),
            new OfferType("breeder", "种猪场来引种", "种猪", 2, 14, 1.45, 2, 3, 1, 0, 0.6, false,
                "看中的是品相好的小猪，按头论价，一头顶好几头肉猪。"),
            new OfferType("sowfarm", "母猪场补后备", "后备母猪", 4, 18, 1.25, 2, 4, 1, 5, 0.5, false,
                "专挑没配过的小母猪，买回去做后备母猪。")
        };

        public static OfferType GetOfferType(string id)
        {
            for (int i = 0; i < OfferTypes.Length; i++)
            {
                if (OfferTypes[i].Id == id) return OfferTypes[i];
            }
            return null;
        }

        // ---- 采购单：随数量阶梯的服务费，大单省一点、小单跑腿贵 ----
        public const int PurchaseKeep = 10;
        public const double PurchaseFee = 60.0;
        public const int PurchaseChance = 26;

        public static readonly PurchaseType[] PurchaseTypes = new PurchaseType[]
        {
            new PurchaseType("piglet", "小猪求购", "外村农户来收小猪", 1, 1.35, 4, "养殖户想补栏，专挑栏里的仔猪，按头给价，比当初买仔猪还贵一点。"),
            new PurchaseType("boar", "种公猪求购", "配种站来挑种公猪", 2, 1.80, 4, "配种站缺种源，收体形周正、没病的小公猪，价给得很公道。"),
            new PurchaseType("sow", "后备母猪求购", "邻场来补后备母猪", 4, 1.60, 4, "隔壁猪场要补后备，收没配过、肚里没崽的小母猪。")
        };

        public static PurchaseType GetPurchaseType(string id)
        {
            for (int i = 0; i < PurchaseTypes.Length; i++)
            {
                if (PurchaseTypes[i].Id == id) return PurchaseTypes[i];
            }
            return null;
        }

        public static readonly int[] PenCapacity = new int[] { 6, 10, 16, 24, 34, 46 };
        public static readonly int[] PenPrice = new int[] { 3000, 8000, 20000, 50000, 120000 };
        public static readonly int[] FeederPrice = new int[] { 5000, 15000, 40000, 100000, 250000 };
        public static readonly int[] CleanerPrice = new int[] { 4000, 12000, 30000, 80000, 200000 };
        public static readonly int[] ClinicPrice = new int[] { 6000, 18000, 45000, 110000, 260000 };
        public static readonly int[] SecurityPrice = new int[] { 8000, 25000, 60000 };

        // ---- 农场阶段：散户 → 合作社 → 规模化猪场 ----
        public static readonly string[] StageName = new string[] { "散户", "合作社", "规模化猪场" };
        public static readonly string[] StageDesc = new string[]
        {
            "一两间猪圈，自己起早贪黑地喂。",
            "几户人家抱团，统一采购统一卖猪。",
            "自动料线、流水出栏，真正的产业。",
        };
        // 各阶段允许的最高猪圈等级（PenCapacity 索引）
        public static readonly int[] StageMaxPen = new int[] { 1, 3, 5 };
        // 升到下一阶的门槛：声誉 / 存栏 / 现金
        public static readonly int[] StageNeedRep = new int[] { 15, 45, 0 };
        public static readonly int[] StageNeedPigs = new int[] { 8, 20, 0 };
        public static readonly double[] StageNeedMoney = new double[] { 20000, 120000, 0 };
        // 各阶段经营加成：维护费折扣 / 声誉获取倍率 / 售价议价
        public static readonly double[] StageUpkeepMul = new double[] { 1.0, 0.7, 0.5 };
        public static readonly double[] StageRepMul = new double[] { 1.0, 1.5, 2.0 };
        public static readonly double[] StageSellMul = new double[] { 1.0, 1.05, 1.12 };

        public static readonly BreedInfo[] Breeds = new BreedInfo[]
        {
            new BreedInfo("土猪", 600, 17.0, 5.0, 110.0, 0, "皮实耐粗饲，回本最快，新手起步首选。", unchecked((int)0xFFB0795E)),
            new BreedInfo("白猪", 1200, 22.0, 7.0, 130.0, 0, "长势飞快的大路货，走量最稳。", unchecked((int)0xFFE6D6C2)),
            new BreedInfo("花猪", 2000, 30.0, 6.5, 125.0, 12, "花纹漂亮卖相好，能卖出溢价。", unchecked((int)0xFFD9A9A0)),
            new BreedInfo("黑猪", 3000, 42.0, 6.0, 120.0, 30, "肉质紧实价坚挺，养殖户的心头好。", unchecked((int)0xFF6B5B54)),
            new BreedInfo("藏香猪", 3400, 70.0, 4.5, 80.0, 55, "高原贵族，出栏慢但一头顶三头。", unchecked((int)0xFF8A6A4F))
        };

        public static readonly AchInfo[] Achievements = new AchInfo[]
        {
            new AchInfo("first_pig", "第一头猪", "买下第一头仔猪"),
            new AchInfo("sold1", "开张生意", "第一次出栏卖猪"),
            new AchInfo("sold10", "小有名气", "累计出栏 10 头"),
            new AchInfo("sold50", "出栏大户", "累计出栏 50 头"),
            new AchInfo("rich1", "万元户", "现金达到 ¥10,000"),
            new AchInfo("rich2", "十万俱乐部", "现金达到 ¥100,000"),
            new AchInfo("stage1", "抱团取暖", "把猪场升到「合作社」"),
            new AchInfo("stage2", "产业化", "把猪场升到「规模化猪场」"),
            new AchInfo("full", "满栏", "猪圈养满，且不少于 6 头"),
            new AchInfo("rare", "名种收藏", "栏里有一头藏香猪"),
            new AchInfo("rep30", "口碑不错", "声誉达到 30 点"),
            new AchInfo("clean", "一尘不染", "清洁度 95 以上且存栏 5 头"),
            new AchInfo("born5", "多子多福", "累计产仔 5 头"),
            new AchInfo("breed1", "牵线搭桥", "手动完成一次配种"),
            new AchInfo("steady", "稳健经营", "累计出栏 20 头且零死亡"),
        };

        // ---- 生长三段：保育期最快，育肥后期料肉比变差、增重放缓 ----
        public const double PhaseNursery = 0.25;
        public const double PhaseGrow = 0.75;
        public const double PhaseFinMul = 0.55;

        // 每公斤增重要吃多少公斤料（料肉比，越高越费料）
        public static double FeedPerGain(double ratio) { return 2.4 * ratio; }

        public static double GrowthMul(double progress)
        {
            if (progress < PhaseNursery) return 0.70;
            if (progress < PhaseGrow) return 1.15;
            return PhaseFinMul;
        }

        public static string PhaseName(double progress)
        {
            if (progress < PhaseNursery) return "保育期";
            if (progress < PhaseGrow) return "生长期";
            return "育肥后期";
        }

        public static AchInfo GetAch(string id)
        {
            for (int i = 0; i < Achievements.Length; i++)
            {
                if (Achievements[i].Id == id) return Achievements[i];
            }
            return null;
        }

        public static readonly string[] PigNames = new string[]
        {
            "小白", "阿花", "圆圆", "胖虎", "妞妞", "大壮", "二花", "黑豆", "团子", "福宝",
            "元宝", "来福", "旺财", "小七", "肉肉", "金宝", "小满", "阿福", "雪球", "布丁",
            "豆芽", "欢喜", "顺子", "糖糖", "墩墩", "小胖", "阿宝", "满仓", "铁蛋", "豌豆"
        };

        public static BreedInfo GetBreed(string name)
        {
            for (int i = 0; i < Breeds.Length; i++)
            {
                if (Breeds[i].Name == name) return Breeds[i];
            }
            return Breeds[0];
        }

        public static string Money(double v)
        {
            return "¥" + v.ToString("N0");
        }

        public static string Money2(double v)
        {
            return "¥" + v.ToString("N2");
        }

        public static string DayTime(double minutes)
        {
            int day = (int)Math.Floor(minutes / MinutesPerDay) + 1;
            double rest = minutes - Math.Floor(minutes / MinutesPerDay) * MinutesPerDay;
            int hh = (int)(rest / 60.0);
            int mm = (int)(rest - hh * 60.0);
            return "第" + day.ToString() + "天 " + hh.ToString("00") + ":" + mm.ToString("00");
        }
    }
}
