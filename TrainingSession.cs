using System;
using System.Collections.Generic;

namespace SportClubApp
{
    public class TrainingSession
    {
        private int sessionId;
        private string trainerName;
        private DateTime date;
        private List<Member> participants;

        public TrainingSession()
        {
            sessionId = 0;
            trainerName = "";
            date = DateTime.Now;
            participants = new List<Member>();
        }

        public TrainingSession(int id, string trainer, DateTime dt, List<Member> members)
        {
            sessionId = id;
            trainerName = trainer;
            date = dt;
            participants = members;
        }

        public void AddParticipant(Member member)
        {
            participants.Add(member);
        }

        public string GetSessionInfo()
        {
            return String.Format("Тренування #{0}, Тренер: {1}, Дата: {2}, Учасників: {3}",
                sessionId, trainerName, date, participants.Count);
        }

        public bool HasParticipant(Member member)
        {
            return participants.Contains(member);
        }

        public int GetParticipantCount()
        {
            return participants.Count;
        }

        public int SessionId
        {
            get { return sessionId; }
            set { sessionId = value; }
        }

        public string TrainerName
        {
            get { return trainerName; }
            set { trainerName = value; }
        }

        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        public List<Member> Participants
        {
            get { return participants; }
            set { participants = value; }
        }
    }
}