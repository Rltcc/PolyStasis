using UnityEngine;

namespace PolyStasis
{
    /// Small geometric builder figure that stands on the island.
    public class BuilderFigure : MonoBehaviour
    {
        [SerializeField] private float bobAmplitude = 0.02f;
        [SerializeField] private float bobSpeed = 0.8f;

        private float baseY;
        private float phase;

        private void Start()
        {
            baseY = transform.position.y;
            phase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            Vector3 pos = transform.position;
            pos.y = baseY + Mathf.Sin(Time.time * bobSpeed + phase) * bobAmplitude;
            transform.position = pos;
        }

        public static BuilderFigure Create(Transform parent, Vector3 localPos, float scale = 0.8f)
        {
            GameObject go = new GameObject("Builder");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = Vector3.one * scale;

            Shader shader = MathUtils.FindShader();
            Material bodyMat = new Material(shader)
            {
                color = MathUtils.HexToColor(0xD0DCE8)
            };
            bodyMat.SetFloat("_Glossiness", 0.22f);
            bodyMat.SetFloat("_Metallic", 0.06f);

            Material darkMat = new Material(shader)
            {
                color = MathUtils.HexToColor(0x7A8EA0)
            };
            darkMat.SetFloat("_Glossiness", 0.10f);
            darkMat.SetFloat("_Metallic", 0.04f);

            // Torso
            CreateBox(go.transform, new Vector3(0, 0.55f, 0), new Vector3(0.20f, 0.60f, 0.15f), bodyMat);
            // Head
            CreateBox(go.transform, new Vector3(0, 1.0f, 0), new Vector3(0.18f, 0.22f, 0.14f), bodyMat);
            // Shoulders
            CreateBox(go.transform, new Vector3(0, 0.82f, 0), new Vector3(0.35f, 0.10f, 0.18f), darkMat);

            // Arms
            for (float side = -1f; side <= 1f; side += 2f)
            {
                GameObject arm = CreateBox(go.transform, new Vector3(side * 0.22f, 0.52f, 0),
                    new Vector3(0.08f, 0.50f, 0.08f), darkMat);
                arm.transform.localRotation = Quaternion.Euler(0, 0, side * 17f);
            }

            // Legs
            for (float side = -1f; side <= 1f; side += 2f)
            {
                CreateBox(go.transform, new Vector3(side * 0.10f, 0.05f, 0),
                    new Vector3(0.09f, 0.50f, 0.10f), darkMat);
            }

            BuilderFigure comp = go.AddComponent<BuilderFigure>();
            return comp;
        }

        private static GameObject CreateBox(Transform parent, Vector3 localPos, Vector3 size, Material mat)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = "BuilderPart";
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = localPos;
            obj.transform.localScale = size;
            obj.GetComponent<MeshRenderer>().material = mat;
            return obj;
        }
    }
}
