using Laba5;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Laba5_Winforms_
{
    public partial class CraftWindow : Form
    {
        public CraftWindow()
        {
            InitializeComponent();
            Init();
        }

        public void Init() {
            if (flowLayoutPanel1 == null) return;
            flowLayoutPanel1.WrapContents = true;

            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();

            foreach (var re in GameArgs.Recipes) {
                Button craftbutt = new Button();


                craftbutt.Location = new Point(3, 3);
                craftbutt.Name = "button1";
                craftbutt.Size = new Size(94, 29);
                craftbutt.TabIndex = 0;
                craftbutt.Text = $"{GameArgs.Trans[re.OutI]} : {re.OutC}";
                craftbutt.UseVisualStyleBackColor = true;
                craftbutt.AutoSize = true;
                craftbutt.BackColor = re.IsCraftable() ? Color.Green : Color.White;
                craftbutt.Click += new EventHandler(re.Craft);


                flowLayoutPanel1.Controls.Add(craftbutt);
            }

           
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
