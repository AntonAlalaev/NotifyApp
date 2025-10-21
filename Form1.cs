
namespace NotifyApp
{
    public partial class Form1 : Form
    {
        // Иконка в области уведомлений (трей)
        private NotifyIcon? trayIcon;

        // Контекстное меню для иконки в трее
        private ContextMenuStrip? trayMenu;

        // Таймер для периодических напоминаний
        private System.Windows.Forms.Timer? reminderTimer;

        // Интервал напоминаний в минутах (по умолчанию 30)
        private int reminderIntervalMinutes = 30;

        // Текст напоминания, который будет показываться пользователю
        private string notifyMessage = "Пора сделать перерыв! Проверьте свою осанку и отдохните.";

        /// <summary>
        /// Конструктор формы — инициализация компонентов, скрытие окна и запуск вспомогательных методов.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            InitializeTrayIcon();
            InitializeTimer();
            
            // Сворачиваем форму в трей сразу после запуска и скрываем её из панели задач
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
            this.Hide();
        }

        /// <summary>
        /// Инициализация иконки в трее и создание меню для неё.
        /// </summary>
        private void InitializeTrayIcon()
        {
            trayMenu = new ContextMenuStrip();

            // Добавляем пункты меню в трей: немедленное напоминание, настройки, разделитель, выход
            trayMenu.Items.Add("Показать напоминание сейчас", null, OnShowReminderNow);
            trayMenu.Items.Add("Настройки", null, OnSettings);
            trayMenu.Items.Add("-");
            trayMenu.Items.Add("Выход", null, OnExit);

            trayIcon = new NotifyIcon
            {
                Text = "Напоминалка",
                Icon = SystemIcons.Information, // Стандартная иконка, можно заменить своей
                ContextMenuStrip = trayMenu,
                Visible = true
            };

            // Двойной клик по иконке открывает окно настроек
            trayIcon.DoubleClick += TrayIcon_DoubleClick;
        }

        /// <summary>
        /// Инициализация таймера, который раз в заданный период будет вызывать напоминание.
        /// </summary>
        private void InitializeTimer()
        {
            reminderTimer = new System.Windows.Forms.Timer
            {
                Interval = reminderIntervalMinutes * 60 * 1000 // миллисекунды
            };
            reminderTimer.Tick += ReminderTimer_Tick;
            reminderTimer.Start();
        }

        /// <summary>
        /// Обработчик события срабатывания таймера — вызывает метод показа напоминания.
        /// </summary>
        private void ReminderTimer_Tick(object? sender, EventArgs e)
        {
            ShowReminder();
        }

        private void ShowReminder()
        {
            if (trayIcon != null)
            {
                trayIcon.BalloonTipIcon = ToolTipIcon.Info;
                trayIcon.BalloonTipTitle = "Напоминание";
                trayIcon.BalloonTipText = notifyMessage;
                trayIcon.ShowBalloonTip(15000); // Показывать 15 секунд

                System.Media.SystemSounds.Asterisk.Play(); // Звуковой сигнал
            }
        }

        /// <summary>
        /// Открывает окно настроек по двойному клику на иконке.
        /// </summary>
        private void TrayIcon_DoubleClick(object? sender, EventArgs e)
        {
            ShowSettingsWindow();
        }

        /// <summary>
        /// Пункт контекстного меню — показать напоминание немедленно.
        /// </summary>
        private void OnShowReminderNow(object? sender, EventArgs e)
        {
            ShowReminder();
        }

        /// <summary>
        /// Пункт контекстного меню — открыть окно настроек.
        /// </summary>
        private void OnSettings(object? sender, EventArgs e)
        {
            ShowSettingsWindow();
        }

        /// <summary>
        /// Окно с настройками: интервал напоминаний и текст сообщения.
        /// </summary>
        private void ShowSettingsWindow()
        {
            // Создаём новое модальное окно настроек
            Form settingsForm = new()
            {
                Text = "Настройки напоминаний",
                Size = new Size(350, 210),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            // Подпись для поля выбора интервала
            Label label = new()
            {
                Text = "Интервал напоминаний (минуты):",
                Location = new Point(20, 20),
                AutoSize = true
            };

            // Поле выбора интервала
            NumericUpDown numericUpDown = new ()
            {
                Location = new Point(20, 45),
                Minimum = 1,
                Maximum = 480,
                Value = reminderIntervalMinutes,
                Width = 100
            };

            // Текстовое поле для нового сообщения напоминания
            TextBox notifyTextBox = new()
            {
                Location = new Point(20, 85),
                Width = 250,
                Text = notifyMessage
            };

            // Кнопка сохранения изменений
            Button saveButton = new ()
            {
                Text = "Сохранить",
                Location = new Point(20, 115),
                Width = 120,
                Height = 30
            };

            // При нажатии — применяем новые значения и закрываем окно
            saveButton.Click += (s, args) =>
            {
                reminderIntervalMinutes = (int)numericUpDown.Value;
                notifyMessage = notifyTextBox.Text;
                if (reminderTimer != null)
                {
                    reminderTimer.Stop();
                    reminderTimer.Interval = reminderIntervalMinutes * 60 * 1000;
                    reminderTimer.Start();
                    MessageBox.Show($"Интервал изменен на {reminderIntervalMinutes} минут", "Успешно");
                }
                settingsForm.Close();
            };

            // Добавление элементов в окно настроек
            settingsForm.Controls.Add(notifyTextBox);
            settingsForm.Controls.Add(label);
            settingsForm.Controls.Add(numericUpDown);
            settingsForm.Controls.Add(saveButton);
            settingsForm.ShowDialog();
        }

        /// <summary>
        /// Пункт меню "Выход" — очищает ресурсы и завершает приложение.
        /// </summary>
        private void OnExit(object? sender, EventArgs e)
        {
            if (reminderTimer != null && trayIcon != null)
            {
                reminderTimer.Stop();
                trayIcon.Visible = false;
                trayIcon.Dispose();
            }
            Application.Exit();
        }

        /// <summary>
        /// Переопределение загрузки формы: окно скрывается при запуске приложения.
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            Visible = false;
            ShowInTaskbar = false;
            base.OnLoad(e);
        }
    }
}
