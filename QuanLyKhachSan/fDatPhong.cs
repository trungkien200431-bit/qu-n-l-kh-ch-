using QuanLyKhachSan.DAO;
using QuanLyKhachSan.DTO;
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

namespace QuanLyKhachSan
{
    public partial class fDatPhong : Form
    {
        public fDatPhong()
        {
            InitializeComponent();
            LoadList();
        }
        void LoadList()
        {
            LoadRoomType();
            LoadDgvDatPhong();
            LoadCustomer();
            AddDatPhongBinding();
        }
        void LoadDgvDatPhong()
        {
            string query = "USP_LoadDatPhong";
            dgvDatPhong.DataSource = DataProvider.Instance.ExecuteQuery(query);

        }
        void AddDatPhongBinding()
        {
            cbCustomer.DataBindings.Add(new Binding("Text", dgvDatPhong.DataSource, "Khách hàng", true, DataSourceUpdateMode.Never));
            cbRoomtype.DataBindings.Add(new Binding("Text", dgvDatPhong.DataSource, "Loại phòng", true, DataSourceUpdateMode.Never));
            cbRoom.DataBindings.Add(new Binding("Text", dgvDatPhong.DataSource, "Phòng", true, DataSourceUpdateMode.Never));
        }
        void LoadRoomType()
        {
            List<RoomType> listRoomType = RoomTypeDAO.Instance.GetListRoomType();
            cbRoomtype.DataSource = listRoomType;
            cbRoomtype.DisplayMember = "NameType";
        }
        void LoadCustomer()
        {
            List<Customer> CustomerList = CustomerDAO.Instance.LoadCustomer();
            cbCustomer.DataSource = CustomerList;
            cbCustomer.DisplayMember = "NameCustomer";
        }
        void LoadRoomListByRoomTypeID(int id)
        {
            List<Room> listFood = RoomDAO.Instance.GetRoomByRoomTypeID(id);
            cbRoom.DataSource = listFood;
            cbRoom.DisplayMember = "NameRoom";
        }

        private void cbRoomtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = 0;

            ComboBox cb = sender as ComboBox;

            if (cb.SelectedItem == null)
                return;

            RoomType selected = cb.SelectedItem as RoomType;
            id = selected.ID;

            LoadRoomListByRoomTypeID(id);
        }

        private void btnAddCustomerByRoom_Click(object sender, EventArgs e)
        {
            int idCustomer = (cbCustomer.SelectedItem as Customer).ID;
            int idRoom = (cbRoom.SelectedItem as Room).ID;

            if (BillDAO.Instance.InsertBill(idCustomer, idRoom))
            {
                MessageBox.Show("Đặt phòng thành công!");
                LoadDgvDatPhong();
            }
            else
            {
                MessageBox.Show("Đặt phòng thất bại!!!");
            }
        }

        private void btnUpdateCustomerByRoom_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbCustomer.SelectedItem == null || cbRoom.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng và phòng!");
                    return;
                }

                int idCustomer = (cbCustomer.SelectedItem as Customer).ID;
                int idRoom = (cbRoom.SelectedItem as Room).ID;

                int idBill = BillDAO.Instance.GetUncheckBillIDByRoomID(idRoom);

                if (idBill == -1)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn chưa thanh toán cho phòng này!");
                    return;
                }

                if (BillDAO.Instance.UpdateBill(idBill, idCustomer, idRoom))
                {
                    MessageBox.Show("Cập nhật hóa đơn thành công!");
                    LoadDgvDatPhong(); 
                }
                else
                {
                    MessageBox.Show("Cập nhật hóa đơn thất bại!!!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message);
            }
        }


        private void btnDeleteCustomerByRoom_Click(object sender, EventArgs e)
        {
            try
            {
                int idRoom = (cbRoom.SelectedItem as Room).ID;
                int idBill = BillDAO.Instance.GetUncheckBillIDByRoomID(idRoom);

                if (idBill == -1)
                {
                    string deleteBillInfoQuery = string.Format("DELETE FROM BillInfo WHERE idBill IN (SELECT id FROM Bill WHERE idRoom = {0})", idRoom);
                    DataProvider.Instance.ExecuteNonQuery(deleteBillInfoQuery);

                    string deleteBillQuery = string.Format("DELETE FROM Bill WHERE idRoom = {0}", idRoom);
                    int result = DataProvider.Instance.ExecuteNonQuery(deleteBillQuery);

                    if (result > 0)
                    {
                        MessageBox.Show("Xóa phòng thành công!");
                        LoadDgvDatPhong();
                    }
                    else
                    {
                        MessageBox.Show("Xóa phòng thất bại!!!");
                    }
                }
                else
                {
                    MessageBox.Show("Không thể xóa phòng vì có hóa đơn chưa thanh toán liên quan!");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi xóa phòng:\n" + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi không xác định khi xóa phòng:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



    }
}
