using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ViewWinForms
{
    public class WinFormsView : IView
    {
        public void Init() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }

        public int RenderChooseScene(List<string> listik)
        {
            int selectedIndex = -1;

            using var form = new Form {
                Text = "Выберите действие",
                Width = 360,
                Height = Math.Min(500, 110 + listik.Count * 42),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false};

            var panel = new FlowLayoutPanel {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(15)};

            for (int i = 0; i < listik.Count; i++)  {
                int index = i;
                var btn = new Button {
                    Text = listik[i],
                    Width = 300,
                    Height = 35,
                    Margin = new Padding(0, 0, 0, 8),
                    Cursor = Cursors.Hand};

                btn.Click += (_, _) => {
                    selectedIndex = index;
                    form.DialogResult = DialogResult.OK;
                    form.Close();};

                panel.Controls.Add(btn);
            }

            form.FormClosing += (_, e) => {
                if (form.DialogResult != DialogResult.OK) {
                    Environment.Exit(0);
                }
            };

            form.Controls.Add(panel);
            form.ShowDialog();

            return selectedIndex;
        }

        public T RenderInputScene<T>(string desc) where T : IParsable<T>
        {
            T? result = default;

            using var form = new Form {
                Text = "Ввод данных",
                Width = 380,
                Height = 185,
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false};

            var lblDesc = new Label {
                Text = desc,
                Left = 15,
                Top = 15,
                Width = 335,
                AutoSize = false,
                Height = 35};

            var txtInput = new TextBox {
                Left = 15,
                Top = 55,
                Width = 335};

            var btnOk = new Button
            {
                Text = "ОК",
                Left = 250,
                Top = 95,
                Width = 100,
                Height = 30
            };

            form.AcceptButton = btnOk;

            btnOk.Click += (_, _) =>
            {
                if (T.TryParse(txtInput.Text, null, out T? parsed))
                {
                    result = parsed;
                    form.DialogResult = DialogResult.OK;
                    form.Close();
                }
                else
                {
                    MessageBox.Show(
                        $"Некорректный формат данных.\nОжидается тип: {typeof(T).Name}",
                        "Ошибка ввода",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtInput.Focus();
                    txtInput.SelectAll();
                }
            };

            form.Controls.AddRange([lblDesc, txtInput, btnOk]);
            form.ShowDialog();

            if (form.DialogResult != DialogResult.OK)
            {
                Environment.Exit(0);
            }

            return result!;
        }

        public void ShowInfo(string info)
        {
            MessageBox.Show(info, "Информация о сотруднике", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
