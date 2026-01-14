using UnityEngine;

public class KangalOtoYurume : MonoBehaviour
{
    public float yurumeHizi = 3f;      // Karakter ne kadar hızlı gitsin?
    
    // Eğer bacak oynatma animasyonu varsa burayı kullanacağız (yoksa boş kalabilir)
    private Animator _anim; 

    public BoxCollider2D kopekCollider2D;
    public BoxCollider2D kizCollider2D;

    public bool _dogAnimController;
    void Start()
    {
        // Varsa Animator bileşenini al
        _anim = GetComponent<Animator>();
        _dogAnimController = true;
    }

    void Update()
    {
        if (_dogAnimController==true)
        {
            transform.Translate(Vector2.right * yurumeHizi * Time.deltaTime); // karakter sağa doğru hareket eder
            _anim.SetBool("isWalking", true);
        }
    }
}   