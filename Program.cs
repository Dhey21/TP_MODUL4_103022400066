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

class DoorMachine
{
    enum State { Terkunci, Terbuka }

    private State currentState;

    public DoorMachine()
    {
        currentState = State.Terkunci;
        Console.WriteLine("[DoorMachine] State awal: Terkunci");
        Console.WriteLine("Pintu terkunci");
    }

    public void BukaPintu()
    {
        if (currentState == State.Terkunci)
        {
            currentState = State.Terbuka;
            Console.WriteLine("\n[Aksi: BukaPintu]");
            Console.WriteLine("Pintu tidak terkunci");
        }
        else
        {
            Console.WriteLine("\n[Aksi: BukaPintu] Pintu sudah terbuka.");
        }
    }

    public void KunciPintu()
    {
        if (currentState == State.Terbuka)
        {
            currentState = State.Terkunci;
            Console.WriteLine("\n[Aksi: KunciPintu]");
            Console.WriteLine("Pintu terkunci");
        }
        else
        {
            Console.WriteLine("\n[Aksi: KunciPintu] Pintu sudah terkunci.");
        }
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
        DoorMachine door = new DoorMachine();

        
        door.BukaPintu();   
        door.KunciPintu();  
        door.BukaPintu();   
        door.BukaPintu();   
        door.KunciPintu();  
    }
}