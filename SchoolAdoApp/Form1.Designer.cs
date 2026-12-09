namespace SchoolAdoApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;

        // Tab 1 - Qiymətlər
        private System.Windows.Forms.Label lblStudent;
        private System.Windows.Forms.ComboBox cmbStudents;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.ComboBox cmbCourses;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.TextBox txtScore;
        private System.Windows.Forms.Button btnAddGrade;
        private System.Windows.Forms.Button btnUpdateGrade;
        private System.Windows.Forms.Button btnDeleteGrade;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.DataGridView dgvGrades;

        // Tab 2 - Fənlər
        private System.Windows.Forms.Label lblCourseTitle;
        private System.Windows.Forms.TextBox txtCourseTitle;
        private System.Windows.Forms.Label lblCredits;
        private System.Windows.Forms.TextBox txtCredits;
        private System.Windows.Forms.Button btnAddCourse;
        private System.Windows.Forms.Button btnUpdateCourse;
        private System.Windows.Forms.Button btnDeleteCourse;
        private System.Windows.Forms.Label lblCourseCount;
        private System.Windows.Forms.DataGridView dgvCourses;

        // Tab 3 - Tələbələr
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnAddStudent;
        private System.Windows.Forms.DataGridView dgvStudents;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();

            this.lblStudent = new System.Windows.Forms.Label();
            this.cmbStudents = new System.Windows.Forms.ComboBox();
            this.lblCourse = new System.Windows.Forms.Label();
            this.cmbCourses = new System.Windows.Forms.ComboBox();
            this.lblScore = new System.Windows.Forms.Label();
            this.txtScore = new System.Windows.Forms.TextBox();
            this.btnAddGrade = new System.Windows.Forms.Button();
            this.btnUpdateGrade = new System.Windows.Forms.Button();
            this.btnDeleteGrade = new System.Windows.Forms.Button();
            this.lblAverage = new System.Windows.Forms.Label();
            this.dgvGrades = new System.Windows.Forms.DataGridView();

            this.lblCourseTitle = new System.Windows.Forms.Label();
            this.txtCourseTitle = new System.Windows.Forms.TextBox();
            this.lblCredits = new System.Windows.Forms.Label();
            this.txtCredits = new System.Windows.Forms.TextBox();
            this.btnAddCourse = new System.Windows.Forms.Button();
            this.btnUpdateCourse = new System.Windows.Forms.Button();
            this.btnDeleteCourse = new System.Windows.Forms.Button();
            this.lblCourseCount = new System.Windows.Forms.Label();
            this.dgvCourses = new System.Windows.Forms.DataGridView();

            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnAddStudent = new System.Windows.Forms.Button();
            this.dgvStudents = new System.Windows.Forms.DataGridView();

            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(880, 460);

            // ==================== TAB 1: QİYMƏTLƏR ====================
            this.tabPage1.Controls.Add(this.lblStudent);
            this.tabPage1.Controls.Add(this.cmbStudents);
            this.tabPage1.Controls.Add(this.lblCourse);
            this.tabPage1.Controls.Add(this.cmbCourses);
            this.tabPage1.Controls.Add(this.lblScore);
            this.tabPage1.Controls.Add(this.txtScore);
            this.tabPage1.Controls.Add(this.btnAddGrade);
            this.tabPage1.Controls.Add(this.btnUpdateGrade);
            this.tabPage1.Controls.Add(this.btnDeleteGrade);
            this.tabPage1.Controls.Add(this.lblAverage);
            this.tabPage1.Controls.Add(this.dgvGrades);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Text = "Qiymətlər";
            this.tabPage1.UseVisualStyleBackColor = true;

            this.lblStudent.AutoSize = true;
            this.lblStudent.Location = new System.Drawing.Point(20, 20);
            this.lblStudent.Text = "Tələbə:";

            this.cmbStudents.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudents.Location = new System.Drawing.Point(20, 42);
            this.cmbStudents.Name = "cmbStudents";
            this.cmbStudents.Size = new System.Drawing.Size(260, 24);

            this.lblCourse.AutoSize = true;
            this.lblCourse.Location = new System.Drawing.Point(20, 80);
            this.lblCourse.Text = "Fənn:";

            this.cmbCourses.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCourses.Location = new System.Drawing.Point(20, 102);
            this.cmbCourses.Name = "cmbCourses";
            this.cmbCourses.Size = new System.Drawing.Size(260, 24);

            this.lblScore.AutoSize = true;
            this.lblScore.Location = new System.Drawing.Point(20, 140);
            this.lblScore.Text = "Qiymət (0-100):";

            this.txtScore.Location = new System.Drawing.Point(20, 162);
            this.txtScore.Name = "txtScore";
            this.txtScore.Size = new System.Drawing.Size(260, 22);

            this.btnAddGrade.Location = new System.Drawing.Point(20, 205);
            this.btnAddGrade.Name = "btnAddGrade";
            this.btnAddGrade.Size = new System.Drawing.Size(82, 32);
            this.btnAddGrade.Text = "Əlavə et";

            this.btnUpdateGrade.Location = new System.Drawing.Point(109, 205);
            this.btnUpdateGrade.Name = "btnUpdateGrade";
            this.btnUpdateGrade.Size = new System.Drawing.Size(82, 32);
            this.btnUpdateGrade.Text = "Yenilə";

            this.btnDeleteGrade.Location = new System.Drawing.Point(198, 205);
            this.btnDeleteGrade.Name = "btnDeleteGrade";
            this.btnDeleteGrade.Size = new System.Drawing.Size(82, 32);
            this.btnDeleteGrade.Text = "Sil";

            this.lblAverage.AutoSize = true;
            this.lblAverage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAverage.Location = new System.Drawing.Point(20, 260);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Text = "Orta bal: -";

            this.dgvGrades.AllowUserToAddRows = false;
            this.dgvGrades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGrades.Location = new System.Drawing.Point(310, 20);
            this.dgvGrades.Name = "dgvGrades";
            this.dgvGrades.ReadOnly = true;
            this.dgvGrades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGrades.Size = new System.Drawing.Size(540, 390);

            // ==================== TAB 2: FƏNLƏR ====================
            this.tabPage2.Controls.Add(this.lblCourseTitle);
            this.tabPage2.Controls.Add(this.txtCourseTitle);
            this.tabPage2.Controls.Add(this.lblCredits);
            this.tabPage2.Controls.Add(this.txtCredits);
            this.tabPage2.Controls.Add(this.btnAddCourse);
            this.tabPage2.Controls.Add(this.btnUpdateCourse);
            this.tabPage2.Controls.Add(this.btnDeleteCourse);
            this.tabPage2.Controls.Add(this.lblCourseCount);
            this.tabPage2.Controls.Add(this.dgvCourses);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Text = "Fənlər";
            this.tabPage2.UseVisualStyleBackColor = true;

            this.lblCourseTitle.AutoSize = true;
            this.lblCourseTitle.Location = new System.Drawing.Point(20, 20);
            this.lblCourseTitle.Text = "Fənnin adı:";

            this.txtCourseTitle.Location = new System.Drawing.Point(20, 42);
            this.txtCourseTitle.Name = "txtCourseTitle";
            this.txtCourseTitle.Size = new System.Drawing.Size(260, 22);

            this.lblCredits.AutoSize = true;
            this.lblCredits.Location = new System.Drawing.Point(20, 80);
            this.lblCredits.Text = "Kredit (1-10):";

            this.txtCredits.Location = new System.Drawing.Point(20, 102);
            this.txtCredits.Name = "txtCredits";
            this.txtCredits.Size = new System.Drawing.Size(260, 22);

            this.btnAddCourse.Location = new System.Drawing.Point(20, 145);
            this.btnAddCourse.Name = "btnAddCourse";
            this.btnAddCourse.Size = new System.Drawing.Size(82, 32);
            this.btnAddCourse.Text = "Əlavə et";

            this.btnUpdateCourse.Location = new System.Drawing.Point(109, 145);
            this.btnUpdateCourse.Name = "btnUpdateCourse";
            this.btnUpdateCourse.Size = new System.Drawing.Size(82, 32);
            this.btnUpdateCourse.Text = "Yenilə";

            this.btnDeleteCourse.Location = new System.Drawing.Point(198, 145);
            this.btnDeleteCourse.Name = "btnDeleteCourse";
            this.btnDeleteCourse.Size = new System.Drawing.Size(82, 32);
            this.btnDeleteCourse.Text = "Sil";

            this.lblCourseCount.AutoSize = true;
            this.lblCourseCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCourseCount.Location = new System.Drawing.Point(20, 200);
            this.lblCourseCount.Name = "lblCourseCount";
            this.lblCourseCount.Text = "Ümumi fənn sayı: 0";

            this.dgvCourses.AllowUserToAddRows = false;
            this.dgvCourses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCourses.Location = new System.Drawing.Point(310, 20);
            this.dgvCourses.Name = "dgvCourses";
            this.dgvCourses.ReadOnly = true;
            this.dgvCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCourses.Size = new System.Drawing.Size(540, 390);

            // ==================== TAB 3: TƏLƏBƏLƏR ====================
            this.tabPage3.Controls.Add(this.lblFirstName);
            this.tabPage3.Controls.Add(this.txtFirstName);
            this.tabPage3.Controls.Add(this.lblLastName);
            this.tabPage3.Controls.Add(this.txtLastName);
            this.tabPage3.Controls.Add(this.lblAge);
            this.tabPage3.Controls.Add(this.txtAge);
            this.tabPage3.Controls.Add(this.lblEmail);
            this.tabPage3.Controls.Add(this.txtEmail);
            this.tabPage3.Controls.Add(this.btnAddStudent);
            this.tabPage3.Controls.Add(this.dgvStudents);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Text = "Tələbələr";
            this.tabPage3.UseVisualStyleBackColor = true;

            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(20, 20);
            this.lblFirstName.Text = "Ad:";

            this.txtFirstName.Location = new System.Drawing.Point(20, 42);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(260, 22);

            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(20, 75);
            this.lblLastName.Text = "Soyad:";

            this.txtLastName.Location = new System.Drawing.Point(20, 97);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(260, 22);

            this.lblAge.AutoSize = true;
            this.lblAge.Location = new System.Drawing.Point(20, 130);
            this.lblAge.Text = "Yaş:";

            this.txtAge.Location = new System.Drawing.Point(20, 152);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(260, 22);

            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(20, 185);
            this.lblEmail.Text = "E-poçt:";

            this.txtEmail.Location = new System.Drawing.Point(20, 207);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(260, 22);

            this.btnAddStudent.Location = new System.Drawing.Point(20, 245);
            this.btnAddStudent.Name = "btnAddStudent";
            this.btnAddStudent.Size = new System.Drawing.Size(260, 35);
            this.btnAddStudent.Text = "Əlavə et";

            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.Location = new System.Drawing.Point(310, 20);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(540, 390);

            // Form1
            this.ClientSize = new System.Drawing.Size(880, 460);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SchoolAdoApp - Tələbə və Qiymət İdarəetməsi";

            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
        }
    }
}