using System;
using System.Drawing;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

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

    // 一块地：三个乘数把「饲料贵不贵 / 猪长得快不快 / 猪价卖不卖得上」和「疫情、环保」摊开
    public class FarmInfo
    {
        public string Id;
        public string Name;
        public string Desc;
        public double Price;
        public double UpkeepMul;      // 租金与场地开销，乘在每日维护费上
        public double GrowthMul;      // 长势系数
        public double FeedMul;        // 饲料采购价系数
        public double SellMul;        // 卖猪售价系数
        public double DiseaseMul;     // 疫情发生率系数
        public string Hint;

        public FarmInfo(string id, string name, string desc, double price, double upkeepMul, double growthMul,
            double feedMul, double sellMul, double diseaseMul, string hint)
        {
            Id = id;
            Name = name;
            Desc = desc;
            Price = price;
            UpkeepMul = upkeepMul;
            GrowthMul = growthMul;
            FeedMul = feedMul;
            SellMul = sellMul;
            DiseaseMul = diseaseMul;
            Hint = hint;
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
    // 一种传染病：现实里真有、真正会让猪场倾家荡产的那几种
    public class DiseaseType
    {
        public string Id;
        public string Name;
        public double Lethal;     // 扑杀/死亡时掉多少健康
        public double KillRate;   // 上报扑杀之外，自然死亡的比例系数
        public double Spread;     // 扩散强度倍率
        public double Fine;       // 私自处理被抓的罚款基数
        public double PayPerPig;  // 上报扑杀时每头补偿
        public string Desc;

        public DiseaseType(string id, string name, double lethal, double killRate, double spread, double fine, double payPerPig, string desc)
        {
            Id = id; Name = name; Lethal = lethal; KillRate = killRate; Spread = spread;
            Fine = fine; PayPerPig = payPerPig; Desc = desc;
        }
    }

    // 防疫物资：不是摆设，库存见底的时候疫情就只能硬扛
    public class SupplyType
    {
        public string Id;
        public string Name;
        public double Price;      // 单价
        public double PackSize;   // 一次买多少
        public string Effect;     // 一句话说明

        public SupplyType(string id, string name, double price, double packSize, string effect)
        {
            Id = id; Name = name; Price = price; PackSize = packSize; Effect = effect;
        }
    }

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
        // 有多少头猪够格上这份报价：买家挑猪而不是乱收
        public int Eligible;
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

    // 事件卡的一个选项：按钮上写什么、点了会怎样
    public class EventChoice
    {
        public string Label;
        public string Detail;
        public double Money;
        public double Rep;
        public double MeatMul;
        public double PigletMul;
        public int EventDays;
        public double Clean;
        public int Vaccine;
        public double MarketMul;
        public string Epidemic;
        public string Result;

        public EventChoice(string label, string detail, double money, double rep, string result)
        {
            Label = label; Detail = detail; Money = money; Rep = rep; Result = result;
            MeatMul = 1.0; PigletMul = 1.0; MarketMul = 1.0;
        }
    }

    // 事件卡：一张纸，一个选择，代价写在选项上
    public class EventCard
    {
        public string Id;
        public string Title;
        public string Body;
        public int Weight;
        public double RepMin;
        public int PigsMin;
        public EventChoice[] Choices;

        public EventCard(string id, string title, string body, int weight, double repMin, int pigsMin, EventChoice[] choices)
        {
            Id = id; Title = title; Body = body; Weight = weight; RepMin = repMin; PigsMin = pigsMin; Choices = choices;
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
        public const string Version = "2.7.3";

        // ---- 四季：1 游戏年 = 160 天（与猪周期同长），每季 40 天 ----
        // 现实锚点：猪最适 18~22℃，>28℃ 热应激减食，冬季呼吸道与腹泻高发
        public const int SeasonDays = 40;
        public static readonly string[] SeasonName = new string[] { "春", "夏", "秋", "冬" };
        // 每季：长势 / 发病 / 料耗 / 饥饿下降 / 清洁度下降
        public static readonly double[] SeasonGrowth = new double[] { 1.00, 0.90, 1.05, 0.95 };
        public static readonly double[] SeasonSick = new double[] { 1.15, 1.00, 0.95, 1.20 };
        public static readonly double[] SeasonFeed = new double[] { 1.00, 1.00, 1.00, 1.10 };
        public static readonly double[] SeasonHunger = new double[] { 1.00, 1.15, 1.00, 1.00 };
        public static readonly double[] SeasonClean = new double[] { 1.00, 1.10, 1.00, 1.00 };
        // 秋收新粮：玉米/麦麸的目标价下探
        public const double AutumnCornDip = 0.92;
        // 冬季腊味季：腊肉售价加成（v2.2 深加工挂钩）
        public const double WinterCureMul = 1.15;
        // 环控设备（通风+保温一体）：每级把夏/冬的长势与料耗惩罚拉回 1/3
        public static readonly int[] HvacPrice = new int[] { 4000, 12000, 30000 };

        // ---- 银行贷款：助农经营贷年化 6%，游戏年 160 天 → 日利率 0.000375 ----
        public const double LoanYearRate = 0.06;
        public const double LoanDailyRate = LoanYearRate / 160.0;
        public static readonly double[] LoanStageCap = new double[] { 20000, 80000, 300000 };
        public const double LoanCollateralPen = 0.6;    // 猪圈累计投入的可抵押比例
        public const double LoanCollateralHerd = 0.5;   // 存栏市值的可抵押比例
        public const int LoanOverdueLimit = 30;         // 连欠 30 天利息 → 强制平仓
        public const double LoanForceMul = 0.85;        // 强平出栏按市价 85%
        public const double LoanDefaultRep = 8.0;       // 强平后仍欠债的声誉损失

        // ---- 生猪期货：大商所 LH 16 吨/手、保证金 8~15%；游戏压缩为 500kg/手、15% ----
        public const double FutKgPerLot = 500.0;
        public const double FutMarginRate = 0.15;
        public const double FutBasis = 0.03;            // 开仓基差 ±3%
        public const double FutBreachRate = 0.25;       // 交割缺口违约金 = 缺口kg×锁价×25%
        public const double FutBreachRep = 5.0;
        public const int FutMaxPositions = 3;
        public static readonly int[] FutDays = new int[] { 20, 40 };

        // ---- 政策性育肥猪保险：现实保费 ¥20~40/头、财政补 70~80%、保额 ¥800~1000 ----
        // 游戏取农户自缴 ¥8/头、保额 ¥600/头、保期 40 天（一茬育肥）、观察期 3 天
        public const double InsPremium = 8.0;
        public const double InsCover = 600.0;
        public const double InsDays = 40.0;
        public const double InsWaitDays = 3.0;
        public const double InsMinRatio = 0.3;

        // ---- v2.1 雇工：现实月薪饲养员 4~6k / 兽医 6~9k / 场长 8~12k，按 30 天月折日薪再压缩 ----
        public static readonly string[] StaffRoleName = new string[] { "饲养员", "兽医", "场长" };
        public static readonly string[] StaffSkillName = new string[] { "初级", "熟练", "老师傅" };
        public static readonly double[][] StaffWage = new double[][]
        {
            new double[] { 90, 126, 171 },
            new double[] { 140, 196, 266 },
            new double[] { 200, 280, 380 },
        };
        public static readonly int[] StaffSignFee = new int[] { 500, 800, 1200 };
        public static readonly int[] StaffCap = new int[] { 3, 2, 1 };
        public const double StaffQuitChance = 0.003;   // 每日基础离职率，场长在场减半
        public const int StaffUnpaidLimit = 3;         // 连欠 3 天工资走人
        public const double VetAutoHealCost = 15.0;    // 兽医巡栏药费 ¥/头
        public const int VetHealPerDay = 4;            // 每名兽医每天最多治 4 头
        public const double StaffFcrPerSkill = 0.03;   // 饲养员省料（取最高技能）
        public const double StaffSickPerSkill = 0.10;  // 兽医压发病率
        public const double StaffShieldPerSkill = 0.08;// 兽医压疫情护盾
        public const double ManagerOfferPerSkill = 0.02;  // 场长谈价
        public const double ManagerUpkeepPerSkill = 0.05; // 场长省维护
        public const double ManagerRepMul = 1.15;      // 场长声誉加成
        public const int FeederCareBonus = 8;          // 每名饲养员 +8 头人工照看容量

        // ---- v2.2 深加工：白条 → 腊肉/香肠/品牌冷鲜肉；现实白条 ~¥22/kg、腊肉 ¥50~70/kg ----
        public static readonly int[] ProcessPrice = new int[] { 8000, 24000, 60000 };
        public static readonly double[] ProcessCap = new double[] { 100, 250, 500 };   // 在制容量 kg
        public static readonly string[] ProductName = new string[] { "腊肉", "香肠", "品牌冷鲜肉" };
        public static readonly double[] ProductYield = new double[] { 0.65, 0.75, 0.95 };
        public static readonly int[] ProductDays = new int[] { 12, 6, 2 };
        public static readonly double[] ProductMul = new double[] { 2.3, 1.9, 1.5 };   // 相对白条出厂价
        public static readonly double[] ProductRot = new double[] { 0.002, 0.005, 0.03 }; // 每日损耗率
        public static readonly double[] ProductRep = new double[] { 0, 0, 30 };
        // 循环收入：有机肥 ¥0.5/kg（现实 ¥400~800/吨），沼气发电补贴性收入
        public const double FertPrice = 0.5;
        public const double FertYield = 0.25;
        public const double BiogasPerPig = 2.5;
        public const int BiogasCap = 16;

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
                "专挑没配过的小母猪，买回去做后备母猪。"),
            new OfferType("auction", "种猪拍卖会", "拍卖种猪", 2, 8, 1.6, 2, 3, 1, 25, 0.8, false,
                "季度拍卖会，品相好的小猪能拍出高价，声誉 25 以上才收得到请柬。")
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

        // ---- 防疫：五种现实里真实存在的猪场大病 ----
        public static readonly DiseaseType[] Diseases = new DiseaseType[]
        {
            new DiseaseType("asf", "非洲猪瘟", 0.85, 0.85, 1.6, 1200, 260,
                "没有疫苗、没有特效药，一头发病全栏遭殃。现实里发现就得上报扑杀。"),
            new DiseaseType("fmd", "口蹄疫", 0.55, 0.45, 1.3, 900, 200,
                "传播极快，幼猪死亡率高，成年猪掉膘厉害。属于一类动物疫病，必须上报。"),
            new DiseaseType("prrs", "猪蓝耳病", 0.35, 0.30, 1.1, 600, 150,
                "母猪流产、仔猪呼吸困难，慢性消耗，猪场常年甩不掉。"),
            new DiseaseType("csf", "猪瘟（古典）", 0.60, 0.55, 1.2, 800, 190,
                "有疫苗但要按时免疫，漏一次就可能全场爆发。"),
            new DiseaseType("ped", "流行性腹泻", 0.30, 0.35, 1.4, 500, 120,
                "仔猪几乎全死，成年猪拉稀掉膘，冬天最容易来。"),
        };

        // ---- 防疫物资：消毒药、疫苗、隔离服、检测试剂 ----
        public static readonly SupplyType[] Supplies = new SupplyType[]
        {
            new SupplyType("disinfect", "消毒药", 12.0, 20.0, "每公斤够全场消一次毒，消毒是防疫的第一道墙"),
            new SupplyType("vaccine", "疫苗", 45.0, 10.0, "打一头用一支，免疫期内大幅降低感染率"),
            new SupplyType("suit", "隔离服", 30.0, 5.0, "封场期间进出都要用，没有就只能硬扛扩散"),
            new SupplyType("test", "检测试剂", 80.0, 5.0, "抽检用，能提前看出谁是带毒猪"),
        };

        public static DiseaseType GetDisease(string id)
        {
            for (int i = 0; i < Diseases.Length; i++) if (Diseases[i].Id == id) return Diseases[i];
            return null;
        }

        public static SupplyType GetSupply(string id)
        {
            for (int i = 0; i < Supplies.Length; i++) if (Supplies[i].Id == id) return Supplies[i];
            return null;
        }

        // ---- 防疫相关常量 ----
        public const double BioIsolatePrice = 1800.0;   // 隔离栏
        public const double BioLockdownPrice = 2600.0;  // 封场围栏与洗消通道
        public const double ReportRepLoss = 12.0;       // 上报防疫部门掉多少声誉
        public const double CoverupFineMin = 0.6;       // 私自处理被抓，罚款 = 存栏价值 × 这个系数起
        public const int CoverupDays = 4;               // 私自处理压多久会被发现
        public const double CoverupRisk = 0.25;         // 每天被查到的概率
        public const int OutbreakWarnDays = 1;          // 发现后留一天做决定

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

        // ---- 事件卡：一封信递到手上，你得在几个选项里挑一个 ----
        // 金钱写成「存栏价值 × 系数」，是因为这个数必须跟着行情走，写死一个数会失真。
        private static EventChoice C(string label, string detail, double money, double rep, string result)
        {
            return new EventChoice(label, detail, money, rep, result);
        }

        // 有效期内的加成：肉价、仔猪价、清洁度、疫苗、一次性行情涨跌
        private static EventChoice Buff(string label, string detail, double money, double rep, double meat, double piglet, int days, string result)
        {
            EventChoice c = new EventChoice(label, detail, money, rep, result);
            c.MeatMul = meat; c.PigletMul = piglet; c.EventDays = days;
            return c;
        }

        private static EventChoice Jolt(string label, string detail, double money, double rep, double market, string result)
        {
            EventChoice c = new EventChoice(label, detail, money, rep, result);
            c.MarketMul = market;
            return c;
        }

        public static readonly EventCard[] Cards = new EventCard[]
        {
            new EventCard("netmon", "网红来带货", "镇上来了个拍短视频的，说要给咱家的黑猪拍条视频，一夜能火。可人家也要吃饭，出场费开口就是一笔钱。",
                8, 12, 1, new EventChoice[]
                {
                    Buff("花钱请她拍", "肉价顶起来十来天", -2000, 2, 1.15, 1.0, 12, "视频爆了，城里人开车来排队买猪，肉价连着十来天都比外头高"),
                    C("让她先试拍，只给一头猪", "不花钱，但人家拍得敷衍", 0, 0, "试拍的那条没什么人看，不过场里倒是热闹了一天"),
                    C("不接，猪圈不给人看", "干净，也不用应酬", 0, 0, "你把人送走了。场子是清净，可镇上那点名气也就散了")
                }),
            new EventCard("vendetta", "村民堵了拉料的车", "村口的路是村民的晒谷场，昨天一头猪拱了人家的菜地，今天料车就被拦下了。",
                7, 0, 1, new EventChoice[]
                {
                    C("赔菜地钱，把事压下来", "和气生财", -1500, 4, "菜地按市价赔了，村里人念你一句实在，愿意出来帮忙的人多了"),
                    C("去赔个不是，帮着补种", "不花钱，但一身土", 0, 1, "你蹲在地里帮人补了半垄菜，村民嘴上不说，路是通了"),
                    C("不理，自己搬料", "省了钱，结下梁子", 0, -5, "路通了，可村里人说你猪场傲慢，往后再有事没人搭把手")
                }),
            new EventCard("subsidy", "镇上下来一笔补贴", "文件写着：存栏 20 头以上的规模场，按头补 120 元，要报材料、要验收、要跑两趟镇上。",
                8, 0, 1, new EventChoice[]
                {
                    C("按真实存栏报", "按头补贴，账也干净", 1, 3, "材料交上去，按实际头数领了补贴，镇上的人记下了你这本账"),
                    C("把存栏往多了报", "多领一倍，赌没人来数", 2, -6, "多报了十几头，钱是多领了，只是这账往后一年都得圆"),
                    C("不报，省下跑腿时间", "不拿这份钱", 0, 0, "你懒得跑那两趟，钱就让别人领走了")
                }),
            new EventCard("glut", "卖不完的猪压栏了", "收猪的车连着几天不来，栏里的猪一天比一天重，料钱也一天比一天多。",
                6, 0, 0, new EventChoice[]
                {
                    Buff("咬牙等一等", "赌后面有人上门", 0, 0, 1.0, 1.0, 0, ""),
                    Jolt("去外地找车，贴运费", "当场出货，肉价略高一点", 0.2, 0, 1.03, "车来了，猪都走了。价还是那个价，只是多跑一趟亏了点运费"),
                    C("先卖一半，剩下的压着", "不赌全集，也不全输", 0, 0, "")
                }),
            new EventCard("vet", "兽医站来驻场", "县里的兽医站想在咱场挂个点，一周来两趟，条件是场里出车位费和驻场补贴。",
                7, 15, 1, new EventChoice[]
                {
                    C("签一年，付驻场费", "往后大病来得晚", -3000, 4, "兽医站挂了牌，每天有人来看圈，心里踏实多了"),
                    C("只请人来看一趟", "花小钱排个隐患", -600, 0, "兽医看了一圈，说别的都好，就是把通风道扫一扫"),
                    C("不签，自家管", "省钱，但靠运气", 0, 0, "你把这事推了，圈里的事还得自己盯着")
                }),
            new EventCard("rumor", "群里传咱家猪有问题", "村口的群里有人说，你们家的猪喂了不该喂的东西。一上午工夫，三个老买家都没提这茬。",
                6, 5, 1, new EventChoice[]
                {
                    C("把检测报告贴出去", "花钱做检测，用证据说话", -1200, 6, "检测报告贴到群里，说话的人没回声了，反倒是几家来问怎么合作的"),
                    C("请人喝顿酒", "面子上的事，面子上了", -800, 2, "一顿酒把疙瘩化开，只是谁都知道这钱是怎么花的"),
                    C("不理，清者自清", "不管，看能不能熬过去", 0, 1, "你一句没说，谣言自己瘸了，只是这阵子来问价的人明显少了")
                }),
            new EventCard("hogpen", "猪圈塌了一角", "半夜下了一场连着的大雨，后墙的排水沟堵死，猪圈塌了一角，还压伤了两头。",
                5, 0, 3, new EventChoice[]
                {
                    C("连夜抢修，把墙脚加固", "猪不再受惊", -2500, 2, "天没亮墙就立起来了，两头的伤也上了药，圈里静了一整天"),
                    C("先挪猪，明天再修", "省了夜工钱，但场里乱", -600, -1, "猪挪到东边挤了一夜，到早上有两头不肯吃料"),
                    C("拿砖随便垫一垫", "糊弄过去，赌不再下雨", 0, -2, "墙角的砖垫得不牢，兽医路过看了一眼，没说话")
                }),
            new EventCard("glutton", "镇上要办流水席", "镇上中秋节要办一场流水席，要摆两天，主办方来问：能不能先赊半扇猪，节后结账。",
                6, 8, 1, new EventChoice[]
                {
                    C("赊半扇，节后再结", "可能收不回来", 0, 0, "半扇猪当天就拉走了。节后那笔钱是还的，只是拖了半个月"),
                    C("只卖不赊，现结", "现金落袋", 600, 2, "半扇猪按现价结清，主办方说你这人直"),
                    Jolt("趁机涨价卖", "镇上人急，价就硬", 1100, -2, 1.0, "价掰得硬，主办方嘴上答应了，可年底会上没人再提你")
                }),
            new EventCard("motor", "饲料车在山路上翻了", "拉玉米麸的车在半道上翻了，一车料撒了一地，司机没事，车得修。",
                5, 0, 1, new EventChoice[]
                {
                    C("出钱修车，料自己去捡", "能捡回一部分", -500, 2, "料捡回来二十来斤，掺着用掉了，司机隔天把谢意带到了镇上"),
                    C("按合同让车队赔", "打官司伤和气", 0, -3, "车队按合同赔了料钱，只是之后再叫车，人家总说排满了"),
                    C("不管，料先不买", "省下这份钱", 0, 0, "你把单子退了，料仓见底的时候只能掺着喂")
                }),
            new EventCard("vacc", "县里组织免费打疫苗", "防疫站下乡，给规模场免费打一轮，条件是排队等，猪得在栏里不许动。",
                6, 0, 1, new EventChoice[]
                {
                    C("排一天队，全场都打", "今天做不成别的", 0, 2, "从早排到黑，一百来头全打上了，这阵子心里安稳"),
                    C("挑半大猪打", "省事，但小的漏了", 0, 1, "打了一半，小的等着下一轮到"),
                    C("不排，回头自己买苗", "自己掏钱，时间自己安排", 0, 0, "你说的没错，只是自己掏的这份钱可不便宜")
                }),
            new EventCard("stray", "一条野狗咬了猪", "一早有人看见一条野狗在栏边乱窜，一头仔猪的腿上有口子。",
                5, 0, 1, new EventChoice[]
                {
                    C("马上打针，全场消毒", "花点钱，不留隐患", -800, 3, "当天就处理干净，之后一周每天有人绕着场走一圈"),
                    C("先观察几天", "省下这笔钱", 0, 0, "那头猪没出事，你也算是运气好"),
                    C("把狗打跑了事", "事没办完", 0, -2, "狗是打跑了，可一说这口子是怎么来的，谁也不好接话")
                }),
            new EventCard("river", "环保来查排污口", "环保站的人踩着雨靴来了，说下游的河水有点浑，要看看咱的排污口。",
                5, 18, 1, new EventChoice[]
                {
                    C("配合检查，该改就改", "先花钱把污水引走", -1200, 4, "检查完当场提了三条整改意见，你当天就动工，人家走时还留了电话"),
                    C("塞个红包打发", "一次能过，但不是长久事", -600, -2, "人走了。你知道这不是长久事"),
                    C("据理力争，不服就复核", "声名在外，但伤和气", 0, 1, "你把复核申请递上去了，事情闹得不大，可脸面上不好看")
                }),
            new EventCard("road", "镇上要修条路", "村里修路要各家分摊。修通之后从镇口到咱场能少走七八里，料车和收猪车都省事。",
                6, 10, 1, new EventChoice[]
                {
                    C("出钱摊派", "路一通，运费明显降", -3000, 5, "路修到门口的那天，全村人都来了，往后车进来再不用绕山"),
                    C("凑个份子", "尽个心", -800, 2, "修路的钱凑上了，你家门口那截修得比别处平整"),
                    C("不出，让别人出", "省钱，但往后都记得", 0, -4, "路照样修通了，只是村口谁家出的这个数，都记得")
                })
        };

        public static EventCard GetCard(string id)
        {
            for (int i = 0; i < AllCards.Count; i++)
            {
                if (AllCards[i].Id == id) return AllCards[i];
            }
            return null;
        }

        // ---- v2.5 剧情链卡：不进随机池，由链状态按幕推送 ----
        public static readonly EventCard[] ChainCards = new EventCard[]
        {
            new EventCard("chainA_1", "老周想赊一批猪", "猪贩子老周搓着手：「兄弟，这批猪先拉走，节后再结账，我老周还能跑了不成？」",
                0, 0, 0, new EventChoice[]
                {
                    C("赊给他，信他一回", "押的是交情", 0, 2, "老周拍着胸脯把猪拉走了，临走塞给你两包好烟"),
                    C("只现结，概不赊欠", "钱货两清最稳", 0.6, 1, "老周有点讪讪，还是掏钱现结了一小批"),
                    C("不赊，免开尊口", "得罪了人", 0, -1, "老周脸沉下来，蹬着三轮走了")
                }),
            new EventCard("chainA_2", "老周周转不开", "节后老周来了，声音低了八度：「货款压在外头了，能不能再宽限些日子？」",
                0, 0, 0, new EventChoice[]
                {
                    C("宽限半月，谁都有难处", "雪中送炭", 0, 3, "老周眼圈有点红，说这情他记下了"),
                    C("先结一半，剩下再说", "各退一步", 0.4, 0, "老周凑了一半给你，剩下的打了欠条"),
                    C("翻脸，再不合作", "钱要紧", 0.2, -3, "老周咬着牙结了账，从此绕着你的场走")
                }),
            new EventCard("chainA_3", "老周带着大单回来", "老周缓过来了，这回带着城里超市的长期订单：「上回的事，谢了。这单咱一起干？」",
                0, 0, 0, new EventChoice[]
                {
                    Buff("接长期单，绑在一起", "肉价顶一阵", 0, 4, 1.08, 1.0, 10, "超市的单子稳，老周给的价也硬，连着十来天都好卖"),
                    C("只结清旧账，不深绑", "落袋为安", 0.8, 2, "旧账一笔勾销，老周说你这人稳"),
                    C("趁机抬价敲一笔", "赚眼前", 1.2, -2, "钱是多赚了，老周嘴上不说，心里记了一笔")
                }),
            new EventCard("chainB_1", "陈老板订年猪", "屠宰场陈老板来订年猪：「体重得达标，膘情要匀，腊月里我统一拉。」",
                0, 0, 0, new EventChoice[]
                {
                    C("接单，按要求养", "稳当生意", 0, 2, "陈老板验了验圈，点头记下了你的号"),
                    C("接，但标准放宽些", "先应下来", 0.5, 0, "陈老板犹豫了一下，还是签了"),
                    C("不接，嫌约束多", "省事", 0, -1, "陈老板收起本子，去了隔壁场")
                }),
            new EventCard("chainB_2", "屠宰场抽检严", "陈老板来提醒：「上头抽检严，你那排污和药残得整一整，别到时候砸了招牌。」",
                0, 0, 0, new EventChoice[]
                {
                    C("花钱整改，达标要紧", "招牌值钱", -800, 3, "整改花了钱，陈老板验过说这回放心了"),
                    C("口头答应，回头再说", "敷衍一下", 0, 0, "陈老板将信将疑地走了"),
                    C("嫌麻烦，不改", "赌查不到", 0, -2, "陈老板皱眉，说你这态度他难做")
                }),
            new EventCard("chainB_3", "年猪兑现订单", "腊月到了，陈老板的车队停在门口：「按合同拉猪，价钱好说。」",
                0, 0, 0, new EventChoice[]
                {
                    Buff("足额交付，长期合作", "白条价顶一阵", 0, 4, 1.10, 1.0, 8, "年猪足额交了，陈老板把白条价给你顶了八天"),
                    C("部分交付，留些压栏", "不全押", 0.6, 1, "交了一半，陈老板说下回补齐"),
                    C("转卖别家，价更高", "失信于人", 1.0, -3, "别家价是高，陈老板的脸黑了，订单黄了")
                }),
            new EventCard("chainC_1", "刘站长的预警", "兽医站刘站长神色凝重：「邻县闹疫病了，建议你这边提前消毒打苗，别大意。」",
                0, 0, 0, new EventChoice[]
                {
                    C("全场消毒打苗", "防患未然", -1000, 3, "全场消了一遍，苗也补上了，刘站长说你这意识到位"),
                    C("只重点防几栏", "省着点", -400, 1, "重点栏防了，刘站长叮嘱剩下的也别松"),
                    C("不当回事", "赌运气", 0, -2, "刘站长摇头走了，说别等出事再找他")
                }),
            new EventCard("chainC_2", "疫病逼近", "疫病眼看逼近，刘站长要驻场排查：「让我进去看看，早发现早处置。」",
                0, 0, 0, new EventChoice[]
                {
                    C("配合封场排查", "信专业", 0, 3, "刘站长查得细，排了几处隐患，心里踏实"),
                    C("自家先处理着", "半信半疑", 0, 0, "你自己消了毒，刘站长说有问题随时喊他"),
                    C("瞒着不让进", "怕传出去", 0, -4, "刘站长吃了闭门羹，说你这要出大事")
                }),
            new EventCard("chainC_3", "擦肩而过", "疫病总算擦肩而过，刘站长来回访：「这回算运气，往后得有个长效机制。」",
                0, 0, 0, new EventChoice[]
                {
                    C("建长效防疫机制", "一劳永逸", -1500, 5, "机制建起来，刘站长说你这场往后稳了"),
                    C("请顿饭致谢", "面上周到", -300, 2, "一顿饭谢了刘站长，关系更近了"),
                    C("觉得没必要", "好了伤疤忘了疼", 0, -1, "刘站长叹口气，说随你吧")
                }),
        };

        public static EventCard GetChainCard(string chainId, int act)
        {
            string id = "chain" + chainId + "_" + (act + 1).ToString();
            for (int i = 0; i < ChainCards.Length; i++) if (ChainCards[i].Id == id) return ChainCards[i];
            return null;
        }

        public static bool IsChainCard(string id)
        {
            return id != null && id.StartsWith("chain");
        }

        public static string ChainIdFromCard(string id)
        {
            // "chainA_1" -> "A"
            if (id == null || id.Length < 7) return "";
            int us = id.IndexOf('_');
            if (us < 6) return "";
            return id.Substring(5, us - 5);
        }

        public static readonly int[] PenCapacity = new int[] { 6, 10, 16, 24, 34, 46 };
        public static readonly int[] PenPrice = new int[] { 3000, 8000, 20000, 50000, 120000 };
        public static readonly int[] FeederPrice = new int[] { 5000, 15000, 40000, 100000, 250000 };
        public static readonly int[] CleanerPrice = new int[] { 4000, 12000, 30000, 80000, 200000 };
        public static readonly int[] ClinicPrice = new int[] { 6000, 18000, 45000, 110000, 260000 };
        public static readonly int[] SecurityPrice = new int[] { 8000, 25000, 60000 };

        // ---- 选址：一块地一种活法 ----
        // 每项都是对既有公式的乘数，地块之间的差别不新增规则，只改已有效果的系数
        public static readonly FarmInfo[] Farms = new FarmInfo[]
        {
            new FarmInfo("hillside", "山区坡地",
                "地便宜，草料管够，就是太冷、太潮，猪长得慢，又好发瘟疫；拉猪的车进不来，卖价也压得低。",
                6000, 0.06, 0.90, 1.25, 0.92, 0.85,
                "便宜地皮适合先活下来，慢慢熬到有钱再换地方"),
            new FarmInfo("plain", "平原粮区",
                "挨着玉米地，饲料最便宜，路也顺。正因为大家都在这儿养猪，猪价卖不高。",
                24000, 0.05, 1.00, 0.86, 1.00, 0.96,
                "饲料便宜到极致，适合自繁自养、走量"),
            new FarmInfo("suburb", "城郊园区",
                "离屠宰场和菜市场都近，猪价卖得贵，环保查得最凶，租金最贵。",
                56000, 0.05, 1.08, 1.12, 1.20, 1.18,
                "卖价最高，但环保和租金两条压力一起压下来"),
        };

        public static FarmInfo GetFarm(string id)
        {
            for (int i = 0; i < Farms.Length; i++) if (Farms[i].Id == id) return Farms[i];
            return Farms[1];
        }

        public static int FarmIndex(string id)
        {
            for (int i = 0; i < Farms.Length; i++) if (Farms[i].Id == id) return i;
            return 1;
        }

        // 换个场只能搬走回本的六成：猪搬不过去、料搬不过去、圈舍地皮全归上家
        public const double MoveSalvage = 0.60;
        // 换场之后头一茬猪不认识你的老客户，售价先按八成算，养满 40 天慢慢回到原价
        public const double MoveSellPenalty = 0.20;
        public const double MoveSettleDays = 40.0;

        // ---- 环保：粪污积累 + 处理设施 + 抽检 ----
        // 每头猪每天排多少公斤粪污
        public const double ManurePerPig = 4.0;
        // 四种解法各自的能力，单位「可消纳的猪头数」：露天堆肥最便宜也最占地方
        public const double ManureCapDump = 4.0;
        public const double ManureCapCompost = 8.0;
        public const double ManureCapSeparate = 12.0;
        public const double ManureCapBiogas = 16.0;
        public static readonly int[] ManurePrice = new int[] { 5000, 16000, 40000, 90000 };
        public static readonly string[] ManureName = new string[] { "露天堆肥", "发酵床", "干湿分离", "沼气池" };
        public static readonly string[] ManureDesc = new string[]
        {
            "挖个坑先堆着，能拖几天是几天",
            "铺垫料让粪自己发酵，省事，能多养一倍",
            "把干粪湿尿分开送，处理量翻倍",
            "沼气池把粪变气，最费钱也最干净"
        };
        // 排放超过消纳能力之后，每超一成，抽检时被抓的概率涨这么多
        public const double ManureRiskPerUnit = 0.30;
        public const int ManureCheckEvery = 20;
        public const int ManureWarnDays = 5;
        public const double ManureFine = 3000.0;
        public const double ManureFinePerPig = 400.0;
        public const int ManureStopDays = 3;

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
        // ---- 衍生生意：代养订单 + 自营屠宰与冷链 ----
        // 集团代养：按存栏头数每天给固定的代养费，猪长到均重他们就拉走
        public const double ContractBase = 3.2;
        public const int ContractRepMin = 20;
        public const int ContractDays = 20;
        // 一头毛猪能出多少公斤白条；肉价在毛猪价上多加两道（加工 + 冷链）
        public const double MeatKg = 0.72;
        public const double ColdCapacity = 400.0;
        public const double ColdRot = 0.9;
        public static readonly double[] ColdPrice = new double[] { 6000, 18000, 45000 };
        public const double ColdPower = 12.0;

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
            new BreedInfo("藏香猪", 3400, 70.0, 4.5, 80.0, 55, "高原贵族，出栏慢但一头顶三头。", unchecked((int)0xFF8A6A4F)),
            new BreedInfo("长白猪", 2200, 24.0, 7.5, 128.0, 25, "母系良种，产仔多，做杂交母本最合适。", unchecked((int)0xFFF0EAE0)),
            new BreedInfo("杜洛克", 2600, 26.0, 8.5, 135.0, 35, "终端父本，长势猛，配杂交母猪出三元猪。", unchecked((int)0xFFC87941))
        };

        // 产仔数：长白多胎、杜洛克偏少，其余 2~4（现实长白窝产仔 12+，游戏压缩）
        public static void Litter(string breed, Random rnd, out int lo, out int hi)
        {
            if (breed == "长白猪") { lo = 3; hi = 5; }
            else if (breed == "杜洛克") { lo = 2; hi = 3; }
            else { lo = 2; hi = 4; }
        }

        // ---- v2.3 育种深化 ----
        public const int LineGoal = 5;             // 同品种优质后代满 5 头育成品系
        public const double LinePotential = 1.08;  // 计入品系进度的最低潜力
        public const double LineSellMul = 1.06;    // 品系售价加成
        public const double LineOfferMul = 1.05;   // 品系种猪报价加成
        public const double SemenBase = 300.0;     // 采精基础价 × 潜力
        public const double SemenMinPotential = 1.10;
        public const double SemenCooldown = 5.0;   // 每头公猪采精冷却天数
        public const double HybridGrowth1 = 1.06;  // 二元杂交长势
        public const double HybridGrowth2 = 1.10;  // 三元杂交长势
        public const double HybridBody = 1.04;     // 杂交抗病

        // ---- v2.4 对手 / 年报 / 肉鸽开局 ----
        public static readonly string[] RivalName = new string[] { "东坡猪场", "河湾养殖", "老李猪场" };
        public static readonly string[] RivalStrategyName = new string[] { "激进", "稳健", "保守" };
        public const double RivalBaseHerd = 90.0;      // 三家基准总存栏
        public const double RivalPriceK = 0.0004;      // 每超出 1 头压价 0.04%
        public const double RivalPriceClamp = 0.08;    // 价格影响封顶 ±8%
        public static readonly double[] ContestPrize = new double[] { 5000, 2000, 1000, 0 };
        public static readonly double[] ContestRep = new double[] { 5, 3, 1, 0 };
        // 肉鸽特质池
        public static readonly string[] TraitPool = new string[]
        {
            "饲料世家", "兽医世家", "祖传猪圈", "起步负债", "料路不通", "环保重点户", "老弱猪群", "名声受损"
        };
        public const double ChalFeedGood = 0.90;
        public const double ChalFeedBad = 1.15;
        public const double ChalSickGood = 0.85;
        public const double ChalRepBad = 0.80;
        public const double ChalStartLoan = 5000;
        public const double ChalLoanRateMul = 2.0;
        public const int ChalCheckEvery = 15;

        // ---- v2.5 关系网：4 个关键人，好感 0~100，≥40 才生效各自加成 ----
        public static readonly string[] NpcName = new string[] { "猪贩子老周", "屠宰场陈老板", "兽医站刘站长", "村支书" };
        public static readonly string[] NpcBonusDesc = new string[]
        {
            "收猪报价 ×1.05", "屠宰白条价 ×1.05", "发病 ×0.92 · 治病药费 ×0.90", "声誉获取 ×1.10 · 环保罚款 ×0.90"
        };
        public const double NpcStartFavor = 20.0;
        public const double NpcThreshold = 40.0;
        public const double NpcDealGain = 2.0;       // 成交一次 +2
        public const double NpcGiftCost = 500.0;     // 每季送礼一次
        public const double NpcGiftGain = 5.0;
        public const int NpcDecayDays = 10;          // 10 天无互动 -1
        public const double NpcDecay = 1.0;
        public const double NpcZhouOffer = 1.05;
        public const double NpcChenCold = 1.05;
        public const double NpcLiuSick = 0.92;
        public const double NpcLiuHeal = 0.90;
        public const double NpcSecRep = 1.10;
        public const double NpcSecFine = 0.90;
        // 剧情链：3 条 × 3 幕，幕间隔 ≥6 天
        public const int ChainGap = 6;
        public const int ChainActs = 3;
        public static readonly string[] ChainId = new string[] { "A", "B", "C" };
        public static readonly string[] ChainName = new string[] { "老周的赊账风波", "陈老板的年猪订单", "刘站长的疫情预警" };
        public static readonly int[] ChainStartDay = new int[] { 8, 14, 20 };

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
            new AchInfo("year1", "一年之计", "猪场经营满一个游戏年（160 天）"),
            new AchInfo("hedge1", "第一份套保", "完成一次生猪期货交割"),
            new AchInfo("inspay", "第一笔理赔", "拿到一次政策性保险赔付"),
            new AchInfo("debtfree", "无债一身轻", "借过银行贷款并全额还清"),
            new AchInfo("boss1", "当老板了", "雇到第一位员工"),
            new AchInfo("fullstaff", "班子齐了", "饲养员 3 名、兽医 2 名、场长 1 名全部到位"),
            new AchInfo("process1", "第一挂腊肉", "完成第一批深加工"),
            new AchInfo("biogas", "沼气点亮", "建成沼气池（粪污设施 4 级）"),
            new AchInfo("brand", "品牌肉", "卖出过品牌冷鲜肉"),
            new AchInfo("hybrid1", "三元杂交", "育成第一头三元杂交猪"),
            new AchInfo("line1", "自成一家", "育成第一个品系"),
            new AchInfo("semen1", "第一份精液订单", "完成一次采精出售"),
            new AchInfo("contest1", "猪王", "在猪王大赛夺冠"),
            new AchInfo("challenge1", "绝地翻盘", "挑战开局存活满一个游戏年"),
            new AchInfo("story1", "有故事的人", "完整走完一条剧情链"),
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

        // ---- v2.6 外部 mod：基础表 + mods 目录追加，迭代一律走 All* ----
        public static readonly List<BreedInfo> AllBreeds = new List<BreedInfo>(Breeds);
        public static readonly List<EventCard> AllCards = new List<EventCard>(Cards);
        public static int ModBreeds, ModCards;

        // 重载 mod：先回到基础表再追加，幂等；返回新增条目数
        public static int LoadMods(string dir)
        {
            AllBreeds.Clear(); AllBreeds.AddRange(Breeds);
            AllCards.Clear(); AllCards.AddRange(Cards);
            ModBreeds = 0; ModCards = 0;
            string md = Path.Combine(dir, "mods");
            ModBreeds = LoadBreedMod(Path.Combine(md, "品种.txt"));
            ModCards = LoadCardMod(Path.Combine(md, "事件卡.txt"));
            return ModBreeds + ModCards;
        }

        private static double MNum(string s, double def)
        {
            double v;
            if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out v)) return v;
            return def;
        }
        private static int MInt(string s, int def)
        {
            int v;
            if (int.TryParse(s, out v)) return v;
            return def;
        }
        private static double MClamp(double v, double lo, double hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }

        // 品种.txt 每行：名字|仔猪价|每公斤价|日长势|目标体重|解锁声誉|描述|色调
        private static int LoadBreedMod(string path)
        {
            if (!File.Exists(path)) return 0;
            int n = 0;
            string[] lines;
            try { lines = File.ReadAllLines(path); } catch { return 0; }
            for (int i = 0; i < lines.Length; i++)
            {
                string t = lines[i].Trim();
                if (t.Length == 0 || t.StartsWith("#")) continue;
                string[] p = t.Split('|');
                if (p.Length < 8) continue;
                string name = p[0].Trim();
                if (name.Length == 0 || name.Length > 12) continue;
                bool dupe = false;
                for (int j = 0; j < AllBreeds.Count; j++) if (AllBreeds[j].Name == name) dupe = true;
                if (dupe) continue;
                int piglet = (int)MClamp(MInt(p[1], 600), 100, 5000);
                double perKg = MClamp(MNum(p[2], 14), 5, 40);
                double growth = MClamp(MNum(p[3], 0.8), 0.3, 3.0);
                double target = MClamp(MNum(p[4], 110), 60, 220);
                int rep = (int)MClamp(MInt(p[5], 20), 0, 100);
                string desc = p[6].Trim();
                int tint = MInt(p[7], unchecked((int)0xFFC8A060));
                AllBreeds.Add(new BreedInfo(name, piglet, perKg, growth, target, rep, desc, tint));
                n++;
            }
            return n;
        }

        // 事件卡.txt 每行：id|标题|正文|权重|声誉门槛|存栏门槛|选项标签|钱|声誉|结果
        private static int LoadCardMod(string path)
        {
            if (!File.Exists(path)) return 0;
            int n = 0;
            string[] lines;
            try { lines = File.ReadAllLines(path); } catch { return 0; }
            for (int i = 0; i < lines.Length; i++)
            {
                string t = lines[i].Trim();
                if (t.Length == 0 || t.StartsWith("#")) continue;
                string[] p = t.Split('|');
                if (p.Length < 10) continue;
                string id = p[0].Trim();
                if (id.Length == 0 || id.Length > 24 || id.StartsWith("chain")) continue;
                bool dupe = false;
                for (int j = 0; j < AllCards.Count; j++) if (AllCards[j].Id == id) dupe = true;
                if (dupe) continue;
                string title = p[1].Trim();
                string body = p[2].Trim();
                if (title.Length == 0) continue;
                int weight = (int)MClamp(MInt(p[3], 5), 1, 20);
                double repMin = MClamp(MNum(p[4], 0), 0, 100);
                int pigsMin = (int)MClamp(MInt(p[5], 0), 0, 50);
                string label = p[6].Trim();
                double money = MClamp(MNum(p[7], 0), -50000, 50000);
                double rep = MClamp(MNum(p[8], 0), -20, 20);
                string result = p[9].Trim();
                EventChoice ch = new EventChoice(label.Length > 0 ? label : "确定", "", money, rep, result);
                AllCards.Add(new EventCard(id, title, body, weight, repMin, pigsMin, new EventChoice[] { ch }));
                n++;
            }
            return n;
        }

        public static BreedInfo GetBreed(string name)
        {
            for (int i = 0; i < AllBreeds.Count; i++)
            {
                if (AllBreeds[i].Name == name) return AllBreeds[i];
            }
            return AllBreeds[0];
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
