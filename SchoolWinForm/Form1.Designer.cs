namespace SchoolWinForm
{
	partial class Form1
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			this.dgvStudents = new System.Windows.Forms.DataGridView();
			this.txtName = new System.Windows.Forms.TextBox();
			this.txtAge = new System.Windows.Forms.TextBox();
			this.cbMajor = new System.Windows.Forms.ComboBox();
			this.btnAdd = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnEdit = new System.Windows.Forms.Button();
			this.btnPrev = new System.Windows.Forms.Button();
			this.btnNext = new System.Windows.Forms.Button();
			this.lblName = new System.Windows.Forms.Label();
			this.lblAge = new System.Windows.Forms.Label();
			this.lblMajor = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
			this.SuspendLayout();
			// 
			// dgvStudents
			// 
			this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvStudents.Location = new System.Drawing.Point(12, 12);
			this.dgvStudents.Name = "dgvStudents";
			this.dgvStudents.RowHeadersWidth = 51;
			this.dgvStudents.RowTemplate.Height = 24;
			this.dgvStudents.Size = new System.Drawing.Size(594, 220);
			this.dgvStudents.TabIndex = 0;
			// 
			// txtName
			// 
			this.txtName.Location = new System.Drawing.Point(105, 247);
			this.txtName.Name = "txtName";
			this.txtName.Size = new System.Drawing.Size(200, 22);
			this.txtName.TabIndex = 2;
			// 
			// txtAge
			// 
			this.txtAge.Location = new System.Drawing.Point(370, 247);
			this.txtAge.Name = "txtAge";
			this.txtAge.Size = new System.Drawing.Size(60, 22);
			this.txtAge.TabIndex = 4;
			// 
			// cbMajor
			// 
			this.cbMajor.FormattingEnabled = true;
			this.cbMajor.Location = new System.Drawing.Point(105, 282);
			this.cbMajor.Name = "cbMajor";
			this.cbMajor.Size = new System.Drawing.Size(200, 24);
			this.cbMajor.TabIndex = 6;
			// 
			// btnAdd
			// 
			this.btnAdd.Location = new System.Drawing.Point(12, 330);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(75, 32);
			this.btnAdd.TabIndex = 7;
			this.btnAdd.Text = "Thêm";
			this.btnAdd.UseVisualStyleBackColor = true;
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// btnDelete
			// 
			this.btnDelete.Location = new System.Drawing.Point(105, 330);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(75, 32);
			this.btnDelete.TabIndex = 8;
			this.btnDelete.Text = "Xóa";
			this.btnDelete.UseVisualStyleBackColor = true;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// btnEdit
			// 
			this.btnEdit.Location = new System.Drawing.Point(200, 330);
			this.btnEdit.Name = "btnEdit";
			this.btnEdit.Size = new System.Drawing.Size(75, 32);
			this.btnEdit.TabIndex = 9;
			this.btnEdit.Text = "Sửa";
			this.btnEdit.UseVisualStyleBackColor = true;
			this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
			// 
			// btnPrev
			// 
			this.btnPrev.Location = new System.Drawing.Point(370, 330);
			this.btnPrev.Name = "btnPrev";
			this.btnPrev.Size = new System.Drawing.Size(90, 32);
			this.btnPrev.TabIndex = 10;
			this.btnPrev.Text = "Previous";
			this.btnPrev.UseVisualStyleBackColor = true;
			this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
			// 
			// btnNext
			// 
			this.btnNext.Location = new System.Drawing.Point(516, 330);
			this.btnNext.Name = "btnNext";
			this.btnNext.Size = new System.Drawing.Size(90, 32);
			this.btnNext.TabIndex = 11;
			this.btnNext.Text = "Next";
			this.btnNext.UseVisualStyleBackColor = true;
			this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
			// 
			// lblName
			// 
			this.lblName.AutoSize = true;
			this.lblName.Location = new System.Drawing.Point(12, 250);
			this.lblName.Name = "lblName";
			this.lblName.Size = new System.Drawing.Size(67, 16);
			this.lblName.TabIndex = 1;
			this.lblName.Text = "Họ và tên:";
			// 
			// lblAge
			// 
			this.lblAge.AutoSize = true;
			this.lblAge.Location = new System.Drawing.Point(325, 250);
			this.lblAge.Name = "lblAge";
			this.lblAge.Size = new System.Drawing.Size(37, 16);
			this.lblAge.TabIndex = 3;
			this.lblAge.Text = "Tuổi:";
			// 
			// lblMajor
			// 
			this.lblMajor.AutoSize = true;
			this.lblMajor.Location = new System.Drawing.Point(12, 285);
			this.lblMajor.Name = "lblMajor";
			this.lblMajor.Size = new System.Drawing.Size(50, 16);
			this.lblMajor.TabIndex = 5;
			this.lblMajor.Text = "Ngành:";
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(630, 385);
			this.Controls.Add(this.btnNext);
			this.Controls.Add(this.btnPrev);
			this.Controls.Add(this.btnEdit);
			this.Controls.Add(this.btnDelete);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.cbMajor);
			this.Controls.Add(this.lblMajor);
			this.Controls.Add(this.txtAge);
			this.Controls.Add(this.lblAge);
			this.Controls.Add(this.txtName);
			this.Controls.Add(this.lblName);
			this.Controls.Add(this.dgvStudents);
			this.Name = "Form1";
			this.Text = "Quản Lý Sinh Viên";
			this.Load += new System.EventHandler(this.Form1_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DataGridView dgvStudents;
		private System.Windows.Forms.TextBox txtName;
		private System.Windows.Forms.TextBox txtAge;
		private System.Windows.Forms.ComboBox cbMajor;
		private System.Windows.Forms.Button btnAdd;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.Button btnEdit;
		private System.Windows.Forms.Button btnPrev;
		private System.Windows.Forms.Button btnNext;
		private System.Windows.Forms.Label lblName;
		private System.Windows.Forms.Label lblAge;
		private System.Windows.Forms.Label lblMajor;
	}
}
