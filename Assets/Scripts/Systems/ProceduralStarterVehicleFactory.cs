using UnityEngine;

namespace SheriffAmericanLife
{
    /// <summary>
    /// Builds an original low-poly starter sedan template for the first playable slice.
    /// Replace with a licensed production prefab when vehicle art is ready.
    /// </summary>
    public static class ProceduralStarterVehicleFactory
    {
        public static GameObject CreateTemplate(Transform parent)
        {
            GameObject root = new GameObject("Procedural Starter Sedan Template");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(0f, -1000f, 0f);
            root.SetActive(false);

            Rigidbody body = root.AddComponent<Rigidbody>();
            body.mass = 1450f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            BoxCollider collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, .72f, 0f);
            collider.size = new Vector3(2.05f, 1.25f, 4.45f);
            root.AddComponent<PatrolVehicleController>();

            Material paint = CreateMaterial(new Color(.58f,.62f,.67f,1f));
            Material glass = CreateMaterial(new Color(.08f,.14f,.2f,1f));
            Material rubber = CreateMaterial(new Color(.035f,.04f,.045f,1f));
            Material trim = CreateMaterial(new Color(.16f,.17f,.18f,1f));
            Material lamp = CreateMaterial(new Color(.92f,.86f,.62f,1f));

            AddPart(root.transform, "Sedan Body", PrimitiveType.Cube,
                new Vector3(0f,.68f,0f), new Vector3(1.95f,.62f,4.25f), paint);
            AddPart(root.transform, "Cabin", PrimitiveType.Cube,
                new Vector3(0f,1.25f,-.22f), new Vector3(1.55f,.86f,2.15f), glass);
            AddPart(root.transform, "Hood", PrimitiveType.Cube,
                new Vector3(0f,1.02f,1.35f), new Vector3(1.82f,.22f,1.2f), paint);
            AddPart(root.transform, "Trunk", PrimitiveType.Cube,
                new Vector3(0f,1.0f,-1.58f), new Vector3(1.8f,.24f,.85f), paint);
            AddPart(root.transform, "Front Bumper", PrimitiveType.Cube,
                new Vector3(0f,.52f,2.18f), new Vector3(1.92f,.2f,.16f), trim);
            AddPart(root.transform, "Rear Bumper", PrimitiveType.Cube,
                new Vector3(0f,.52f,-2.18f), new Vector3(1.92f,.2f,.16f), trim);

            for (int side = -1; side <= 1; side += 2)
            {
                for (int axle = -1; axle <= 1; axle += 2)
                {
                    AddPart(root.transform, "Wheel", PrimitiveType.Cylinder,
                        new Vector3(side * .98f,.38f,axle * 1.38f),
                        new Vector3(.72f,.2f,.72f), rubber, Quaternion.Euler(0f,0f,90f));
                }
            }

            for (int side = -1; side <= 1; side += 2)
            {
                AddPart(root.transform, "Headlamp", PrimitiveType.Cube,
                    new Vector3(side * .62f,.9f,2.14f), new Vector3(.38f,.2f,.06f), lamp);
            }

            return root;
        }

        private static GameObject AddPart(Transform parent, string name, PrimitiveType type,
            Vector3 position, Vector3 scale, Material material, Quaternion? rotation = null)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localRotation = rotation ?? Quaternion.identity;
            part.transform.localScale = scale;
            Collider partCollider = part.GetComponent<Collider>();
            if (partCollider != null) Object.Destroy(partCollider);
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            return part;
        }

        private static Material CreateMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}
