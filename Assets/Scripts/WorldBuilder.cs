using System.Collections.Generic;
using UnityEngine;

namespace PolyStasis
{
    /// Procedural low-poly world: floating island, rocks, crystals, ruins, canyon, ember, motes.
    public class WorldBuilder : MonoBehaviour
    {
        [Header("Island")]
        [SerializeField] private float islandRadius = 2.6f;
        [SerializeField] private int islandSegments = 16;
        [SerializeField] private int islandLevels = 6;

        [Header("Crystals")]
        [SerializeField] private int crystalClusters = 3;

        [Header("Ruins (canyon+)")]
        [SerializeField] private bool enableRuins = true;

        [Header("Background")]
        [SerializeField] private int bgRockCount = 7;

        [Header("Foreground")]
        [SerializeField] private int fgFragmentCount = 8;

        [Header("Fracture")]
        [SerializeField] private int fractureLineCount = 12;

        [Header("Builder")]
        [SerializeField] private Vector3 builderOffset = new Vector3(0f, 1.05f, 0.6f);

        private System.Func<float> random;
        private Material islandBodyMat, platformMat, ridgeMat, crystalMat, ruinMat;
        private Material riftMat, amberCoreMat, amberFragMat, bgRockMat, fgFragMat;
        private Material fractureLineMat;

        private void Awake()
        {
            // Deterministic seed from current date key
            int seed = (int)MathUtils.Hash(System.DateTime.Now.ToString("yyyy-MM-dd"));
            random = MathUtils.Mulberry32(seed);
            CreateMaterials();
            BuildAll();
        }

        // ---- public entry point for SceneInitializer (called before Awake) ----
        public void BuildWithSeed(int seed)
        {
            random = MathUtils.Mulberry32(seed);
            CreateMaterials();
            BuildAll();
        }

        private void CreateMaterials()
        {
            Shader s = MathUtils.FindShader();

            islandBodyMat = NewMat(s, 0x5C7A96, roughness: 0.9f, metallic: 0.03f);
            platformMat = NewMat(s, 0x7A90A8, roughness: 0.85f, metallic: 0.04f);
            ridgeMat = NewMat(s, 0x8A9EB8, roughness: 0.82f, metallic: 0.05f);
            crystalMat = NewMatHSL(s, 0.56f, 0.38f, 0.50f, roughness: 0.4f, metallic: 0.3f);
            ruinMat = NewMat(s, 0x8898A8, roughness: 0.9f, metallic: 0.05f);
            riftMat = NewMat(s, 0x0D1820, roughness: 0.95f, metallic: 0.01f);

            amberCoreMat = NewMat(s, 0xF0A030, roughness: 0.3f, metallic: 0.2f,
                emissive: 0xE89030, emissiveIntensity: 0.65f);
            amberFragMat = NewMat(s, 0xE8983C, roughness: 0.5f, metallic: 0.1f,
                emissive: 0xD07820, emissiveIntensity: 0.25f);

            bgRockMat = NewMatHSL(s, 0.58f, 0.15f, 0.35f, roughness: 0.92f, metallic: 0.02f);
            fgFragMat = NewMatHSL(s, 0.57f, 0.2f, 0.3f, roughness: 0.88f, metallic: 0.04f);

            fractureLineMat = new Material(Shader.Find("Standard"))
            {
                color = MathUtils.HexToColor(0x2A5878)
            };
            fractureLineMat.SetFloat("_Mode", 2f); // Fade
            fractureLineMat.SetOverrideTag("RenderType", "Transparent");
            fractureLineMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            fractureLineMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            fractureLineMat.EnableKeyword("_ALPHABLEND_ON");
            Color c = fractureLineMat.color;
            c.a = 0.22f;
            fractureLineMat.color = c;
        }

        private void BuildAll()
        {
            // Central floating island group
            GameObject islandGo = new GameObject("FloatingIsland");
            islandGo.transform.SetParent(transform, false);
            islandGo.transform.localPosition = new Vector3(0, -0.5f, 0);

            islandGo.AddComponent<MeshFilter>().mesh = BuildIslandBody();
            islandGo.AddComponent<MeshRenderer>().material = islandBodyMat;

            // Platform top
            GameObject platformGo = new GameObject("Platform");
            platformGo.transform.SetParent(islandGo.transform, false);
            platformGo.AddComponent<MeshFilter>().mesh = BuildPlatformTop();
            platformGo.AddComponent<MeshRenderer>().material = platformMat;

            // Ridge peaks
            GameObject ridgeGo = new GameObject("RidgePeaks");
            ridgeGo.transform.SetParent(islandGo.transform, false);
            BuildRidgePeaks(ridgeGo.transform);

            // Crystal clusters
            Vector3[] crystalPositions = {
                new Vector3(-0.75f, 0.02f, 0.45f),
                new Vector3(0.65f, 0.02f, -0.5f),
                new Vector3(0.10f, 0.02f, 0.65f),
            };
            for (int i = 0; i < crystalClusters; i++)
            {
                Vector3 p = crystalPositions[i];
                BuildCrystalCluster(islandGo.transform,
                    p.x + (random() - 0.5f) * 0.4f,
                    p.z + (random() - 0.5f) * 0.4f);
            }

            // Ring ruins
            if (enableRuins)
            {
                BuildRingRuins(islandGo.transform);
            }

            // Rift canyon
            BuildRiftCanyon(islandGo.transform);

            // Amber ember
            BuildAmberEmber(islandGo.transform);

            // Background rocks
            GameObject bgGo = new GameObject("BackgroundRocks");
            bgGo.transform.SetParent(transform, false);
            BuildBackgroundRocks(bgGo.transform);

            // Foreground fragments
            GameObject fgGo = new GameObject("ForegroundFragments");
            fgGo.transform.SetParent(transform, false);
            BuildForegroundFragments(fgGo.transform);

            // Fracture lines
            GameObject fracGo = new GameObject("FractureLines");
            fracGo.transform.SetParent(transform, false);
            for (int i = 0; i < fractureLineCount; i++)
            {
                BuildFractureLine(fracGo.transform);
            }

            // Builder figure
            float bx = (random() - 0.5f) * 0.7f;
            float bz = (random() - 0.5f) * 0.4f;
            BuilderFigure.Create(islandGo.transform, new Vector3(bx, 1.35f, bz));

            // Particle motes
            ParticleMotes.Create(islandGo.transform, new Vector3(0, -0.1f, 0), 50);
        }

        // ──────────────────────────────────────────
        //  Island body — irregular truncated cone
        // ──────────────────────────────────────────
        private Mesh BuildIslandBody()
        {
            float[][] profile = {
                new[] { -0.05f, 0.98f },
                new[] { -0.55f, 0.88f },
                new[] { -1.20f, 0.68f },
                new[] { -1.95f, 0.40f },
                new[] { -2.70f, 0.16f },
                new[] { -3.20f, 0.03f },
            };
            int segs = islandSegments;
            float[][] jitter = new float[6][];
            for (int l = 0; l < 6; l++)
            {
                jitter[l] = new float[segs];
                for (int i = 0; i < segs; i++) jitter[l][i] = 0.85f + random() * 0.3f;
            }

            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();

            for (int l = 0; l < islandLevels; l++)
            {
                float y = profile[l][0];
                float r = profile[l][1] * islandRadius;
                for (int i = 0; i < segs; i++)
                {
                    float angle = (float)i / segs * Mathf.PI * 2f;
                    float jr = r * jitter[l][i];
                    float yj = (l > 0 && l < islandLevels - 1) ? y + random() * 0.12f - 0.06f : y;
                    verts.Add(new Vector3(Mathf.Cos(angle) * jr, yj, Mathf.Sin(angle) * jr));
                }
            }

            for (int l = 0; l < islandLevels - 1; l++)
            {
                for (int i = 0; i < segs; i++)
                {
                    int a = l * segs + i;
                    int b = l * segs + (i + 1) % segs;
                    int c = (l + 1) * segs + i;
                    int d = (l + 1) * segs + (i + 1) % segs;
                    tris.AddRange(new[] { a, c, b, b, c, d });
                }
            }

            // Bottom cap
            int tip = verts.Count;
            verts.Add(new Vector3(0, profile[5][0] - 0.2f - random() * 0.1f, 0));
            int lastRing = (islandLevels - 1) * segs;
            for (int i = 0; i < segs; i++)
            {
                tris.AddRange(new[] { tip, lastRing + (i + 1) % segs, lastRing + i });
            }

            Mesh m = new Mesh { name = "IslandBody" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            return m;
        }

        private Mesh BuildPlatformTop()
        {
            int segs = islandSegments;
            List<Vector3> verts = new List<Vector3> { new Vector3(0, 0.02f, 0) };
            List<int> tris = new List<int>();

            for (int i = 0; i < segs; i++)
            {
                float a = (float)i / segs * Mathf.PI * 2f;
                float r = islandRadius * 0.96f * (0.84f + random() * 0.32f);
                verts.Add(new Vector3(Mathf.Cos(a) * r, 0.02f + random() * 0.05f, Mathf.Sin(a) * r));
            }
            for (int i = 0; i < segs; i++)
            {
                tris.AddRange(new[] { 0, 1 + i, 1 + (i + 1) % segs });
            }

            Mesh m = new Mesh { name = "Platform" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            return m;
        }

        // ──────────────────────────────────────────
        //  Ridge peaks
        // ──────────────────────────────────────────
        private void BuildRidgePeaks(Transform parent)
        {
            int count = 5 + Mathf.FloorToInt(random() * 4);
            float length = islandRadius * 1.4f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / (count - 1);
                float x = (t - 0.5f) * length;
                float h = 0.25f + random() * 1.0f;
                float w = 0.12f + random() * 0.32f;
                float z = (random() - 0.5f) * 0.3f;

                GameObject peak = new GameObject("Peak");
                peak.transform.SetParent(parent, false);
                peak.transform.localPosition = new Vector3(x, h / 2f + 0.02f, z);
                peak.transform.localRotation = Quaternion.Euler(0, random() * 360f, 0);

                Mesh cone = BuildCone(w, h, 3);
                peak.AddComponent<MeshFilter>().mesh = cone;
                peak.AddComponent<MeshRenderer>().material = ridgeMat;
            }
        }

        // ──────────────────────────────────────────
        //  Crystal clusters
        // ──────────────────────────────────────────
        private void BuildCrystalCluster(Transform parent, float cx, float cz)
        {
            GameObject cluster = new GameObject("CrystalCluster");
            cluster.transform.SetParent(parent, false);
            cluster.transform.localPosition = new Vector3(cx, 0, cz);

            int count = 3 + Mathf.FloorToInt(random() * 5);
            for (int i = 0; i < count; i++)
            {
                float h = 0.4f + random() * 1.6f;
                float w = 0.05f + random() * 0.14f;
                int sides = 3 + Mathf.FloorToInt(random() * 2);

                GameObject crystal = new GameObject("Crystal");
                crystal.transform.SetParent(cluster.transform, false);
                crystal.transform.localPosition = new Vector3(
                    random() * 0.5f - 0.25f,
                    h / 2f + 0.02f,
                    random() * 0.5f - 0.25f
                );
                crystal.transform.localRotation = Quaternion.Euler(
                    random() * 8f,
                    random() * 360f,
                    random() * 10f
                );

                Mesh cone = BuildCone(w, h, sides);
                crystal.AddComponent<MeshFilter>().mesh = cone;
                crystal.AddComponent<MeshRenderer>().material = crystalMat;
            }
        }

        // ──────────────────────────────────────────
        //  Ring ruins
        // ──────────────────────────────────────────
        private void BuildRingRuins(Transform parent)
        {
            GameObject ruins = new GameObject("RingRuins");
            ruins.transform.SetParent(parent, false);
            ruins.transform.localPosition = new Vector3(0, 0.04f, 0);

            int count = 8 + Mathf.FloorToInt(random() * 8);
            float ringR = islandRadius * 0.58f;

            for (int i = 0; i < count; i++)
            {
                if (random() > 0.75f) continue;
                float angle = (float)i / count * Mathf.PI * 2f;
                float h = 0.25f + random() * 0.65f;
                float w = 0.06f + random() * 0.14f;
                float d = 0.06f + random() * 0.12f;

                GameObject stone = GameObject.CreatePrimitive(PrimitiveType.Cube);
                stone.name = "RuinStone";
                stone.transform.SetParent(ruins.transform, false);
                stone.transform.localPosition = new Vector3(
                    Mathf.Cos(angle) * ringR,
                    h / 2f + 0.02f,
                    Mathf.Sin(angle) * ringR
                );
                stone.transform.localScale = new Vector3(w, h, d);
                stone.transform.localRotation = Quaternion.Euler(
                    (random() - 0.5f) * 17f,
                    angle * Mathf.Rad2Deg + 90f,
                    0
                );
                stone.GetComponent<MeshRenderer>().material = ruinMat;
            }
        }

        // ──────────────────────────────────────────
        //  Rift canyon
        // ──────────────────────────────────────────
        private void BuildRiftCanyon(Transform parent)
        {
            GameObject rift = new GameObject("RiftCanyon");
            rift.transform.SetParent(parent, false);

            float angle = random() * Mathf.PI * 2f;
            float riftLen = islandRadius * 0.7f;
            float riftW = 0.1f + random() * 0.2f;
            float riftD = 0.25f + random() * 0.55f;

            GameObject wedge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wedge.name = "RiftWedge";
            wedge.transform.SetParent(rift.transform, false);
            wedge.transform.localPosition = new Vector3(0, -riftD / 2f + 0.02f, 0);
            wedge.transform.localScale = new Vector3(riftW, riftD, riftLen);
            wedge.transform.localRotation = Quaternion.Euler(0, angle * Mathf.Rad2Deg, 0);
            wedge.GetComponent<MeshRenderer>().material = riftMat;

            if (random() > 0.4f)
            {
                GameObject crack = GameObject.CreatePrimitive(PrimitiveType.Cube);
                crack.name = "RiftCrack";
                crack.transform.SetParent(rift.transform, false);
                crack.transform.localPosition = new Vector3(0, -riftD * 0.25f, 0);
                crack.transform.localScale = new Vector3(riftW * 0.55f, riftD * 0.45f, riftLen * 0.45f);
                crack.transform.localRotation = Quaternion.Euler(0, (angle + (random() - 0.5f) * 0.7f) * Mathf.Rad2Deg, 0);
                crack.GetComponent<MeshRenderer>().material = riftMat;
            }
        }

        // ──────────────────────────────────────────
        //  Amber ember — warm glowing core
        // ──────────────────────────────────────────
        private void BuildAmberEmber(Transform parent)
        {
            GameObject ember = new GameObject("AmberEmber");
            ember.transform.SetParent(parent, false);
            ember.transform.localPosition = new Vector3(0, -0.12f - random() * 0.12f, 0);

            // Core icosahedron
            GameObject core = new GameObject("EmberCore");
            core.transform.SetParent(ember.transform, false);
            Mesh icoMesh = BuildIcosahedron(0.12f + random() * 0.1f);
            core.AddComponent<MeshFilter>().mesh = icoMesh;
            core.AddComponent<MeshRenderer>().material = amberCoreMat;

            // Ember fragments
            int fragCount = 3 + Mathf.FloorToInt(random() * 3);
            for (int i = 0; i < fragCount; i++)
            {
                float a = random() * Mathf.PI * 2f;
                float d = 0.18f + random() * 0.28f;
                float s = 0.03f + random() * 0.07f;

                GameObject frag = new GameObject("EmberFrag");
                frag.transform.SetParent(ember.transform, false);
                frag.transform.localPosition = new Vector3(
                    Mathf.Cos(a) * d,
                    -0.08f + random() * 0.08f,
                    Mathf.Sin(a) * d
                );

                Mesh tet = BuildTetrahedron(s);
                frag.AddComponent<MeshFilter>().mesh = tet;
                frag.AddComponent<MeshRenderer>().material = amberFragMat;
            }
        }

        // ──────────────────────────────────────────
        //  Background floating rocks
        // ──────────────────────────────────────────
        private void BuildBackgroundRocks(Transform parent)
        {
            for (int i = 0; i < bgRockCount; i++)
            {
                float size = 0.3f + random() * 0.8f;
                float angle = random() * Mathf.PI * 2f;
                float dist = 5f + random() * 6f;

                GameObject rock = new GameObject("BgRock");
                rock.transform.SetParent(parent, false);
                rock.transform.localPosition = new Vector3(
                    Mathf.Cos(angle) * dist,
                    3f + random() * 6f,
                    Mathf.Sin(angle) * dist * 0.7f
                );
                rock.transform.localRotation = Quaternion.Euler(
                    random() * 30f,
                    random() * 360f,
                    random() * 20f
                );

                Mesh rockMesh = BuildFloatingRock(size);
                rock.AddComponent<MeshFilter>().mesh = rockMesh;
                Material mat = new Material(bgRockMat);
                mat.color = MathUtils.HslToRgb(0.58f, 0.15f, 0.25f + random() * 0.2f);
                rock.AddComponent<MeshRenderer>().material = mat;
            }
        }

        // ──────────────────────────────────────────
        //  Foreground fragments
        // ──────────────────────────────────────────
        private void BuildForegroundFragments(Transform parent)
        {
            for (int i = 0; i < fgFragmentCount; i++)
            {
                float size = 0.15f + random() * 0.55f;

                GameObject frag = new GameObject("FgFragment");
                frag.transform.SetParent(parent, false);
                frag.transform.localPosition = new Vector3(
                    (random() - 0.5f) * 7f,
                    -4f - random() * 3.5f,
                    (random() - 0.5f) * 4f
                );
                frag.transform.localRotation = Quaternion.Euler(
                    random() * 120f,
                    random() * 360f,
                    random() * 60f
                );

                Mesh tet = BuildTetrahedron(size);
                frag.AddComponent<MeshFilter>().mesh = tet;
                Material mat = new Material(fgFragMat);
                mat.color = MathUtils.HslToRgb(0.57f, 0.2f, 0.2f + random() * 0.22f);
                frag.AddComponent<MeshRenderer>().material = mat;
            }
        }

        // ──────────────────────────────────────────
        //  Fracture line
        // ──────────────────────────────────────────
        private void BuildFractureLine(Transform parent)
        {
            float angle = random() * Mathf.PI * 2f;
            float len = 0.8f + random() * 2.2f;
            Vector3 start = new Vector3(
                (random() - 0.5f) * 6f,
                0,
                (random() - 0.5f) * 3.5f
            );

            GameObject line = new GameObject("FractureLine");
            line.transform.SetParent(parent, false);
            LineRenderer lr = line.AddComponent<LineRenderer>();
            lr.positionCount = 2;
            lr.SetPosition(0, start);
            lr.SetPosition(1, start + new Vector3(Mathf.Cos(angle) * len, 0, Mathf.Sin(angle) * len));
            lr.startWidth = 0.015f;
            lr.endWidth = 0.01f;
            lr.material = fractureLineMat;
            lr.useWorldSpace = false;
        }

        // ──────────────────────────────────────────
        //  Primitive mesh builders
        // ──────────────────────────────────────────
        private Mesh BuildCone(float radius, float height, int sides)
        {
            Mesh m = new Mesh();
            Vector3[] verts = new Vector3[sides + 2];
            int[] tris = new int[sides * 6];

            verts[0] = new Vector3(0, height / 2f, 0); // top
            verts[1] = new Vector3(0, -height / 2f, 0); // bottom

            for (int i = 0; i < sides; i++)
            {
                float a = (float)i / sides * Mathf.PI * 2f;
                verts[2 + i] = new Vector3(Mathf.Cos(a) * radius, -height / 2f, Mathf.Sin(a) * radius);
            }

            for (int i = 0; i < sides; i++)
            {
                int next = 2 + (i + 1) % sides;
                int cur = 2 + i;
                tris[i * 6 + 0] = 0; tris[i * 6 + 1] = cur; tris[i * 6 + 2] = next;
                tris[i * 6 + 3] = 1; tris[i * 6 + 4] = next; tris[i * 6 + 5] = cur;
            }

            m.vertices = verts;
            m.triangles = tris;
            m.RecalculateNormals();
            return m;
        }

        private Mesh BuildTetrahedron(float size)
        {
            Mesh m = new Mesh();
            float a = size * 0.7f;
            Vector3[] verts =
            {
                new Vector3(0, a, 0),
                new Vector3(a, -a * 0.5f, a * 0.577f),
                new Vector3(-a, -a * 0.5f, a * 0.577f),
                new Vector3(0, -a * 0.5f, -a * 0.577f),
            };
            int[] tris =
            {
                0, 1, 2,
                0, 2, 3,
                0, 3, 1,
                1, 3, 2,
            };
            m.vertices = verts;
            m.triangles = tris;
            m.RecalculateNormals();
            return m;
        }

        private Mesh BuildIcosahedron(float radius)
        {
            Mesh m = new Mesh();
            float t = (1f + Mathf.Sqrt(5f)) / 2f;
            Vector3[] baseVerts =
            {
                new Vector3(-1,  t,  0).normalized * radius,
                new Vector3( 1,  t,  0).normalized * radius,
                new Vector3(-1, -t,  0).normalized * radius,
                new Vector3( 1, -t,  0).normalized * radius,
                new Vector3( 0, -1,  t).normalized * radius,
                new Vector3( 0,  1,  t).normalized * radius,
                new Vector3( 0, -1, -t).normalized * radius,
                new Vector3( 0,  1, -t).normalized * radius,
                new Vector3( t,  0, -1).normalized * radius,
                new Vector3( t,  0,  1).normalized * radius,
                new Vector3(-t,  0, -1).normalized * radius,
                new Vector3(-t,  0,  1).normalized * radius,
            };
            int[] baseTris =
            {
                0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11,
                1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
                3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9,
                4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1,
            };
            m.vertices = baseVerts;
            m.triangles = baseTris;
            m.RecalculateNormals();
            return m;
        }

        private Mesh BuildFloatingRock(float size)
        {
            int segs = 8;
            int levels = 3;
            float[][] profile = {
                new[] { 0f, 0.9f },
                new[] { -0.4f * size, 0.6f },
                new[] { -1.0f * size, 0.08f },
            };

            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();

            for (int l = 0; l < levels; l++)
            {
                float y = profile[l][0];
                float r = profile[l][1] * size;
                for (int i = 0; i < segs; i++)
                {
                    float a = (float)i / segs * Mathf.PI * 2f;
                    float jr = r * (0.8f + random() * 0.4f);
                    verts.Add(new Vector3(Mathf.Cos(a) * jr, y + random() * 0.06f - 0.03f, Mathf.Sin(a) * jr));
                }
            }

            for (int l = 0; l < levels - 1; l++)
            {
                for (int i = 0; i < segs; i++)
                {
                    int a = l * segs + i;
                    int b = l * segs + (i + 1) % segs;
                    int c = (l + 1) * segs + i;
                    int d = (l + 1) * segs + (i + 1) % segs;
                    tris.AddRange(new[] { a, c, b, b, c, d });
                }
            }

            // Bottom tip
            int tip = verts.Count;
            verts.Add(new Vector3(0, profile[2][0] - 0.15f * size, 0));
            int lr = (levels - 1) * segs;
            for (int i = 0; i < segs; i++)
                tris.AddRange(new[] { tip, lr + (i + 1) % segs, lr + i });

            // Top cap
            int top = verts.Count;
            verts.Add(new Vector3(0, profile[0][0] + 0.03f, 0));
            for (int i = 0; i < segs; i++)
                tris.AddRange(new[] { top, i, (i + 1) % segs });

            Mesh m = new Mesh { name = "FloatingRock" };
            m.SetVertices(verts);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            return m;
        }

        // ──────────────────────────────────────────
        //  Material helpers
        // ──────────────────────────────────────────
        private static Material NewMat(Shader s, uint hexColor, float roughness = 0.5f, float metallic = 0f,
            uint emissive = 0, float emissiveIntensity = 0f)
        {
            Material mat = new Material(s) { color = MathUtils.HexToColor(hexColor) };
            mat.SetFloat("_Glossiness", 1f - roughness);
            mat.SetFloat("_Metallic", metallic);
            if (emissive != 0)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", MathUtils.HexToColor(emissive) * emissiveIntensity);
            }
            return mat;
        }

        private static Material NewMatHSL(Shader s, float h, float sat, float l,
            float roughness = 0.5f, float metallic = 0f)
        {
            Material mat = new Material(s) { color = MathUtils.HslToRgb(h, sat, l) };
            mat.SetFloat("_Glossiness", 1f - roughness);
            mat.SetFloat("_Metallic", metallic);
            return mat;
        }
    }
}
