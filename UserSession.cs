namespace KirtasiyeOtomasyonu;

/// <summary>
/// Giriş yapan kullanıcının oturum bilgilerini uygulama boyunca taşır.
/// </summary>
public static class UserSession
{
    public static int KullaniciId { get; set; }
    public static string KullaniciAdi { get; set; } = string.Empty;
    public static string Yetki { get; set; } = string.Empty; // "Admin" veya "Kullanici"

    public static bool IsAdmin => Yetki == "Admin";

    public static void Temizle()
    {
        KullaniciId = 0;
        KullaniciAdi = string.Empty;
        Yetki = string.Empty;
    }
}
