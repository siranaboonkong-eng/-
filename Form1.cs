using System;
using System.Linq;
using System.Windows.Forms;
using System.Text.RegularExpressions;
// ต้องติดตั้ง NuGet Package: Microsoft.EntityFrameworkCore.Sqlite ก่อนนะครับ
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp12 // ใช้ชื่อ Namespace ของคุณ
{
    public partial class Form1 : Form
    {
        // 1. สร้างตัวแปรเชื่อมต่อฐานข้อมูล
        AppDbContext db = new AppDbContext();

        public Form1()
        {
            InitializeComponent();

            // ผูก Event ให้กับปุ่มและ DataGridView ด้วยโค้ด
            // (เพื่อป้องกันปัญหาไม่ได้ผูก Event ในหน้า Design)
            btnSave.Click += new EventHandler(btnSave_Click);
            btnUpdate.Click += new EventHandler(btnUpdate_Click);
            btnDelete.Click += new EventHandler(btnDelete_Click);
            dataGridView1.CellClick += new DataGridViewCellEventHandler(dataGridView1_CellClick);
        }

        // 2. เมื่อฟอร์มโหลดขึ้นมา
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // สร้างไฟล์ Customer.db อัตโนมัติถ้ายังไม่มี
                db.Database.EnsureCreated();

                // เพิ่มตัวเลือกให้ ComboBox
                cmbCustomerType.Items.AddRange(new string[] { "ทั่วไป", "VIP", "องค์กร" });
                cmbStatus.Items.AddRange(new string[] { "ใช้งาน", "ยกเลิก" });

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการโหลดระบบ: " + ex.Message);
            }
        }

        // 3. ฟังก์ชันโหลดข้อมูลเข้า DataGridView
        private void LoadData()
        {
            try
            {
                var customers = db.Customers.ToList();
                dataGridView1.DataSource = customers;
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("โหลดข้อมูลไม่สำเร็จ: " + ex.Message);
            }
        }

        // 4. ฟังก์ชันล้างช่องกรอกข้อมูล
        private void ClearForm()
        {
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            cmbCustomerType.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            txtCustomerID.Enabled = true; // เปิดให้พิมพ์ ID ได้เวลาเพิ่มใหม่
        }

        // 5. ฟังก์ชันตรวจสอบความถูกต้องก่อนบันทึก
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text) ||
                string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("กรุณากรอก รหัสลูกค้า และ ชื่อลูกค้า", "แจ้งเตือน");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("รูปแบบอีเมลไม่ถูกต้อง", "แจ้งเตือน");
                    return false;
                }
            }
            return true;
        }

        // ==========================================
        // 6. ปุ่ม Save (เพิ่มข้อมูล)
        // ==========================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var existingCustomer = db.Customers.FirstOrDefault(c => c.CustomerID == txtCustomerID.Text);
                if (existingCustomer != null)
                {
                    MessageBox.Show("รหัสลูกค้านี้มีแล้ว กรุณาใช้รหัสอื่น", "แจ้งเตือน");
                    return;
                }

                Customer newCustomer = new Customer
                {
                    CustomerID = txtCustomerID.Text,
                    CustomerName = txtCustomerName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    Address = txtAddress.Text,
                    CustomerType = cmbCustomerType.Text,
                    Status = cmbStatus.Text
                };

                db.Customers.Add(newCustomer);
                db.SaveChanges();
                MessageBox.Show("บันทึกข้อมูลสำเร็จ", "สำเร็จ");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("บันทึกไม่สำเร็จ: " + ex.Message);
            }
        }

        // ==========================================
        // 7. ปุ่ม Update (แก้ไขข้อมูล)
        // ==========================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var customer = db.Customers.FirstOrDefault(c => c.CustomerID == txtCustomerID.Text);
                if (customer != null)
                {
                    customer.CustomerName = txtCustomerName.Text;
                    customer.Email = txtEmail.Text;
                    customer.Phone = txtPhone.Text;
                    customer.Address = txtAddress.Text;
                    customer.CustomerType = cmbCustomerType.Text;
                    customer.Status = cmbStatus.Text;

                    db.SaveChanges();
                    MessageBox.Show("แก้ไขข้อมูลสำเร็จ", "สำเร็จ");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("แก้ไขไม่สำเร็จ: " + ex.Message);
            }
        }

        // ==========================================
        // 8. ปุ่ม Delete (ลบข้อมูล)
        // ==========================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text)) return;

            if (MessageBox.Show("แน่ใจหรือไม่ที่จะลบข้อมูลนี้?", "ยืนยัน", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    var customer = db.Customers.FirstOrDefault(c => c.CustomerID == txtCustomerID.Text);
                    if (customer != null)
                    {
                        db.Customers.Remove(customer);
                        db.SaveChanges();
                        MessageBox.Show("ลบข้อมูลสำเร็จ", "สำเร็จ");
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ลบไม่สำเร็จ: " + ex.Message);
                }
            }
        }

        // ==========================================
        // 9. เมื่อคลิกเลือกข้อมูลในตาราง (ให้นำมาแสดงในช่องกรอก)
        // ==========================================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtCustomerID.Text = row.Cells["CustomerID"].Value?.ToString();
                txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtPhone.Text = row.Cells["Phone"].Value?.ToString();
                txtAddress.Text = row.Cells["Address"].Value?.ToString();
                cmbCustomerType.Text = row.Cells["CustomerType"].Value?.ToString();
                cmbStatus.Text = row.Cells["Status"].Value?.ToString();

                txtCustomerID.Enabled = false; // ป้องกันการเปลี่ยน ID ตอนจะอัปเดต
            }
        }
    }

    // ==========================================
    // 10. ส่วนของฐานข้อมูล (คลาส Model และ DbContext)
    // ==========================================
    public class Customer
    {
        public string CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string CustomerType { get; set; }
        public string Status { get; set; }
    }

    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // เชื่อมต่อ SQLite (จะสร้างไฟล์ Customer.db ในโฟลเดอร์ bin/Debug)
            optionsBuilder.UseSqlite("Data Source=Customer.db");
        }
    }
}