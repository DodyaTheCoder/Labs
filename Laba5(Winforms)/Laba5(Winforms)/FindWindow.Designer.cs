namespace Laba5_Winforms_
{
    partial class FindWindow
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(431, 302);
            button1.Name = "button1";
            button1.Size = new Size(203, 123);
            button1.TabIndex = 0;
            button1.Text = "Искать железо";
            button1.UseVisualStyleBackColor = true;
            button1.Click += FindIron;
            // 
            // button2
            // 
            button2.Location = new Point(236, 40);
            button2.Name = "button2";
            button2.Size = new Size(145, 63);
            button2.TabIndex = 1;
            button2.Text = "искать кремний";
            button2.UseVisualStyleBackColor = true;
            button2.Click += FindSi;
            // 
            // button3
            // 
            button3.Location = new Point(37, 290);
            button3.Name = "button3";
            button3.Size = new Size(161, 116);
            button3.TabIndex = 2;
            button3.Text = "Искать Медь";
            button3.UseVisualStyleBackColor = true;
            button3.Click += FindCopper;
            // 
            // button4
            // 
            button4.Location = new Point(184, 141);
            button4.Name = "button4";
            button4.Size = new Size(151, 94);
            button4.TabIndex = 3;
            button4.Text = "искать песок";
            button4.UseVisualStyleBackColor = true;
            button4.Click += FindSand;
            // 
            // button5
            // 
            button5.Location = new Point(497, 141);
            button5.Name = "button5";
            button5.Size = new Size(180, 94);
            button5.TabIndex = 4;
            button5.Text = "иСкать Растение";
            button5.UseVisualStyleBackColor = true;
            button5.Click += FindPlant;
            // 
            // FindWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "FindWindow";
            Text = "FindWindow";
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}