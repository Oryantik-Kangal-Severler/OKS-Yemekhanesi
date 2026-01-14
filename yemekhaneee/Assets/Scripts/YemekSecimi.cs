using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChooseFood : MonoBehaviour
{
    public static ChooseFood instance;
    public string selectedFood;
    public string textForScene;
    public GameObject kyk;
    public GameObject kofte;
    public TextMeshProUGUI eventText;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void SelectKyk()
    {
        selectedFood = "kyk";
        textForScene = "Çivi çiviyi söker demişler, sefil hayatına geri döndün tebrikler! ";

        kyk.SetActive(false);
        kofte.SetActive(false);
        eventText.text = "";
        
        SceneManager.LoadScene("sahne7"); 
    }

    public void SelectKofte()
    {
        selectedFood = "kofte";
        textForScene = "Sivas Köftesine bağlımlı olduğundan dolayı sonsuza dek ORYANTİK SİVAS KANGALISIN!!!";

        kyk.SetActive(false);
        kofte.SetActive(false);
        eventText.text = "";
        
        SceneManager.LoadScene("sahne7");
    }
}
