using UnityEngine;

public class AtaqueTower : MonoBehaviour
{
  
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float maxLifetime = 0.6f;
    private Transform alvo;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
       
    }

    void Start()
    {
        Destroy(gameObject, maxLifetime);
    }
    public void DefinirAlvo(Transform novoAlvo)
    {
        alvo = novoAlvo;
    }
   

    private void FixedUpdate()
    {
        
        if (alvo == null)
        {
            Destroy(gameObject);
            return;
        }

      
        Vector2 direcao = (alvo.position - transform.position).normalized;
        rb.MovePosition(rb.position + direcao * moveSpeed * Time.fixedDeltaTime);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("inimigo"))
        {
            EnemyController inimigo = collision.GetComponent<EnemyController>();

            if (inimigo != null)
            {
                inimigo.TakeDamage(damage);
               
            }

            
            Destroy(gameObject);
        }
    }
}