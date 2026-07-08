using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VeganShooter.Game
{
    public class MapLoader : MonoBehaviour
    {
        public static MapLoader Instance { get; private set; }

        [SerializeField] MapDefinition defaultMap;
        [SerializeField] FarmyardMapGenerator mapGenerator;

        public MapDefinition CurrentMap { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void LoadMap(MapDefinition map)
        {
            CurrentMap = map != null ? map : defaultMap;
            if (CurrentMap == null) return;

            if (!string.IsNullOrEmpty(CurrentMap.sceneName))
                SceneManager.LoadScene(CurrentMap.sceneName);
            else if (CurrentMap.generateAtRuntime && mapGenerator)
                mapGenerator.Generate(CurrentMap);
        }

        public IEnumerator LoadMapAsync(MapDefinition map)
        {
            CurrentMap = map != null ? map : defaultMap;
            if (CurrentMap == null) yield break;

            if (!string.IsNullOrEmpty(CurrentMap.sceneName))
            {
                var op = SceneManager.LoadSceneAsync(CurrentMap.sceneName);
                while (!op.isDone) yield return null;
            }
            else if (CurrentMap.generateAtRuntime && mapGenerator)
            {
                mapGenerator.Generate(CurrentMap);
            }
        }
    }
}
