using System;
using System.Collections.Generic;
using System.IO;

namespace SportClubApp
{
    public class MemberManager
    {
        private List<Member> members;
        private const string DataFile = "club_data.txt";

        public MemberManager()
        {
            members = new List<Member>();
        }

        public List<Member> GetMembers()
        {
            return members;
        }

        public void AddMember(MemberData data, int nextId)
        {
            if (string.IsNullOrEmpty(data.FullName) || data.Balance < 0 || data.EndDate <= data.StartDate || string.IsNullOrEmpty(data.TrainerName))
            {
                throw new ArgumentException("Введіть коректні дані!");
            }

            Membership membership;
            if (data.MembershipType == "Базовий")
            {
                membership = new BasicMembership(nextId, 500.0, data.EndDate, 0);
            }
            else
            {
                membership = new PremiumMembership(nextId, 1000.0, data.EndDate, 0, "Сауна, Басейн");
            }

            Member member = new Member(nextId, data.FullName, data.Balance, membership, data.SportType, data.StartDate, data.EndDate, data.TrainerName);
            members.Add(member);
        }

        public void EditMember(int index, MemberData data)
        {
            if (index < 0 || index >= members.Count)
            {
                throw new ArgumentException("Виберіть клієнта для редагування!");
            }

            if (string.IsNullOrEmpty(data.FullName) || data.Balance < 0 || data.EndDate <= data.StartDate || string.IsNullOrEmpty(data.TrainerName))
            {
                throw new ArgumentException("Введіть коректні дані!");
            }

            Member member = members[index];
            member.FullName = data.FullName;
            member.Balance = data.Balance;
            member.SportType = data.SportType;
            member.StartDate = data.StartDate;
            member.EndDate = data.EndDate;
            member.TrainerName = data.TrainerName;

            Membership membership;
            if (data.MembershipType == "Базовий")
            {
                membership = new BasicMembership(member.Membership.SubscriptionId, 500.0, data.EndDate, 0);
            }
            else
            {
                membership = new PremiumMembership(member.Membership.SubscriptionId, 1000.0, data.EndDate, 0, "Сауна, Басейн");
            }
            member.Membership = membership;
        }

        public void DeleteMember(int index)
        {
            if (index < 0 || index >= members.Count)
            {
                throw new ArgumentException("Виберіть клієнта для видалення!");
            }
            members.RemoveAt(index);
        }

        public void SaveData()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(DataFile))
                {
                    foreach (Member member in members)
                    {
                        writer.WriteLine(String.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6:yyyy-MM-dd}|{7}|{8:yyyy-MM-dd}|{9:yyyy-MM-dd}|{10}",
                            member.MemberId, member.FullName, member.Balance, member.Membership.Type,
                            member.Membership.SubscriptionId, member.Membership.Price, member.Membership.ExpiryDate,
                            member.SportType, member.StartDate, member.EndDate, member.TrainerName));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(String.Format("Помилка при збереженні: {0}", ex.Message));
            }
        }

        public void LoadData()
        {
            members.Clear();
            if (File.Exists(DataFile))
            {
                try
                {
                    using (StreamReader reader = new StreamReader(DataFile))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            string[] parts = line.Split('|');
                            if (parts.Length == 11)
                            {
                                int memberId = int.Parse(parts[0]);
                                string fullName = parts[1];
                                double balance = double.Parse(parts[2]);
                                string membershipType = parts[3];
                                int subscriptionId = int.Parse(parts[4]);
                                double price = double.Parse(parts[5]);
                                DateTime expiry = DateTime.Parse(parts[6]);
                                string sportType = parts[7];
                                DateTime startDate = DateTime.Parse(parts[8]);
                                DateTime endDate = DateTime.Parse(parts[9]);
                                string trainerName = parts[10];

                                Membership membership;
                                if (membershipType == "Basic")
                                {
                                    membership = new BasicMembership(subscriptionId, price, expiry, 0);
                                }
                                else
                                {
                                    membership = new PremiumMembership(subscriptionId, price, expiry, 0, "Сауна, Басейн");
                                }

                                Member member = new Member(memberId, fullName, balance, membership, sportType, startDate, endDate, trainerName);
                                members.Add(member);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(String.Format("Помилка при завантаженні: {0}", ex.Message));
                }
            }
        }
    }
}