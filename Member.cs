using System;

namespace SportClubApp
{
    public class Member
    {
        private int memberId;
        private string fullName;
        private double balance;
        private Membership membership;
        private string sportType;
        private DateTime startDate;
        private DateTime endDate;
        private string trainerName;

        public Member()
        {
            memberId = 0;
            fullName = "";
            balance = 0.0;
            membership = new BasicMembership();
            sportType = "";
            startDate = DateTime.Now;
            endDate = DateTime.Now.AddMonths(1);
            trainerName = "";
        }

        public Member(int id, string name, double bal, Membership sub, string sport, DateTime start, DateTime end, string trainer)
        {
            memberId = id;
            fullName = name;
            balance = bal;
            membership = sub;
            sportType = sport;
            startDate = start;
            endDate = end;
            trainerName = trainer;
        }

        public bool CanAccessFacility(string facility)
        {
            return membership.HasAccess(facility);
        }

        public string GetMemberInfo()
        {
            // Заменяем строковую интерполяцию на String.Format для совместимости
            return String.Format("{0} - {1} - Баланс: {2} грн - Спорт: {3} - Тренер: {4} - {5:dd.MM.yyyy} - {6:dd.MM.yyyy}",
                fullName, membership.Type, balance, sportType, trainerName, startDate, endDate);
        }

        public void UpdateBalance(double amount)
        {
            balance += amount;
        }

        public bool IsSubscriptionValid()
        {
            return membership.ExpiryDate >= DateTime.Now;
        }

        public void UpdateMembership(Membership newMembership)
        {
            membership = newMembership;
        }

        public void UpdateMembership(int newId, double newPrice)
        {
            membership.SubscriptionId = newId;
            membership.Price = newPrice;
        }

        public int MemberId
        {
            get { return memberId; }
            set { memberId = value; }
        }

        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }

        public double Balance
        {
            get { return balance; }
            set { balance = value; }
        }

        public Membership Membership
        {
            get { return membership; }
            set { membership = value; }
        }

        public string SportType
        {
            get { return sportType; }
            set { sportType = value; }
        }

        public DateTime StartDate
        {
            get { return startDate; }
            set { startDate = value; }
        }

        public DateTime EndDate
        {
            get { return endDate; }
            set { endDate = value; }
        }

        public string TrainerName
        {
            get { return trainerName; }
            set { trainerName = value; }
        }
    }
}