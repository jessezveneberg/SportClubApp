using System;

namespace SportClubApp
{
    public class MemberData
    {
        private string fullName;
        private double balance;
        private string membershipType;
        private string sportType;
        private string trainerName;
        private DateTime startDate;
        private DateTime endDate;
        private bool gymAccess;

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

        public string MembershipType
        {
            get { return membershipType; }
            set { membershipType = value; }
        }

        public string SportType
        {
            get { return sportType; }
            set { sportType = value; }
        }

        public string TrainerName
        {
            get { return trainerName; }
            set { trainerName = value; }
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

        public bool GymAccess
        {
            get { return gymAccess; }
            set { gymAccess = value; }
        }
    }
}