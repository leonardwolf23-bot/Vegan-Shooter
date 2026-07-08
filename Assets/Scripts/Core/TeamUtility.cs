using UnityEngine;
using VeganShooter.Game;

namespace VeganShooter.Core
{
    public static class TeamUtility
    {
        public static bool AreEnemies(Team a, Team b)
        {
            if (a == Team.None || b == Team.None) return false;
            return a != b;
        }

        public static bool AreAllies(Team a, Team b) => a != Team.None && a == b;

        public static Team GetTeamFromObject(GameObject obj)
        {
            var identity = obj.GetComponentInParent<Networking.NetworkPlayerIdentity>();
            if (identity) return identity.Team;
            return Team.None;
        }

        public static bool CanDamage(GameObject attacker, GameObject target)
        {
            var attackerTeam = GetTeamFromObject(attacker);
            var targetTeam = GetTeamFromObject(target);
            if (attackerTeam == Team.None || targetTeam == Team.None) return true;
            return AreEnemies(attackerTeam, targetTeam);
        }

        public static string GetTeamDisplayName(Team team)
        {
            return team switch
            {
                Team.Activists => "Aktivisten",
                Team.Traders => "Tierhändler",
                _ => "Kein Team"
            };
        }

        public static Color GetTeamColor(Team team)
        {
            return team switch
            {
                Team.Activists => new Color(0.2f, 0.8f, 0.3f),
                Team.Traders => new Color(0.8f, 0.2f, 0.2f),
                _ => Color.gray
            };
        }
    }
}
