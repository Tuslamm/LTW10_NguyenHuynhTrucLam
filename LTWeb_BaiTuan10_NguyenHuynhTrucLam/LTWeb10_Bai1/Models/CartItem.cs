using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb10_Bai1.Models
{
    public class CartItem
    {
        public int iMaSach { get; set; }
        public string sTenSach { get; set; }
        public string sAnhBia { get; set; }
        public double dDonGia { get; set; }
        public int iSoLuong { get; set; }

        public double ThanhTien
        {
            get { return iSoLuong * dDonGia; }
        }

        QL_BHEntities data = new QL_BHEntities();
        public CartItem() { }
        public CartItem(int MaSach)
        {
            SanPham sach = data.SanPham.SingleOrDefault(s => s.MaSP == MaSach);
            if (sach != null)
            {
                iMaSach = MaSach;
                sTenSach = sach.TenSP;
                sAnhBia = sach.HinhAnh;
                dDonGia = double.Parse(sach.DonGia.ToString());
                iSoLuong = 1;
            }
        }
    }
}
