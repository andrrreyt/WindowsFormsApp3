using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form3 : Form
    {
        public OrganizerForm MainForm { get; set; }
        public Form3()
        {
            InitializeComponent();
        }

        private void b_find_Click(object sender, EventArgs e)
        {
            string searchInput = tb_input_finder.Text.Trim();
            if (string.IsNullOrEmpty(searchInput))
            {
                MessageBox.Show("Введите значение для поиска.");
                return;
            }

            if (rb_hours.Checked)
            {
                int hour;
                if (!int.TryParse(searchInput, out hour) || hour < 0 || hour > 23)
                {
                    MessageBox.Show("Введите корректный час (0-23).");
                    return;
                }
                MainForm.FilterByTime("hours", hour.ToString());
            }
            else if (rb_minutes.Checked)
            {
                int minute;
                if (!int.TryParse(searchInput, out minute) || minute < 0 || minute > 59)
                {
                    MessageBox.Show("Введите корректное значение минут (0-59).");
                    return;
                }
                MainForm.FilterByTime("minutes", minute.ToString());
            }
            else if (rb_hours_and_minutes.Checked)
            {
                DateTime dt;
                if (!DateTime.TryParseExact(searchInput, "H:mm", null, System.Globalization.DateTimeStyles.None, out dt) &&
                    !DateTime.TryParseExact(searchInput, "HH:mm", null, System.Globalization.DateTimeStyles.None, out dt))
                {
                    MessageBox.Show("Введите корректное время в формате HH:mm (например, 14:35).");
                    return;
                }
                string formattedTime = dt.ToString("HH:mm");
                MainForm.FilterByTime("full", formattedTime);
            }
            else
            {
                MessageBox.Show("Выберите режим поиска (часы, минуты или часы и минуты).");
            }

        }

        private void tb_input_finder_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
