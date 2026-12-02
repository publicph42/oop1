namespace KalitimUygulama;

public abstract class EvcilMemeliKalitim : MemeliKalitim
{
    public string Isim { get; private set; } = "Default isim";
    public string FavoriteOyuncak { get; set; } = "Default favorite oyuncak";

    protected EvcilMemeliKalitim(int yas, string isim, string favOyuncak)
        : this(yas, isim, favOyuncak, false) { }

    protected EvcilMemeliKalitim(int yas, string isim, string favOyuncak, bool hamile)
        : base(yas, hamile)
    {
        if (string.IsNullOrWhiteSpace(isim))
        {
            throw new ArgumentException("Evcil hayvanin ismi bos birakilmaz", nameof(isim));
        }
        else
        {
            this.Isim = isim;
            this.FavoriteOyuncak = favOyuncak;
            Console.WriteLine(
                $"3. Seviye - Evcil Memeli Kalitim Calisti. Isim -> {this.Isim} FavoriteOyuncak -> {this.FavoriteOyuncak}"
            );
        }
    }

    public virtual void Konus()
    {
        Console.WriteLine($"{this.Isim} konusuyor: Merhaba.");
    }

    public override string ToString()
    {
        return $"base.ToString() | Isim -> {Isim}, Oyuncak -> {FavoriteOyuncak}";
    }
}
