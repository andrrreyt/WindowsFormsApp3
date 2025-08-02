namespace WindowsFormsApp3
{
    partial class OrganizerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrganizerForm));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rb_event = new System.Windows.Forms.RadioButton();
            this.rb_category = new System.Windows.Forms.RadioButton();
            this.cb_filter = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.buttonOK = new System.Windows.Forms.Button();
            this.B_Find = new System.Windows.Forms.Button();
            this.B_Filter = new System.Windows.Forms.Button();
            this.EventContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.EditContextMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.RemoveContextMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lv_listdata = new System.Windows.Forms.ListView();
            this.Дата = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Время = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Описание = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.EventContextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.rb_event);
            this.groupBox1.Controls.Add(this.rb_category);
            this.groupBox1.Controls.Add(this.cb_filter);
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(800, 50);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // rb_event
            // 
            this.rb_event.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rb_event.AutoSize = true;
            this.rb_event.Location = new System.Drawing.Point(618, 15);
            this.rb_event.Name = "rb_event";
            this.rb_event.Size = new System.Drawing.Size(109, 20);
            this.rb_event.TabIndex = 3;
            this.rb_event.Text = "Все события";
            this.rb_event.UseVisualStyleBackColor = true;
            this.rb_event.CheckedChanged += new System.EventHandler(this.rb_event_CheckedChanged);
            // 
            // rb_category
            // 
            this.rb_category.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rb_category.AutoSize = true;
            this.rb_category.Checked = true;
            this.rb_category.Location = new System.Drawing.Point(404, 12);
            this.rb_category.Name = "rb_category";
            this.rb_category.Size = new System.Drawing.Size(123, 20);
            this.rb_category.TabIndex = 2;
            this.rb_category.TabStop = true;
            this.rb_category.Text = "Все категории";
            this.rb_category.UseVisualStyleBackColor = true;
            this.rb_category.CheckedChanged += new System.EventHandler(this.radioByCategory_CheckedChanged);
            // 
            // cb_filter
            // 
            this.cb_filter.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cb_filter.FormattingEnabled = true;
            this.cb_filter.Items.AddRange(new object[] {
            "Памятка",
            "Встреча",
            "Задание"});
            this.cb_filter.Location = new System.Drawing.Point(25, 14);
            this.cb_filter.Name = "cb_filter";
            this.cb_filter.Size = new System.Drawing.Size(121, 24);
            this.cb_filter.TabIndex = 1;
            this.cb_filter.SelectedIndexChanged += new System.EventHandler(this.cb_filter_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.buttonOK);
            this.panel1.Controls.Add(this.B_Find);
            this.panel1.Controls.Add(this.B_Filter);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 370);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 80);
            this.panel1.TabIndex = 1;
            // 
            // buttonOK
            // 
            this.buttonOK.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonOK.Location = new System.Drawing.Point(517, 23);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(75, 23);
            this.buttonOK.TabIndex = 2;
            this.buttonOK.Text = "Add";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.B_Add_Click);
            // 
            // B_Find
            // 
            this.B_Find.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.B_Find.Location = new System.Drawing.Point(249, 23);
            this.B_Find.Name = "B_Find";
            this.B_Find.Size = new System.Drawing.Size(75, 23);
            this.B_Find.TabIndex = 1;
            this.B_Find.Text = "Find";
            this.B_Find.UseVisualStyleBackColor = true;
            this.B_Find.Click += new System.EventHandler(this.B_Find_Click);
            // 
            // B_Filter
            // 
            this.B_Filter.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.B_Filter.Location = new System.Drawing.Point(4, 24);
            this.B_Filter.Name = "B_Filter";
            this.B_Filter.Size = new System.Drawing.Size(75, 23);
            this.B_Filter.TabIndex = 0;
            this.B_Filter.Text = "Filter";
            this.B_Filter.UseVisualStyleBackColor = true;
            this.B_Filter.Click += new System.EventHandler(this.B_Filter_Click);
            // 
            // EventContextMenuStrip
            // 
            this.EventContextMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.EventContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.EditContextMenuItem,
            this.RemoveContextMenuItem});
            this.EventContextMenuStrip.Name = "EventContextMenuStrip";
            this.EventContextMenuStrip.Size = new System.Drawing.Size(133, 52);
            // 
            // EditContextMenuItem
            // 
            this.EditContextMenuItem.Name = "EditContextMenuItem";
            this.EditContextMenuItem.Size = new System.Drawing.Size(132, 24);
            this.EditContextMenuItem.Text = "Edit";
            this.EditContextMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // RemoveContextMenuItem
            // 
            this.RemoveContextMenuItem.Name = "RemoveContextMenuItem";
            this.RemoveContextMenuItem.Size = new System.Drawing.Size(132, 24);
            this.RemoveContextMenuItem.Text = "Remove";
            this.RemoveContextMenuItem.Click += new System.EventHandler(this.RemoveContextMenuItem_Click);
            // 
            // lv_listdata
            // 
            this.lv_listdata.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lv_listdata.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Дата,
            this.Время,
            this.Описание});
            this.lv_listdata.ContextMenuStrip = this.EventContextMenuStrip;
            this.lv_listdata.FullRowSelect = true;
            this.lv_listdata.GridLines = true;
            this.lv_listdata.HideSelection = false;
            this.lv_listdata.Location = new System.Drawing.Point(0, 56);
            this.lv_listdata.MultiSelect = false;
            this.lv_listdata.Name = "lv_listdata";
            this.lv_listdata.Size = new System.Drawing.Size(800, 320);
            this.lv_listdata.SmallImageList = this.imageList1;
            this.lv_listdata.TabIndex = 3;
            this.lv_listdata.UseCompatibleStateImageBehavior = false;
            this.lv_listdata.View = System.Windows.Forms.View.Details;
            this.lv_listdata.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // Дата
            // 
            this.Дата.Text = "Дата";
            // 
            // Время
            // 
            this.Время.Text = "Время";
            // 
            // Описание
            // 
            this.Описание.Text = "Описание";
            this.Описание.Width = 1304;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "h943pfcnpv.png");
            this.imageList1.Images.SetKeyName(1, "eb07aa5b867317a596f1585176045cfc--ux-designer-patel.jpg");
            this.imageList1.Images.SetKeyName(2, "1691610435_new_preview_manual-icon-07_57.png");
            // 
            // OrganizerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lv_listdata);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox1);
            this.KeyPreview = true;
            this.Name = "OrganizerForm";
            this.Text = "OrganizerForm";
            this.Load += new System.EventHandler(this.OrganizerForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OrganizerForm_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.EventContextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rb_event;
        private System.Windows.Forms.RadioButton rb_category;
        private System.Windows.Forms.ComboBox cb_filter;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ContextMenuStrip EventContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem EditContextMenuItem;
        private System.Windows.Forms.ToolStripMenuItem RemoveContextMenuItem;
        private System.Windows.Forms.ListView lv_listdata;
        private System.Windows.Forms.ColumnHeader Дата;
        private System.Windows.Forms.ColumnHeader Время;
        private System.Windows.Forms.ColumnHeader Описание;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button B_Find;
        private System.Windows.Forms.Button B_Filter;
        private System.Windows.Forms.ImageList imageList1;
    }
}