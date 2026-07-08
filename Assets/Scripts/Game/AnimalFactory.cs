using UnityEngine;

namespace VeganShooter.Game
{
    public static class AnimalFactory
    {
        static readonly Color[] AnimalColors =
        {
            new(0.6f, 0.35f, 0.15f),
            new(0.95f, 0.75f, 0.75f),
            new(0.95f, 0.9f, 0.2f),
            new(0.9f, 0.9f, 0.9f)
        };

        public static AnimalController CreateAnimal(AnimalType type, Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = $"Animal_{type}";
            go.transform.SetParent(parent, false);
            go.transform.localScale = GetScale(type);

            var renderer = go.GetComponent<Renderer>();
            if (renderer)
            {
                renderer.material = new Material(Shader.Find("Standard"));
                renderer.material.color = AnimalColors[(int)type];
            }

            Object.Destroy(go.GetComponent<Collider>());
            var capsule = go.AddComponent<CapsuleCollider>();
            capsule.height = 1f;
            capsule.radius = 0.35f;
            capsule.isTrigger = true;

            return go.AddComponent<AnimalController>();
        }

        static Vector3 GetScale(AnimalType type)
        {
            return type switch
            {
                AnimalType.Cow => new Vector3(1.2f, 1.2f, 1.2f),
                AnimalType.Pig => new Vector3(0.9f, 0.8f, 0.9f),
                AnimalType.Chicken => new Vector3(0.4f, 0.4f, 0.4f),
                AnimalType.Sheep => new Vector3(0.8f, 0.8f, 0.8f),
                _ => Vector3.one
            };
        }
    }
}
