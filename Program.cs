// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// C# 12.0, .NET 8 變數與資料型別範例
using System;

class Program
{
    static void Main()
    {
        // 1. 整數型別 int
        int a = 10;
        Console.WriteLine($"int a = {a}");

        // 2. 浮點數型別 float
        float b = 3.14f;
        Console.WriteLine($"float b = {b}");

        // 3. 雙精度浮點數 double
        double c = 2.71828;
        Console.WriteLine($"double c = {c}");

        // 4. 字元型別 char
        char d = 'A';
        Console.WriteLine($"char d = {d}");

        // 5. 字串型別 string
        string e = "Hello";
        Console.WriteLine($"string e = {e}");

        // 6. 布林型別 bool
        bool f = true;
        Console.WriteLine($"bool f = {f}");

        // 7. 長整數 long
        long g = 1234567890123L;
        Console.WriteLine($"long g = {g}");

        // 8. 短整數 short
        short h = 32767;
        Console.WriteLine($"short h = {h}");

        // 9. 無號整數 uint
        uint i = 4000000000;
        Console.WriteLine($"uint i = {i}");

        // 10. 無號長整數 ulong
        ulong j = 1234567890123456789UL;
        Console.WriteLine($"ulong j = {j}");

        // 11. 無號短整數 ushort
        ushort k = 65535;
        Console.WriteLine($"ushort k = {k}");

        // 12. 位元組 byte
        byte l = 255;
        Console.WriteLine($"byte l = {l}");

        // 13. 有號位元組 sbyte
        sbyte m = -128;
        Console.WriteLine($"sbyte m = {m}");

        // 14. 十六進位表示法
        int n = 0xFF;
        Console.WriteLine($"int n (hex) = {n}");

        // 15. 二進位表示法
        int o = 0b1010;
        Console.WriteLine($"int o (bin) = {o}");

        // 16. 科學記號
        double p = 1.23e4;
        Console.WriteLine($"double p (sci) = {p}");

        // 17. 常數 const
        const int q = 100;
        Console.WriteLine($"const int q = {q}");

        // 18. 變數型別自動推斷 var
        var r = "自動推斷型別";
        Console.WriteLine($"var r = {r}");

        // 19. Nullable 型別
        int? s = null;
        Console.WriteLine($"int? s = {s}");

        // 20. 物件型別 object
        object t = 123;
        Console.WriteLine($"object t = {t}");

        // 21. 陣列 int[]
        int[] u = { 1, 2, 3 };
        Console.WriteLine($"int[] u = {{{string.Join(",", u)}}}");

        // 22. 字串陣列 string[]
        string[] v = { "A", "B", "C" };
        Console.WriteLine($"string[] v = {{{string.Join(",", v)}}}");

        // 23. 列舉 enum
        DayOfWeek w = DayOfWeek.Monday;
        Console.WriteLine($"enum w = {w}");

        // 24. 結構 struct
        Point pt = new Point(3, 4);
        Console.WriteLine($"struct pt = ({pt.X},{pt.Y})");

        // 25. 類別 class
        Person person = new Person("Tom", 20);
        Console.WriteLine($"class person = {person.Name}, {person.Age}");

        // 26. 字串插值
        string x = $"Hello, {person.Name}";
        Console.WriteLine($"string interpolation x = {x}");

        // 27. 字串連接
        string y = "Hello" + " World";
        Console.WriteLine($"string concat y = {y}");

        // 28. 轉型 (int to double)
        double z = (double)a;
        Console.WriteLine($"cast int to double z = {z}");

        // 29. 轉型 (string to int)
        int aa = int.Parse("123");
        Console.WriteLine($"parse string to int aa = {aa}");

        // 30. TryParse
        bool bb = int.TryParse("abc", out int cc);
        Console.WriteLine($"TryParse bb = {bb}, cc = {cc}");

        // 31. 字串長度
        int dd = e.Length;
        Console.WriteLine($"string length dd = {dd}");

        // 32. 陣列長度
        int ee = u.Length;
        Console.WriteLine($"array length ee = {ee}");

        // 33. 字元轉 int
        int ff = (int)d;
        Console.WriteLine($"char to int ff = {ff}");

        // 34. int 轉字元
        char gg = (char)66;
        Console.WriteLine($"int to char gg = {gg}");

        // 35. 字串轉大寫
        string hh = e.ToUpper();
        Console.WriteLine($"string to upper hh = {hh}");

        // 36. 字串轉小寫
        string ii = e.ToLower();
        Console.WriteLine($"string to lower ii = {ii}");

        // 37. 字串包含
        bool jj = e.Contains("H");
        Console.WriteLine($"string contains jj = {jj}");

        // 38. 字串取代
        string kk = e.Replace("H", "h");
        Console.WriteLine($"string replace kk = {kk}");

        // 39. 字串分割
        string[] ll = y.Split(' ');
        Console.WriteLine($"string split ll = {{{string.Join(",", ll)}}}");

        // 40. 字串合併
        string mm = string.Join("-", v);
        Console.WriteLine($"string join mm = {mm}");

        // 41. 陣列排序
        int[] nn = { 3, 1, 2 };
        Array.Sort(nn);
        Console.WriteLine($"array sort nn = {{{string.Join(",", nn)}}}");

        // 42. 陣列反轉
        Array.Reverse(nn);
        Console.WriteLine($"array reverse nn = {{{string.Join(",", nn)}}}");

        // 43. 取得目前時間
        DateTime oo = DateTime.Now;
        Console.WriteLine($"DateTime now oo = {oo}");

        // 44. 取得今日日期
        DateTime pp = DateTime.Today;
        Console.WriteLine($"DateTime today pp = {pp}");

        // 45. TimeSpan
        TimeSpan qq = new TimeSpan(1, 2, 3);
        Console.WriteLine($"TimeSpan qq = {qq}");

        // 46. Guid
        Guid rr = Guid.NewGuid();
        Console.WriteLine($"Guid rr = {rr}");

        // 47. List<T>
        var ss = new System.Collections.Generic.List<int> { 1, 2, 3 };
        Console.WriteLine($"List<int> ss = {{{string.Join(",", ss)}}}");

        // 48. Dictionary<TKey, TValue>
        var tt = new System.Collections.Generic.Dictionary<string, int> { { "A", 1 }, { "B", 2 } };
        Console.WriteLine($"Dictionary tt = {string.Join(", ", tt)}");

        // 49. Stack<T>
        var uu = new System.Collections.Generic.Stack<int>();
        uu.Push(1); uu.Push(2);
        Console.WriteLine($"Stack<int> uu = {{{string.Join(",", uu)}}}");

        // 50. Queue<T>
        var vv = new System.Collections.Generic.Queue<int>();
        vv.Enqueue(1); vv.Enqueue(2);
        Console.WriteLine($"Queue<int> vv = {{{string.Join(",", vv)}}}");

        // 51. Nullable bool
        bool? ww = null;
        Console.WriteLine($"bool? ww = {ww}");

        // 52. 使用 default 關鍵字
        int xx = default;
        Console.WriteLine($"default int xx = {xx}");

        // 53. 使用 new() 初始化器
        var yy = new Person { Name = "Amy", Age = 18 };
        Console.WriteLine($"new() Person yy = {yy.Name}, {yy.Age}");

        // 54. 字串插值複雜運算
        string zz = $"{a + b + c}";
        Console.WriteLine($"string interpolation zz = {zz}");

        // 55. 使用 is 判斷型別
        bool aaa = t is int;
        Console.WriteLine($"object t is int aaa = {aaa}");
    }
}

// 結構 struct 範例
struct Point
{
    public int X;
    public int Y;
    public Point(int x, int y) { X = x; Y = y; }
}

// 類別 class 範例
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public Person() { }
    public Person(string name, int age) { Name = name; Age = age; }
}
