using System;

namespace SportClubApp
{
    public class Trainer
    {
        public string Name { get; set; }
        public string SportType { get; set; }
        public DayOfWeek[] Days { get; set; }

        public Trainer(string name, string sportType, DayOfWeek[] days)
        {
            Name = name;
            SportType = sportType;
            Days = days;
        }

        public override string ToString()
        {
            return String.Format("{0} - {1}", Name, SportType);
        }
    }
}