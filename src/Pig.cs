using System;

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
            return p;
        }

        public bool IsMature
        {
            get { return Weight >= Info.TargetWeight * 0.85; }
        }

        public bool IsBoarReady
        {
            get { return Male && AgeDays > 4 && Health > 50 && !Sick; }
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
