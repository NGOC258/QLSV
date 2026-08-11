using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_QLSV.GiangVien
{
    public partial class FrmMainGV : Form
    {
        private Form activeForm = null;

        private string maGV;

            
        public FrmMainGV(string maNguoiDung)
        {
            InitializeComponent();
            maGV = maNguoiDung.ToUpper();
        }
        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnHienThi.Controls.Clear();
            pnHienThi.Controls.Add(childForm);
            pnHienThi.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btNhapDiem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new GUI_QLSV.FrmNhapDiem(this.maGV));

        }

        private void btXemTKB_Click(object sender, EventArgs e)
        {
            OpenChildForm(new GUI_QLSV.FrmTKBGV(this.maGV));
        }
    }
}
