using UnityEngine;
using UnityEngine.SceneManagement; // Sahne geçişi için şart
using TMPro; // TextMeshPro (TMP) kullandığın için bu kütüphane şart!
using UnityEngine.SceneManagement;

public class Sahne1Yoneticisi : MonoBehaviour
{
    // Oyun bittiğinde açılacak panel (Zehirlenince)
    public GameObject gameOverPaneli; 
    public TextMeshProUGUI resultText;
    public GameObject deadGirl;
    public GameObject restartButton;
    public GameObject yemekYeBtn;
    public GameObject yemekDokBtn;
    public TextMeshProUGUI eventText;
    public GameObject girl;
    
    public void Buton_YemegiYe()
    {
        resultText.text = "Zavallı çömez zehirlenip öldün... GAME OVER.";
        eventText.text = "";
        girl.SetActive(false);
        deadGirl.SetActive(true);
        restartButton.SetActive(true);
        yemekYeBtn.SetActive(false);
        yemekDokBtn.SetActive(false);
        
    }

    public void Buton_YemegiDok()
    {
        Debug.Log("Yemek döküldü, Sahne 2'ye geçiliyor.");
        // Sahne 2'nin adını tırnak içine tam olarak yazmalısın
        SceneManager.LoadScene("Sahne2"); 
    }

    // Game Over ekranındaki "Tekrar Dene" butonu için
    public void OyunuBastanBaslat()
    {
        SceneManager.LoadScene("Sahne1");
    }
}