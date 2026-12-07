using System;
using System.Collections.Generic;

namespace PigTycoon
{
    public class Pig
    {
        public int Id;
        public string Name;
        public string Breed;
        public double Weight;
        public double Health;
        public double Hunger;
        public double AgeDays;
        public bool Male;
        public bool Sick;
        public double PregnantDaysLeft;
        public double BoughtPrice;
        // 打过疫苗的猪（按天计有效期），期间不容易被疫情放倒
        public double VaxDaysLeft;
        // 这笔猪是合同猪，被合同的保底价锁住了，得等企业来拉
        public bool Reserved;
        // 政策性育肥猪保险剩余天数（0 = 没投保）；投保后头 3 天是观察期，死了不赔
        public double InsuredDaysLeft;

        // ---- 个体化：性格、遗传基因、健康档案（V1.7 起在 UI 里真正起作用的先放这里） ----
        // 性格：0 温顺 / 1 急躁 / 2 贪吃 / 3 结实，各自在长势、掉膘、抗病上有不同的偏向
        public int Personality;
        // 三条遗传基因，1.0 是平均水平，0.85~1.15 之间浮动，后代向父母均值回归再带一点扰动
        public double GrowthGene = 1.0;
        public double BodyGene = 1.0;
        public double MeatGene = 1.0;
        // 父系/母系：只记母亲（分娩的那头）和栏里当时站着的公猪，用来判断近亲
        public int ParentId;
        public int SireId;
        public int PartnerId;   // 这次怀的是谁的孩子（自动配种时用来认父亲）
        // v2.3 杂交标记：0 纯种 / 1 二元杂交 / 2 三元杂交（杜洛克×杂交母猪）
        public int Hybrid;
        public double SemenCooldown;   // 采精冷却剩余天数
        public List<string> HealthLog = new List<string>();

        public BreedInfo Info { get { return Cfg.GetBreed(Breed); } }

        public Pig()
        {
            Health = 100;
            Hunger = 80;
        }

        public static Pig Create(int id, string breed, Random rnd, bool free)
        {
            BreedInfo b = Cfg.GetBreed(breed);
            Pig p = new Pig();
            p.Id = id;
            p.Breed = breed;
            p.Name = Cfg.PigNames[rnd.Next(Cfg.PigNames.Length)];
            p.Weight = b.TargetWeight * 0.16 + rnd.NextDouble() * 3.0;
            p.Health = 92 + rnd.NextDouble() * 8;
            p.Hunger = 75 + rnd.NextDouble() * 20;
            p.AgeDays = 0;
            p.Male = rnd.Next(100) < 45;
            p.PregnantDaysLeft = 0;
            p.BoughtPrice = free ? 0 : b.PigletPrice;
            p.Personality = rnd.Next(4);
            p.GrowthGene = 0.85 + rnd.NextDouble() * 0.30;
            p.BodyGene = 0.85 + rnd.NextDouble() * 0.30;
            p.MeatGene = 0.85 + rnd.NextDouble() * 0.30;
            p.HealthLog.Add("第 1 天，买回来的 " + breed + " 仔猪");
            return p;
        }

        public bool IsMature
        {
            get { return Weight >= Info.TargetWeight * 0.85; }
        }

        public bool IsBoarReady
        {
            get { return Male && AgeDays >= 4 && Health > 50 && !Sick; }
        }

        public double Progress
        {
            get
            {
                double r = Weight / Info.TargetWeight;
                if (r > 1.0) r = 1.0;
                if (r < 0) r = 0;
                return r;
            }
        }

        public static readonly string[] TraitName = new string[] { "温顺", "急躁", "贪吃", "结实" };

        public string TraitText { get { return TraitName[Personality % TraitName.Length]; } }

        // 性格对长势/掉膘/抗病的影响：各有各的强项，没有绝对的好猪
        public double TraitGrowth
        {
            get
            {
                if (Personality == 2) return 1.05;
                if (Personality == 1) return 1.03;
                return 1.0;
            }
        }

        public double TraitFatLoss
        {
            get
            {
                if (Personality == 3) return 0.85;
                if (Personality == 2) return 1.15;
                return 1.0;
            }
        }

        public double TraitSick
        {
            get
            {
                if (Personality == 3) return 0.80;
                if (Personality == 1) return 1.15;
                return 1.0;
            }
        }

        // 综合潜力：三条基因的均值，UI 上按星显示
        public double Potential { get { return (GrowthGene + BodyGene + MeatGene) / 3.0; } }

        // 杂交优势：二元 ×1.06、三元 ×1.10 长势；杂交个体抗病 ×1.04
        public double HybridGrowth
        {
            get
            {
                if (Hybrid >= 2) return Cfg.HybridGrowth2;
                if (Hybrid == 1) return Cfg.HybridGrowth1;
                return 1.0;
            }
        }
        public double HybridSickMul { get { return Hybrid >= 1 ? 1.0 / Cfg.HybridBody : 1.0; } }
        public string HybridText { get { return Hybrid >= 2 ? "三元杂交" : (Hybrid == 1 ? "二元杂交" : "纯种"); } }

        public string StarText
        {
            get
            {
                int n = (int)Math.Round((Potential - 0.85) / 0.30 * 5.0);
                if (n < 1) n = 1;
                if (n > 5) n = 5;
                return new string('★', n) + new string('☆', 5 - n);
            }
        }

        public void Log(string text)
        {
            HealthLog.Add(text);
            while (HealthLog.Count > 8) HealthLog.RemoveAt(0);
        }

        // 猪的表情：一眼就能从表格里认出这头猪现在什么处境
        public string Emoji
        {
            get
            {
                if (Sick) return "🤒";
                if (Health < 40) return "😰";
                if (PregnantDaysLeft > 0) return "🤰";
                if (Hunger < 20) return "😫";
                if (IsMature) return "🐷";
                if (Hunger < 45) return "😋";
                return "🙂";
            }
        }

        public string StatusText
        {
            get
            {
                if (Sick) return "生病";
                if (PregnantDaysLeft > 0) return "怀孕中";
                if (Hunger < 20) return "快饿死了";
                if (IsMature) return "可出栏";
                if (Hunger < 45) return "饿了";
                return "健康";
            }
        }

        // 现在这头猪按什么价走：体重压价 + 健康 + 生病，和现实收猪先看均重再看膘情一个道理
        public double SellPricePerKg(double rep, double meatMul)
        {
            return Info.PricePerKg * (1.0 + rep * 0.005) * meatMul;
        }

        public double MarketValue(double rep, double meatMul)
        {
            double v = Weight * Info.PricePerKg * (1.0 + rep * 0.005) * meatMul;
            if (IsMature) v *= 1.08;
            if (Health < 40) v *= 0.8;
            if (Sick) v *= 0.45;
            return Math.Max(0, v);
        }
    }
}
