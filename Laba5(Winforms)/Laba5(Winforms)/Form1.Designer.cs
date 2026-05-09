using Laba5;

namespace Laba5_Winforms_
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            SatBar = new ProgressBar();
            HoursLBar = new ProgressBar();
            SatText = new TextBox();
            HoursLText = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(66, 161);
            button1.Name = "button1";
            button1.Size = new Size(107, 23);
            button1.TabIndex = 0;
            button1.Text = "поиск ресурсов";
            button1.UseVisualStyleBackColor = true;
            button1.Click += GoFindSmfg;
            // 
            // button2
            // 
            button2.Location = new Point(368, 209);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 1;
            button2.Text = "поесть";
            button2.UseVisualStyleBackColor = true;
            button2.Click += GoEat;
            // 
            // button3
            // 
            button3.Location = new Point(667, 209);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 2;
            button3.Text = "крафт";
            button3.UseVisualStyleBackColor = true;
            button3.Click += GoCraft;
            // 
            // button4
            // 
            button4.Location = new Point(294, 393);
            button4.Name = "button4";
            button4.Size = new Size(235, 23);
            button4.TabIndex = 3;
            button4.Text = "закончить день";
            button4.UseVisualStyleBackColor = true;
            button4.Click += GoSkipDay;
            // 
            // SatBar
            // 
            SatBar.Location = new Point(204, 12);
            SatBar.Name = "SatBar";
            SatBar.Size = new Size(584, 17);
            SatBar.TabIndex = 4;
            SatBar.Maximum = GameArgs.MaxSaturation;
            // 
            // HoursLBar
            // 
            HoursLBar.Location = new Point(204, 63);
            HoursLBar.Name = "HoursLBar";
            HoursLBar.Size = new Size(591, 19);
            HoursLBar.TabIndex = 5;
            HoursLBar.Maximum = 16;
            // 
            // textBox1
            // 
            SatText.Location = new Point(12, 6);
            SatText.Name = "textBox1";
            SatText.Size = new Size(128, 23);
            SatText.TabIndex = 6;
            // 
            // textBox2
            // 
            HoursLText.Location = new Point(0, 83);
            HoursLText.Name = "textBox2";
            HoursLText.Size = new Size(128, 23);
            HoursLText.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(HoursLText);
            Controls.Add(SatText);
            Controls.Add(HoursLBar);
            Controls.Add(SatBar);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private ProgressBar SatBar;
        private ProgressBar HoursLBar;
        private TextBox SatText;
        private TextBox HoursLText;
    }
}
