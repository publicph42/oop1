namespace KalitimUygulama;

public abstract class HayvanKalitim
{
    private int _yas;
    public int Yas
    {
        get { return _yas; }
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Yas negatif olamaz!");
            else
                _yas = value;
        }
    }

    protected virtual int BacakSayisi
    {
        get { return 0; }
    }
    protected virtual int GozCifti
    {
        get { return 0; }
    }

    protected HayvanKalitim(int yas)
    {
        this.Yas = yas;
        Console.WriteLine($"\n1. Seviye = Hayvan Kalitim Kurucu Calisti. Yas -> {Yas}");
    }

    public void BacayVeGozSayisiYazdir()
    {
        Console.WriteLine(
            $"Fiziksel Ozellik -> Ben {this.BacakSayisi} bacak ve {this.GozCifti} sayisina sahibim."
        );
    }

    public void YasiYaz()
    {
        Console.WriteLine($"Yas bilgisi -> Ben {this.Yas} yasindayim.");
    }

    public override string ToString()
    {
        return $"[{GetType().Name}] Yas: {Yas}, Bacak: {BacakSayisi}, Goz Sayisi: {GozCifti * 2}";
    }

    public abstract void Beslen();

    public static bool operator <(HayvanKalitim self, HayvanKalitim other)
    {
        if (self is null || other is null)
            throw new ArgumentNullException("Karislastiran hayvan nesneleri null olamaz");
        return self.Yas < other.Yas;
    }

    public static bool operator <=(HayvanKalitim self, HayvanKalitim other)
    {
        if (self is null || other is null)
            throw new ArgumentNullException("Karislastiran hayvan nesneleri null olamaz");
        return self.Yas <= other.Yas;
    }

    public static bool operator >(HayvanKalitim self, HayvanKalitim other)
    {
        if (self is null || other is null)
            throw new ArgumentNullException("Karislastiran hayvan nesneleri null olamaz");
        return self.Yas > other.Yas;
    }

    public static bool operator >=(HayvanKalitim self, HayvanKalitim other)
    {
        if (self is null || other is null)
            throw new ArgumentNullException("Karislastiran hayvan nesneleri null olamaz");
        return self.Yas >= other.Yas;
    }
}
