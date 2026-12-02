namespace KalitimUygulama;

using System;
using System.Text;

public class KopekKalitim : EvcilMemeliKalitim
{
    protected override int BacakSayisi
    {
        get { return 4; }
    }
    public virtual string Tur
    {
        get { return "Sadece Kopek"; }
    }

    public virtual string TurAilesi
    {
        get { return "Kopek"; }
    }

    public KopekKalitim(int yas, string isim, string favOyuncak)
        : this(yas, isim, favOyuncak, false) { }

    public KopekKalitim(int yas, string isim, string favOyuncak, bool hamile)
        : base(yas, isim, favOyuncak, hamile)
    {
        Console.WriteLine($"4. Seviye - Kopek Kalitim Kurucu Calisti. {this.Isim} hazir!");
    }

    public override void Beslen()
    {
        Console.WriteLine($"{this.Isim} (Kopek) -> Kuru mama ve kemik ile besleniyor");
    }

    public override void Konus()
    {
        this.Havla();
    }

    public void Havla() => HavlamayiYazdir(1, null!, false);

    public void Havla(int kacKez) => HavlamayiYazdir(kacKez, null!, false);

    public void Havla(int kacKez, EvcilMemeliKalitim digerEvcilMemeli) =>
        HavlamayiYazdir(kacKez, digerEvcilMemeli, false);

    public void Havla(int kacKez, EvcilMemeliKalitim digerEvcilMemeli, bool kizgin) =>
        HavlamayiYazdir(kacKez, digerEvcilMemeli, kizgin);

    private void HavlamayiYazdir(int kacKez, EvcilMemeliKalitim digerEvcilMemeli, bool kizgin)
    {
        if (kacKez <= 0)
            return;

        var sb = new StringBuilder();
        sb.Append(this.Isim);

        if (digerEvcilMemeli != null)
            sb.Append($", {digerEvcilMemeli.Isim}'e dedi ki: ");
        else
            sb.Append($": ");

        if (kizgin)
            sb.Append("Grrr! ");

        sb.Append(string.Concat(Enumerable.Repeat("Woof ", kacKez)).TrimEnd());
        Console.WriteLine(sb.ToString());
    }

    public void TuruYazdir() => Console.WriteLine($"Tur: {this.Tur}");

    public void TuruAilesiniYazdir() => Console.WriteLine($"Tur Ailesi: {this.TurAilesi}");
}
