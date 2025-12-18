using bai6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;

namespace bai6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Sự kiện Load của Form
        private void frmLoadData(object sender, EventArgs e)
        {
            try
            {
                LoadFaculties(); // 1. Phải load Khoa trước
                LoadStudentsToGrid(); // 2. Load sinh viên sau
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo: " + ex.Message);
            }
        }

        // =================================================================
        // 1. ĐỔ DỮ LIỆU VÀO COMBOBOX KHOA (FIX LỖI SELECTEDVALUE NULL)
        // =================================================================
        private void LoadFaculties()
        {
            using (var context = new StudentContextDB())
            {
                List<Faculty> listFaculties = context.Faculties.ToList();

                // THIẾT LẬP TƯỜNG MINH ĐỂ TRÁNH LỖI NULL KHI NHẤN THÊM
                cmbFaculty.DataSource = listFaculties;
                cmbFaculty.DisplayMember = "FacultyName"; // Tên hiển thị
                cmbFaculty.ValueMember = "FacultyID";    // Giá trị thực tế (Khóa phụ)
            }
        }

        // =================================================================
        // 2. TRUY VẤN DỮ LIỆU SINH VIÊN
        // =================================================================
        private void LoadStudentsToGrid()
        {
            try
            {
                using (var context = new StudentContextDB())
                {
                    List<Student> listStudent = context.Students
                        .Include("Faculty")
                        .ToList();
                    BindGrid(listStudent);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}");
            }
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;
                dgvStudent.Rows[index].Cells[2].Value = item.Faculty?.FacultyName;
                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore;
            }
        }

        // =================================================================
        // 3. CHỨC NĂNG THÊM / CẬP NHẬT (FIX LỖI NULLREFERENCEEXCEPTION)
        // =================================================================
        private void btnAddUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra đầu vào
                if (string.IsNullOrWhiteSpace(txtStudentID.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ Mã SV và Họ Tên!");
                    return;
                }

                // Kiểm tra ComboBox để tránh lỗi NullReferenceException
                if (cmbFaculty.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn Khoa!");
                    return;
                }

                if (!double.TryParse(txtAverageScore.Text, out double diemTB))
                {
                    MessageBox.Show("Điểm trung bình phải là số!");
                    return;
                }

                using (var context = new StudentContextDB())
                {
                    // Lấy ID khoa an toàn
                    int selectedFacultyId = (int)cmbFaculty.SelectedValue;

                    Student s = context.Students.FirstOrDefault(p => p.StudentID == txtStudentID.Text.Trim());

                    if (s == null) // Thêm mới
                    {
                        Student newStudent = new Student
                        {
                            StudentID = txtStudentID.Text.Trim(),
                            FullName = txtFullName.Text.Trim(),
                            AverageScore = diemTB,
                            FacultyID = selectedFacultyId
                        };
                        context.Students.Add(newStudent);
                        MessageBox.Show("Thêm mới thành công!");
                    }
                    else // Cập nhật
                    {
                        s.FullName = txtFullName.Text.Trim();
                        s.AverageScore = diemTB;
                        s.FacultyID = selectedFacultyId;
                        MessageBox.Show("Cập nhật dữ liệu thành công!");
                    }

                    context.SaveChanges();
                    LoadStudentsToGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // =================================================================
        // 4. CHỨC NĂNG XÓA
        // =================================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new StudentContextDB())
                {
                    string id = txtStudentID.Text.Trim();
                    Student s = context.Students.FirstOrDefault(p => p.StudentID == id);

                    if (s != null)
                    {
                        var res = MessageBox.Show("Xác nhận xóa sinh viên này?", "Thông báo", MessageBoxButtons.YesNo);
                        if (res == DialogResult.Yes)
                        {
                            context.Students.Remove(s);
                            context.SaveChanges();
                            LoadStudentsToGrid();
                            MessageBox.Show("Xóa thành công!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sinh viên để xóa!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        // =================================================================
        // 5. SỰ KIỆN CLICK VÀO DÒNG TRÊN LƯỚI
        // =================================================================
        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudent.Rows[e.RowIndex];
                txtStudentID.Text = row.Cells[0].Value?.ToString();
                txtFullName.Text = row.Cells[1].Value?.ToString();
                cmbFaculty.Text = row.Cells[2].Value?.ToString();
                txtAverageScore.Text = row.Cells[3].Value?.ToString();
            }
        }

        // =================================================================
        // 6. THOÁT
        // =================================================================
        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        // =================================================================
        // SỰ KIỆN CLICK VÀO DÒNG TRÊN LƯỚI ĐỂ HIỂN THỊ DỮ LIỆU LÊN TEXTBOX
        // =================================================================
        // Đổi tên từ dgvStudent_CellClick1 thành dgvStudent_CellClick_1
        private void dgvStudent_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // Kiểm tra tránh click vào tiêu đề cột (RowIndex = -1)
                if (e.RowIndex >= 0)
                {
                    // Lấy dòng hiện tại đang được nhấn
                    DataGridViewRow row = dgvStudent.Rows[e.RowIndex];

                    // 1. Đổ Mã số sinh viên (Cột 0)
                    txtStudentID.Text = row.Cells[0].Value?.ToString();

                    // 2. Đổ Họ tên sinh viên (Cột 1)
                    txtFullName.Text = row.Cells[1].Value?.ToString();

                    // 3. Đổ Tên Khoa (Cột 2) - Gán vào ComboBox
                    cmbFaculty.Text = row.Cells[2].Value?.ToString();

                    // 4. Đổ Điểm trung bình (Cột 3)
                    txtAverageScore.Text = row.Cells[3].Value?.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn dòng: " + ex.Message);
            }
        }
    }
}