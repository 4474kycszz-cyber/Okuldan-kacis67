using UnityEngine;

namespace DarkSchool
{
    // Runtime greybox scene builder. Replace generated meshes with licensed art assets for final visuals.
    public class SchoolCourtyardBootstrap : MonoBehaviour
    {
        [SerializeField] private bool buildOnStart = true;
        [SerializeField] private int studentCount = 14;
        [SerializeField] private Vector2 courtyardSize = new Vector2(46, 34);

        private Material wall, trim, glass, ground, darkMetal, uniformA, uniformB, skin, foliage;

        private void Start()
        {
            if (buildOnStart) Build();
        }

        [ContextMenu("Build School Courtyard")]
        public void Build()
        {
            if (transform.childCount > 0) return;
            CreateMaterials();
            MakeCube("Courtyard ground", new Vector3(0, -0.35f, 0), new Vector3(courtyardSize.x, 0.6f, courtyardSize.y), ground);
            BuildSchool();
            BuildEntranceGate();
            BuildYardDetails();
            SpawnStudents();
            BuildPlayerStart();
        }

        private void CreateMaterials()
        {
            wall = Mat("Warm concrete", new Color(0.66f, 0.64f, 0.57f));
            trim = Mat("Painted stone", new Color(0.25f, 0.29f, 0.31f));
            glass = Mat("Dark reflective glass", new Color(0.08f, 0.17f, 0.21f));
            ground = Mat("Courtyard paving", new Color(0.31f, 0.32f, 0.30f));
            darkMetal = Mat("Gate metal", new Color(0.10f, 0.12f, 0.13f));
            uniformA = Mat("Navy school uniform", new Color(0.10f, 0.17f, 0.27f));
            uniformB = Mat("Blue school uniform", new Color(0.22f, 0.31f, 0.42f));
            skin = Mat("Skin", new Color(0.72f, 0.53f, 0.39f));
            foliage = Mat("Tree foliage", new Color(0.12f, 0.25f, 0.15f));
        }

        private Material Mat(string label, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) shader = Shader.Find("Standard");
            var m = new Material(shader) { name = label, color = color };
            return m;
        }

        private Transform MakeCube(string label, Vector3 position, Vector3 scale, Material material, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = label;
            go.transform.SetParent(parent ? parent : transform, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go.transform;
        }

        private void BuildSchool()
        {
            MakeCube("Main school facade", new Vector3(0, 5.1f, 13.5f), new Vector3(31, 10, 5), wall);
            MakeCube("Entrance canopy", new Vector3(0, 7.1f, 10.2f), new Vector3(9, 0.45f, 3.0f), trim);
            MakeCube("Entrance dark recess", new Vector3(0, 2.7f, 10.86f), new Vector3(5.2f, 5.3f, 0.18f), trim);
            MakeCube("Left entrance pier", new Vector3(-3.0f, 2.8f, 10.7f), new Vector3(0.45f, 5.6f, 0.6f), wall);
            MakeCube("Right entrance pier", new Vector3(3.0f, 2.8f, 10.7f), new Vector3(0.45f, 5.6f, 0.6f), wall);
            MakeCube("Entrance step 1", new Vector3(0, 0.12f, 9.1f), new Vector3(8, 0.24f, 1.1f), trim);
            MakeCube("Entrance step 2", new Vector3(0, 0.25f, 9.65f), new Vector3(7, 0.24f, 0.9f), trim);

            for (int floor = 0; floor < 2; floor++)
            for (int i = 0; i < 7; i++)
            {
                float x = -12 + i * 4;
                float y = 3.1f + floor * 4.0f;
                if (floor == 0 && Mathf.Abs(x) < 3.5f) continue;
                MakeCube("Window frame", new Vector3(x, y, 10.94f), new Vector3(2.4f, 2.25f, 0.22f), trim);
                MakeCube("Window glass", new Vector3(x, y, 10.80f), new Vector3(2.05f, 1.9f, 0.08f), glass);
                MakeCube("Window mullion", new Vector3(x, y, 10.73f), new Vector3(0.08f, 1.9f, 0.06f), wall);
            }
            MakeCube("School sign backing", new Vector3(0, 8.3f, 10.78f), new Vector3(8.5f, 0.9f, 0.25f), trim);
        }

        private void BuildEntranceGate()
        {
            MakeCube("Gate left post", new Vector3(-5.2f, 1.8f, -14), new Vector3(0.55f, 3.6f, 0.65f), trim);
            MakeCube("Gate right post", new Vector3(5.2f, 1.8f, -14), new Vector3(0.55f, 3.6f, 0.65f), trim);
            var leftPivot = new GameObject("Left gate hinge").transform;
            leftPivot.SetParent(transform, false);
            leftPivot.localPosition = new Vector3(-4.9f, 0, -14);
            var rightPivot = new GameObject("Right gate hinge").transform;
            rightPivot.SetParent(transform, false);
            rightPivot.localPosition = new Vector3(4.9f, 0, -14);
            MakeCube("Left gate leaf", new Vector3(2.45f, 1.45f, 0), new Vector3(4.9f, 2.9f, 0.18f), darkMetal, leftPivot);
            MakeCube("Right gate leaf", new Vector3(-2.45f, 1.45f, 0), new Vector3(4.9f, 2.9f, 0.18f), darkMetal, rightPivot);
            for (int i = 0; i < 13; i++)
            {
                float x = -4.7f + i * 0.38f;
                MakeCube("Gate vertical bar L", new Vector3(x, 1.45f, 0), new Vector3(0.055f, 2.8f, 0.12f), trim, leftPivot);
                MakeCube("Gate vertical bar R", new Vector3(-x, 1.45f, 0), new Vector3(0.055f, 2.8f, 0.12f), trim, rightPivot);
            }
            var gate = gameObject.AddComponent<SchoolGate>();
            // Assign private serialized references through reflection-free public setup is added below.
            gate.SendMessage("Configure", new object[] { leftPivot, rightPivot }, SendMessageOptions.DontRequireReceiver);
        }

        private void BuildYardDetails()
        {
            for (int i = 0; i < 5; i++)
            {
                float x = -17 + i * 8.5f;
                MakeCube("Garden planter", new Vector3(x, 0.25f, 3), new Vector3(3.5f, 0.5f, 2.3f), trim);
                var tree = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                tree.name = "Tree trunk";
                tree.transform.SetParent(transform, false);
                tree.transform.localPosition = new Vector3(x, 1.8f, 3);
                tree.transform.localScale = new Vector3(0.45f, 1.8f, 0.45f);
                tree.GetComponent<Renderer>().sharedMaterial = trim;
                var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Tree crown";
                crown.transform.SetParent(transform, false);
                crown.transform.localPosition = new Vector3(x, 4.2f, 3);
                crown.transform.localScale = new Vector3(3.1f, 3.4f, 3.1f);
                crown.GetComponent<Renderer>().sharedMaterial = foliage;
            }
            MakeCube("Basketball backboard", new Vector3(17, 4.1f, -3), new Vector3(2.1f, 1.3f, 0.15f), wall);
            MakeCube("Basketball pole", new Vector3(17, 2.0f, -3), new Vector3(0.16f, 4, 0.16f), darkMetal);
            MakeCube("Bench seat", new Vector3(-12, 0.8f, -4), new Vector3(3.2f, 0.18f, 0.8f), trim);
            MakeCube("Bench back", new Vector3(-12, 1.35f, -4.35f), new Vector3(3.2f, 0.9f, 0.16f), trim);
        }

        private void SpawnStudents()
        {
            for (int i = 0; i < studentCount; i++)
            {
                float x = Random.Range(-10f, 10f);
                float z = Random.Range(-10f, 5f);
                var student = new GameObject("Student NPC " + (i + 1));
                student.transform.SetParent(transform, false);
                student.transform.localPosition = new Vector3(x, 0, z);
                Material uniform = (i % 2 == 0) ? uniformA : uniformB;

                var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.name = "Uniform torso";
                body.transform.SetParent(student.transform, false);
                body.transform.localPosition = new Vector3(0, 1.12f, 0);
                body.transform.localScale = new Vector3(0.34f, 0.48f, 0.23f);
                body.GetComponent<Renderer>().sharedMaterial = uniform;

                var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                head.name = "Head";
                head.transform.SetParent(student.transform, false);
                head.transform.localPosition = new Vector3(0, 2.02f, 0);
                head.transform.localScale = new Vector3(0.23f, 0.27f, 0.23f);
                head.GetComponent<Renderer>().sharedMaterial = skin;

                Transform leftArm = MakeLimbPivot(student.transform, "Left arm", new Vector3(-0.23f, 1.52f, 0), uniform);
                Transform rightArm = MakeLimbPivot(student.transform, "Right arm", new Vector3(0.23f, 1.52f, 0), uniform);
                Transform leftLeg = MakeLimbPivot(student.transform, "Left leg", new Vector3(-0.105f, 0.78f, 0), darkMetal);
                Transform rightLeg = MakeLimbPivot(student.transform, "Right leg", new Vector3(0.105f, 0.78f, 0), darkMetal);

                var wander = student.AddComponent<SimpleStudentWander>();
                wander.SetBounds(new Vector2(-13, -12), new Vector2(13, 7));
                var rig = student.AddComponent<ProceduralStudentRig>();
                rig.leftArm = leftArm; rig.rightArm = rightArm;
                rig.leftLeg = leftLeg; rig.rightLeg = rightLeg; rig.head = head.transform;
            }
        }

        private Transform MakeLimbPivot(Transform parent, string label, Vector3 localPosition, Material material)
        {
            var pivot = new GameObject(label + " pivot").transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = localPosition;
            var limb = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            limb.name = label;
            limb.transform.SetParent(pivot, false);
            limb.transform.localPosition = new Vector3(0, -0.27f, 0);
            limb.transform.localScale = new Vector3(0.17f, 0.31f, 0.17f);
            limb.GetComponent<Renderer>().sharedMaterial = material;
            return pivot;
        }

        private void BuildPlayerStart()
        {
            var start = new GameObject("Player Start");
            start.transform.SetParent(transform, false);
            start.transform.localPosition = new Vector3(0, 0.1f, -9);
        }
    }
}