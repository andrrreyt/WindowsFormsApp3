using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class OrganizerForm : Form
    {

        private bool isSorted = false;
        private List<string> originalLines = new List<string>();

        public OrganizerForm()
        {
            InitializeComponent();

            LoadEvents();



           

        }

        private void LoadEvents()
        {
            lv_listdata.Items.Clear();
            string filePath = Path.Combine(Application.StartupPath, "events.txt");
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл events.txt не найден!");
                return;
            }

            string selectedFilter = null;
            if (rb_event.Checked && !string.IsNullOrWhiteSpace(cb_filter.Text))
            {
                if (cb_filter.Text == "Памятка")
                    selectedFilter = "memo";
                else if (cb_filter.Text == "Встреча")
                    selectedFilter = "meeting";
                else if (cb_filter.Text == "Задание")
                    selectedFilter = "task";
            }

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(';');
                if (parts.Length < 4)
                    continue;

                if (!string.IsNullOrEmpty(selectedFilter) && parts[3].Trim() != selectedFilter)
                    continue;

                AddEventToListView(line);
            }
        }

        private void AddEventToListView(string eventLine)
        {
            string[] parts = eventLine.Split(';');
            if (parts.Length < 4)
                return;

            ListViewItem lvi = new ListViewItem(parts[0]); // Дата
            lvi.SubItems.Add(parts[1]);                   // Время
            lvi.SubItems.Add(parts[2]);                   // Событие

            switch (parts[3].Trim().ToLower())
            {
                case "memo":
                    lvi.ImageIndex = 0;
                    break;
                case "meeting":
                    lvi.ImageIndex = 1;
                    break;
                case "task":
                    lvi.ImageIndex = 2;
                    break;
                default:
                    lvi.ImageIndex = -1;
                    break;
            }
            lv_listdata.Items.Add(lvi);
        }



        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (lv_listdata.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите запись для редактирования.");
                return;
            }

            int index = lv_listdata.SelectedItems[0].Index;

            string filePath = Path.Combine(Application.StartupPath, "events.txt");
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл events.txt не найден!");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            if (index < 0 || index >= lines.Length)
            {
                MessageBox.Show("Неверный индекс записи.");
                return;
            }

            string existingEvent = lines[index];

            Form2 editForm = new Form2();
            editForm.IsEdit = true;
            editForm.RecordIndex = index;
            editForm.ExistingEvent = existingEvent;

            editForm.EventEdited = (updatedEvent, recordIndex) =>
            {
                ListViewItem lvi = lv_listdata.Items[recordIndex];
                string[] parts = updatedEvent.Split(';');
                if (parts.Length >= 4)
                {
                    lvi.Text = parts[0];              // Дата
                    lvi.SubItems[1].Text = parts[1];    // Время
                    lvi.SubItems[2].Text = parts[2];    // Событие
                    switch (parts[3].Trim().ToLower())
                    {
                        case "memo":
                            lvi.ImageIndex = 0;
                            break;
                        case "meeting":
                            lvi.ImageIndex = 1;
                            break;
                        case "task":
                            lvi.ImageIndex = 2;
                            break;
                        default:
                            lvi.ImageIndex = -1;
                            break;
                    }
                }
                lines[recordIndex] = updatedEvent;
                File.WriteAllLines(filePath, lines);
            };

            editForm.ShowDialog();
        }


        private void OrganizerForm_Load(object sender, EventArgs e)
        {

        }

        private void RemoveContextMenuItem_Click(object sender, EventArgs e)
        {
            if (lv_listdata.SelectedItems.Count == 0)
                return;

            ListViewItem selectedItem = lv_listdata.SelectedItems[0];

            string recordDetails = $"{selectedItem.Text} / {selectedItem.SubItems[1].Text} / {selectedItem.SubItems[2].Text}";

            DialogResult dr = MessageBox.Show(
                $"Are you sure you want to delete the record <{recordDetails}>?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr != DialogResult.Yes)
                return;

            int index = selectedItem.Index;

            lv_listdata.Items.RemoveAt(index);

            string filePath = Path.Combine(Application.StartupPath, "events.txt");
            if (File.Exists(filePath))
            {
                List<string> lines = File.ReadAllLines(filePath).ToList();
                if (index >= 0 && index < lines.Count)
                {
                    lines.RemoveAt(index);
                    File.WriteAllLines(filePath, lines);
                }
            }
        }


        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void B_Add_Click(object sender, EventArgs e)
        {
            Form2 f3 = new Form2();
            f3.NewEventAdded = (string newEvent) =>
            {
                AddEventToListView(newEvent);

                string filePath = Path.Combine(Application.StartupPath, "events.txt");

                File.AppendAllText(filePath, newEvent + Environment.NewLine);
            };
            f3.ShowDialog();
        }

        private void B_Filter_Click(object sender, EventArgs e)
        {
            string filePath = Path.Combine(Application.StartupPath, "events.txt");

            if (!isSorted && File.Exists(filePath))
            {
                originalLines = File.ReadAllLines(filePath).ToList();
            }

            if (!isSorted)
            {
                Dictionary<string, List<ListViewItem>> groups = new Dictionary<string, List<ListViewItem>>();
                foreach (ListViewItem item in lv_listdata.Items)
                {
                    string dateStr = item.Text.Trim();
                    if (!groups.ContainsKey(dateStr))
                        groups[dateStr] = new List<ListViewItem>();
                    groups[dateStr].Add(item);
                }

                foreach (var group in groups)
                {
                    group.Value.Sort((a, b) =>
                    {
                        DateTime tA = DateTime.ParseExact(a.SubItems[1].Text.Trim(), "HH:mm", null);
                        DateTime tB = DateTime.ParseExact(b.SubItems[1].Text.Trim(), "HH:mm", null);
                        return tA.CompareTo(tB);
                    });
                }

                var sortedGroups = groups.OrderByDescending(g => g.Value.Count)
                                         .ThenBy(g => DateTime.ParseExact(g.Key, "dd.MM.yyyy", null));

                List<ListViewItem> sortedItems = new List<ListViewItem>();
                foreach (var group in sortedGroups)
                {
                    sortedItems.AddRange(group.Value);
                }

                lv_listdata.Items.Clear();
                foreach (ListViewItem item in sortedItems)
                {
                    lv_listdata.Items.Add(item);
                }

                List<string> sortedLines = new List<string>();
                foreach (ListViewItem item in lv_listdata.Items)
                {

                    string type = "";
                    switch (item.ImageIndex)
                    {
                        case 0:
                            type = "memo";
                            break;
                        case 1:
                            type = "meeting";
                            break;
                        case 2:
                            type = "task";
                            break;
                        default:
                            type = "";
                            break;
                    }
                    sortedLines.Add($"{item.Text};{item.SubItems[1].Text};{item.SubItems[2].Text};{type}");
                }
                File.WriteAllLines(filePath, sortedLines);
                isSorted = true;
            }
            else
            {
                if (originalLines != null && originalLines.Count > 0)
                {
                    lv_listdata.Items.Clear();
                    foreach (string line in originalLines)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;
                        AddEventToListView(line);
                    }
                    File.WriteAllLines(filePath, originalLines);
                }
                isSorted = false;
            }
        }


        private void cb_filter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEvents();
        }

        private void radioByCategory_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rb_event_CheckedChanged(object sender, EventArgs e)
        {
            cb_filter.Enabled = rb_event.Checked;
            LoadEvents();
        }

        private void OrganizerForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (lv_listdata.SelectedItems.Count > 0)
                {
                    RemoveContextMenuItem_Click(sender, e);
                }
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.O)
            {
                OpenFileDialog ofd = new OpenFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                    Title = "Открыть файл с записями"
                };
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadEventsFromFile(ofd.FileName);
                }
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.S)
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                    Title = "Сохранить записи в файл"
                };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    SaveEventsToFile(sfd.FileName);
                }
                e.Handled = true;
            }
        }

        private void LoadEventsFromFile(string filePath)
        {
            lv_listdata.Items.Clear();
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл не найден!");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                AddEventToListView(line);
            }

        }

        private void SaveEventsToFile(string filePath)
        {
            List<string> lines = new List<string>();
            foreach (ListViewItem item in lv_listdata.Items)
            {
                if (item.Tag != null)
                {
                    lines.Add(item.Tag.ToString());
                }
                else
                {
                    string type = "";
                    switch (item.ImageIndex)
                    {
                        case 0:
                            type = "memo";
                            break;
                        case 1:
                            type = "meeting";
                            break;
                        case 2:
                            type = "task";
                            break;
                        default:
                            type = "";
                            break;
                    }
                    string line = $"{item.Text};{item.SubItems[1].Text};{item.SubItems[2].Text};{type}";
                    lines.Add(line);
                }
            }
            File.WriteAllLines(filePath, lines);
            MessageBox.Show("Записи успешно сохранены!");
        }
        public void FilterByTime(string mode, string searchValue)
        {
            lv_listdata.Items.Clear();

            string filePath = Path.Combine(Application.StartupPath, "events.txt");
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл events.txt не найден!");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            List<string> filteredLines = new List<string>();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(';');
                if (parts.Length < 4)
                    continue;

                string timePart = parts[1].Trim();
                DateTime dt;
                if (!DateTime.TryParseExact(timePart, "HH:mm", null, System.Globalization.DateTimeStyles.None, out dt))
                    continue;

                bool match = false;
                switch (mode)
                {
                    case "full":
                        match = (timePart == searchValue);
                        break;
                    case "hours":
                        int searchHour;
                        if (int.TryParse(searchValue, out searchHour))
                        {
                            match = (dt.Hour == searchHour);
                        }
                        break;
                    case "minutes":
                        int searchMinute;
                        if (int.TryParse(searchValue, out searchMinute))
                        {
                            match = (dt.Minute == searchMinute);
                        }
                        break;
                }

                if (match)
                    filteredLines.Add(line);
            }

            if (filteredLines.Count == 0)
            {
                MessageBox.Show("Записи не найдены.");
            }
            else
            {
                foreach (string line in filteredLines)
                {
                    AddEventToListView(line);
                }
            }
        }

        private void B_Find_Click(object sender, EventArgs e)
        {
            Form3 searchForm = new Form3();
            searchForm.MainForm = this;
            searchForm.ShowDialog();
        }

    }
}
