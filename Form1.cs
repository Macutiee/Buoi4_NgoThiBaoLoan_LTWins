using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Buoi4_NgoThiBaoLoan
{
    public partial class EmployeeManagementForm : Form
    {
        private BindingList<EmployeeData> employees = new BindingList<EmployeeData>();
        public EmployeeManagementForm()
        {
            InitializeComponent();
            dgvEmployees.AutoGenerateColumns = true;
            dgvEmployees.DataSource = employees;
        }

        public class EmployeeData
        {
            public string EmployeeID { get; set; }
            public string Fullname { get; set; }
            public double Salary { get; set; }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            EmployeeForm frm = new EmployeeForm();
            frm.OnSaveEmployee += (emp) =>
            {
                employees.Add(emp);
            };
            frm.ShowDialog();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null)
            {
                MessageBox.Show("Chưa chọn nhân viên để sửa");
                return;
            }

            EmployeeData emp = dgvEmployees.CurrentRow.DataBoundItem as EmployeeData;

            EmployeeForm frm = new EmployeeForm(emp);
            frm.OnSaveEmployee += (updated) =>
            {
                emp.EmployeeID = updated.EmployeeID;
                emp.Fullname = updated.Fullname;
                emp.Salary = updated.Salary;

                dgvEmployees.Refresh();
            };
            frm.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null)
                return;

            EmployeeData emp = dgvEmployees.CurrentRow.DataBoundItem as EmployeeData;
            employees.Remove(emp);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
