using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SportClubApp
{
    public class UIComponents
    {
        private readonly MainForm mainForm;
        private TextBox txtFullName;
        private TextBox txtBalance;
        private ComboBox cbMembershipType;
        private ComboBox cbSportType;
        private ComboBox cbTrainer;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private CheckBox chkGymAccess;
        private ListBox lstMembers;
        private TextBox txtMemberDetails;
        private TabControl tabControl;
        private SplitContainer splitContainer; // Додаємо поле для доступу до SplitContainer

        public UIComponents(MainForm form)
        {
            mainForm = form;
            InitializeComponents();
            // Налаштування SplitterDistance після ініціалізації
            mainForm.Load += (s, e) => AdjustSplitterDistance();
        }

        private void InitializeComponents()
        {
            mainForm.Text = "Спортивний клуб";
            mainForm.WindowState = FormWindowState.Maximized;
            mainForm.BackColor = Color.FromArgb(240, 240, 240);
            mainForm.Font = new Font("Segoe UI", 10);

            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            TabPage membersTab = new TabPage("Клієнти");
            TabPage trainersTab = new TabPage("Тренери");
            TabPage reportTab = new TabPage("Звіт");

            // Ініціалізація SplitContainer
            splitContainer = new SplitContainer();
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Orientation = Orientation.Horizontal;
            splitContainer.Panel1MinSize = 300; // Мінімальна висота верхньої панелі
            splitContainer.Panel2MinSize = 150; // Мінімальна висота нижньої панелі

            TableLayoutPanel inputPanel = new TableLayoutPanel();
            inputPanel.Dock = DockStyle.Fill;
            inputPanel.Width = 400;
            inputPanel.Padding = new Padding(20);
            inputPanel.RowCount = 11;
            inputPanel.ColumnCount = 2;
            inputPanel.AutoSize = true;
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));

            Label lblTitle = new Label();
            lblTitle.Text = "Управління клієнтами спортивного клубу";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.ForeColor = Color.FromArgb(0, 120, 215);
            inputPanel.Controls.Add(lblTitle, 0, 0);
            inputPanel.SetColumnSpan(lblTitle, 2);

            Label lblName = new Label();
            lblName.Text = "ПІБ:";
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            lblName.AutoSize = true;
            txtFullName = new TextBox();
            txtFullName.Width = 230;
            txtFullName.Margin = new Padding(5);
            inputPanel.Controls.Add(lblName, 0, 1);
            inputPanel.Controls.Add(txtFullName, 1, 1);

            Label lblBalance = new Label();
            lblBalance.Text = "Баланс (грн):";
            lblBalance.TextAlign = ContentAlignment.MiddleLeft;
            lblBalance.AutoSize = true;
            txtBalance = new TextBox();
            txtBalance.Width = 230;
            txtBalance.Margin = new Padding(5);
            inputPanel.Controls.Add(lblBalance, 0, 2);
            inputPanel.Controls.Add(txtBalance, 1, 2);

            Label lblMembership = new Label();
            lblMembership.Text = "Абонемент:";
            lblMembership.TextAlign = ContentAlignment.MiddleLeft;
            lblMembership.AutoSize = true;
            cbMembershipType = new ComboBox();
            cbMembershipType.Width = 230;
            cbMembershipType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMembershipType.Margin = new Padding(5);
            cbMembershipType.Items.AddRange(new object[] { "Базовий", "Преміум" });
            inputPanel.Controls.Add(lblMembership, 0, 3);
            inputPanel.Controls.Add(cbMembershipType, 1, 3);

            Label lblSport = new Label();
            lblSport.Text = "Вид спорту:";
            lblSport.TextAlign = ContentAlignment.MiddleLeft;
            lblSport.AutoSize = true;
            cbSportType = new ComboBox();
            cbSportType.Width = 230;
            cbSportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSportType.Margin = new Padding(5);
            cbSportType.Items.AddRange(new object[] { "Футбол", "Бокс", "Йога", "Плавання" });
            cbSportType.SelectedIndexChanged += new EventHandler(OnSportTypeChanged);
            inputPanel.Controls.Add(lblSport, 0, 4);
            inputPanel.Controls.Add(cbSportType, 1, 4);

            Label lblTrainer = new Label();
            lblTrainer.Text = "Тренер:";
            lblTrainer.TextAlign = ContentAlignment.MiddleLeft;
            lblTrainer.AutoSize = true;
            cbTrainer = new ComboBox();
            cbTrainer.Width = 230;
            cbTrainer.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTrainer.Margin = new Padding(5);
            inputPanel.Controls.Add(lblTrainer, 0, 5);
            inputPanel.Controls.Add(cbTrainer, 1, 5);

            Label lblStartDate = new Label();
            lblStartDate.Text = "Дата початку:";
            lblStartDate.TextAlign = ContentAlignment.MiddleLeft;
            lblStartDate.AutoSize = true;
            dtpStartDate = new DateTimePicker();
            dtpStartDate.Width = 230;
            dtpStartDate.Margin = new Padding(5);
            inputPanel.Controls.Add(lblStartDate, 0, 6);
            inputPanel.Controls.Add(dtpStartDate, 1, 6);

            Label lblEndDate = new Label();
            lblEndDate.Text = "Дата закінчення:";
            lblEndDate.TextAlign = ContentAlignment.MiddleLeft;
            lblEndDate.AutoSize = true;
            dtpEndDate = new DateTimePicker();
            dtpEndDate.Width = 230;
            dtpEndDate.Margin = new Padding(5);
            inputPanel.Controls.Add(lblEndDate, 0, 7);
            inputPanel.Controls.Add(dtpEndDate, 1, 7);

            chkGymAccess = new CheckBox();
            chkGymAccess.Text = "Доступ до залу";
            chkGymAccess.Margin = new Padding(5);
            inputPanel.Controls.Add(chkGymAccess, 1, 8);

            Label lblMemberDetails = new Label();
            lblMemberDetails.Text = "Деталі клієнта:";
            lblMemberDetails.TextAlign = ContentAlignment.MiddleLeft;
            lblMemberDetails.AutoSize = true;
            txtMemberDetails = new TextBox();
            txtMemberDetails.Width = 230;
            txtMemberDetails.Multiline = true;
            txtMemberDetails.Height = 60;
            txtMemberDetails.Margin = new Padding(5);
            txtMemberDetails.ReadOnly = true;
            inputPanel.Controls.Add(lblMemberDetails, 0, 9);
            inputPanel.Controls.Add(txtMemberDetails, 1, 9);

            // Панель для кнопок у нижньому лівому куті
            Panel buttonPanelContainer = new Panel();
            buttonPanelContainer.Dock = DockStyle.Bottom;
            buttonPanelContainer.Height = 150;
            buttonPanelContainer.Padding = new Padding(10);

            GroupBox buttonGroup = new GroupBox();
            buttonGroup.Text = "Керування клієнтами";
            buttonGroup.AutoSize = true;
            buttonGroup.Dock = DockStyle.Fill;

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel();
            buttonPanel.AutoSize = true;
            buttonPanel.FlowDirection = FlowDirection.LeftToRight;
            buttonPanel.Margin = new Padding(10);
            buttonPanel.Padding = new Padding(10);

            Button btnAddMember = CreateStyledButton("Додати клієнта");
            btnAddMember.Click += new EventHandler(OnAddMemberClick);
            buttonPanel.Controls.Add(btnAddMember);

            Button btnEditMember = CreateStyledButton("Редагувати клієнта");
            btnEditMember.Click += new EventHandler(OnEditMemberClick);
            buttonPanel.Controls.Add(btnEditMember);

            Button btnDeleteMember = CreateStyledButton("Видалити клієнта");
            btnDeleteMember.Click += new EventHandler(OnDeleteMemberClick);
            buttonPanel.Controls.Add(btnDeleteMember);

            Button btnSave = CreateStyledButton("Зберегти дані");
            btnSave.Click += new EventHandler(OnSaveClick);
            buttonPanel.Controls.Add(btnSave);

            Button btnLoad = CreateStyledButton("Завантажити дані");
            btnLoad.Click += new EventHandler(OnLoadClick);
            buttonPanel.Controls.Add(btnLoad);

            buttonGroup.Controls.Add(buttonPanel);
            buttonPanelContainer.Controls.Add(buttonGroup);
            splitContainer.Panel2.Controls.Add(buttonPanelContainer);

            lstMembers = new ListBox();
            lstMembers.Dock = DockStyle.Fill;
            lstMembers.Margin = new Padding(20);
            lstMembers.Font = new Font("Segoe UI", 10);
            lstMembers.IntegralHeight = false;
            lstMembers.SelectedIndexChanged += new EventHandler(OnMemberSelectedChanged);

            Panel listPanel = new Panel();
            listPanel.Dock = DockStyle.Fill;
            listPanel.Padding = new Padding(20);
            listPanel.Controls.Add(lstMembers);
            splitContainer.Panel2.Controls.Add(listPanel);

            splitContainer.Panel1.Controls.Add(inputPanel);
            membersTab.Controls.Add(splitContainer);

            ListBox trainersList = new ListBox();
            trainersList.Dock = DockStyle.Fill;
            trainersList.Margin = new Padding(20);
            trainersList.Font = new Font("Segoe UI", 10);
            trainersList.IntegralHeight = false;
            trainersTab.Controls.Add(trainersList);

            Panel reportPanel = new Panel();
            reportPanel.Dock = DockStyle.Fill;
            reportPanel.Padding = new Padding(20);

            FlowLayoutPanel reportButtonPanel = new FlowLayoutPanel();
            reportButtonPanel.AutoSize = true;
            reportButtonPanel.FlowDirection = FlowDirection.LeftToRight;
            reportButtonPanel.Margin = new Padding(10);
            reportButtonPanel.Padding = new Padding(10);

            Button btnGenerateReport = CreateStyledButton("Генерувати звіт");
            btnGenerateReport.Click += new EventHandler(OnGenerateReportClick);
            reportButtonPanel.Controls.Add(btnGenerateReport);

            Button btnOpenReport = CreateStyledButton("Відкрити звіт");
            btnOpenReport.Click += new EventHandler(OnOpenReportClick);
            reportButtonPanel.Controls.Add(btnOpenReport);

            reportPanel.Controls.Add(reportButtonPanel);

            tabControl.Controls.Add(membersTab);
            tabControl.Controls.Add(trainersTab);
            tabControl.Controls.Add(reportTab);

            reportTab.Controls.Add(reportPanel);

            mainForm.Controls.Add(tabControl);
        }

        private void AdjustSplitterDistance()
        {
            if (splitContainer != null && splitContainer.Width > (splitContainer.Panel1MinSize + splitContainer.Panel2MinSize))
            {
                splitContainer.SplitterDistance = splitContainer.Panel1MinSize + 100; // Динамічне налаштування
            }
            else
            {
                splitContainer.SplitterDistance = splitContainer.Width - splitContainer.Panel2MinSize - 50; // Забезпечуємо мінімальний простір
            }
        }

        private void OnSportTypeChanged(object sender, EventArgs e)
        {
            mainForm.UpdateTrainerList();
        }

        private void OnAddMemberClick(object sender, EventArgs e)
        {
            mainForm.AddMember();
            UpdateSelectedMemberDetails();
        }

        private void OnEditMemberClick(object sender, EventArgs e)
        {
            mainForm.EditMember();
            UpdateSelectedMemberDetails();
        }

        private void OnDeleteMemberClick(object sender, EventArgs e)
        {
            mainForm.DeleteMember();
            UpdateSelectedMemberDetails();
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            mainForm.SaveData();
            UpdateSelectedMemberDetails();
        }

        private void OnLoadClick(object sender, EventArgs e)
        {
            mainForm.LoadData();
            UpdateSelectedMemberDetails();
        }

        private void OnGenerateReportClick(object sender, EventArgs e)
        {
            mainForm.GenerateReport();
        }

        private void OnOpenReportClick(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("report.txt");
            }
            catch (Exception ex)
            {
                MessageBox.Show(String.Format("Помилка при відкритті звіту: {0}", ex.Message));
            }
        }

        private void OnMemberSelectedChanged(object sender, EventArgs e)
        {
            UpdateSelectedMemberDetails();
        }

        private void UpdateSelectedMemberDetails()
        {
            int index = lstMembers.SelectedIndex;
            if (index != -1 && mainForm != null)
            {
                Member member = mainForm.GetMembers()[index];
                txtMemberDetails.Text = member.GetMemberInfo();
            }
            else
            {
                txtMemberDetails.Text = "Жоден клієнт не вибрано.";
            }
        }

        private Button CreateStyledButton(string text)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = 200;
            button.Height = 40;
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Color.FromArgb(0, 120, 215);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Margin = new Padding(5);
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 150, 255);
            return button;
        }

        public MemberData GetInputData()
        {
            MemberData data = new MemberData();
            data.FullName = txtFullName.Text;
            double balance;
            data.Balance = double.TryParse(txtBalance.Text, out balance) ? balance : 0;
            data.MembershipType = cbMembershipType.SelectedItem != null ? cbMembershipType.SelectedItem.ToString() : "";
            data.SportType = cbSportType.SelectedItem != null ? cbSportType.SelectedItem.ToString() : "";
            data.TrainerName = cbTrainer.SelectedItem != null ? cbTrainer.SelectedItem.ToString().Split(new[] { " - " }, StringSplitOptions.None)[0] : "";
            data.StartDate = dtpStartDate.Value;
            data.EndDate = dtpEndDate.Value;
            data.GymAccess = chkGymAccess.Checked;
            return data;
        }

        public void SetInputData(Member member)
        {
            txtFullName.Text = member.FullName;
            txtBalance.Text = member.Balance.ToString();
            cbMembershipType.SelectedItem = member.Membership.Type == "Basic" ? "Базовий" : "Преміум";
            cbSportType.SelectedItem = member.SportType;
            dtpStartDate.Value = member.StartDate;
            dtpEndDate.Value = member.EndDate;
            chkGymAccess.Checked = member.CanAccessFacility("Gym");

            string trainerString = "";
            foreach (Trainer trainer in mainForm.GetTrainers())
            {
                if (trainer.Name == member.TrainerName && trainer.SportType == member.SportType)
                {
                    trainerString = trainer.ToString();
                    break;
                }
            }
            cbTrainer.SelectedItem = trainerString;
        }

        public void ClearInputs()
        {
            txtFullName.Clear();
            txtBalance.Clear();
            cbMembershipType.SelectedIndex = -1;
            cbSportType.SelectedIndex = -1;
            cbTrainer.SelectedIndex = -1;
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now.AddMonths(1);
            chkGymAccess.Checked = false;
            txtMemberDetails.Text = "Жоден клієнт не вибрано.";
        }

        public void UpdateMemberList(List<Member> members)
        {
            lstMembers.Items.Clear();
            if (members != null && members.Count > 0)
            {
                foreach (Member member in members)
                {
                    lstMembers.Items.Add(member.GetMemberInfo());
                }
                MessageBox.Show($"Оновлено {members.Count} клієнтів."); // Відлагодження
            }
            else
            {
                MessageBox.Show("Список клієнтів порожній.");
            }
            UpdateSelectedMemberDetails();
        }

        public void UpdateTrainerList(List<Trainer> trainers, string selectedSport)
        {
            cbTrainer.Items.Clear();
            if (!string.IsNullOrEmpty(selectedSport))
            {
                foreach (Trainer trainer in trainers)
                {
                    if (trainer.SportType == selectedSport)
                    {
                        cbTrainer.Items.Add(trainer.ToString());
                    }
                }
                if (cbTrainer.Items.Count > 0)
                {
                    cbTrainer.SelectedIndex = 0;
                }
            }
        }

        public int SelectedMemberIndex
        {
            get { return lstMembers.SelectedIndex; }
        }

        public ListBox TrainersList
        {
            get { return tabControl.TabPages[1].Controls[0] as ListBox; }
        }
    }
}