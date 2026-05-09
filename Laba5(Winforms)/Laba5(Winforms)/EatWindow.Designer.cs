namespace Laba5_Winforms_
{
    partial class EatWindow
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
            RatioText = new TextBox();
            RatioButt = new Button();
            SuspendLayout();
            // 
            // RatioText
            // 
            RatioText.Location = new Point(26, 34);
            RatioText.Multiline = true;
            RatioText.Name = "RatioText";
            RatioText.Size = new Size(745, 84);
            RatioText.TabIndex = 0;
            // 
            // RatioButt
            // 
            RatioButt.Location = new Point(530, 246);
            RatioButt.Name = "RatioButt";
            RatioButt.Size = new Size(191, 98);
            RatioButt.TabIndex = 2;
            RatioButt.Text = "Покушац";
            RatioButt.UseVisualStyleBackColor = true;
            // 
            // EatWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(RatioButt);
            Controls.Add(RatioText);
            Name = "EatWindow";
            Text = "EatWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox RatioText;
        private Button RatioButt;
    }
}