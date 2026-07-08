using UnityEngine;

namespace VeganShooter.Game
{
    public static class DefaultMapConfig
    {
        public static MapDefinition CreateFarmyard()
        {
            var map = ScriptableObject.CreateInstance<MapDefinition>();
            map.mapId = "farmyard";
            map.displayName = "Farmyard";
            map.description = "Ein Hof mit zwei Tierherden — Kühe und Schweine warten auf ihre Befreiung.";
            map.generateAtRuntime = true;
            return map;
        }
    }
}
