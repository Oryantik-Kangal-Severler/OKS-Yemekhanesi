using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro; // TextMeshPro kullandığın için şart

public class HikayeAkisi : MonoBehaviour
{
    [Header("Ekranda Değişecek Yerler")]
    public Image ekrandakiResimKutusu;      // Resmin göründüğü yer
    public TextMeshProUGUI ekrandakiYaziKutusu; // Yazının göründüğü yer

    [Header("Sırasıyla Gelecek Resimler")]
    // Arkadaşının çizdiği 5 resmi buraya sırayla sürükleyeceksin
    public Sprite[] resimListesi; 

    // SENARYO BURADA (Senin verdiğin metinler)
    private string[] senaryoSatirlari = {
        "Alaylı bir KYK öğrencisisin!", 
        
        "Yemeği çöpe döktün ve Sivaslı bir kangal gelip çöpten karnını doyurmaya çalıştı.",
        
        "Kangal kuduz oldu ve zavallı bir mühendislik öğrencisini ısırdı! Monster çantası yere savruldu!",
        
        "Gariban gencin mühendislik fakültesinden yediği darbeler yetmemiş gibi, bir dakika o da ne-??",
        
        "Genç ORYANTİK KANGAL'A DÖNÜŞÜYOR!"
    };

    private int suankiSira = 0; // Kaçıncı karedeyiz?

    void Start()
    {
        // Oyun başlar başlamaz ilk sahneyi göster
        Guncelle();
    }

    // Devam butonuna bunu bağlayacağız
    public void SonrakiSahneyeGec()
    {
        suankiSira++; // Sırayı bir artır

        // Eğer daha anlatacak hikaye varsa güncelle
        if (suankiSira < senaryoSatirlari.Length)
        {
            Guncelle();
        }
        // Hikaye bittiyse GERÇEK Sahne 7'ye geç
        else
        {
            Debug.Log("Hikaye bitti, Sahne 7 (Oyun Kısmı) yükleniyor...");
            SceneManager.LoadScene("Sahne7"); // Buraya gitmek istediğin sahne adını tam yaz
        }
    }

    void Guncelle()
    {
        // Yazıyı değiştir
        ekrandakiYaziKutusu.text = senaryoSatirlari[suankiSira];

        // Resmi değiştir (Eğer resim listesi doluysa hata vermesin diye kontrol ediyoruz)
        if (resimListesi.Length > suankiSira)
        {
            ekrandakiResimKutusu.sprite = resimListesi[suankiSira];
        }
    }
}