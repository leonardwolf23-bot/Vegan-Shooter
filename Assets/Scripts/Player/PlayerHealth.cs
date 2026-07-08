using System;
using UnityEngine;
using VeganShooter.Core;
using VeganShooter.Game;

namespace VeganShooter.Player
{
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] float maxHealth = 100f;
        [SerializeField] float respawnDelay = 5f;

        float currentHealth;
        bool isAlive = true;
        GameObject lastAttacker;

        public float MaxHealth => maxHealth;
        public float CurrentHealth => currentHealth;
        public bool IsAlive => isAlive;

        public event Action<float, float> OnHealthChanged;
        public event Action OnDeath;
        public event Action OnRespawn;

        void Awake()
        {
            currentHealth = maxHealth;
        }

        public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal, GameObject attacker = null)
        {
            if (!isAlive) return;
            if (attacker && !TeamUtility.CanDamage(attacker, gameObject)) return;

            lastAttacker = attacker;
            currentHealth = Mathf.Max(0f, currentHealth - amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth <= 0f)
                Die();
        }

        public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal)
        {
            TakeDamage(amount, hitPoint, hitNormal, null);
        }

        public void Heal(float amount)
        {
            if (!isAlive) return;
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        void Die()
        {
            isAlive = false;
            OnDeath?.Invoke();
            Invoke(nameof(Respawn), respawnDelay);
        }

        void Respawn()
        {
            currentHealth = maxHealth;
            isAlive = true;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            OnRespawn?.Invoke();

            var identity = GetComponent<Networking.NetworkPlayerIdentity>();
            if (identity)
            {
                var teamManager = FindObjectOfType<TeamManager>();
                teamManager?.TeleportToSpawn(gameObject, identity.Team);
            }
        }
    }
}
