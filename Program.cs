using system:
class program
{
int a = 10, b = 6;

static int penjumlahan(int a, int b)
{
    return a + b;
}

static int pengurangan(int a, int b)
{
    return a - b;
}

static int perkalian(int a, int b)
{
    return a * b;
}

static int pembagian(int a, int b)
{
    return a / b;
}

 static void Main(string[] args)
    {
        Console.WriteLine("Nilai a = " + a);
        Console.WriteLine("Nilai b = " + b);

        Console.WriteLine("Hasil Penjumlahan: " + penjumlahan(a, b));
        Console.WriteLine("Hasil Pengurangan: " + pengurangan(a, b));
        Console.WriteLine("Hasil Perkalian: " + perkalian(a, b));
        Console.WriteLine("Hasil Pembagian: " + pembagian(a, b));
    }
}
