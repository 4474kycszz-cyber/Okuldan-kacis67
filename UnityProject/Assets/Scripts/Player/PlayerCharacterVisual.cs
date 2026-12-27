using UnityEngine;

namespace DarkSchool
{
    // Temporary procedural visual rig for testing controller scale and animation hooks.
    // Replace the generated meshes with a licensed humanoid character before release.
    public class PlayerCharacterVisual : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        private Transform leftArm, rightArm, leftLeg, rightLeg;
        private float phase;

        public void Build()
        {
            Material shirt = MakeMaterial("Student jacket", new Color(0.12f, 0.22f, 0.34f));
            Material trousers = MakeMaterial("Dark trousers", new Color(0.13f, 0.15f, 0.18f));
            Material skin = MakeMaterial("Skin", new Color(0.72f, 0.53f, 0.40f));
            Material hair = MakeMaterial("Hair", new Color(0.12f, 0.10f, 0.09f));
            Material shoes = MakeMaterial("Shoes", new Color(0.035f, 0.04f, 0.05f));
            Part("Torso", PrimitiveType.Capsule, new Vector3(0, 1.12f, 0), new Vector3(.39f, .48f, .25f), shirt);
            Part("Neck", PrimitiveType.Cylinder, new Vector3(0, 1.57f, 0), new Vector3(.10f, .10f, .10f), skin);
            Part("Head", PrimitiveType.Sphere, new Vector3(0, 1.78f, .015f), new Vector3(.25f, .30f, .24f), skin);
            Part("Hair", PrimitiveType.Sphere, new Vector3(0, 1.91f, -.005f), new Vector3(.255f, .18f, .25f), hair);
            Part("Backpack", PrimitiveType.Cube, new Vector3(0, 1.12f, -.22f), new Vector3(.31f, .43f, .16f), trousers);
            leftArm = Limb("Left arm", new Vector3(-.27f, 1.38f, 0), shirt);
            rightArm = Limb("Right arm", new Vector3(.27f, 1.38f, 0), shirt);
            leftLeg = Limb("Left leg", new Vector3(-.12f, .73f, 0), trousers);
            rightLeg = Limb("Right leg", new Vector3(.12f, .73f, 0), trousers);
            Part("Left shoe", PrimitiveType.Cube, new Vector3(-.12f, .12f, .10f), new Vector3(.17f, .12f, .29f), shoes);
            Part("Right shoe", PrimitiveType.Cube, new Vector3(.12f, .12f, .10f), new Vector3(.17f, .12f, .29f), shoes);
        }

        private Transform Limb(string label, Vector3 position, Material material)
        {
            var pivot = new GameObject(label + " pivot").transform;
            pivot.SetParent(transform, false);
            pivot.localPosition = position;
            var mesh = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            mesh.name = label;
            mesh.transform.SetParent(pivot, false);
            mesh.transform.localPosition = new Vector3(0, -.25f, 0);
            mesh.transform.localScale = new Vector3(.17f, .30f, .17f);
            mesh.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = mesh.GetComponent<Collider>();
            if (collider) Destroy(collider);
            return pivot;
        }

        private void Part(string label, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            var mesh = GameObject.CreatePrimitive(type);
            mesh.name = label;
            mesh.transform.SetParent(transform, false);
            mesh.transform.localPosition = position;
            mesh.transform.localScale = scale;
            mesh.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = mesh.GetComponent<Collider>();
            if (collider) Destroy(collider);
        }

        private Material MakeMaterial(string label, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) shader = Shader.Find("Standard");
            return new Material(shader) { name = label, color = color };
        }

        private void Update()
        {
            if (animator) return;
            phase += Time.deltaTime * 9f;
            float movement = Mathf.Clamp01(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).magnitude);
            float swing = Mathf.Sin(phase) * 28f * movement;
            if (leftArm) leftArm.localRotation = Quaternion.Euler(-swing, 0, -5);
            if (rightArm) rightArm.localRotation = Quaternion.Euler(swing, 0, 5);
            if (leftLeg) leftLeg.localRotation = Quaternion.Euler(swing, 0, 0);
            if (rightLeg) rightLeg.localRotation = Quaternion.Euler(-swing, 0, 0);
        }
    }
}