namespace Round_Kullanimi__Ondalikli_Sayiyi_Tam_Sayiya_Yuvarlama_
{
    internal class Program
    {
        static void Main(string[] args)
        {   //Kullanıcıdan ondalıklı sayı al ve bunu tam sayıya yuvarlayan program yazınız.

            Console.Write("Merhaba Ondalıklı Bir Sayi Giriniz: ");
            double sayi = Convert.ToDouble(Console.ReadLine());

            double sonuc = Math.Round(sayi);

            Console.Write($"Girmiş olduğunuz sayının yuvarlanmış Hali: {sonuc}");

            Console.ReadLine();

        }
    }
}
