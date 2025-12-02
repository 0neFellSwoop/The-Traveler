using Unity.VisualScripting;
using UnityEngine;

namespace DefaultNamespace
{
    public interface IEnemy
    {
        int Health { get; set; }
        int Damage { get; }
        float Speed { get; }
        
        void TakeDamage(int amount);
        void Attack();
        void Move();
        void Die();
    }
}