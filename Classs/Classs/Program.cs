//1. Account adinda class yaradib, onun icinde Login methodu yazin.
// Hemin login methoduna username ve password gelecek.
// Username lorem123 ve password 123456* -a beraberdirse ekrana giriw ugurludur yazilsin,
// eks halda email ve ya password sehvdir cixsin.

//account account1 = new account();
//account1.Login("lorem123", "123456*");

//class account
//{
//    public void Login(string username, string password)// method
//    {
//        if (username == "lorem123" && password == "123456*")
//        {
//            Console.WriteLine("Girish ugurludur");
//        }
//        else
//        {
//            Console.WriteLine("Email ve ya password sehvdir");
//        }
//    }
//}

//2.int tipindən bir array olur içində müsbət və mənfi
//ədədlər olur elə bir method yazın ki, bu array-i parametr olaraq qəbul etsin və
//qəbul etdiyi array-in əvvəlcədən assign olunması məcburi olsun daha sonra içindəki
//mənfi ədədləri müsbətə çevirib həmin array-i geriyə qaytarsın
 int [] numbers = { -1, 2, -3, 4, -5, 6 };
    int[] convertedNumbers = ConvertNegativesToPositives(numbers); 
    Console.WriteLine(string.Join(", ", convertedNumbers));
    static int[] ConvertNegativesToPositives(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] < 0)
            {
                arr[i] = -arr[i];
            }
        }
        return arr;
    }