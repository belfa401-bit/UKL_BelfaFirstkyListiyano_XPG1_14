


class Stand
{
    protected string _namaStand;
    protected double _hargaSewaPerHari;
    protected bool _IsAvailable;

    public Stand(String namaStand, double hargaSewaPerHari)
    {
        _namaStand = namaStand;
        _hargaSewaPerHari = hargaSewaPerHari;
        _IsAvailable = true;
    }

    public String namaStand
    {
        get { return _namaStand; }
        set { _namaStand = value; }
    }

    public double HargaSewa
    {
        get { return _hargaSewaPerHari; }
        set
        {
            if (value > 0)
            {
                _hargaSewaPerHari += value;
            }
            else
            {
                Console.WriteLine("Harga sewa harus lebih dari 0!");
            }
        }
    }

    public bool isAvailable
    {
        get { return _IsAvailable; }

    }


    public void tampilkanInfo()
    {

        Console.WriteLine($"Nama Stand: {_namaStand}");
        Console.WriteLine($"Harga Sewa Per Hari: {_hargaSewaPerHari}");
        Console.WriteLine($"Status Stand: {(_IsAvailable ? "Tersedia" : "Tidak Tersedia")}");

    }

    public void UbahStatus()
    {
        _IsAvailable = !_IsAvailable;
    }

    public virtual double HitungTotal(int jumlahHari)
    {
        return _hargaSewaPerHari * jumlahHari;
    }

    class OutDoor : Stand
    {

        protected double _biayaTenda;

        public OutDoor(String nama_Stand, double harga_PerHari)
            : base(nama_Stand, harga_PerHari)
        {
            _biayaTenda = 75000;
        }

        public override double HitungTotal(int jumlahHari)
        {
            return base.HitungTotal(jumlahHari) + _biayaTenda;
        }
    }

    class InDoor : Stand
    {
        protected double _biayaListrik;

        public
    }
}