using System.Collections.Generic;
using UnityEngine;

namespace VeganShooter.Game
{
    public class FarmyardMapGenerator : MonoBehaviour
    {
        [SerializeField] Material groundMaterial;
        [SerializeField] Material wallMaterial;
        [SerializeField] Material penMaterial;
        [SerializeField] Material rescueMaterial;

        readonly List<Transform> activistSpawns = new();
        readonly List<Transform> traderSpawns = new();

        Transform mapRoot;
        TeamManager teamManager;
        RescueGameMode rescueGameMode;

        public IReadOnlyList<Transform> ActivistSpawns => activistSpawns;
        public IReadOnlyList<Transform> TraderSpawns => traderSpawns;

        public void Generate(MapDefinition map)
        {
            Cleanup();
            mapRoot = new GameObject($"Map_{map.mapId}").transform;

            teamManager = FindObjectOfType<TeamManager>();
            rescueGameMode = FindObjectOfType<RescueGameMode>();
            if (!rescueGameMode)
            {
                var go = new GameObject("RescueGameMode");
                rescueGameMode = go.AddComponent<RescueGameMode>();
            }

            BuildGround();
            BuildPerimeterWalls();
            BuildCover();
            BuildSpawnAreas();
            BuildHerdAreas();
            WireTeamManager();
            rescueGameMode.SetupHerds();
        }

        void Cleanup()
        {
            if (mapRoot) Destroy(mapRoot.gameObject);
            activistSpawns.Clear();
            traderSpawns.Clear();
        }

        void BuildGround()
        {
            var ground = CreateCube("Ground", mapRoot, new Vector3(0f, -0.5f, 0f), new Vector3(80f, 1f, 60f), GetMat(groundMaterial, new Color(0.35f, 0.55f, 0.25f)));
            ground.isStatic = true;
        }

        void BuildPerimeterWalls()
        {
            CreateWall("Wall_N", new Vector3(0f, 2f, 30f), new Vector3(80f, 4f, 1f));
            CreateWall("Wall_S", new Vector3(0f, 2f, -30f), new Vector3(80f, 4f, 1f));
            CreateWall("Wall_E", new Vector3(40f, 2f, 0f), new Vector3(1f, 4f, 60f));
            CreateWall("Wall_W", new Vector3(-40f, 2f, 0f), new Vector3(1f, 4f, 60f));
        }

        void BuildCover()
        {
            CreateCube("Haystack_A", mapRoot, new Vector3(-10f, 1f, 5f), new Vector3(3f, 2f, 3f), GetMat(null, new Color(0.85f, 0.75f, 0.3f)));
            CreateCube("Haystack_B", mapRoot, new Vector3(12f, 1f, -8f), new Vector3(3f, 2f, 3f), GetMat(null, new Color(0.85f, 0.75f, 0.3f)));
            CreateCube("Truck", mapRoot, new Vector3(0f, 1.2f, 0f), new Vector3(4f, 2.4f, 7f), GetMat(null, new Color(0.5f, 0.5f, 0.55f)));
            CreateCube("Barn", mapRoot, new Vector3(25f, 2f, 15f), new Vector3(10f, 4f, 8f), GetMat(null, new Color(0.55f, 0.25f, 0.15f)));
        }

        void BuildSpawnAreas()
        {
            Vector3[] activistPositions = { new(-32f, 0f, 20f), new(-32f, 0f, 0f), new(-32f, 0f, -20f) };
            Vector3[] traderPositions = { new(32f, 0f, 20f), new(32f, 0f, 0f), new(32f, 0f, -20f) };

            for (int i = 0; i < activistPositions.Length; i++)
                activistSpawns.Add(CreateSpawnPoint($"ActivistSpawn_{i + 1}", activistPositions[i], Quaternion.Euler(0f, 90f, 0f)));

            for (int i = 0; i < traderPositions.Length; i++)
                traderSpawns.Add(CreateSpawnPoint($"TraderSpawn_{i + 1}", traderPositions[i], Quaternion.Euler(0f, -90f, 0f)));
        }

        void BuildHerdAreas()
        {
            BuildHerdSetup("Herd_Cows", AnimalType.Cow, new Vector3(-18f, 0f, 18f), new Vector3(-30f, 0f, 25f), "Kuhherde");
            BuildHerdSetup("Herd_Pigs", AnimalType.Pig, new Vector3(-18f, 0f, -18f), new Vector3(-30f, 0f, -25f), "Schweineherde");
        }

        void BuildHerdSetup(string name, AnimalType type, Vector3 penPos, Vector3 rescuePos, string herdName)
        {
            var herdRoot = new GameObject(name).transform;
            herdRoot.SetParent(mapRoot, false);

            var pen = CreatePen($"{name}_Pen", penPos);
            var rescue = CreateRescueZone($"{name}_Rescue", rescuePos, $"{herdName} Ziel");

            var interactGo = new GameObject($"{name}_GateInteract");
            interactGo.transform.SetParent(herdRoot, false);
            interactGo.transform.position = penPos + new Vector3(4f, 0f, 0f);
            var interactable = interactGo.AddComponent<HerdInteractable>();

            var herd = herdRoot.gameObject.AddComponent<AnimalHerd>();
            SetPrivateField(herd, "herdName", herdName);
            SetPrivateField(herd, "animalType", type);
            SetPrivateField(herd, "pen", pen);
            SetPrivateField(herd, "rescueZone", rescue);

            rescueGameMode.RegisterHerd(herd);
            interactable.BindHerd(herd);
        }

        HerdPen CreatePen(string name, Vector3 position)
        {
            var penRoot = new GameObject(name).transform;
            penRoot.SetParent(mapRoot, false);
            penRoot.position = position;

            CreateCube($"{name}_Floor", penRoot, Vector3.zero, new Vector3(8f, 0.2f, 8f), GetMat(penMaterial, new Color(0.6f, 0.45f, 0.25f)));

            float half = 4f;
            CreateCube($"{name}_Fence_N", penRoot, new Vector3(0f, 0.75f, half), new Vector3(8f, 1.5f, 0.3f), GetMat(null, new Color(0.45f, 0.3f, 0.15f)));
            CreateCube($"{name}_Fence_S", penRoot, new Vector3(0f, 0.75f, -half), new Vector3(8f, 1.5f, 0.3f), GetMat(null, new Color(0.45f, 0.3f, 0.15f)));
            CreateCube($"{name}_Fence_W", penRoot, new Vector3(-half, 0.75f, 0f), new Vector3(0.3f, 1.5f, 8f), GetMat(null, new Color(0.45f, 0.3f, 0.15f)));

            var gate = CreateCube($"{name}_Gate", penRoot, new Vector3(half, 0.75f, 0f), new Vector3(0.3f, 1.5f, 3f), GetMat(null, new Color(0.55f, 0.35f, 0.2f))).transform;
            gate.localPosition = new Vector3(half, 0.75f, 0f);

            var pen = penRoot.gameObject.AddComponent<HerdPen>();
            SetPrivateField(pen, "gate", gate);
            return pen;
        }

        RescueZone CreateRescueZone(string name, Vector3 position, string zoneName)
        {
            var zoneRoot = new GameObject(name).transform;
            zoneRoot.SetParent(mapRoot, false);
            zoneRoot.position = position;

            CreateCube($"{name}_Marker", zoneRoot, Vector3.zero, new Vector3(10f, 0.1f, 10f), GetMat(rescueMaterial, new Color(0.2f, 0.75f, 0.35f, 0.6f)));
            var zone = zoneRoot.gameObject.AddComponent<RescueZone>();
            SetPrivateField(zone, "zoneName", zoneName);
            return zone;
        }

        Transform CreateSpawnPoint(string name, Vector3 pos, Quaternion rot)
        {
            var go = new GameObject(name);
            go.transform.SetParent(mapRoot, false);
            go.transform.SetPositionAndRotation(pos, rot);
            return go.transform;
        }

        void CreateWall(string name, Vector3 pos, Vector3 scale)
        {
            var wall = CreateCube(name, mapRoot, pos, scale, GetMat(wallMaterial, new Color(0.4f, 0.4f, 0.42f)));
            wall.isStatic = true;
        }

        static GameObject CreateCube(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (mat) go.GetComponent<Renderer>().material = mat;
            return go;
        }

        Material GetMat(Material preferred, Color color)
        {
            if (preferred) return preferred;
            var mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            return mat;
        }

        void WireTeamManager()
        {
            if (!teamManager) return;
            SetPrivateField(teamManager, "activistSpawnPoints", activistSpawns);
            SetPrivateField(teamManager, "traderSpawnPoints", traderSpawns);
        }

        static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            field?.SetValue(target, value);
        }
    }
}
