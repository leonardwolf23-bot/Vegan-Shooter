using System.Collections.Generic;
using UnityEngine;

namespace VeganShooter.Game
{
    public class TeamManager : MonoBehaviour
    {
        [SerializeField] List<Transform> activistSpawnPoints = new();
        [SerializeField] List<Transform> traderSpawnPoints = new();

        readonly Dictionary<uint, Team> playerTeams = new();
        int activistCount;
        int traderCount;

        public IReadOnlyList<Transform> ActivistSpawnPoints => activistSpawnPoints;
        public IReadOnlyList<Transform> TraderSpawnPoints => traderSpawnPoints;

        public Team AssignBalancedTeam(uint netId)
        {
            Team team;
            if (activistCount <= traderCount && activistCount < MatchSettings.PlayersPerTeam)
            {
                team = Team.Activists;
                activistCount++;
            }
            else if (traderCount < MatchSettings.PlayersPerTeam)
            {
                team = Team.Traders;
                traderCount++;
            }
            else
            {
                team = activistCount <= traderCount ? Team.Activists : Team.Traders;
            }

            playerTeams[netId] = team;
            return team;
        }

        public void RegisterTeam(uint netId, Team team)
        {
            playerTeams[netId] = team;
            if (team == Team.Activists) activistCount++;
            else if (team == Team.Traders) traderCount++;
        }

        public void UnregisterPlayer(uint netId)
        {
            if (!playerTeams.TryGetValue(netId, out var team)) return;
            if (team == Team.Activists) activistCount = Mathf.Max(0, activistCount - 1);
            else if (team == Team.Traders) traderCount = Mathf.Max(0, traderCount - 1);
            playerTeams.Remove(netId);
        }

        public Team GetTeam(uint netId)
        {
            return playerTeams.TryGetValue(netId, out var team) ? team : Team.None;
        }

        public void TeleportToSpawn(GameObject player, Team team)
        {
            var spawns = team == Team.Activists ? activistSpawnPoints : traderSpawnPoints;
            if (spawns.Count == 0) return;

            Transform spawn = spawns[Random.Range(0, spawns.Count)];
            var controller = player.GetComponent<CharacterController>();
            if (controller) controller.enabled = false;

            player.transform.SetPositionAndRotation(spawn.position, spawn.rotation);

            if (controller) controller.enabled = true;
        }

        public bool AreEnemies(uint a, uint b)
        {
            return Core.TeamUtility.AreEnemies(GetTeam(a), GetTeam(b));
        }
    }
}
