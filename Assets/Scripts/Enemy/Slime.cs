using DG.Tweening;
using System;
using UnityEngine;

namespace Assets.Scripts.Enemy
{
    public class Slime : MonoBehaviour
    {
        public SpriteRenderer spriteRenderer;
        public Rigidbody2D rb;

        public static event Action OnSlimeDamaged;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if(collision.gameObject.CompareTag("Player"))
            {
                DamageTaken();
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                Attack();
            }
        }

        private void DamageTaken()
        {
            OnSlimeDamaged?.Invoke();

            spriteRenderer.material.DOColor(Color.red, "_Color", 0.5f).SetEase(Ease.InOutBounce).From();
            
            Vector2 forceDirection = new Vector2(1f, 1f).normalized;
            rb.AddForce(forceDirection * 10f, ForceMode2D.Impulse);
        }

        private void Attack()         
        {
            Debug.Log("Slime attacked!");
        }
    }
}
