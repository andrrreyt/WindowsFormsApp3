using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form2 : Form
    {
        public Event NewEvent { get; set; }

        public Action<string> NewEventAdded;
        public bool IsEdit { get; set; } = false;
        public int RecordIndex { get; set; } = -1;
        public string ExistingEvent { get; set; } = "";
        public Action<string, int> EventEdited;


        public Form2()
        {
            //InitializeComponent();
            InitializeComponent();
            //cb_type.DataSource = Enum.GetValues(typeof(EventCategory));
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = mc_calendar.SelectionStart.Date;
            DateTime selectedTime = dtp_time.Value; // значение из DateTimePicker
            DateTime eventDateTime = selectedDate + selectedTime.TimeOfDay;

            if (eventDateTime < DateTime.Now)
            {
                MessageBox.Show("Нельзя создать запись для прошедшего времени или даты!");
                return;
            }

            string date = eventDateTime.ToString("dd.MM.yyyy");
            string time = eventDateTime.ToString("HH:mm");
            string text = textBoxDescription.Text;
            string temp_type = cb_type.Text;
            string type = "";

            if (string.IsNullOrWhiteSpace(temp_type))
            {
                MessageBox.Show("Выберите правильный тип");
                return;
            }

            if (temp_type == "Задание")
            {
                type = "task";
            }
            else if (temp_type == "Встреча")
            {
                type = "meeting";
            }
            else if (temp_type == "Памятка")
            {
                type = "memo";
            }
            else
            {
                MessageBox.Show("Выберите правильный тип");
                return;
            }

            string newEvent = $"{date};{time};{text};{type}";

            if (IsEdit)
            {
                EventEdited?.Invoke(newEvent, RecordIndex);
            }
            else
            {
                NewEventAdded?.Invoke(newEvent);
            }

            this.Close();
        }


        private void buttonCancel_Click(object sender, EventArgs e)
        {

            this.DialogResult = DialogResult.Cancel; // Устанавливаем DialogResult в Cancel
            this.Close(); // Закрываем форму
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
