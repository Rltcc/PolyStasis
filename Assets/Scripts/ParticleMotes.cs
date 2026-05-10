using UnityEngine;

namespace PolyStasis
{
    /// Floating particle motes — warm amber specks drifting near the core.
    public class ParticleMotes : MonoBehaviour
    {
        [SerializeField] private int moteCount = 60;
        [SerializeField] private float radius = 1.5f;
        [SerializeField] private float minSpeed = 0.08f;
        [SerializeField] private float maxSpeed = 0.35f;
        [SerializeField] private float moteScale = 0.04f;

        private Transform[] motes;
        private Vector3[] velocities;
        private float[] phases;
        private Vector3 anchor;

        public static ParticleMotes Create(Transform parent, Vector3 localAnchor, int count = 60)
        {
            GameObject go = new GameObject("Motes");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localAnchor;

            ParticleMotes comp = go.AddComponent<ParticleMotes>();
            comp.anchor = Vector3.zero;
            comp.moteCount = count;
            return comp;
        }

        private void Start()
        {
            motes = new Transform[moteCount];
            velocities = new Vector3[moteCount];
            phases = new float[moteCount];

            Shader shader = MathUtils.FindShader();
            Material mat = new Material(shader)
            {
                color = MathUtils.HexToColor(0xF0A030)
            };
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", MathUtils.HexToColor(0xE89030) * 0.65f);

            for (int i = 0; i < moteCount; i++)
            {
                GameObject mote = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                mote.name = "Mote";
                mote.transform.SetParent(transform, false);
                mote.transform.localScale = Vector3.one * moteScale * Random.Range(0.6f, 1.4f);
                mote.GetComponent<MeshRenderer>().material = mat;
                // Reduce sphere segments
                Destroy(mote.GetComponent<SphereCollider>());

                float a = Random.Range(0f, Mathf.PI * 2f);
                float d = Random.Range(0.1f, radius);
                mote.transform.localPosition = new Vector3(
                    Mathf.Cos(a) * d,
                    Random.Range(-0.4f, 0.4f),
                    Mathf.Sin(a) * d
                );

                velocities[i] = Random.insideUnitSphere * Random.Range(minSpeed, maxSpeed);
                phases[i] = Random.Range(0f, Mathf.PI * 2f);
                motes[i] = mote.transform;
            }
        }

        private void Update()
        {
            for (int i = 0; i < motes.Length; i++)
            {
                Transform t = motes[i];
                Vector3 localPos = t.localPosition;

                // Drift
                localPos += velocities[i] * Time.deltaTime;

                // Contain within sphere
                float dist = localPos.magnitude;
                if (dist > radius)
                {
                    velocities[i] = -velocities[i] * 0.7f;
                    localPos = localPos.normalized * radius * 0.9f;
                }

                // Gentle sine wobble
                localPos.y += Mathf.Sin(Time.time * 1.2f + phases[i]) * 0.003f;

                t.localPosition = localPos;

                // Pulse scale
                float pulse = 1f + Mathf.Sin(Time.time * 2.5f + phases[i]) * 0.15f;
                t.localScale = Vector3.one * moteScale * pulse;
            }
        }
    }
}
