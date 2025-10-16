using QuanLyKhachSan.DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyKhachSan.DAO
{
    public class BillDAO
    {
        private static BillDAO instance;

        public static BillDAO Instance
        {
            get { if (instance == null) instance = new BillDAO(); return BillDAO.instance; }
            private set { BillDAO.instance = value; }
        }

        private BillDAO() { }

        public void CheckOut(int idBill)
        {
            string query = "UPDATE Bill SET DateCheckOut = GETDATE(), Status = 1 WHERE id = " + idBill;
            DataProvider.Instance.ExecuteNonQuery(query);
        }

        public int GetUncheckBillIDByRoomID(int idRoom)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT * FROM dbo.Bill WHERE idRoom = " + idRoom + " AND Status = 0");

            if (data.Rows.Count > 0)
            {
                Bill bill = new Bill(data.Rows[0]);
                return bill.ID;
            }

            return -1;
        }

        public bool InsertBill(int idCustomer, int idRoom)
        {
            string query = string.Format("USP_InsertBill @idCustomer = {0}, @idRoom = {1}", idCustomer, idRoom);
            int result = DataProvider.Instance.ExecuteNonQuery(query);
            return result > 0;
        }

        public bool UpdateBill(int idBill, int idCustomer, int idRoom)
        {
            string query = string.Format("UPDATE Bill SET idCustomer = {0}, idRoom = {1} WHERE id = {2}", idCustomer, idRoom, idBill);
            int result = DataProvider.Instance.ExecuteNonQuery(query);
            return result > 0;
        }

        public bool DeleteBill(int idBill)
        {
            try
            {
                string deleteBillInfoQuery = string.Format("DELETE FROM BillInfo WHERE idBill = {0}", idBill);
                DataProvider.Instance.ExecuteNonQuery(deleteBillInfoQuery);

                string deleteBillQuery = string.Format("DELETE FROM Bill WHERE id = {0}", idBill);
                int result = DataProvider.Instance.ExecuteNonQuery(deleteBillQuery);

                return result > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Lỗi SQL khi xóa Bill: " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi không xác định khi xóa Bill: " + ex.Message);
                return false;
            }
        }

    }
}
