using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class KopekScript : MonoBehaviour
{
    public GameObject kopek;
    public GameObject kuduzKopek;
    public TextMeshProUGUI textMesh;
    public GameObject contuinueButton;
    public bool isFirstClicked = false;

    public void contButton()
    {       
        if (isFirstClicked == false)
        {
            kopek.SetActive(false);
            kuduzKopek.SetActive(true);
            isFirstClicked = true;
            textMesh.text = "Kangal kuduz oldu";
            return;
        }
        SceneManager.LoadScene("Sahne4");
    }
}
