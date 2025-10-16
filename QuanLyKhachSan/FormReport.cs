using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class FormReport : Form
    {
        public FormReport()
        {
            InitializeComponent();
        }

        private void FormReport_Load(object sender, EventArgs e)
        {
            
            this.customerTableAdapter.Fill(this.quanLyKhachSanDataSet1.Customer);
            
            this.uSP_LoadCustomerTableAdapter.Fill(this.quanLyKhachSanDataSet.USP_LoadCustomer);

            this.reportViewer1.RefreshReport();

            //this.uSP_LoadCustomerTableAdapter.Fill(this..DanhSachNV_BP, "KT");
            this.reportViewer1.RefreshReport();
        }
    }
}
