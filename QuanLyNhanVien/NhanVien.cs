
using System;

namespace QuanLyNhanVien
{
    public class NhanVien
    {
        public string MaNV { get; set; }
        public string TenNV { get; set; }
        public decimal LuongCanBan { get; set; }

        public NhanVien(string maNV, string tenNV, decimal luongCanBan)
        {
            MaNV = maNV;
            TenNV = tenNV;
            LuongCanBan = luongCanBan;
        }
    }
}
