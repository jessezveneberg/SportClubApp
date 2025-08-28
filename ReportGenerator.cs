using System;
using System.Collections.Generic;
using System.IO;

namespace SportClubApp
{
    public class ReportGenerator
    {
        private const string ReportFile = "report.txt";

        public void GenerateReport(List<Member> members)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(ReportFile))
                {
                    writer.WriteLine("Повний звіт спортивного клубу");
                    writer.WriteLine("==================================");
                    foreach (Member member in members)
                    {
                        writer.WriteLine(String.Format("Ім'я клієнта: {0}", member.FullName));
                        writer.WriteLine(String.Format("Ім'я тренера: {0}", member.TrainerName));
                        writer.WriteLine(String.Format("Вид спорту: {0}", member.SportType));
                        writer.WriteLine(String.Format("Дата та час проведення: {0:dd.MM.yyyy} - {1:dd.MM.yyyy}", member.StartDate, member.EndDate));
                        writer.WriteLine(String.Format("Тип абонементу: {0}", member.Membership.Type));
                        writer.WriteLine(String.Format("Баланс: {0} грн", member.Balance));
                        writer.WriteLine("----------------------------------");
                    }
                    writer.WriteLine("==================================");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(String.Format("Помилка при генерації звіту: {0}", ex.Message));
            }
        }
    }
}