using DefaultNamespace;
using Unity.Mathematics.Geometry;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyWolf : MonoBehaviour, IEnemy
{

    [SerializeField] private int _health = 2;
    [SerializeField] private int _damage = 1;
    [SerializeField] private float _speed = 2f;
    Transform playerTransform;
    public int Health { get => _health; set => _health = value;  }
    public int Damage => _damage;
    public float Speed => _speed;
    
    public Rigidbody2D rb;

    public float coolDown = 3f;
    public float attackDistance = 0.3f;
    public GameObject PointA;
    public GameObject PointB;
    public Animator anim;
    private Transform currentPoint;
    public GameObject player;
    Player playerScript;
    private Transform playerPosition;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerScript = player.GetComponent<Player>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentPoint = PointA.transform;
        playerPosition = playerScript.transform;
        Flip();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerScript.timeState == 0)
        {
            anim.SetBool("isPast", true);
        }
        else
        {
            anim.SetBool("isPast", false);
        }
        
        
        if (coolDown > 0)
        {
            coolDown -= Time.deltaTime;        
        }
        if (Vector2.Distance(playerPosition.position, currentPoint.position) < attackDistance && coolDown <= 0)
        {
            Attack();
        }
        
        
        
        Vector2 point = currentPoint.position - transform.position;
        if (currentPoint == PointB.transform)
        {
            rb.linearVelocity = new Vector2(Speed, 0);
        }
        else
        {
            rb.linearVelocity = new Vector2(-Speed, 0);
        }

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.2f && currentPoint == PointB.transform)
        {
            Flip();
            currentPoint = PointA.transform;
        }
        
        if (Vector2.Distance(transform.position, currentPoint.position) < 0.2f && currentPoint == PointA.transform)
        {
            Flip();
            currentPoint = PointB.transform;
        }
    }

    private void Flip()
    {
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
            
        if (other.tag == "PlayerAttack")
            Die();
    }
    public void TakeDamage(int amount)
    {
        Health -= amount;
        if (Health <= 0)
        {
            Die();
        }
    }
    
    public void Attack()
    {
        anim.SetTrigger("Attack");
        coolDown = 1.5f;
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}
