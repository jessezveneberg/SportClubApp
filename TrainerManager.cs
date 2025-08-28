using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SportClubApp
{
    public class TrainerManager
    {
        private List<Trainer> trainers;

        public TrainerManager()
        {
            trainers = new List<Trainer>();
            InitializeTrainers();
        }

        public List<Trainer> GetTrainers()
        {
            return trainers;
        }

        private void InitializeTrainers()
        {
            trainers.Add(new Trainer("Іван Іванов", "Футбол", new[] { DayOfWeek.Monday, DayOfWeek.Wednesday }));
            trainers.Add(new Trainer("Петро Петров", "Футбол", new[] { DayOfWeek.Tuesday, DayOfWeek.Thursday }));
            trainers.Add(new Trainer("Олена Сидорова", "Бокс", new[] { DayOfWeek.Monday, DayOfWeek.Friday }));
            trainers.Add(new Trainer("Марія Коваль", "Йога", new[] { DayOfWeek.Tuesday, DayOfWeek.Saturday }));
            trainers.Add(new Trainer("Андрій Шевченко", "Плавання", new[] { DayOfWeek.Wednesday, DayOfWeek.Sunday }));
        }

        public void UpdateTrainerList(ListBox listBox)
        {
            listBox.Items.Clear();
            foreach (Trainer trainer in trainers)
            {
                listBox.Items.Add(String.Format("{0} - {1} ({2})", trainer.Name, trainer.SportType, string.Join(", ", trainer.Days)));
            }
        }
    }
}