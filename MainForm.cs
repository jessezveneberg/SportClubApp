using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SportClubApp
{
    public partial class MainForm : Form
    {
        private readonly MemberManager memberManager;
        private readonly TrainerManager trainerManager;
        private readonly ReportGenerator reportGenerator;
        private readonly UIComponents uiComponents;

        public MainForm()
        {
            InitializeComponent();
            memberManager = new MemberManager();
            trainerManager = new TrainerManager();
            reportGenerator = new ReportGenerator();
            uiComponents = new UIComponents(this);
            DoubleBuffered = true;
            LoadData();
            UpdateTrainersTab();
            uiComponents.UpdateMemberList(memberManager.GetMembers()); // Оновлюємо список при старті
            AddTestDataIfEmpty(); // Додаємо тестові дані, якщо список порожній
            this.Refresh();
        }

     
        private void AddTestDataIfEmpty()
        {
            if (memberManager.GetMembers().Count == 0)
            {
                MemberData testData1 = new MemberData
                {
                    FullName = "Іван Іванов",
                    Balance = 1000.0,
                    MembershipType = "Базовий",
                    SportType = "Футбол",
                    TrainerName = "Іван Іванов",
                    StartDate = new DateTime(2025, 6, 1),
                    EndDate = new DateTime(2025, 7, 1),
                    GymAccess = true
                };
                memberManager.AddMember(testData1, 1);

                MemberData testData2 = new MemberData
                {
                    FullName = "Петро Петров",
                    Balance = 1500.0,
                    MembershipType = "Преміум",
                    SportType = "Бокс",
                    TrainerName = "Олена Сидорова",
                    StartDate = new DateTime(2025, 6, 1),
                    EndDate = new DateTime(2025, 8, 1),
                    GymAccess = true
                };
                memberManager.AddMember(testData2, 2);

                uiComponents.UpdateMemberList(memberManager.GetMembers());
                memberManager.SaveData(); // Зберігаємо тестові дані
                MessageBox.Show("Додано тестових клієнтів. Перевірте список!");
            }
        }

        public List<Trainer> GetTrainers()
        {
            return trainerManager.GetTrainers();
        }

        public List<Member> GetMembers() // Новий публічний метод
        {
            return memberManager.GetMembers();
        }

        public void AddMember()
        {
            try
            {
                MemberData data = uiComponents.GetInputData();
                memberManager.AddMember(data, memberManager.GetMembers().Count + 1);
                uiComponents.UpdateMemberList(memberManager.GetMembers());
                uiComponents.ClearInputs();
                MessageBox.Show("Клієнта додано!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void EditMember()
        {
            try
            {
                int index = uiComponents.SelectedMemberIndex;
                MemberData data = uiComponents.GetInputData();
                memberManager.EditMember(index, data);
                uiComponents.UpdateMemberList(memberManager.GetMembers());
                uiComponents.ClearInputs();
                MessageBox.Show("Дані клієнта оновлено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void DeleteMember()
        {
            try
            {
                int index = uiComponents.SelectedMemberIndex;
                if (MessageBox.Show("Ви впевнені, що хочете видалити цього клієнта?", "Підтвердження", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    memberManager.DeleteMember(index);
                    uiComponents.UpdateMemberList(memberManager.GetMembers());
                    uiComponents.ClearInputs();
                    MessageBox.Show("Клієнта видалено!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void SaveData()
        {
            try
            {
                memberManager.SaveData();
                uiComponents.UpdateMemberList(memberManager.GetMembers());
                MessageBox.Show("Дані успішно збережено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void LoadData()
        {
            try
            {
                memberManager.LoadData();
                uiComponents.UpdateMemberList(memberManager.GetMembers());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void GenerateReport()
        {
            try
            {
                reportGenerator.GenerateReport(memberManager.GetMembers());
                MessageBox.Show("Звіт згенеровано!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void UpdateTrainerList()
        {
            MemberData data = uiComponents.GetInputData();
            uiComponents.UpdateTrainerList(trainerManager.GetTrainers(), data.SportType);
        }

        public void OnMemberSelected()
        {
            int index = uiComponents.SelectedMemberIndex;
            if (index != -1)
            {
                Member member = memberManager.GetMembers()[index];
                uiComponents.SetInputData(member);
            }
        }

        private void UpdateTrainersTab()
        {
            trainerManager.UpdateTrainerList(uiComponents.TrainersList);
        }
    }
}