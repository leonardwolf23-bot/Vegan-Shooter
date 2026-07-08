using UnityEngine;
using UnityEngine.UI;
using VeganShooter.Player;
using VeganShooter.Weapons;

namespace VeganShooter.UI
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] PlayerHealth playerHealth;
        [SerializeField] WeaponManager weaponManager;
        [SerializeField] Game.GameManager gameManager;

        [Header("UI References")]
        [SerializeField] Slider healthBar;
        [SerializeField] Text ammoText;
        [SerializeField] Text weaponNameText;
        [SerializeField] Text phaseText;
        [SerializeField] Text scoreText;
        [SerializeField] Text timerText;

        void OnEnable()
        {
            if (playerHealth)
                playerHealth.OnHealthChanged += UpdateHealth;
        }

        void OnDisable()
        {
            if (playerHealth)
                playerHealth.OnHealthChanged -= UpdateHealth;
        }

        void Update()
        {
            UpdateAmmo();
            UpdateGameInfo();
        }

        void UpdateHealth(float current, float max)
        {
            if (healthBar) healthBar.value = current / max;
        }

        void UpdateAmmo()
        {
            var weapon = weaponManager?.CurrentWeapon;
            if (weapon == null) return;

            if (ammoText)
                ammoText.text = $"{weapon.CurrentAmmo} / {weapon.Data.magazineSize}";

            if (weaponNameText)
                weaponNameText.text = weapon.Data.displayName;
        }

        void UpdateGameInfo()
        {
            if (gameManager == null) return;

            if (phaseText)
                phaseText.text = gameManager.GetPhaseDisplayName();

            if (scoreText)
                scoreText.text = $"Greens {gameManager.GreensScore} : {gameManager.ProcessedScore} Processed";

            if (timerText)
            {
                int minutes = Mathf.FloorToInt(gameManager.PhaseTimeRemaining / 60f);
                int seconds = Mathf.FloorToInt(gameManager.PhaseTimeRemaining % 60f);
                timerText.text = $"{minutes:00}:{seconds:00}";
            }
        }
    }
}
