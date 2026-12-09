using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SchoolAdoApp.Models;
using SchoolAdoApp.Repositories;

namespace SchoolAdoApp
{
    public partial class Form1 : Form
    {
        private readonly string _connStr = @"Server=(localdb)\MSSQLLocalDB;Database=SchoolAdoDb;Trusted_Connection=True;"; private readonly CourseRepository _courseRepo = new CourseRepository();
        private readonly StudentRepository _studentRepo = new StudentRepository();

        private int _selectedGradeId = 0;
        private int _selectedCourseId = 0;

        public Form1()
        {
            InitializeComponent();

            // Event bağlantıları (Dizaynda iki dəfə klikləməyə ehtiyac yoxdur)
            this.Load += Form1_Load;
            cmbStudents.SelectedIndexChanged += (s, e) => CalculateStudentAverage();
            btnAddGrade.Click += BtnAddGrade_Click;
            btnUpdateGrade.Click += BtnUpdateGrade_Click;
            btnDeleteGrade.Click += BtnDeleteGrade_Click;
            dgvGrades.CellClick += DgvGrades_CellClick;

            btnAddCourse.Click += BtnAddCourse_Click;
            btnUpdateCourse.Click += BtnUpdateCourse_Click;
            btnDeleteCourse.Click += BtnDeleteCourse_Click;
            dgvCourses.CellClick += DgvCourses_CellClick;

            btnAddStudent.Click += BtnAddStudent_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadStudentsAndCombos();
            LoadCourses();
            LoadGrades();
        }

        // ==================== TAPŞIRIQ 1: QİYMƏTLƏR ====================

        private void LoadStudentsAndCombos()
        {
            var students = _studentRepo.GetAll();
            dgvStudents.DataSource = students;

            cmbStudents.DataSource = null;
            cmbStudents.DataSource = students;
            cmbStudents.DisplayMember = "FullName";
            cmbStudents.ValueMember = "Id";

            var courses = _courseRepo.GetAll();
            cmbCourses.DataSource = null;
            cmbCourses.DataSource = courses;
            cmbCourses.DisplayMember = "Title";
            cmbCourses.ValueMember = "Id";

            CalculateStudentAverage();
        }

        private void LoadGrades()
        {
            using (var conn = new SqlConnection(_connStr))
            {
                string query = @"
                    SELECT g.Id, 
                           (s.FirstName + ' ' + s.LastName) AS Telebe, 
                           c.Title AS Fenn, 
                           g.Score AS Qiymet,
                           g.StudentId,
                           g.CourseId
                    FROM Grades g
                    INNER JOIN Students s ON g.StudentId = s.Id
                    INNER JOIN Courses c ON g.CourseId = c.Id";

                var adapter = new SqlDataAdapter(query, conn);
                var dt = new DataTable();
                adapter.Fill(dt);
                dgvGrades.DataSource = dt;
                if (dgvGrades.Columns["StudentId"] != null) dgvGrades.Columns["StudentId"].Visible = false;
                if (dgvGrades.Columns["CourseId"] != null) dgvGrades.Columns["CourseId"].Visible = false;
            }
            CalculateStudentAverage();
        }

        private void CalculateStudentAverage()
        {
            if (cmbStudents.SelectedValue == null || !(cmbStudents.SelectedValue is int studentId))
                return;

            using (var conn = new SqlConnection(_connStr))
            {
                var cmd = new SqlCommand("SELECT AVG(Score * 1.0) FROM Grades WHERE StudentId = @StudentId", conn);
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result == DBNull.Value || result == null)
                    lblAverage.Text = "Orta bal: Qiymət yoxdur";
                else
                    lblAverage.Text = $"Orta bal: {Convert.ToDouble(result):F2}";
            }
        }

        private void BtnAddGrade_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtScore.Text, out int score) || score < 0 || score > 100)
            {
                MessageBox.Show("Qiymət 0 ilə 100 arasında tam ədəd olmalıdır!");
                return;
            }

            using (var conn = new SqlConnection(_connStr))
            {
                var cmd = new SqlCommand("INSERT INTO Grades (StudentId, CourseId, Score) VALUES (@SId, @CId, @Score)", conn);
                cmd.Parameters.AddWithValue("@SId", (int)cmbStudents.SelectedValue);
                cmd.Parameters.AddWithValue("@CId", (int)cmbCourses.SelectedValue);
                cmd.Parameters.AddWithValue("@Score", score);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            txtScore.Clear();
            LoadGrades();
        }

        private void DgvGrades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvGrades.Rows[e.RowIndex];
            _selectedGradeId = Convert.ToInt32(row.Cells["Id"].Value);
            cmbStudents.SelectedValue = Convert.ToInt32(row.Cells["StudentId"].Value);
            cmbCourses.SelectedValue = Convert.ToInt32(row.Cells["CourseId"].Value);
            txtScore.Text = row.Cells["Qiymet"].Value.ToString();
        }

        private void BtnUpdateGrade_Click(object sender, EventArgs e)
        {
            if (_selectedGradeId == 0) { MessageBox.Show("Cədvəldən qiymət seçin!"); return; }
            if (!int.TryParse(txtScore.Text, out int score) || score < 0 || score > 100)
            {
                MessageBox.Show("Qiymət 0-100 arası olmalıdır!");
                return;
            }

            using (var conn = new SqlConnection(_connStr))
            {
                var cmd = new SqlCommand("UPDATE Grades SET StudentId=@SId, CourseId=@CId, Score=@Score WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", _selectedGradeId);
                cmd.Parameters.AddWithValue("@SId", (int)cmbStudents.SelectedValue);
                cmd.Parameters.AddWithValue("@CId", (int)cmbCourses.SelectedValue);
                cmd.Parameters.AddWithValue("@Score", score);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            _selectedGradeId = 0;
            LoadGrades();
        }

        private void BtnDeleteGrade_Click(object sender, EventArgs e)
        {
            if (_selectedGradeId == 0) { MessageBox.Show("Silmək üçün sətir seçin!"); return; }

            using (var conn = new SqlConnection(_connStr))
            {
                var cmd = new SqlCommand("DELETE FROM Grades WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", _selectedGradeId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            _selectedGradeId = 0;
            txtScore.Clear();
            LoadGrades();
        }

        // ==================== TAPŞIRIQ 2: FƏNLƏR (CRUD) ====================

        private void LoadCourses()
        {
            dgvCourses.DataSource = _courseRepo.GetAll();
            lblCourseCount.Text = $"Ümumi fənn sayı: {_courseRepo.Count()}";
        }

        private void BtnAddCourse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseTitle.Text))
            {
                MessageBox.Show("Fənnin adını daxil edin!");
                return;
            }
            if (!int.TryParse(txtCredits.Text, out int credits) || credits < 1 || credits > 10)
            {
                MessageBox.Show("Kredit 1 ilə 10 arasında olmalıdır!");
                return;
            }

            _courseRepo.Add(new Course { Title = txtCourseTitle.Text.Trim(), Credits = credits });
            txtCourseTitle.Clear();
            txtCredits.Clear();
            LoadCourses();
            LoadStudentsAndCombos();
        }

        private void DgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvCourses.Rows[e.RowIndex];
            _selectedCourseId = Convert.ToInt32(row.Cells["Id"].Value);
            txtCourseTitle.Text = row.Cells["Title"].Value.ToString();
            txtCredits.Text = row.Cells["Credits"].Value.ToString();
        }

        private void BtnUpdateCourse_Click(object sender, EventArgs e)
        {
            if (_selectedCourseId == 0) { MessageBox.Show("Yeniləmək üçün fənn seçin!"); return; }
            if (string.IsNullOrWhiteSpace(txtCourseTitle.Text) ||
                !int.TryParse(txtCredits.Text, out int credits) || credits < 1 || credits > 10)
            {
                MessageBox.Show("Ad boş ola bilməz və kredit 1–10 arası olmalıdır!");
                return;
            }

            _courseRepo.Update(new Course { Id = _selectedCourseId, Title = txtCourseTitle.Text.Trim(), Credits = credits });
            _selectedCourseId = 0;
            LoadCourses();
            LoadStudentsAndCombos();
        }

        private void BtnDeleteCourse_Click(object sender, EventArgs e)
        {
            if (_selectedCourseId == 0) { MessageBox.Show("Silmək üçün fənn seçin!"); return; }

            try
            {
                _courseRepo.Delete(_selectedCourseId);
                _selectedCourseId = 0;
                txtCourseTitle.Clear();
                txtCredits.Clear();
                LoadCourses();
                LoadStudentsAndCombos();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Bu fənnə aid qiymətlər mövcud olduğu üçün silinə bilməz! (Xəta 547)",
                    "Silmə Xətası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ==================== TAPŞIRIQ 3: TƏLƏBƏ ƏLAVƏ ETMƏK ====================

        private void BtnAddStudent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Ad və soyad boş ola bilməz!");
                return;
            }
            if (!int.TryParse(txtAge.Text, out int age) || age <= 0)
            {
                MessageBox.Show("Yaşı düzgün rəqəmlə daxil edin!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("E-poçt daxil edin!");
                return;
            }

            try
            {
                _studentRepo.Add(new Student
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Age = age,
                    Email = txtEmail.Text.Trim()
                });

                txtFirstName.Clear();
                txtLastName.Clear();
                txtAge.Clear();
                txtEmail.Clear();
                LoadStudentsAndCombos();
                MessageBox.Show("Tələbə uğurla əlavə edildi!");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Bu e-poçt artıq mövcuddur!", "Dublikat E-poçt", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}