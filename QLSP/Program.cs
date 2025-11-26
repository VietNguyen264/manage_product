using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ProductManagement
{
    // phần định nghĩa struct cho sản phẩm
    struct Product
    {
        public string Id;      // Mã sản phẩm
        public string Name;    // Tên sản phẩm
        public double Price;   // Giá sản phẩm
        public int Quantity;   // Số lượng tồn kho
    }

    class Program
    {
        // danh sách sản phẩm sử dụng List để dễ mở rộng
        static List<Product> products = new List<Product>();
        // Đường dẫn file lưu trữ
        static string filePath = "data.txt";

        static void Main(string[] args)
        {
            
        Console.InputEncoding = Encoding.UTF8;    
        Console.OutputEncoding = Encoding.UTF8; 
            // đọc dữ liệu từ file khi khởi động
            LoadFromFile();

            while (true)
            {
                Console.WriteLine("\n=== QUẢN LÝ SẢN PHẨM ===");
                Console.WriteLine("1. Thêm sản phẩm");
                Console.WriteLine("2. Xem danh sách sản phẩm");
                Console.WriteLine("3. Sắp xếp theo tên");
                Console.WriteLine("4. Sắp xếp theo giá");
                Console.WriteLine("5. Tìm kiếm sản phẩm");
                Console.WriteLine("6. Xóa sản phẩm");
                Console.WriteLine("7. Thoát chương trình (lưu danh sách sản phẩm vào data.txt)");

                Console.Write("Chọn chức năng (1-7): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddProduct();
                        break;
                    case "2":
                        DisplayProducts();
                        break;
                    case "3":
                        SortByName();
                        break;
                    case "4":
                        SortByPrice();
                        break;
                    case "5":
                        SearchProduct();
                        break;
                    case "6":
                        DeleteProduct();
                        break;
                    case "7":
                        SaveToFile();
                        Console.WriteLine("Đã lưu dữ liệu và thoát chương trình!");
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ, vui lòng thử lại!");
                        break;
                }
            }
        }

        // Thêm sản phẩm
        static void AddProduct()
        {
            Product product = new Product();

            try
            {
                Console.Write("Nhập mã sản phẩm: ");
                product.Id = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(product.Id))
                    throw new Exception("Mã sản phẩm không được để trống!");

                // kiểm tra mã sản phẩm đã tồn tại
                foreach (var p in products)
                {
                    if (p.Id == product.Id)
                        throw new Exception("Mã sản phẩm đã tồn tại!");
                }

                Console.Write("Nhập tên sản phẩm: ");
                product.Name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(product.Name))
                    throw new Exception("Tên sản phẩm không được để trống!");

                Console.Write("Nhập giá sản phẩm: ");
                product.Price = double.Parse(Console.ReadLine());
                if (product.Price < 0)
                    throw new Exception("Giá không được âm!");

                Console.Write("Nhập số lượng tồn kho: ");
                product.Quantity = int.Parse(Console.ReadLine());
                if (product.Quantity < 0)
                    throw new Exception("Số lượng không được âm!");

                products.Add(product);
                Console.WriteLine("Thêm sản phẩm thành công!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Dữ liệu nhập không đúng định dạng (giá và số lượng phải là số)!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
            }
        }

        // hiển thị danh sách sản phẩm
        static void DisplayProducts()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Danh sách sản phẩm trống!");
                return;
            }

            Console.WriteLine("\n=== DANH SÁCH SẢN PHẨM ===");
            Console.WriteLine("Mã\tTên\tGiá\tSố lượng");
            foreach (var product in products)
            {
                Console.WriteLine($"{product.Id}\t{product.Name}\t{product.Price}\t{product.Quantity}");
            }
        }

        // sắp xếp theo tên (sử dụng Bubble Sort để đơn giản hơn)
        static void SortByName()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Danh sách sản phẩm trống!");
                return;
            }

            for (int i = 0; i < products.Count - 1; i++)
            {
                for (int j = 0; j < products.Count - i - 1; j++)
                {
                    if (string.Compare(products[j].Name, products[j + 1].Name) > 0)
                    {
                        // hoán đổi
                        Product temp = products[j];
                        products[j] = products[j + 1];
                        products[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("Sắp xếp theo tên thành công!");
            DisplayProducts();
        }

        // sắp xếp theo giá (Bubble Sort)
        static void SortByPrice()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Danh sách sản phẩm trống!");
                return;
            }

            for (int i = 0; i < products.Count - 1; i++)
            {
                for (int j = 0; j < products.Count - i - 1; j++)
                {
                    if (products[j].Price > products[j + 1].Price)
                    {
                        // Hoán đổi
                        Product temp = products[j];
                        products[j] = products[j + 1];
                        products[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("Sắp xếp theo giá thành công!");
            DisplayProducts();
        }

        // tìm kiếm sản phẩm theo mã hoặc tên
        static void SearchProduct()
        {
            Console.Write("Nhập mã hoặc tên sản phẩm cần tìm: ");
            string keyword = Console.ReadLine().ToLower();

            bool found = false;
            Console.WriteLine("\n=== KẾT QUẢ TÌM KIẾM ===");
            Console.WriteLine("Mã\tTên\tGiá\tSố lượng");
            foreach (var product in products)
            {
                if (product.Id.ToLower().Contains(keyword) || product.Name.ToLower().Contains(keyword))
                {
                    Console.WriteLine($"{product.Id}\t{product.Name}\t{product.Price}\t{product.Quantity}");
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("Không tìm thấy sản phẩm nào!");
        }

        // xóa sản phẩm
        static void DeleteProduct()
        {
            Console.Write("Nhập mã sản phẩm cần xóa: ");
            string id = Console.ReadLine();

            int index = -1;
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                products.RemoveAt(index);
                Console.WriteLine("Xóa sản phẩm thành công!");
            }
            else
            {
                Console.WriteLine("Không tìm thấy sản phẩm với mã này!");
            }
        }

        //đọc dữ liệu từ file
        static void LoadFromFile()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string[] lines = File.ReadAllLines(filePath);
                    foreach (string line in lines)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length == 4)
                        {
                            Product product = new Product
                            {
                                Id = parts[0],
                                Name = parts[1],
                                Price = double.Parse(parts[2]),
                                Quantity = int.Parse(parts[3])
                            };
                            products.Add(product);
                        }
                    }
                    Console.WriteLine("Đã tải dữ liệu từ file!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi đọc file: {ex.Message}");
            }
        }

        // lưu dữ liệu vào file
        static void SaveToFile()
        {
            try
            {
                List<string> lines = new List<string>();
                foreach (var product in products)
                {
                    lines.Add($"{product.Id}|{product.Name}|{product.Price}|{product.Quantity}");
                }
                File.WriteAllLines(filePath, lines);
                Console.WriteLine("Đã lưu dữ liệu vào file!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lưu file: {ex.Message}");
            }
        }
    }
}