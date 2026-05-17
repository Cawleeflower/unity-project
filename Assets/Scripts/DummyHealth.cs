using UnityEngine;

public class DummyHealth : MonoBehaviour, IDamageable
  {
      [SerializeField] private int maxHealth = 100;
      private int currentHealth;

      private void Start() => currentHealth = maxHealth;

      public void TakeDamage(int amount)
      {
          currentHealth -= amount;
          Debug.Log($"Dummy hit! HP: {currentHealth}");

          if (currentHealth <= 0)
              Destroy(gameObject);
      }
  }