using System;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;

namespace ManagementSuiteApp
{
    public class MainForm : Form
    {
        // Левое крыло: Системные Утилиты
        private Button btnChecker;
        private Button btnFlash;
        private Button btnSecurity;
        private Button btnDinner;

        // Правое крыло: Active Directory (Управление пользователями)
        private Label lblAdTitle;
        private Label lblName;
        private TextBox txtPersonName;
        private Label lblCode;
        private TextBox txtPersonCode;
        private Label lblGroup;
        private ComboBox cmbGroups;
        private Button btnAddPerson;
        private ListBox listUsers;

        // НОВЫЕ РЫЧАГИ УПРАВЛЕНИЯ ПЕРСОНАМИ
        private Button btnDeletePerson;
        private Button btnClearDomain;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;

        public MainForm()
        {
            // Спецификации расширенного Win32-окна для размещения элементов управления
            this.Text = "MANAGEMENT SUITE APP v1.8 [AD Control Edition]";
            this.Size = new Size(720, 480); // Немного увеличили высоту под новые кнопки управления
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(28, 28, 28); // Тёмно-неоновый стиль империи

            Font adminFont = new Font("Roboto", 10, FontStyle.Bold);
            Font regularFont = new Font("Roboto", 9, FontStyle.Regular);

            // =========================================================================
            // ЛЕВАЯ ПАНЕЛЬ: УТИЛИТЫ И КУЛИНАРИЯ
            // =========================================================================
            btnChecker = new Button() { Text = "🔍 WINDOWS CHECKER", Location = new Point(20, 20), Size = new Size(150, 140), BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };
            btnChecker.Click += (s, e) => { lblStatus.Text = "[MSA] Инициализация Windows Checker... Сканирование Roboto штук!"; Process.Start("regedit.exe"); };

            btnFlash = new Button() { Text = "💾 WINDOWS FLASH", Location = new Point(190, 20), Size = new Size(150, 140), BackColor = Color.FromArgb(16, 124, 65), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };
            btnFlash.Click += (s, e) => { lblStatus.Text = "[MSA] Движок WindowsFlash.exe активен. Образ Longhorn Beta 1 взведён!"; Process.Start("diskmgmt.msc"); };

            btnSecurity = new Button() { Text = "🔒 SECURITY DOOR", Location = new Point(20, 180), Size = new Size(150, 140), BackColor = Color.FromArgb(183, 28, 28), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };
            btnSecurity.Click += (s, e) => { lblStatus.Text = "[SECURITY] Железный занавес Security-Door запечатан! Проверка прав СИСТЕМЫ."; Process.Start("cmd.exe", "/k whoami"); };

            btnDinner = new Button() { Text = "🍝 MSA DINNER", Location = new Point(190, 180), Size = new Size(150, 140), BackColor = Color.FromArgb(230, 81, 0), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };
            btnDinner.Click += (s, e) => { lblStatus.Text = "[KITCHEN] Кабинет Спагэтти.cab успешно развёрнут в ОЗУ. Сытость: ♾"; };

            // =========================================================================
            // ПРАВАЯ ПАНЕЛЬ: ACTIVE DIRECTORY И СОВРЕМЕННЫЙ КОНТРОЛЬ ЮЗЕРОВ
            // =========================================================================
            lblAdTitle = new Label() { Text = "👥 СУВЕРЕННЫЙ ПУЛЬТ ACTIVE DIRECTORY", Location = new Point(370, 20), Width = 310, ForeColor = Color.FromArgb(0, 120, 215), Font = adminFont };

            lblName = new Label() { Text = "Имя персоны:", Location = new Point(370, 50), Width = 100, ForeColor = Color.White, Font = regularFont };
            txtPersonName = new TextBox() { Location = new Point(480, 47), Width = 200, BackColor = Color.FromArgb(45, 45, 48), ForeColor = Color.Lime, Font = regularFont };

            lblCode = new Label() { Text = "Личный код:", Location = new Point(370, 80), Width = 100, ForeColor = Color.White, Font = regularFont };
            txtPersonCode = new TextBox() { Location = new Point(480, 77), Width = 200, BackColor = Color.FromArgb(45, 45, 48), ForeColor = Color.Lime, Font = regularFont };

            lblGroup = new Label() { Text = "Группа прав:", Location = new Point(370, 110), Width = 100, ForeColor = Color.White, Font = regularFont };
            cmbGroups = new ComboBox() { Location = new Point(480, 107), Width = 200, BackColor = Color.FromArgb(45, 45, 48), ForeColor = Color.White, Font = regularFont, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGroups.Items.Add("MSA (Management Suite Admin)");
            cmbGroups.Items.Add("MSU (Management Suite User)");
            cmbGroups.SelectedIndex = 0;

            btnAddPerson = new Button() { Text = "➕ ИНЖЕКТИРОВАТЬ ПЕРСОНУ", Location = new Point(370, 140), Size = new Size(310, 30), BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };

            listUsers = new ListBox() { Location = new Point(370, 180), Size = new Size(310, 140), BackColor = Color.FromArgb(45, 45, 48), ForeColor = Color.Cyan, Font = regularFont };
            listUsers.Items.Add("[MSA] Nikita | Token: 832934 (Supreme Owner)");

            // НОВАЯ КНОПКА 1: Удаление выбранного юзера из ОЗУ хоста
            btnDeletePerson = new Button() { Text = "🪓 УДАЛИТЬ ПЕРСОНУ", Location = new Point(370, 330), Size = new Size(150, 32), BackColor = Color.FromArgb(183, 28, 28), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };

            // НОВАЯ КНОПКА 2: Тотальное обнуление всего списка домена
            btnClearDomain = new Button() { Text = "🧹 СБРОСИТЬ КЭШ", Location = new Point(530, 330), Size = new Size(150, 32), BackColor = Color.FromArgb(61, 61, 61), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };

            // Логика: Добавление персоны
            btnAddPerson.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtPersonName.Text) || string.IsNullOrWhiteSpace(txtPersonCode.Text))
                {
                    MessageBox.Show("ОШИБКА ДЕПЛОЯ!\nПоля 'Имя' и 'Личный код' не могут быть пустыми.", "Active Directory Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string selectedGroup = cmbGroups.SelectedIndex == 0 ? "MSA" : "MSU";
                string newUserLog = $"[{selectedGroup}] {txtPersonName.Text} | Code: {txtPersonCode.Text}";
                listUsers.Items.Add(newUserLog);
                lblStatus.Text = $"[AD] Персона '{txtPersonName.Text}' добавлена в группу {selectedGroup}!";
                txtPersonName.Clear();
                txtPersonCode.Clear();
            };

            // Логика: Ручное удаление выделенного юзера
            btnDeletePerson.Click += (s, e) => {
                if (listUsers.SelectedItem != null)
                {
                    string selectedUser = listUsers.SelectedItem.ToString();

                    // Блокируем удаление Верховного Создателя! Защита ring-0!
                    if (selectedUser.Contains("Nikita (Supreme Owner)"))
                    {
                        MessageBox.Show("КРИТИЧЕСКИЙ ОТКАЗ БЕЗОПАСНОСТИ!\nУчётная запись Создателя Nikita защищена флагом Read-Only и не может быть удалена.", "MSEM DEFENSE BLOCKED", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    listUsers.Items.Remove(listUsers.SelectedItem);
                    lblStatus.Text = "[AD] Учётная запись успешно стёрта из таблиц Active Directory.";
                }
                else
                {
                    lblStatus.Text = "[ВАРНИНГ] Сначала выдели юзера мышкой в списке для удаления!";
                }
            };

            // Логика: Полная очистка всего доменного кэша пользователей
            btnClearDomain.Click += (s, e) => {
                listUsers.Items.Clear();
                // Автоматически возвращаем рут-аккаунт Никиты после вайпа
                listUsers.Items.Add("[MSA] Nikita | Token: 832934 (Supreme Owner)");
                lblStatus.Text = "[AD] База данных домена очищена. Скрипт восстановления рута выполнен.";
            };

            // =========================================================================
            // НИЖНИЙ СТАТУС-БАР (Под патронажем MSEM)
            // =========================================================================
            statusStrip = new StatusStrip() { BackColor = Color.FromArgb(45, 45, 48) };
            lblStatus = new ToolStripStatusLabel("Статус: Модуль контроля запущен. Доступны рычаги удаления и сброса кэша.");
            lblStatus.ForeColor = Color.Lime;
            lblStatus.Font = new Font("Roboto", 9, FontStyle.Regular);
            statusStrip.Items.Add(lblStatus);

            // Монтируем компоненты обеих панелей и новые кнопки управления на холст формы
            this.Controls.Add(btnChecker);
            this.Controls.Add(btnFlash);
            this.Controls.Add(btnSecurity);
            this.Controls.Add(btnDinner);

            this.Controls.Add(lblAdTitle);
            this.Controls.Add(lblName);
            this.Controls.Add(txtPersonName);
            this.Controls.Add(lblCode);
            this.Controls.Add(txtPersonCode);
            this.Controls.Add(lblGroup);
            this.Controls.Add(cmbGroups);
            this.Controls.Add(btnAddPerson);
            this.Controls.Add(listUsers); this.Controls.Add(btnDeletePerson); this.Controls.Add(btnClearDomain); this.Controls.Add(statusStrip);
        }
    }
}