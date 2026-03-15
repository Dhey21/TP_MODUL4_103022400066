class KodePos
{
    private static Dictionary<string, int> tabelKodePos = new Dictionary<string, int>()
    {
        { "Batununggal", 40266 },
        { "Kujangsari",  40287 },
        { "Mengger",     40267 },
        { "Wates",       40256 },
        { "Cijaura",     40287 },
        { "Jatisari",    40286 },
        { "Margasari",   40286 },
        { "Sekejati",    40286 },
        { "Kebonwaru",   40272 },
        { "Maleer",      40274 }
    };

    public int getKodePos(string kelurahan)
    {
        if (tabelKodePos.ContainsKey(kelurahan))
            return tabelKodePos[kelurahan];
        else
            return -1; 
    }
}

class Program
{
    static void Main(string[] args)
    {
        KodePos kp = new KodePos();

        string[] daftarKelurahan = {
            "Batununggal", "Kujangsari", "Mengger", "Wates",
            "Cijaura", "Jatisari", "Margasari", "Sekejati",
            "Kebonwaru", "Maleer"
        };

        Console.WriteLine($"{"Kelurahan",-15} | {"Kode Pos"}");
        Console.WriteLine(new string('-', 28));
        foreach (string kel in daftarKelurahan)
        {
            int kode = kp.getKodePos(kel);
            Console.WriteLine($"{kel,-15} | {kode}");
        }
    }
}