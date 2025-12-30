using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using SchoolWinForm.NewFolder1;

namespace SchoolWinForm
{
    public partial class Form1 : Form
    {
        // ✅ SỬA LỖI 1: Dùng SchoolModels, không phải SchoolModel
        SchoolModels db = new SchoolModels();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbMajor.Items.AddRange(new string[]
            {
                "Công nghệ thông tin",
                "Kế toán",
                "Quản trị kinh doanh"
            });

            LoadData();
            dgvStudents.AllowUserToAddRows = false;

            dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;
        }

        private void LoadData()
        {
            dgvStudents.DataSource = db.Students.ToList();
        }

        private void ClearInput()
        {
            txtName.Clear();
            txtAge.Clear();
            cbMajor.SelectedIndex = -1;
        }

        // CLICK DÒNG → ĐỔ DỮ LIỆU XUỐNG FORM
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

            txtName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            txtAge.Text = row.Cells["Age"].Value?.ToString() ?? "";
            cbMajor.Text = row.Cells["Major"].Value?.ToString() ?? "";
        }

        // THÊM
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) ||
                string.IsNullOrWhiteSpace(cbMajor.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            if (!int.TryParse(txtAge.Text.Trim(), out int age))
            {
                MessageBox.Show("Tuổi phải là số");
                return;
            }

            Student sv = new Student
            {
                FullName = txtName.Text.Trim(),
                Age = age,
                Major = cbMajor.Text
            };

            db.Students.Add(sv);
            db.SaveChanges();

            LoadData();
            ClearInput();
        }

        // SỬA
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null) return;

            int id = (int)dgvStudents.CurrentRow.Cells["StudentId"].Value;
            Student sv = db.Students.Find(id);

            if (sv == null) return;

            if (!int.TryParse(txtAge.Text.Trim(), out int age))
            {
                MessageBox.Show("Tuổi phải là số");
                return;
            }

            sv.FullName = txtName.Text.Trim();
            sv.Age = age;
            sv.Major = cbMajor.Text;

            db.SaveChanges();
            LoadData();
        }

        // XÓA
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null) return;

            int id = (int)dgvStudents.CurrentRow.Cells["StudentId"].Value;
            Student sv = db.Students.Find(id);

            if (sv == null) return;

            db.Students.Remove(sv);
            db.SaveChanges();

            LoadData();
            ClearInput();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvStudents.Rows.Count == 0) return;

            int index = dgvStudents.CurrentRow?.Index ?? 0;

            if (index < dgvStudents.Rows.Count - 1)
                index++;

            dgvStudents.ClearSelection();
            dgvStudents.Rows[index].Selected = true;
            dgvStudents.CurrentCell = dgvStudents.Rows[index].Cells[0];
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (dgvStudents.Rows.Count == 0) return;

            int index = dgvStudents.CurrentRow?.Index ?? 0;

            if (index > 0)
                index--;

            dgvStudents.ClearSelection();
            dgvStudents.Rows[index].Selected = true;
            dgvStudents.CurrentCell = dgvStudents.Rows[index].Cells[0];
        }

        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null) return;

            // ✅ SỬA LỖI 2 & 3: Dùng ?.ToString() để tránh null
            txtName.Text = dgvStudents.CurrentRow.Cells["FullName"].Value?.ToString() ?? "";
            txtAge.Text = dgvStudents.CurrentRow.Cells["Age"].Value?.ToString() ?? "";
            cbMajor.Text = dgvStudents.CurrentRow.Cells["Major"].Value?.ToString() ?? "";
        }
    }
}