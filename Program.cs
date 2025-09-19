using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{
    using System;

    class Program
    {
        // Nhập ma trận
        static int[,] NhapMaTran(out int dong, out int cot)
        {
            Console.Write("Nhập số dòng: ");
            dong = int.Parse(Console.ReadLine());
            Console.Write("Nhập số cột: ");
            cot = int.Parse(Console.ReadLine());

            int[,] mt = new int[dong, cot];
            for (int i = 0; i < dong; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    Console.Write($"Nhập phần tử [{i},{j}]: ");
                    mt[i, j] = int.Parse(Console.ReadLine());
                }
            }
            return mt;
        }

        // In song song 2 ma trận
        static void InHaiMaTran(int[,] A, int dongA, int cotA,
                                int[,] B, int dongB, int cotB,
                                string tenA = "Ma trận A", string tenB = "Ma trận B")
        {
            int dongMax = Math.Max(dongA, dongB);
            Console.WriteLine(tenA.PadRight(cotA * 5 + 5) + tenB);

            for (int i = 0; i < dongMax; i++)
            {
                if (i < dongA)
                {
                    for (int j = 0; j < cotA; j++)
                        Console.Write(A[i, j].ToString().PadLeft(5));
                }
                else Console.Write(new string(' ', cotA * 5));

                Console.Write("   ");

                if (i < dongB)
                {
                    for (int j = 0; j < cotB; j++)
                        Console.Write(B[i, j].ToString().PadLeft(5));
                }
                Console.WriteLine();
            }
        }

        // Cộng
        static int[,] Cong(int[,] A, int[,] B, int dong, int cot)
        {
            int[,] kq = new int[dong, cot];
            for (int i = 0; i < dong; i++)
                for (int j = 0; j < cot; j++)
                    kq[i, j] = A[i, j] + B[i, j];
            return kq;
        }

        // Nhân
        static int[,] Nhan(int[,] A, int[,] B, int dongA, int cotA, int cotB)
        {
            int[,] kq = new int[dongA, cotB];
            for (int i = 0; i < dongA; i++)
                for (int j = 0; j < cotB; j++)
                {
                    kq[i, j] = 0;
                    for (int k = 0; k < cotA; k++)
                        kq[i, j] += A[i, k] * B[k, j];
                }
            return kq;
        }

        // Chuyển vị
        static int[,] ChuyenVi(int[,] A, int dong, int cot)
        {
            int[,] kq = new int[cot, dong];
            for (int i = 0; i < dong; i++)
                for (int j = 0; j < cot; j++)
                    kq[j, i] = A[i, j];
            return kq;
        }

        // Min, Max
        static (int min, int max) TimMinMax(int[,] A, int dong, int cot)
        {
            int min = A[0, 0], max = A[0, 0];
            for (int i = 0; i < dong; i++)
                for (int j = 0; j < cot; j++)
                {
                    if (A[i, j] < min) min = A[i, j];
                    if (A[i, j] > max) max = A[i, j];
                }
            return (min, max);
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int[,] A = null, B = null;
            int dongA = 0, cotA = 0, dongB = 0, cotB = 0;

            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Nhập ma trận A");
                Console.WriteLine("2. Nhập ma trận B");
                Console.WriteLine("3. Hiển thị A và B");
                Console.WriteLine("4. Cộng A + B");
                Console.WriteLine("5. Nhân A × B");
                Console.WriteLine("6. Chuyển vị A và B");
                Console.WriteLine("7. Tìm min, max của A và B");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                int chon = int.Parse(Console.ReadLine());

                if (chon == 0) break;

                switch (chon)
                {
                    case 1:
                        A = NhapMaTran(out dongA, out cotA);
                        break;
                    case 2:
                        B = NhapMaTran(out dongB, out cotB);
                        break;
                    case 3:
                        if (A != null && B != null)
                            InHaiMaTran(A, dongA, cotA, B, dongB, cotB);
                        else Console.WriteLine("Chưa có đủ ma trận.");
                        break;
                    case 4:
                        if (A != null && B != null && dongA == dongB && cotA == cotB)
                        {
                            Console.WriteLine("A + B:");
                            int[,] tong = Cong(A, B, dongA, cotA);
                            InHaiMaTran(A, dongA, cotA, B, dongB, cotB, "A", "B");
                            Console.WriteLine("\nKết quả:");
                            InHaiMaTran(tong, dongA, cotA, tong, dongA, cotA, "A+B", "A+B");
                        }
                        else Console.WriteLine("Không thể cộng.");
                        break;
                    case 5:
                        if (A != null && B != null && cotA == dongB)
                        {
                            Console.WriteLine("A × B:");
                            int[,] nhan = Nhan(A, B, dongA, cotA, cotB);
                            InHaiMaTran(nhan, dongA, cotB, nhan, dongA, cotB, "A×B", "A×B");
                        }
                        else Console.WriteLine("Không thể nhân.");
                        break;
                    case 6:
                        if (A != null && B != null)
                        {
                            Console.WriteLine("Chuyển vị A và B:");
                            int[,] At = ChuyenVi(A, dongA, cotA);
                            int[,] Bt = ChuyenVi(B, dongB, cotB);
                            InHaiMaTran(At, cotA, dongA, Bt, cotB, dongB, "Aᵀ", "Bᵀ");
                        }
                        break;
                    case 7:
                        if (A != null && B != null)
                        {
                            var (minA, maxA) = TimMinMax(A, dongA, cotA);
                            var (minB, maxB) = TimMinMax(B, dongB, cotB);
                            Console.WriteLine($"A: min = {minA}, max = {maxA}");
                            Console.WriteLine($"B: min = {minB}, max = {maxB}");
                        }
                        break;
                }
            }
        }
    }
}
