using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Buoi4_NgoThiBaoLoan.EmployeeManagementForm;

namespace Buoi4_NgoThiBaoLoan
{
    public partial class EmployeeForm : Form
    {
        public delegate void SaveEmployee(EmployeeData emp);
        public event SaveEmployee OnSaveEmployee;



        public EmployeeForm()
        {
            InitializeComponent();
        }

        public EmployeeForm(EmployeeData emp) : this()
        {
            txtID.Text = emp.EmployeeID;
            txtFullname.Text = emp.Fullname;
            txtSalary.Text = emp.Salary.ToString();
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtSalary.Text, out double salary))
            {
                MessageBox.Show("Salary phải là số hợp lệ!");
                return;
            }

            EmployeeData emp = new EmployeeData()
            {
                EmployeeID = txtID.Text,
                Fullname = txtFullname.Text,
                Salary = salary
            };

            OnSaveEmployee?.Invoke(emp);
            this.Close();
        }

        private void btnSkip_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
