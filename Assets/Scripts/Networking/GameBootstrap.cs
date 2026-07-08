using VeganShooter.Game;

namespace VeganShooter.Networking
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] MapDefinition defaultMap;
        [SerializeField] bool autoGenerateMap = true;

        void Start()
        {
            if (!autoGenerateMap || !defaultMap) return;

            var loader = FindObjectOfType<MapLoader>();
            var generator = FindObjectOfType<FarmyardMapGenerator>();
            if (loader == null && generator != null)
            {
                var loaderGo = new GameObject("MapLoader");
                loader = loaderGo.AddComponent<MapLoader>();
            }

            loader?.LoadMap(defaultMap);
        }
    }
}
