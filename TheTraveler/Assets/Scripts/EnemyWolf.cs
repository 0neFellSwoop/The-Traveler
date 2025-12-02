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

    public float chaseDistance = 2f;

    public float attackDistance = 0.5f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject target = GameObject.FindWithTag("Player");
        if (target != null)
        {
            playerTransform = target.transform;
        }
        else
        {
            Debug.LogError("No player found");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Mathf.Abs(playerTransform.transform.position.x - transform.position.x) < chaseDistance)
        {
            Move();
            if (Mathf.Abs(playerTransform.position.x - transform.position.x) < attackDistance)
            {
                Attack();
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
        }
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
        Debug.Log("ATTACKING");
    }

    public void Move()
    {
        Vector2 directionToPlayer = new Vector2(playerTransform.position.x - transform.position.x, transform.position.y).normalized;
        rb.linearVelocity = directionToPlayer * _speed;
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}
