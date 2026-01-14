using UnityEngine;
using UnityEngine.SceneManagement;

public class GeçişYapSahne3 : MonoBehaviour
{
    public GameObject contuinueButton;

    public void contBtn()
    {
        SceneManager.LoadScene("Sahne3");
    }
}
