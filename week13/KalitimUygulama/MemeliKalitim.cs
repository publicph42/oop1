namespace KalitimUygulama;

public abstract class MemeliKalitim : HayvanKalitim
{
    protected override int GozCifti
    {
        get { return 1; }
    }
    public bool Hamile { get; set; }

    protected MemeliKalitim(int yas)
        : this(yas, false) { }

    protected MemeliKalitim(int yas, bool hamile)
        : base(yas)
    {
        this.Hamile = hamile;
        Console.WriteLine($"2. Seviye - Memeli Kalitim kurucu calisti. Hamilelik -> {this.Hamile}");
    }

    public void YavruEmzir()
    {
        Console.WriteLine($"Memeli davranisi -> Yavrularini sut ile besledi");
    }

    public override void Beslen()
    {
        Console.WriteLine($"Hayvan beslendi");
    }
}
