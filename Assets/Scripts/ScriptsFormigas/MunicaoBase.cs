using UnityEngine;


public class MunicaoBase : MonoBehaviour
{
    public float tempoVida = 0.2f;
    void Start() 
    
    {
     Destroy(gameObject, tempoVida);
    }
    void OnTriggerEnter2D(Collider2D colidiu)
    {
        if (colidiu.CompareTag("enemy"))
        {
           
            Destroy(gameObject);
        }
    }
}
