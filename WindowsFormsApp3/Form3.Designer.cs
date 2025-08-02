namespace WindowsFormsApp3
{
    partial class Form3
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
            this.tb_input_finder = new System.Windows.Forms.TextBox();
            this.b_find = new System.Windows.Forms.Button();
            this.rb_hours = new System.Windows.Forms.RadioButton();
            this.rb_minutes = new System.Windows.Forms.RadioButton();
            this.rb_hours_and_minutes = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // tb_input_finder
            // 
            this.tb_input_finder.Location = new System.Drawing.Point(26, 22);
            this.tb_input_finder.Name = "tb_input_finder";
            this.tb_input_finder.Size = new System.Drawing.Size(143, 22);
            this.tb_input_finder.TabIndex = 0;
            this.tb_input_finder.TextChanged += new System.EventHandler(this.tb_input_finder_TextChanged);
            // 
            // b_find
            // 
            this.b_find.Location = new System.Drawing.Point(26, 50);
            this.b_find.Name = "b_find";
            this.b_find.Size = new System.Drawing.Size(143, 52);
            this.b_find.TabIndex = 1;
            this.b_find.Text = "Найти";
            this.b_find.UseVisualStyleBackColor = true;
            this.b_find.Click += new System.EventHandler(this.b_find_Click);
            // 
            // rb_hours
            // 
            this.rb_hours.AutoSize = true;
            this.rb_hours.Location = new System.Drawing.Point(234, 23);
            this.rb_hours.Name = "rb_hours";
            this.rb_hours.Size = new System.Drawing.Size(61, 20);
            this.rb_hours.TabIndex = 2;
            this.rb_hours.TabStop = true;
            this.rb_hours.Text = "Часы";
            this.rb_hours.UseVisualStyleBackColor = true;
            // 
            // rb_minutes
            // 
            this.rb_minutes.AutoSize = true;
            this.rb_minutes.Location = new System.Drawing.Point(234, 50);
            this.rb_minutes.Name = "rb_minutes";
            this.rb_minutes.Size = new System.Drawing.Size(79, 20);
            this.rb_minutes.TabIndex = 3;
            this.rb_minutes.TabStop = true;
            this.rb_minutes.Text = "Минуты";
            this.rb_minutes.UseVisualStyleBackColor = true;
            // 
            // rb_hours_and_minutes
            // 
            this.rb_hours_and_minutes.AutoSize = true;
            this.rb_hours_and_minutes.Location = new System.Drawing.Point(234, 76);
            this.rb_hours_and_minutes.Name = "rb_hours_and_minutes";
            this.rb_hours_and_minutes.Size = new System.Drawing.Size(124, 20);
            this.rb_hours_and_minutes.TabIndex = 4;
            this.rb_hours_and_minutes.TabStop = true;
            this.rb_hours_and_minutes.Text = "Часы и минуты";
            this.rb_hours_and_minutes.UseVisualStyleBackColor = true;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(488, 123);
            this.Controls.Add(this.rb_hours_and_minutes);
            this.Controls.Add(this.rb_minutes);
            this.Controls.Add(this.rb_hours);
            this.Controls.Add(this.b_find);
            this.Controls.Add(this.tb_input_finder);
            this.MaximumSize = new System.Drawing.Size(506, 170);
            this.MinimumSize = new System.Drawing.Size(506, 170);
            this.Name = "Form3";
            this.Text = "Поисковик";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tb_input_finder;
        private System.Windows.Forms.Button b_find;
        private System.Windows.Forms.RadioButton rb_hours;
        private System.Windows.Forms.RadioButton rb_minutes;
        private System.Windows.Forms.RadioButton rb_hours_and_minutes;
    }
}