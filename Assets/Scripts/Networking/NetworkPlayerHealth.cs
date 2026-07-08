using Mirror;
using UnityEngine;
using VeganShooter.Player;

namespace VeganShooter.Networking
{
    public class NetworkPlayerHealth : NetworkBehaviour
    {
        [SerializeField] PlayerHealth health;

        [SyncVar(hook = nameof(OnHealthSync))]
        float syncedHealth = 100f;

        public float SyncedHealth => syncedHealth;

        void Awake()
        {
            if (!health) health = GetComponent<PlayerHealth>();
        }

        public override void OnStartServer()
        {
            syncedHealth = health.MaxHealth;
        }

        [Server]
        public void ServerTakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal, GameObject attacker)
        {
            if (!health.IsAlive) return;

            if (attacker && !Core.TeamUtility.CanDamage(attacker, gameObject)) return;

            health.TakeDamage(amount, hitPoint, hitNormal, attacker);
            syncedHealth = health.CurrentHealth;

            if (!health.IsAlive)
                RpcOnDeath();
        }

        [ClientRpc]
        void RpcOnDeath()
        {
            // Platz für Tod-Animation / Sound
        }

        void OnHealthSync(float oldHealth, float newHealth)
        {
            if (isServer) return;
            if (health)
            {
                float diff = newHealth - health.CurrentHealth;
                if (diff < 0f)
                    health.TakeDamage(-diff, transform.position, Vector3.up);
            }
        }
    }
}
