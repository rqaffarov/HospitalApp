using System.Drawing;
using System.Windows.Forms;

namespace HospitalApp.UI
{
    public static class UiStyle
    {
        public static readonly Color SidebarDark = Color.FromArgb(30, 41, 59);       // #1E293B
        public static readonly Color SidebarHover = Color.FromArgb(51, 65, 85);      // #334155
        public static readonly Color PrimaryTeal = Color.FromArgb(13, 148, 136);     // #0D9488
        public static readonly Color PrimaryTealDark = Color.FromArgb(15, 118, 110); // #0F766E
        public static readonly Color BackgroundLight = Color.FromArgb(241, 245, 249);// #F1F5F9
        public static readonly Color CardWhite = Color.White;
        public static readonly Color TextDark = Color.FromArgb(15, 23, 42);          // #0F172A
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);      // #64748B
        public static readonly Color BorderGray = Color.FromArgb(226, 232, 240);     // #E2E8F0
        public static readonly Color AccentBlue = Color.FromArgb(37, 99, 235);       // #2563EB
        public static readonly Color AccentAmber = Color.FromArgb(217, 119, 6);      // #D97706
        public static readonly Color AccentGreen = Color.FromArgb(5, 150, 105);      // #059669
        public static readonly Color DangerRed = Color.FromArgb(220, 38, 38);        // #DC2626

        public static void StyleButton(Button btn, Color backColor, Color foreColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BorderGray;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = SidebarDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            dgv.RowTemplate.Height = 36;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 251, 241); // #CCFBF1
            dgv.DefaultCellStyle.SelectionForeColor = TextDark;
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        public static void ApplyStatusColors(DataGridView dgv, string statusColumnName)
        {
            if (dgv.Columns[statusColumnName] == null) return;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                object val = row.Cells[statusColumnName].Value;
                if (val == null) continue;

                string status = val.ToString();
                DataGridViewCell cell = row.Cells[statusColumnName];

                if (status == "Tamamlandı")
                {
                    cell.Style.BackColor = Color.FromArgb(220, 252, 231);
                    cell.Style.ForeColor = Color.FromArgb(22, 101, 52);
                    cell.Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else if (status == "Gözləmədə")
                {
                    cell.Style.BackColor = Color.FromArgb(254, 243, 199);
                    cell.Style.ForeColor = Color.FromArgb(146, 64, 14);
                    cell.Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else if (status == "Ləğv edildi")
                {
                    cell.Style.BackColor = Color.FromArgb(254, 226, 226);
                    cell.Style.ForeColor = Color.FromArgb(153, 27, 27);
                    cell.Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }
        }
    }
}