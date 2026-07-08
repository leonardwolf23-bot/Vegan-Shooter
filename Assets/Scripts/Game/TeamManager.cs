using System.Collections.Generic;
using UnityEngine;

namespace VeganShooter.Game
{
    public class TeamManager : MonoBehaviour
    {
        [SerializeField] List<Transform> greensSpawnPoints = new();
        [SerializeField] List<Transform> processedSpawnPoints = new();

        readonly Dictionary<GameObject, Team> playerTeams = new();

        public void AssignTeam(GameObject player, Team team)
        {
            playerTeams[player] = team;
            TeleportToSpawn(player, team);
        }

        public Team GetTeam(GameObject player)
        {
            return playerTeams.TryGetValue(player, out var team) ? team : Team.None;
        }

        public void TeleportToSpawn(GameObject player, Team team)
        {
            var spawns = team == Team.Greens ? greensSpawnPoints : processedSpawnPoints;
            if (spawns.Count == 0) return;

            Transform spawn = spawns[Random.Range(0, spawns.Count)];
            var controller = player.GetComponent<CharacterController>();
            if (controller) controller.enabled = false;

            player.transform.position = spawn.position;
            player.transform.rotation = spawn.rotation;

            if (controller) controller.enabled = true;
        }

        public bool AreEnemies(GameObject a, GameObject b)
        {
            if (!playerTeams.ContainsKey(a) || !playerTeams.ContainsKey(b)) return false;
            return playerTeams[a] != playerTeams[b] && playerTeams[a] != Team.None;
        }
    }
}
