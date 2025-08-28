using System;

namespace SportClubApp
{
    public class BasicMembership : Membership
    {
        public BasicMembership()
            : base()
        {
        }

        public BasicMembership(int id, double price, DateTime expiry, int visits)
            : base(id, price, "Basic", expiry, visits)
        {
        }

        public override bool HasAccess(string facility)
        {
            return facility == "Gym";
        }

        public override string GetDescription()
        {
            return String.Format("Базовий абонемент #{0}, Ціна: {1} грн, Термін: {2:dd.MM.yyyy}",
                subscriptionId, price, expiryDate);
        }

        public override string Type
        {
            get { return "Basic"; }
        }
    }
}