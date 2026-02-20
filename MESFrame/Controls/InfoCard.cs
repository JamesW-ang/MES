using System;
using System.Drawing;
using System.Windows.Forms;

namespace MESFrame.Controls
{
    /// <summary>
    /// 信息卡片控件（果链风格：白色卡片）
    /// </summary>
    public class InfoCard : Panel
    {
        private Label lblTitle;
        private Label lblValue;
        private Label lblUnit;
        private Color _accentColor = Color.FromArgb(0, 122, 255); // 苹果蓝

        public string Title
        {
            get => lblTitle?.Text ?? "";
            set { if (lblTitle != null) lblTitle.Text = value; }
        }

        public string Value
        {
            get => lblValue?.Text ?? "";
            set { if (lblValue != null) lblValue.Text = value; }
        }

        public string Unit
        {
            get => lblUnit?.Text ?? "";
            set { if (lblUnit != null) lblUnit.Text = value; }
        }

        public Color AccentColor
        {
            get => _accentColor;
            set
            {
                _accentColor = value;
                if (lblValue != null) lblValue.ForeColor = value;
                Invalidate();
            }
        }

        public InfoCard()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.White;
            this.BorderStyle = BorderStyle.None;
            this.Padding = new Padding(20, 12, 20, 12);
            this.MinimumSize = new Size(140, 108);

            lblTitle = new Label
            {
                Text = "标题",
                Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(142, 142, 147),
                Location = new Point(20, 12),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                MaximumSize = new Size(400, 0)
            };

            lblValue = new Label
            {
                Text = "0",
                Font = new Font("Microsoft YaHei UI", 28F, FontStyle.Bold),
                ForeColor = _accentColor,
                Location = new Point(20, 32),
                AutoSize = true,
                Padding = new Padding(0),
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                MaximumSize = new Size(400, 0)
            };

            lblUnit = new Label
            {
                Text = "",
                Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(142, 142, 147),
                Location = new Point(20, 68),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                MaximumSize = new Size(400, 0)
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblValue);
            this.Controls.Add(lblUnit);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // 绘制圆角和阴影效果
            using (var brush = new SolidBrush(Color.White))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
            // 绘制边框（浅灰色）
            using (var pen = new Pen(Color.FromArgb(230, 230, 230), 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }
        }
    }
}
