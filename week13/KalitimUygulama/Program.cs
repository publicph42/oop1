namespace KalitimUygulama;

internal class Program
{
    static void Main(string[] args)
    {
        // MemeliKalitim m1 = new MemeliKalitim(4);
        // MemeliKalitim m2 = new MemeliKalitim(420, true);
        KopekKalitim k1 = new KopekKalitim(10, "Oskar", "Ball");
        KopekKalitim k2 = new KopekKalitim(956, "Pofuduk", "Bear");

        k1.Havla(4, k2, true);
    }
}
