using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static quanlihieuthuoc.Program;
using System.Diagnostics;
using System.IO;

namespace quanlihieuthuoc
{
    internal class Program
    {
        static SortedList<string, Thuoc> khoThuoc = new SortedList<string, Thuoc>();
        public struct Thuoc
        {
            public string MaThuoc;
            public string TenThuoc;
            public string DonViTinh;
            public DateTime HanSuDung;
            public int SoLuong;
                public Thuoc(string ma,string ten,string dvt,DateTime hsd,int sl)
                {
                    MaThuoc = ma;
                    TenThuoc = ten;
                    DonViTinh = dvt;
                    HanSuDung = hsd;
                    SoLuong = sl;
                }
            public void InThongTin()
            {
                Console.WriteLine("Mã: {0}, Tên: {1}, ĐVT: {2}, HSD: {3}, SL tồn: {4}",MaThuoc,TenThuoc,DonViTinh,HanSuDung.ToString("dd/MM/yyyy"),SoLuong);
            }
        }
        
        
        static void KTHieuSuat()
        {
            Console.WriteLine("\n KIỂM TRA HIỆU SUẤT HỆ THỐNG ");            
            khoThuoc.Clear();
            int soLuongThuoc = 10000;
            Console.WriteLine("Dang tao ngau nhien " + soLuongThuoc + " thuoc...");
            Random random = new Random();          
            Stopwatch sw = new Stopwatch();
            sw.Start();
            for (int i = 0; i < soLuongThuoc; i++)
            {
                string ma = "T" + i.ToString("D5"); 
                string ten = "Thuoc_" + i;
                string donVi = "Vien";
                DateTime hanDung = DateTime.Now.AddDays(random.Next(30, 365 * 3)); 
                int soLuong = random.Next(1, 500);
                khoThuoc.Add(ma, new Thuoc(ma, ten, donVi, hanDung, soLuong));
            }
            sw.Stop();
            Console.WriteLine("Thoi gian them " + soLuongThuoc + " thuoc: " + sw.ElapsedMilliseconds + " ms");            
            sw.Restart();
            for (int i = 0; i < 1000; i++)
            {
                string ma = "T" + random.Next(0, soLuongThuoc).ToString("D5");
                bool tonTai = khoThuoc.ContainsKey(ma);
            }
            sw.Stop();
            Console.WriteLine("Thoi gian tim kiem 1000 thuoc: " + sw.ElapsedMilliseconds + " ms");            
            sw.Restart();
            for (int i = 0; i < 1000; i++)
            {
                string ma = "T" + random.Next(0, soLuongThuoc).ToString("D5");
                khoThuoc.Remove(ma);
            }
            sw.Stop();
            Console.WriteLine("Thoi gian xoa 1000 thuoc: " + sw.ElapsedMilliseconds + " ms");
            Console.WriteLine("So thuoc con lai trong kho: " + khoThuoc.Count);
            Console.WriteLine("Kiem tra hieu suat hoan tat\n");
        }
        static void XuatFile()
        {
            string duongDan = "kho_thuoc.txt";
            try
            {
                if (!File.Exists(duongDan))
                {
                    Console.WriteLine(" File dữ liệu chưa tồn tại Hãy lưu file trước.");
                    return;
                }
                StreamReader reader = new StreamReader(duongDan, Encoding.UTF8);
                Console.WriteLine("\n DANH SÁCH THUỐC TỪ FILE ");
                string dong;
                bool boDongTieuDe = true;
                while ((dong = reader.ReadLine()) != null)
                {
                    if (boDongTieuDe)
                    {                      
                        boDongTieuDe = false;
                        continue;
                    }                  
                    string[] phan = dong.Split(';');
                    if (phan.Length == 5)
                    {
                        Console.WriteLine("Mã: " + phan[0] +
                                          ", Tên: " + phan[1] +
                                          ", ĐVT: " + phan[2] +
                                          ", HSD: " + phan[3] +
                                          ", SL: " + phan[4]);
                    }
                }
                reader.Close();
                Console.WriteLine("\n Xuất dữ liệu từ file thành công");
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Lỗi khi đọc file: " + ex.Message);
            }
        }
        static void LuuFile()
        {
            string duongDan = "kho_thuoc.txt"; 

            try
            {                
                StreamWriter writer = new StreamWriter(duongDan, false, Encoding.UTF8);                
                writer.WriteLine("MaThuoc;TenThuoc;DonViTinh;HanSuDung;SoLuong");               
                foreach (var item in khoThuoc.Values)
                {
                    string dong = item.MaThuoc + ";" + item.TenThuoc + ";" + item.DonViTinh + ";" +
                                  item.HanSuDung.ToString("dd/MM/yyyy") + ";" + item.SoLuong;
                    writer.WriteLine(dong);
                }
                writer.Close();
                Console.WriteLine(" Đã lưu dữ liệu vào file " + duongDan);
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Lỗi khi lưu file: " + ex.Message);
            }
        }

        static void LietKeThuocSapHetHan()
        {
            Console.Write(" Nhập ngày cần kiểm tra (dd/MM/yyyy): ");
            DateTime ngayKiemTra = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);

            Console.WriteLine("\n Danh sách thuốc có hạn sử dụng trước {0} ",ngayKiemTra.ToString("dd/MM/yyyy"));

            bool found = false;
            foreach (var item in khoThuoc.Values)
            {
                if (item.HanSuDung <= ngayKiemTra)
                {
                    item.InThongTin();
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine(" Không có thuốc nào sắp hết hạn trước ngày này.");
        }
        static void CapNhatThuoc()
        {
            Console.Write(" Nhập mã thuốc cần cập nhật: ");
            string ma = Console.ReadLine();            
            if (!khoThuoc.ContainsKey(ma))
            {
                Console.WriteLine(" Không tìm thấy thuốc có mã: {0}",ma);
                return;
            }            
            Thuoc thuoc = khoThuoc[ma];

            Console.WriteLine("\n THÔNG TIN HIỆN TẠI ");
            thuoc.InThongTin();

            Console.WriteLine("\n  CẬP NHẬT THÔNG TIN ");
            Console.WriteLine("1. Cập nhật tên thuốc");
            Console.WriteLine("2. Cập nhật đơn vị tính");
            Console.WriteLine("3. Cập nhật hạn sử dụng");
            Console.WriteLine("4. Cập nhật số lượng tồn");
            Console.WriteLine("5. Cập nhật tất cả thông tin");
            Console.Write(" Nhập lựa chọn: ");
            int chon = int.Parse(Console.ReadLine());

            switch (chon)
            {
                case 1:
                    Console.Write("Nhập tên mới: ");
                    thuoc.TenThuoc = Console.ReadLine();
                    break;
                case 2:
                    Console.Write("Nhập đơn vị tính mới: ");
                    thuoc.DonViTinh = Console.ReadLine();
                    break;
                case 3:
                    Console.Write("Nhập hạn sử dụng mới (dd/MM/yyyy): ");
                    thuoc.HanSuDung = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);
                    break;
                case 4:
                    Console.Write("Nhập số lượng mới: ");
                    thuoc.SoLuong = int.Parse(Console.ReadLine());
                    break;
                case 5:
                    Console.Write("Nhập tên mới: ");
                    thuoc.TenThuoc = Console.ReadLine();
                    Console.Write("Nhập đơn vị tính mới: ");
                    thuoc.DonViTinh = Console.ReadLine();
                    Console.Write("Nhập hạn sử dụng mới (dd/MM/yyyy): ");
                    thuoc.HanSuDung = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);
                    Console.Write("Nhập số lượng mới: ");
                    thuoc.SoLuong = int.Parse(Console.ReadLine());
                    break;
                default:
                    Console.WriteLine(" Lựa chọn không hợp lệ");
                    return;
            }            
            khoThuoc[ma] = thuoc; 
            Console.WriteLine(" Cập nhật thành công");
            Console.WriteLine(" Thông tin sau khi cập nhật:");
            thuoc.InThongTin();
        }
        static void XoaTheoMa()
        {
            Console.Write(" Nhập mã thuốc cần xóa: ");
            string ma = Console.ReadLine();

            if (khoThuoc.ContainsKey(ma))
            {
                khoThuoc.Remove(ma);
                Console.WriteLine(" Đã xóa thành công thuốc có mã: {ma}");
            }
            else
            {
                Console.WriteLine(" Không tìm thấy thuốc có mã: {ma}");
            }
        }
        static void XoaTheoHanSuDung()
        {
            Console.Write(" Nhập ngày (dd/MM/yyyy): ");
            DateTime ngay = DateTime.ParseExact(Console.ReadLine().Trim(), "dd/MM/yyyy", null);

            var danhSachCanXoa = khoThuoc
                .Where(t => t.Value.HanSuDung <= ngay)
                .Select(t => t.Key)
                .ToList();

            if (danhSachCanXoa.Count > 0)
            {
                foreach (var key in danhSachCanXoa)
                    khoThuoc.Remove(key);

                Console.WriteLine(" Đã xóa {0} thuốc có hạn sử dụng trước {1}", danhSachCanXoa.Count,ngay.ToString("dd/MM/yyyy"));
            }
            else
            {
                Console.WriteLine(" Không có thuốc nào hết hạn trước ngày này.");
            }
        }

        static void XoaTheoTen()
        {
            Console.Write(" Nhập tên thuốc cần xóa: ");
            string ten = Console.ReadLine();

            var danhSachCanXoa = khoThuoc
                .Where(t => t.Value.TenThuoc.Equals(ten, StringComparison.OrdinalIgnoreCase))
                .Select(t => t.Key)
                .ToList();

            if (danhSachCanXoa.Count > 0)
            {
                foreach (var key in danhSachCanXoa)
                    khoThuoc.Remove(key);

                Console.WriteLine(" Đã xóa {danhSachCanXoa.Count} thuốc có tên: {ten}");
            }
            else
            {
                Console.WriteLine(" Không tìm thấy thuốc tên: {ten}");
            }
        }

        static void XoaThuoc()
        {
            Console.WriteLine("\n  CHỌN KIỂU XÓA THUỐC ");
            Console.WriteLine("1. Xóa theo mã thuốc");
            Console.WriteLine("2. Xóa theo tên thuốc");
            Console.WriteLine("3. Xóa các thuốc có hạn sử dụng trước ngày nhất định");
            Console.Write(" Nhập lựa chọn: ");

            int chon = int.Parse(Console.ReadLine());
            switch (chon)
            {
                case 1:
                    XoaTheoMa();
                    break;
                case 2:
                    XoaTheoTen();
                    break;
                case 3:
                    XoaTheoHanSuDung();
                    break;
                default:
                    Console.WriteLine(" Lựa chọn không hợp lệ");
                    break;
            }
        }
        static void HienThiDanhSachThuoc()
        {
            Console.WriteLine("\n DANH SÁCH THUỐC TRONG KHO ");
            if (khoThuoc.Count == 0)
            {
                Console.WriteLine("Kho hiện đang trống, chưa có thuốc nào.");
                return;
            }
            Console.WriteLine("{0,-10} {1,-20} {2,-10} {3,-15} {4,-10}",
                "Mã thuốc", "Tên thuốc", "ĐVT", "Hạn sử dụng", "Số lượng");
            Console.WriteLine(new string('-', 70));
            foreach (var item in khoThuoc.Values)
            {
                Console.WriteLine("{0,-10} {1,-20} {2,-10} {3,-15:dd/MM/yyyy} {4,-10}",
                    item.MaThuoc, item.TenThuoc, item.DonViTinh, item.HanSuDung, item.SoLuong);
            }            
        }
        static void TimKiem()
        {
            Console.WriteLine(" CHỌN KIỂU TÌM KIẾM:");
            Console.WriteLine("1. Tìm theo mã thuốc");
            Console.WriteLine("2. Tìm theo tên thuốc");
            Console.WriteLine("3. Tìm theo hạn sử dụng (trước ngày)");
            Console.Write("Nhập lựa chọn: ");
            int chon = int.Parse(Console.ReadLine());

            bool found = false;

            switch (chon)
            {
                case 1:
                    Console.Write("Nhập mã thuốc: ");
                    string ma = Console.ReadLine();

                    if (khoThuoc.ContainsKey(ma))
                    {
                        Console.WriteLine(" Tìm thấy thuốc:");
                        khoThuoc[ma].InThongTin();
                    }
                    else
                    {
                        Console.WriteLine(" Không tìm thấy thuốc có mã: " + ma);
                    }
                    break;

                case 2:
                    Console.Write("Nhập tên thuốc: ");
                    string ten = Console.ReadLine().ToLower();

                    foreach (var item in khoThuoc.Values)
                    {
                        if (item.TenThuoc.ToLower().Contains(ten))
                        {
                            item.InThongTin();
                            found = true;
                        }
                    }

                    if (!found)
                        Console.WriteLine(" Không có thuốc nào trùng với tên bạn nhập.");
                    break;

                case 3:
                    Console.Write("Nhập ngày (dd/MM/yyyy): ");
                    DateTime han = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);

                    foreach (var item in khoThuoc.Values)
                    {
                        if (item.HanSuDung < han)
                        {
                            item.InThongTin();
                            found = true;
                        }
                    }

                    if (!found)
                        Console.WriteLine(" Không có thuốc nào hết hạn trước ngày này.");
                    break;

                default:
                    Console.WriteLine(" Lựa chọn không hợp lệ!");
                    break;
            }
        }
        static void ThemThuoc( )                    
        {
            Thuoc t = new Thuoc();

            Console.Write("Nhập mã thuốc: ");
            t.MaThuoc = Console.ReadLine();
            if (khoThuoc.ContainsKey(t.MaThuoc))
            {
                Console.WriteLine(" Mã thuốc đã tồn tại");
                return;
            }
            Console.Write("Nhập tên thuốc: ");
            t.TenThuoc = Console.ReadLine();
            Console.Write("Nhập đơn vị tính: ");
            t.DonViTinh = Console.ReadLine();
            Console.Write("Nhập hạn sử dụng (dd/MM/yyyy): ");
            t.HanSuDung = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);
            Console.Write("Nhập số lượng tồn: ");
            t.SoLuong = int.Parse(Console.ReadLine());
            khoThuoc.Add(t.MaThuoc, t);
            Console.WriteLine(" Đã thêm thuốc thành công");
        }

        
        static void Main(string[] args)
        {            
            khoThuoc.Add("T001", new Thuoc("T001", "Paracetamol", "Hộp", new DateTime(2025, 5, 20), 120));
            khoThuoc.Add("T002", new Thuoc("T002", "Amoxicillin", "Vỉ", new DateTime(2025, 8, 15), 200));
            Console.OutputEncoding = Encoding.UTF8;
            int chonso;
            do
            {
                Console.WriteLine("\t Quản lý kho dược phẩm ");
                Console.WriteLine("1.Thêm thuốc");
                Console.WriteLine("2.Tìm thuốc ");
                Console.WriteLine("3.Xóa thuốc ");
                Console.WriteLine("4.Cập nhật thuốc ");
                Console.WriteLine("5.Liệt kê thuốc sắp hết hạn ");                
                Console.WriteLine("6.Kiểm tra tốc độ sử lý");
                Console.WriteLine("7.Xuất File");
                Console.WriteLine("8.Lưu File");
                Console.WriteLine("9.Hiển thị danh sách thuốc ");
                Console.WriteLine("0.Thoát");
                Console.WriteLine("\t Chọn số");
                chonso = int.Parse(Console.ReadLine());
                switch(chonso)
                {
                    case 1:
                        ThemThuoc();
                        break;
                    case 2:
                        TimKiem();
                        break;
                    case 3:
                        XoaThuoc();
                        break;
                    case 4:
                        CapNhatThuoc();
                        break;
                    case 5:
                        LietKeThuocSapHetHan();
                        break;                    
                    case 6:
                        KTHieuSuat();
                        break;
                    case 7:
                        XuatFile();
                        break;
                    case 8:
                        LuuFile();
                        break;
                    case 9:
                        HienThiDanhSachThuoc();
                        break;
                    case 0:
                        break;

                       
                }
            } while (chonso != 0);

            Console.ReadKey();
        }
    }
}
