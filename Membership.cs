using System;

namespace SportClubApp
{
    public abstract class Membership
    {
        protected int subscriptionId;
        protected double price;
        protected string type;
        protected DateTime expiryDate;
        protected int visitsLeft;

        public Membership()
            : this(0, 0.0, "Unknown", DateTime.Now, 0)
        {
        }

        public Membership(int id, double price, string type, DateTime expiry, int visits)
        {
            subscriptionId = id;
            this.price = price;
            this.type = type;
            expiryDate = expiry;
            visitsLeft = visits;
        }

        public virtual bool HasAccess(string facility)
        {
            return false;
        }

        public abstract string GetDescription();

        public abstract string Type { get; }

        public int SubscriptionId
        {
            get { return subscriptionId; }
            set { subscriptionId = value; }
        }

        public double Price
        {
            get { return price; }
            set { price = value; }
        }

        public DateTime ExpiryDate
        {
            get { return expiryDate; }
            set { expiryDate = value; }
        }

        public int VisitsLeft
        {
            get { return visitsLeft; }
            set { visitsLeft = value; }
        }
    }
}