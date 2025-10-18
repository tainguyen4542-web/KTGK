using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KTGK
{
    public partial class Form1 : Form
    {
        private bool sortDescending = true;

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load_1;
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            dgvTinhHinh.CellClick += dgvTinhHinh_CellClick;
            btnThem.Click += btnThem_Click;
            btnCapNhat.Click += btnCapNhat_Click;

            // menu (nếu có trên form)
            if (mnuSapXep != null) mnuSapXep.Click += (s, e) => ToggleSort();
            if (mnuNhomNguyCo != null) mnuNhomNguyCo.Click += (s, e) => ShowRiskAreas();
        }
       
        private void LoadTrangThai()
        {
           
            DataTable dt = DataAccess.Query("SELECT MaTT, TenTT FROM TrangThai ORDER BY MaTT");
            cmbTrangThai.DataSource = dt;
            cmbTrangThai.DisplayMember = "TenTT";
            cmbTrangThai.ValueMember = "MaTT";
            cmbTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            try
            {
                dgvTinhHinh.AutoGenerateColumns = false;
                dgvTinhHinh.ReadOnly = true;
                dgvTinhHinh.RowHeadersVisible = false;
                dgvTinhHinh.AllowUserToAddRows = false;
                dgvTinhHinh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                LoadTrangThai();   // nạp combobox trạng thái
                LoadDiaPhuong();   // nạp dữ liệu DataGridView
                ClearInputs();     // 🟢 reset form về mặc định ngay khi mở
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load form: " + ex.Message);
            }
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1) ToggleSort();      // phím tắt cho menu F1
            if (e.KeyCode == Keys.F2) ShowRiskAreas();   // phím tắt cho menu F2
        }
        private void ToggleSort()
        {
            
            sortDescending = !sortDescending;
            LoadDiaPhuong();
        }
        private void ShowRiskAreas()
        {
           
            LoadDiaPhuong("WHERE t.TenTT <> N'Bình thường'");
        }
        private void LoadDiaPhuong(string where = "")
        {
            string sql = "SELECT d.MaDP, d.TenDP, d.SoCaNhiemMoi, t.TenTT " +
                         "FROM DiaPhuong d JOIN TrangThai t ON d.MaTT = t.MaTT " + where +
                         $" ORDER BY d.SoCaNhiemMoi {(sortDescending ? "DESC" : "ASC")}";
            dgvTinhHinh.DataSource = DataAccess.Query(sql);
        }

        private void mnuSapXep_Click(object sender, EventArgs e)
        {
            sortDescending = !sortDescending;  // đổi tăng/giảm
            LoadDiaPhuong();
        }

        private void dgvTinhHinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvTinhHinh.Rows[e.RowIndex];

            txtMaDP.Text = r.Cells["MaDP"].Value?.ToString();
            txtTenDP.Text = r.Cells["TenDP"].Value?.ToString();
            txtSoCa.Text = r.Cells["SoCaNhiemMoi"].Value?.ToString();

            string tenTT = r.Cells["TenTT"].Value?.ToString();
            if (!string.IsNullOrEmpty(tenTT))
                cmbTrangThai.SelectedIndex = cmbTrangThai.FindStringExact(tenTT);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDP.Text) ||
       string.IsNullOrWhiteSpace(txtTenDP.Text) ||
       string.IsNullOrWhiteSpace(txtSoCa.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            
            string ma = txtMaDP.Text.Trim().ToUpper();
            if (ma.Length != 3)
            {
                MessageBox.Show("Mã ĐP phải đúng 3 ký tự!");
                txtMaDP.Focus();
                return;
            }
            if (!int.TryParse(txtSoCa.Text.Trim(), out int soCa) || soCa < 0)
            {
                MessageBox.Show("Số ca nhiễm phải là số nguyên ≥ 0!");
                txtSoCa.Focus();
                return;
            }

           
            int existed = Convert.ToInt32(DataAccess.Scalar(
                "SELECT COUNT(*) FROM DiaPhuong WHERE MaDP=@m",
                new SqlParameter("@m", ma)));
            if (existed > 0)
            {
                MessageBox.Show("Mã địa phương đã tồn tại!");
                txtMaDP.Focus();
                txtMaDP.SelectAll();
                return;
            }

            
            int n = DataAccess.Execute(
                @"INSERT INTO DiaPhuong(MaDP, TenDP, SoCaNhiemMoi, MaTT)
          VALUES(@Ma, @Ten, @SoCa, @TT)",
                new SqlParameter("@Ma", ma),
                new SqlParameter("@Ten", txtTenDP.Text.Trim()),
                new SqlParameter("@SoCa", soCa),
                new SqlParameter("@TT", cmbTrangThai.SelectedValue));

            if (n > 0)
            {
                MessageBox.Show("Thêm mới thành công!");

                
                LoadDiaPhuong();

                
                ClearInputs(); 
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (!ValidateInput(out int soCa)) return;

                string ma = txtMaDP.Text.Trim().ToUpper();

               
                DataTable old = DataAccess.Query(
                    "SELECT d.MaTT, t.TenTT FROM DiaPhuong d JOIN TrangThai t ON d.MaTT=t.MaTT WHERE d.MaDP=@Ma",
                    new SqlParameter("@Ma", ma));

                if (old.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy địa phương!");
                    txtMaDP.Focus();
                    txtMaDP.SelectAll();
                    return;
                }

                int oldTT = Convert.ToInt32(old.Rows[0]["MaTT"]);
                string cu = old.Rows[0]["TenTT"].ToString();
                int newTT = Convert.ToInt32(cmbTrangThai.SelectedValue);

               
                if (oldTT != newTT)
                {
                    string moi = DataAccess.Scalar(
                        "SELECT TenTT FROM TrangThai WHERE MaTT=@t",
                        new SqlParameter("@t", newTT)
                    )?.ToString() ?? "(trạng thái mới)";

                    var dr = MessageBox.Show(
                        $"Địa phương có sự thay đổi từ '{cu}' -> '{moi}'?",
                        "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (dr == DialogResult.No) return;
                }

                
                int n = DataAccess.Execute(
                    @"UPDATE DiaPhuong
              SET TenDP=@Ten, SoCaNhiemMoi=@SoCa, MaTT=@TT
              WHERE MaDP=@Ma",
                    new SqlParameter("@Ten", txtTenDP.Text.Trim()),
                    new SqlParameter("@SoCa", soCa),
                    new SqlParameter("@TT", newTT),
                    new SqlParameter("@Ma", ma));

                if (n > 0)
                {
                    MessageBox.Show("Cập nhật thành công!");
                    LoadDiaPhuong();  
                    ClearInputs();    
                }
                else
                {
                   
                    MessageBox.Show("Không có bản ghi nào được cập nhật.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi");
            }
        }

        private void mnuNhomNguyCo_Click(object sender, EventArgs e)
        {
            LoadDiaPhuong("WHERE t.TenTT <> N'Bình thường'");
        }
        private bool ValidateInput(out int soCa)
        {
            soCa = 0;
            if (string.IsNullOrWhiteSpace(txtMaDP.Text) ||
                string.IsNullOrWhiteSpace(txtTenDP.Text) ||
                string.IsNullOrWhiteSpace(txtSoCa.Text))
            { MessageBox.Show("Vui lòng nhập đầy đủ thông tin!"); return false; }

            if (txtMaDP.Text.Trim().Length != 3)
            { MessageBox.Show("Mã địa phương phải có 3 ký tự!"); return false; }

            if (!int.TryParse(txtSoCa.Text.Trim(), out soCa) || soCa < 0)
            { MessageBox.Show("Số ca nhiễm phải là số nguyên ≥ 0!"); return false; }

            return true;
        }
        private void ClearInputs()
        {
            txtMaDP.Clear();
            txtTenDP.Clear();
            txtSoCa.Text = "0";
            if (cmbTrangThai.Items.Count > 0) cmbTrangThai.SelectedIndex = 0;
            txtMaDP.Focus();
        }
    }
}
