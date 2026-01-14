using UnityEngine;
using TMPro;

public class lastScreen : MonoBehaviour
{
    public GameObject koftePanel;
    public GameObject kykPanel;
    public GameObject kofteBG;
    public GameObject kykBG;
    public GameObject dog;
    public GameObject girl;
    public TextMeshProUGUI resultText;
    public GameObject quitButton;

    void Start()
    {
        if(ChooseFood.instance != null)
        {
            string typeFood = ChooseFood.instance.selectedFood;
            string result = ChooseFood.instance.textForScene;

            if(typeFood == "kyk")
            {
               kykPanel.SetActive(true);
               kykBG.SetActive(true);
               girl.SetActive(true);
               resultText.text = result;
               quitButton.SetActive(true);
            }
            else if(typeFood == "kofte")
            {   
                koftePanel.SetActive(true);
                kofteBG.SetActive(true);
                dog.SetActive(true);
                resultText.text = result;
                quitButton.SetActive(true);
            }
            else
            {
                Debug.Log("yemek türü yok");
            }
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
