using System;
using System.Windows.Forms;

namespace ManagementSuiteApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Создание пуленепробиваемого Win32-окна регистрации устройства
            Form authForm = new Form();
            authForm.Text = "🔐 ВЕРИФИКАЦИЯ MSA";
            authForm.Size = new System.Drawing.Size(320, 180);
            authForm.StartPosition = FormStartPosition.CenterScreen;
            authForm.FormBorderStyle = FormBorderStyle.FixedSingle;
            authForm.MaximizeBox = false;
            authForm.MinimizeBox = false;
            authForm.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);

            System.Drawing.Font customFont = new System.Drawing.Font("Roboto", 9, System.Drawing.FontStyle.Bold);

            Label lblInfo = new Label() { Text = "ВВЕДИТЕ УЛЬТИМАТИВНЫЙ КОД УСТРОЙСТВА:", Left = 15, Top = 15, Width = 280, ForeColor = System.Drawing.Color.White, Font = customFont };
            TextBox txtCode = new TextBox() { Left = 20, Top = 45, Width = 260, BackColor = System.Drawing.Color.FromArgb(45, 45, 48), ForeColor = System.Drawing.Color.Lime, Font = new System.Drawing.Font("Roboto", 12), PasswordChar = '●' };
            Button btnAuth = new Button() { Text = "🔒 ПРОВЕРИТЬ ДЕСКРИПТОР", Left = 20, Top = 85, Width = 260, Height = 35, BackColor = System.Drawing.Color.FromArgb(0, 120, 215), ForeColor = System.Drawing.Color.White, Font = customFont, FlatStyle = FlatStyle.Flat };

            authForm.Controls.Add(lblInfo);
            authForm.Controls.Add(txtCode);
            authForm.Controls.Add(btnAuth);

            bool isAuthorized = false;

            // Логика проверки секретного токена Никиты
            btnAuth.Click += (s, e) => {
                if (txtCode.Text == "832934") // Твой личный аппаратный ключ авторизации!
                {
                    isAuthorized = true;
                    authForm.Close(); // Освобождаем ОЗУ от окна верификации
                }
                else
                {
                    MessageBox.Show("КРИТИЧЕСКИЙ ОТКАЗ ДОСТУПА!\nКод устройства невалиден. Дескрипторы заблокированы.", "MSEM SECURITY FAULT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtCode.Clear();
                }
            };

            Application.Run(authForm);

            // Если хэндшейк прошёл успешно — нативно вызываем основное ядро формы!
            if (isAuthorized)
            {
                Application.Run(new MainForm());
            }
        }
    }
}
