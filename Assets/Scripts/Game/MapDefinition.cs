using UnityEngine;

namespace VeganShooter.Game
{
    public enum AnimalType
    {
        Cow,
        Pig,
        Chicken,
        Sheep
    }

    [CreateAssetMenu(fileName = "NewMap", menuName = "Vegan Shooter/Map Definition")]
    public class MapDefinition : ScriptableObject
    {
        public string mapId;
        public string displayName;
        [TextArea] public string description;
        public Sprite previewImage;
        public string sceneName;
        public bool generateAtRuntime = true;
    }
}
