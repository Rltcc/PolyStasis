using UnityEngine;

namespace PolyStasis
{
    /// Entry point. Builds the full scene on Start — no manual setup needed.
    /// Attach to the root GameObject in Main.unity.
    public class SceneInitializer : MonoBehaviour
    {
        [Header("Background")]
        [SerializeField] private Color bgColor = new Color(0.012f, 0.039f, 0.078f); // #030A14
        [SerializeField] private Color fogColor = new Color(0.012f, 0.039f, 0.078f);
        [SerializeField] private float fogStart = 10f;
        [SerializeField] private float fogEnd = 52f;

        [Header("Lighting")]
        [SerializeField] private Color ambientColor = new Color(0.094f, 0.157f, 0.219f); // #182838
        [SerializeField] private Color hemisphereSky = new Color(0.188f, 0.282f, 0.376f); // #304860
        [SerializeField] private Color hemisphereGround = new Color(0.031f, 0.063f, 0.094f); // #081018
        [SerializeField] private Color topLightColor = new Color(0.847f, 0.918f, 1f); // #D8EAFF
        [SerializeField] private Color rimLightColor = new Color(0.227f, 0.596f, 0.784f); // #3A98C8
        [SerializeField] private Color fillLightColor = new Color(0.290f, 0.376f, 0.502f); // #4A6080
        [SerializeField] private Color amberColor = new Color(0.910f, 0.565f, 0.188f); // #E89030

        [Header("Camera Orbit")]
        [SerializeField] private float defaultYaw = -0.08f;
        [SerializeField] private float defaultPitch = 0.48f;
        [SerializeField] private float defaultZoom = 15f;

        [Header("Seed (0 = today)")]
        [SerializeField] private int overrideSeed = 0;

        private void Start()
        {
            SetupEnvironment();
            SetupLighting();
            SetupCamera();
            BuildWorld();
            SetupFog();
        }

        private void SetupEnvironment()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambientColor;
            RenderSettings.reflectionIntensity = 0.3f;
        }

        private void SetupLighting()
        {
            // Ambient is set via RenderSettings above

            // Hemisphere (simulated with two lights)
            Light hemiUp = CreateLight("HemisphereSky", LightType.Directional, hemisphereSky, 0.8f);
            hemiUp.transform.rotation = Quaternion.Euler(50f, -30f, 0);

            // Top directional
            Light top = CreateLight("TopLight", LightType.Directional, topLightColor, 1.8f);
            top.transform.rotation = Quaternion.Euler(70f, -20f, 0);

            // Rim light
            Light rim = CreateLight("RimLight", LightType.Directional, rimLightColor, 3.5f);
            rim.transform.rotation = Quaternion.Euler(20f, 140f, 0);

            // Fill light
            Light fill = CreateLight("FillLight", LightType.Directional, fillLightColor, 0.6f);
            fill.transform.rotation = Quaternion.Euler(15f, 180f, 0);

            // Amber core point light
            Light amber = CreateLight("AmberCore", LightType.Point, amberColor, 2.2f);
            amber.transform.localPosition = new Vector3(0, -0.2f, 0);
            amber.range = 6.5f;
            amber.intensity = 0.8f;

            // Subtle second warm point
            Light warmFill = CreateLight("WarmFill", LightType.Point,
                new Color(0.7f, 0.35f, 0.12f), 0.5f);
            warmFill.transform.localPosition = new Vector3(0, 1.5f, -2f);
            warmFill.range = 10f;
        }

        private void SetupCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
            }

            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bgColor;
            cam.fieldOfView = 38f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 100f;

            CameraOrbit orbit = cam.gameObject.GetComponent<CameraOrbit>();
            if (orbit == null) orbit = cam.gameObject.AddComponent<CameraOrbit>();
        }

        private void SetupFog()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogStartDistance = fogStart;
            RenderSettings.fogEndDistance = fogEnd;
        }

        private void BuildWorld()
        {
            GameObject worldRoot = new GameObject("World");
            worldRoot.transform.SetParent(transform, false);

            WorldBuilder builder = worldRoot.AddComponent<WorldBuilder>();
            int seed = overrideSeed != 0
                ? overrideSeed
                : (int)MathUtils.Hash(System.DateTime.Now.ToString("yyyy-MM-dd"));
            builder.BuildWithSeed(seed);
        }

        private Light CreateLight(string name, LightType type, Color color, float intensity)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, false);
            Light light = go.AddComponent<Light>();
            light.type = type;
            light.color = color;
            light.intensity = intensity;
            return light;
        }
    }
}
