using UnityEngine;
using UnityEngine.UI;
using VeganShooter.Core;
using VeganShooter.Game;
using VeganShooter.Player;
using VeganShooter.Weapons;

namespace VeganShooter.UI
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] PlayerHealth playerHealth;
        [SerializeField] WeaponManager weaponManager;
        [SerializeField] GameManager gameManager;
        [SerializeField] RescueGameMode rescueGameMode;

        [Header("UI References")]
        [SerializeField] Slider healthBar;
        [SerializeField] Text ammoText;
        [SerializeField] Text weaponNameText;
        [SerializeField] Text phaseText;
        [SerializeField] Text scoreText;
        [SerializeField] Text timerText;
        [SerializeField] Text teamText;
        [SerializeField] Text objectiveText;

        void OnEnable()
        {
            if (playerHealth)
                playerHealth.OnHealthChanged += UpdateHealth;
            if (rescueGameMode)
                rescueGameMode.OnHerdCountChanged += UpdateObjective;
        }

        void OnDisable()
        {
            if (playerHealth)
                playerHealth.OnHealthChanged -= UpdateHealth;
            if (rescueGameMode)
                rescueGameMode.OnHerdCountChanged -= UpdateObjective;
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
                scoreText.text = $"Aktivisten {gameManager.ActivistsScore} : {gameManager.TradersScore} Händler";

            if (timerText)
            {
                int minutes = Mathf.FloorToInt(gameManager.PhaseTimeRemaining / 60f);
                int seconds = Mathf.FloorToInt(gameManager.PhaseTimeRemaining % 60f);
                timerText.text = $"{minutes:00}:{seconds:00}";
            }

            var identity = playerHealth ? playerHealth.GetComponent<Networking.NetworkPlayerIdentity>() : null;
            if (teamText && identity)
            {
                teamText.text = TeamUtility.GetTeamDisplayName(identity.Team);
                teamText.color = TeamUtility.GetTeamColor(identity.Team);
            }
        }

        void UpdateObjective(int rescued, int total)
        {
            if (objectiveText)
                objectiveText.text = $"Gerettete Herden: {rescued}/{total}";
        }
    }
}
