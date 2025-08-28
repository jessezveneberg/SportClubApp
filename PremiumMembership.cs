using System;

namespace SportClubApp
{
    public class PremiumMembership : Membership
    {
        private string additionalServices;

        public PremiumMembership()
            : base()
        {
            additionalServices = "";
        }

        public PremiumMembership(int id, double price, DateTime expiry, int visits, string services)
            : base(id, price, "Premium", expiry, visits)
        {
            additionalServices = services;
        }

        public override bool HasAccess(string facility)
        {
            return facility == "Gym" || facility == "Sauna";
        }

        public override string GetDescription()
        {
            return String.Format("Преміум абонемент #{0}, Ціна: {1} грн, Термін: {2:dd.MM.yyyy}, Послуги: {3}",
                subscriptionId, price, expiryDate, additionalServices);
        }

        public override string Type
        {
            get { return "Premium"; }
        }

        public string AdditionalServices
        {
            get { return additionalServices; }
            set { additionalServices = value; }
        }
    }
}