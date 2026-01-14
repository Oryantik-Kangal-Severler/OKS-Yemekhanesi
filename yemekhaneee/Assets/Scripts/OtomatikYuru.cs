using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class OtomatikYuru : MonoBehaviour
{
    public float yurumeHizi = 3f;      // Karakter ne kadar hızlı gitsin?
    
    // Eğer bacak oynatma animasyonu varsa burayı kullanacağız (yoksa boş kalabilir)
    private Animator _anim; 

    public BoxCollider2D kopekCollider2D;
    public BoxCollider2D kizCollider2D;

    public bool _girlAnimController;

    public TextMeshProUGUI textMesh;
    public GameObject canta;
    public GameObject devamBtn;

    void Start()
    {
        // Varsa Animator bileşenini al
        _anim = GetComponent<Animator>();
        _girlAnimController = true;
    }

    void Update()
    {
        if (_girlAnimController==true)
        {
           
            transform.Translate(Vector2.right * yurumeHizi * Time.deltaTime); // karakter sağa doğru hareket eder
            _anim.SetBool("isWalking", true);
        }

        if (kopekCollider2D.IsTouching(kizCollider2D))
        {
            yurumeHizi = 0f;
            _anim.SetBool("isWalking", false);

            textMesh.text = "Zavallı mühendislik öğrencisi kangal tarafından ısırıldı! Monster çantası yere savruldu! Gariban gencin mühendislik fakültesinden yediği darbeler yetmemiş gibi bir de kangal tarafından ısırıldı!";
            canta.SetActive(true);
            devamBtn.SetActive(true); 
        }
    }

    public void DevamEt()
    {
         SceneManager.LoadScene("Sahne5");
    }
    
}   