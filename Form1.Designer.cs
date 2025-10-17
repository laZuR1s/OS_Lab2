namespace OS_Lab2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button_Check = new Button();
            label1 = new Label();
            label2 = new Label();
            label_FirstPath = new Label();
            label_SecondPath = new Label();
            SuspendLayout();
            // 
            // button_Check
            // 
            button_Check.Font = new Font("Segoe UI", 20F);
            button_Check.Location = new Point(399, 167);
            button_Check.Name = "button_Check";
            button_Check.Size = new Size(312, 94);
            button_Check.TabIndex = 0;
            button_Check.Text = "Проверить";
            button_Check.UseVisualStyleBackColor = true;
            button_Check.Click += button_Check_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 11);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 1;
            label1.Text = "Каталог 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 82);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 2;
            label2.Text = "Каталог 2";
            // 
            // label_FirstPath
            // 
            label_FirstPath.BackColor = SystemColors.ControlDark;
            label_FirstPath.Location = new Point(12, 26);
            label_FirstPath.Name = "label_FirstPath";
            label_FirstPath.Size = new Size(456, 33);
            label_FirstPath.TabIndex = 3;
            label_FirstPath.Click += label_FirstPath_Click;
            // 
            // label_SecondPath
            // 
            label_SecondPath.BackColor = SystemColors.ControlDark;
            label_SecondPath.Location = new Point(12, 97);
            label_SecondPath.Name = "label_SecondPath";
            label_SecondPath.Size = new Size(456, 33);
            label_SecondPath.TabIndex = 3;
            label_SecondPath.Click += label_SecondPath_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(723, 273);
            Controls.Add(label_SecondPath);
            Controls.Add(label_FirstPath);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button_Check);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button_Check;
        private Label label1;
        private Label label2;
        private Label label_FirstPath;
        private Label label_SecondPath;
    }
}
