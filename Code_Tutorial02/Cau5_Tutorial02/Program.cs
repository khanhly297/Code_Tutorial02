using System;
using System.Diagnostics;
using System.Runtime.InteropServices; 

namespace DotNetInternalsDemo
{
    // --- Câu 1 & 2: Khai báo cấu trúc dữ liệu ---
    public struct PointStruct { public int X; public int Y; }

 
    public class PointClass { public int X; public int Y; }

    class Program
    {
        // API của Windows để nạp font (Dành cho Câu 5)
        
        [DllImport("gdi32.dll")]
        private static extern int AddFontResourceEx(string lpszFilename, uint fl, IntPtr pdv);

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== CÂU 1: VALUE VS REFERENCE TYPES ===");
            DemoValueVsReference();

            Console.WriteLine("\n=== CÂU 2: MEMORY LAYOUT & PERFORMANCE ===");
            CompareMemoryAndSpeed();

            Console.WriteLine("\n=== CÂU 5: MEMBERSHIP CARD (SIMULATION) ===");
            
            PrintMembershipCard("Khánh Ly", "MEM-2026-KL", "Gold Member");

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }

        // --- Giải quyết Câu 1 ---
        static void DemoValueVsReference()
        {
           
            PointStruct s1 = new PointStruct { X = 10, Y = 10 };
            PointStruct s2 = s1; 
            s2.X = 99;
            Console.WriteLine($"Struct: s1.X={s1.X}, s2.X={s2.X} (s1 giữ nguyên vì s2 là bản sao)");

           
            PointClass c1 = new PointClass { X = 10, Y = 10 };
            PointClass c2 = c1; 
            c2.X = 99;
            Console.WriteLine($"Class:  c1.X={c1.X}, c2.X={c2.X} (c1 bị đổi vì c1 và c2 cùng trỏ 1 nơi)");
        }

        // --- Giải quyết Câu 2 ---
        static void CompareMemoryAndSpeed()
        {
            int count = 1_000_000; 

            
            GC.Collect();
            GC.WaitForPendingFinalizers();
            long memBeforeStruct = GC.GetTotalMemory(true);

            PointStruct[] structArray = new PointStruct[count];

         
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < count; i++)
            {
                structArray[i].X = i;
            }
            sw.Stop();
            long memAfterStruct = GC.GetTotalMemory(true);
            long sizeStruct = memAfterStruct - memBeforeStruct;

            Console.WriteLine($"[Struct Array]");
            Console.WriteLine($" - Memory: ~{sizeStruct / 1024 / 1024} MB ({sizeStruct:N0} bytes)");
            Console.WriteLine($" - Time:   {sw.ElapsedMilliseconds} ms");

            GC.Collect();
            GC.WaitForPendingFinalizers();
            long memBeforeClass = GC.GetTotalMemory(true);

            PointClass[] classArray = new PointClass[count]; 
            for (int i = 0; i < count; i++)
            {
                classArray[i] = new PointClass();
            }

            long memAfterClassInit = GC.GetTotalMemory(true);

           
            sw.Restart();
            for (int i = 0; i < count; i++)
            {
                classArray[i].X = i;
            }
            sw.Stop();

            long sizeClass = memAfterClassInit - memBeforeClass;

            Console.WriteLine($"[Class Array]");
            Console.WriteLine($" - Memory: ~{sizeClass / 1024 / 1024} MB ({sizeClass:N0} bytes)");
            Console.WriteLine($" - Time:   {sw.ElapsedMilliseconds} ms");

            Console.WriteLine($"> Nhận xét: Class tốn nhiều RAM hơn (do Object Header) và chậm hơn (do phân mảnh bộ nhớ).");
        }

        // --- Giải quyết Câu 5 ---
        static void PrintMembershipCard(string name, string id, string level)
        {
            string fontFileName = "custom_font.ttf"; 
            if (System.IO.File.Exists(fontFileName))
            {
              
                int result = AddFontResourceEx(fontFileName, 0x10, IntPtr.Zero);
                if (result > 0)
                    Console.WriteLine($"> [System] Đã nạp thành công font: {fontFileName}");
                else
                    Console.WriteLine($"> [System] Lỗi khi nạp font.");
            }
            else
            {
                Console.WriteLine($"> [System] Không tìm thấy file '{fontFileName}', sử dụng font mặc định Console.");
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow; 
            Console.WriteLine("╔═════════════════════════════════════╗");

            Console.ForegroundColor = ConsoleColor.Cyan;  
            Console.WriteLine("║           TYPECRM MEMBERSHIP        ║");

            Console.ForegroundColor = ConsoleColor.White; 
            Console.WriteLine("╠═════════════════════════════════════╣");
            Console.WriteLine($"║ Name:  {name,-29}║");
            Console.WriteLine($"║ ID:    {id,-29}║");
            Console.WriteLine($"║ Level: {level,-29}║");

            Console.ForegroundColor = ConsoleColor.Yellow; 
            Console.WriteLine("╚═════════════════════════════════════╝");
            Console.ResetColor();
        }
    }
}