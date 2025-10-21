using System;
using System.Drawing;
using Microsoft.Toolkit.Uwp.Notifications;
using System.Windows.Forms;

namespace NotifyApp
{
    /// <summary>
    /// Частичное определение класса <see cref="Form1"/>, 
    /// которое создаётся автоматически конструктором Windows Forms Designer.
    /// В этом файле хранится базовая структура формы и инициализация её компонентов.
    /// Изменения вручную в этом файле не рекомендуются, 
    /// так как они могут быть перезаписаны дизайнером.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Контейнер компонентов формы. 
        /// Содержит все элементы управления, добавленные через дизайнер.
        /// Используется для их корректной очистки при уничтожении формы.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освобождает все ресурсы, используемые формой.
        /// Этот метод вызывается автоматически при закрытии формы или завершении приложения.
        /// </summary>
        /// <param name="disposing">
        /// true — если нужно освободить управляемые и неуправляемые ресурсы; 
        /// false — если только неуправляемые.
        /// </param>
        protected override void Dispose(bool disposing)
        {
            // Если вызвано освобождение управляемых ресурсов, 
            // то освобождаем содержимое контейнера компонентов.
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            // Вызываем базовую реализацию Dispose (Form).
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Метод, создающий и настраивающий все визуальные элементы формы.
        /// Этот код генерируется автоматически Visual Studio и отвечает за:
        /// - создание окна,
        /// - задание его размеров, шрифта, масштаба,
        /// - настройку базовых свойств, таких как заголовок (Text), имя (Name), и размер (ClientSize).
        /// </summary>
        private void InitializeComponent()
        {
            // Приостановка автоматического визуального обновления формы 
            // для ускорения инициализации элементов интерфейса.
            SuspendLayout();
            
            // 
            // Form1
            // 
            
            // Настройки масштаба при изменении разрешения дисплея и DPI.
            AutoScaleDimensions = new SizeF(10F, 25F);
            
            // Определяет, как размеры элементов подстраиваются под системные шрифты и DPI.
            AutoScaleMode = AutoScaleMode.Font;
            
            // Размер клиентской области окна (без рамок и заголовка).
            ClientSize = new Size(687, 406);
            
            // Устанавливает внутреннее имя формы (используется в коде).
            Name = "Form1";
            
            // Заголовок, отображаемый на панели окна.
            Text = "Напоминалка";
            
            // Возобновляем обновление внимания и готовим форму к использованию.
            ResumeLayout(false);
        }

        #endregion
    }
}
