using System;
using System.Windows.Forms;

namespace MESFrame.Forms
{
    public partial class InputDialogForm : Form
    {
        public string InputText { get; private set; } = string.Empty;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblPrompt;

        public InputDialogForm(string title, string prompt, string defaultValue = "")
        {
            InitializeComponent(title, prompt, defaultValue);
        }

        private void InitializeComponent(string title, string prompt, string defaultValue)
        {
            this.Text = title;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = true;
            this.MinimizeBox = true;

            this.lblPrompt = new Label { Text = prompt, Location = new System.Drawing.Point(12, 15), AutoSize = true };
            this.txtInput = new TextBox { Location = new System.Drawing.Point(12, 40), Width = 300, Text = defaultValue, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            this.btnOK = new Button { Text = "确定", Location = new System.Drawing.Point(156, 75), Width = 75, DialogResult = DialogResult.OK, Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            this.btnCancel = new Button { Text = "取消", Location = new System.Drawing.Point(237, 75), Width = 75, DialogResult = DialogResult.Cancel, Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;

            this.Controls.AddRange(new Control[] { lblPrompt, txtInput, btnOK, btnCancel });
            this.ClientSize = new System.Drawing.Size(324, 110);
            this.MinimumSize = new System.Drawing.Size(324, 110);

            this.btnOK.Click += (s, e) => { InputText = txtInput.Text; };
        }
    }
}
