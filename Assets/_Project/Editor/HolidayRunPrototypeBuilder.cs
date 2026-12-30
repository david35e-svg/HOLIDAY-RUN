using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace HolidayRun.EditorTools
{
    /// <summary>
    /// Generates the prototype scene and its greybox prefabs from simple shapes.
    /// Running it again overwrites everything under Prefabs/Generated and the Prototype scene.
    /// </summary>
    public static class HolidayRunPrototypeBuilder
    {
        private const string PrefabFolder = "Assets/_Project/Prefabs/Generated";
        private const string ScenePath = "Assets/_Project/Scenes/Prototype.unity";
        private const float SegmentLength = 30f;

        private static Material stone, line, wallA, wallB, roof, window, blue, white, gold, flame, clay, wood, skin, shirt, pants, bubble;

        [MenuItem("HOLIDAY RUN/Rebuild Prototype Scene")]
        public static void BuildPrototype()
        {
            Directory.CreateDirectory(PrefabFolder);
            AssetDatabase.Refresh();
            CreateMaterials();
            ConfigurePlayer();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var game = new GameObject("GameManager").AddComponent<GameManager>();
            PlayerRunnerController player = CreatePlayer();

            var track = new GameObject("Track").AddComponent<TrackSpawner>();
            SetArray(track, "segmentPrefabs", CreateSegment(0), CreateSegment(1), CreateSegment(2));

            var course = new GameObject("Course").AddComponent<CourseSpawner>();
            Set(course, "lowPrefab", CreateLow());
            Set(course, "highPrefab", CreateHigh());
            Set(course, "fullPrefab", CreateFull());
            Set(course, "coinPrefab", CreateCoin());
            SetArray(course, "powerUpPrefabs",
                CreatePowerUp("Shield", new Color(0.3f, 0.75f, 1f)), CreatePowerUp("Magnet", new Color(1f, 0.3f, 0.3f)),
                CreatePowerUp("Speed", new Color(0.4f, 1f, 0.4f)), CreatePowerUp("Score", new Color(0.85f, 0.45f, 1f)));

            var sound = new GameObject("Audio", typeof(AudioSource)).AddComponent<AudioService>();
            var director = new GameObject("RunDirector").AddComponent<RunDirector>();
            Set(director, "game", game);
            Set(director, "player", player);
            Set(director, "course", course);
            Set(director, "track", track);
            Set(director, "sound", sound);

            var ui = new GameObject("UI").AddComponent<GameUI>();
            Set(ui, "game", game);
            Set(ui, "run", director);

            CreateCamera(player.transform);
            CreateLighting();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("HOLIDAY RUN: prototype scene is ready. Press Play.");
        }

        [MenuItem("HOLIDAY RUN/Build Windows Test Version")]
        public static void BuildWindows()
        {
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/Windows/HolidayRun.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Windows build failed: " + report.summary.result);
        }

        [MenuItem("HOLIDAY RUN/Build Android Test Version")]
        public static void BuildAndroid()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new BuildFailedException("Android Build Support is not installed. Add it in Unity Hub > Installs > Add modules.");

            ConfigurePlayer();
            EditorUserBuildSettings.buildAppBundle = false;
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/Android/HolidayRun.apk",
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Android build failed: " + report.summary.result);
        }

        /// <summary>Browser version. Also the way to play on an iPhone without a Mac.</summary>
        [MenuItem("HOLIDAY RUN/Build Web Test Version")]
        public static void BuildWeb()
        {
            ConfigurePlayer();
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/Web",
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Web build failed: " + report.summary.result);
        }

        private static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "Holiday Run";
            PlayerSettings.productName = "HOLIDAY RUN";
            // Can still be changed freely, until the first upload to a store.
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.holidayrun.game");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.holidayrun.game");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 540;
            PlayerSettings.defaultScreenHeight = 960;
            PlayerSettings.resizableWindow = true;
            // Many current phones only run 64-bit apps, which Unity builds through IL2CPP.
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.WebGL.template = "PROJECT:HolidayRun";
            // The fallback lets any web host serve the compressed files without special headers.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
        }

        private static PlayerRunnerController CreatePlayer()
        {
            var root = new GameObject("Player");
            Transform body = Empty("Body", root.transform, Vector3.zero);
            Shape(PrimitiveType.Capsule, body, new Vector3(0f, 1.05f, 0f), new Vector3(0.55f, 0.42f, 0.4f), shirt);
            Shape(PrimitiveType.Sphere, body, new Vector3(0f, 1.62f, 0f), Vector3.one * 0.46f, skin);
            Shape(PrimitiveType.Sphere, body, new Vector3(0f, 1.76f, -0.05f), new Vector3(0.36f, 0.2f, 0.36f), blue);
            Transform leftLeg = Limb(body, "LeftLeg", new Vector3(-0.15f, 0.75f, 0f), 0.7f, 0.2f, pants);
            Transform rightLeg = Limb(body, "RightLeg", new Vector3(0.15f, 0.75f, 0f), 0.7f, 0.2f, pants);
            Transform leftArm = Limb(body, "LeftArm", new Vector3(-0.36f, 1.3f, 0f), 0.55f, 0.15f, skin);
            Transform rightArm = Limb(body, "RightArm", new Vector3(0.36f, 1.3f, 0f), 0.55f, 0.15f, skin);
            GameObject shield = Shape(PrimitiveType.Sphere, root.transform, new Vector3(0f, 0.95f, 0f), Vector3.one * 2.2f, bubble);

            var player = root.AddComponent<PlayerRunnerController>();
            Set(player, "body", body);
            Set(player, "leftLeg", leftLeg);
            Set(player, "rightLeg", rightLeg);
            Set(player, "leftArm", leftArm);
            Set(player, "rightArm", rightArm);
            Set(player, "shieldBubble", shield);
            return player;
        }

        private static Transform Limb(Transform parent, string name, Vector3 joint, float length, float width, Material material)
        {
            Transform pivot = Empty(name, parent, joint);
            Shape(PrimitiveType.Capsule, pivot, new Vector3(0f, -length * 0.5f, 0f), new Vector3(width, length * 0.5f, width), material);
            return pivot;
        }

        private static TrackSegment CreateSegment(int variant)
        {
            var root = new GameObject("Street_" + variant);
            Transform t = root.transform;
            float middle = SegmentLength * 0.5f;
            Shape(PrimitiveType.Cube, t, new Vector3(0f, -0.25f, middle), new Vector3(8.4f, 0.5f, SegmentLength), stone);
            for (int side = -1; side <= 1; side += 2)
            {
                Shape(PrimitiveType.Cube, t, new Vector3(side * 1.25f, 0.01f, middle), new Vector3(0.06f, 0.02f, SegmentLength), line);
                Shape(PrimitiveType.Cube, t, new Vector3(side * 5.2f, 0f, middle), new Vector3(2f, 0.4f, SegmentLength), line);
                for (int i = 0; i < 3; i++)
                {
                    float height = 5f + (i * 7 + variant * 5 + (side + 1) * 2) % 4;
                    House(t, side, 5f + i * 10f, height, (i + variant) % 2 == 0 ? wallA : wallB);
                }
                Menorah(t, new Vector3(side * 5f, 0.2f, 10f + variant * 4f + side * 3f));
            }
            // A string of blue and white flags across the street.
            for (int i = 0; i < 9; i++)
            {
                float x = -6f + i * 1.5f;
                float sag = 5.6f + x * x * 0.03f;
                Shape(PrimitiveType.Cube, t, new Vector3(x, sag, 20f), new Vector3(0.5f, 0.6f, 0.04f), i % 2 == 0 ? blue : white);
            }

            var segment = root.AddComponent<TrackSegment>();
            var serialized = new SerializedObject(segment);
            serialized.FindProperty("length").floatValue = SegmentLength;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return SavePrefab(root).GetComponent<TrackSegment>();
        }

        private static void House(Transform parent, int side, float z, float height, Material wall)
        {
            Transform house = Empty("House", parent, new Vector3(side * 8.7f, 0f, z));
            Shape(PrimitiveType.Cube, house, new Vector3(0f, height * 0.5f, 0f), new Vector3(5f, height, 9.4f), wall);
            Shape(PrimitiveType.Cube, house, new Vector3(0f, height + 0.15f, 0f), new Vector3(5.4f, 0.3f, 9.8f), roof);
            for (float y = 2f; y < height - 1f; y += 2.2f)
                for (int i = -1; i <= 1; i++)
                    Shape(PrimitiveType.Cube, house, new Vector3(-side * 2.52f, y, i * 2.8f), new Vector3(0.08f, 1.2f, 1f), window);
        }

        // Hanukkah menorah: eight candles and a raised shamash in the middle.
        private static void Menorah(Transform parent, Vector3 position)
        {
            Transform menorah = Empty("Menorah", parent, position);
            Shape(PrimitiveType.Cylinder, menorah, new Vector3(0f, 0.1f, 0f), new Vector3(0.7f, 0.1f, 0.7f), gold);
            Shape(PrimitiveType.Cube, menorah, new Vector3(0f, 0.85f, 0f), new Vector3(0.12f, 1.5f, 0.12f), gold);
            Shape(PrimitiveType.Cube, menorah, new Vector3(0f, 1.3f, 0f), new Vector3(1.9f, 0.1f, 0.12f), gold);
            for (int i = -4; i <= 4; i++)
            {
                float y = i == 0 ? 1.8f : 1.5f;
                Shape(PrimitiveType.Cube, menorah, new Vector3(i * 0.22f, y, 0f), new Vector3(0.09f, 0.35f, 0.09f), white);
                Shape(PrimitiveType.Sphere, menorah, new Vector3(i * 0.22f, y + 0.28f, 0f), new Vector3(0.13f, 0.22f, 0.13f), flame);
            }
        }

        private static GameObject CreateLow() // oil jugs: jump
        {
            var root = new GameObject("Low_OilJugs");
            for (int i = -1; i <= 1; i++)
            {
                Transform jug = Empty("Jug", root.transform, new Vector3(i * 0.68f, 0f, 0f));
                Shape(PrimitiveType.Sphere, jug, new Vector3(0f, 0.35f, 0f), new Vector3(0.66f, 0.7f, 0.66f), clay);
                Shape(PrimitiveType.Cylinder, jug, new Vector3(0f, 0.74f, 0f), new Vector3(0.24f, 0.12f, 0.24f), clay);
                Shape(PrimitiveType.Cylinder, jug, new Vector3(0f, 0.87f, 0f), new Vector3(0.32f, 0.03f, 0.32f), gold);
            }
            return SavePrefab(root);
        }

        private static GameObject CreateHigh() // banner: slide
        {
            var root = new GameObject("High_Banner");
            for (int side = -1; side <= 1; side += 2)
                Shape(PrimitiveType.Cube, root.transform, new Vector3(side * 1.1f, 1.35f, 0f), new Vector3(0.12f, 2.7f, 0.12f), wood);
            Shape(PrimitiveType.Cube, root.transform, new Vector3(0f, 1.95f, 0f), new Vector3(2.2f, 1.4f, 0.16f), blue);
            Shape(PrimitiveType.Cube, root.transform, new Vector3(0f, 1.4f, 0f), new Vector3(2.2f, 0.14f, 0.18f), white);
            Shape(PrimitiveType.Cube, root.transform, new Vector3(0f, 2.5f, 0f), new Vector3(2.2f, 0.14f, 0.18f), white);
            return SavePrefab(root);
        }

        private static GameObject CreateFull() // giant dreidel: change lane
        {
            var root = new GameObject("Full_Dreidel");
            Shape(PrimitiveType.Cube, root.transform, new Vector3(0f, 1.6f, 0f), new Vector3(1.5f, 1.4f, 1.1f), blue);
            Shape(PrimitiveType.Cube, root.transform, new Vector3(0f, 1.6f, 0f), new Vector3(1.56f, 0.12f, 1.16f), gold);
            // The point is built from shrinking steps.
            for (int i = 0; i < 4; i++)
            {
                float size = 1.25f - i * 0.3f;
                Shape(PrimitiveType.Cube, root.transform, new Vector3(0f, 0.8f - i * 0.2f, 0f), new Vector3(size, 0.21f, size * 0.75f), i % 2 == 0 ? white : blue);
            }
            Shape(PrimitiveType.Cylinder, root.transform, new Vector3(0f, 2.6f, 0f), new Vector3(0.24f, 0.32f, 0.24f), wood);
            // Raised letter shin, so the front reads as a dreidel.
            Shape(PrimitiveType.Cube, root.transform, new Vector3(0f, 1.36f, -0.58f), new Vector3(0.74f, 0.13f, 0.08f), gold);
            for (int i = -1; i <= 1; i++)
                Shape(PrimitiveType.Cube, root.transform, new Vector3(i * 0.305f, 1.65f, -0.58f), new Vector3(0.13f, 0.6f, 0.08f), gold);
            return SavePrefab(root);
        }

        private static GameObject CreateCoin()
        {
            var root = new GameObject("Coin");
            GameObject disc = Shape(PrimitiveType.Cylinder, root.transform, Vector3.zero, new Vector3(0.62f, 0.05f, 0.62f), gold);
            disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            root.AddComponent<Spinner>();
            return SavePrefab(root);
        }

        private static GameObject CreatePowerUp(string name, Color color)
        {
            var root = new GameObject("PowerUp_" + name);
            Material material = Glow("PowerUp" + name, color, 1.5f);
            Shape(PrimitiveType.Cube, root.transform, Vector3.zero, Vector3.one * 0.6f, material)
                .transform.localRotation = Quaternion.Euler(45f, 35f, 0f);
            Shape(PrimitiveType.Cube, root.transform, new Vector3(0f, -0.95f, 0f), new Vector3(1.3f, 0.03f, 1.3f), material);
            root.AddComponent<Spinner>();
            return SavePrefab(root);
        }

        private static void CreateCamera(Transform target)
        {
            var item = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            item.transform.SetPositionAndRotation(new Vector3(0f, 4.3f, -6.2f), Quaternion.Euler(17f, 0f, 0f));
            var camera = item.GetComponent<Camera>();
            camera.fieldOfView = 68f;
            camera.farClipPlane = 140f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = NightSky;
            Set(item.AddComponent<FollowCamera>(), "target", target);
        }

        private static readonly Color NightSky = new Color(0.09f, 0.11f, 0.29f);

        private static void CreateLighting()
        {
            var light = new GameObject("Moon", typeof(Light)).GetComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.85f, 0.88f, 1f);
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(50f, 25f, 0f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.42f, 0.42f, 0.62f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 45f;
            RenderSettings.fogEndDistance = 105f;
            RenderSettings.fogColor = NightSky;
        }

        private static void CreateMaterials()
        {
            stone = Lit("Stone", new Color(0.46f, 0.44f, 0.55f));
            line = Lit("Pavement", new Color(0.7f, 0.66f, 0.68f));
            wallA = Lit("WallSand", new Color(0.8f, 0.62f, 0.45f));
            wallB = Lit("WallRose", new Color(0.7f, 0.45f, 0.45f));
            roof = Lit("Roof", new Color(0.35f, 0.2f, 0.28f));
            blue = Lit("FestiveBlue", new Color(0.12f, 0.35f, 0.9f));
            white = Lit("White", new Color(0.95f, 0.95f, 1f));
            clay = Lit("Clay", new Color(0.85f, 0.4f, 0.2f));
            wood = Lit("Wood", new Color(0.5f, 0.32f, 0.18f));
            skin = Lit("Skin", new Color(0.93f, 0.7f, 0.52f));
            shirt = Lit("Shirt", new Color(0.95f, 0.35f, 0.25f));
            pants = Lit("Pants", new Color(0.16f, 0.2f, 0.42f));
            gold = Glow("Gold", new Color(1f, 0.72f, 0.15f), 0.45f);
            window = Glow("Window", new Color(1f, 0.8f, 0.4f), 1.1f);
            flame = Glow("Flame", new Color(1f, 0.6f, 0.15f), 2f);
            bubble = Lit("ShieldBubble", new Color(0.4f, 0.8f, 1f, 0.25f));
            bubble.SetFloat("_Surface", 1f);
            bubble.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            bubble.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            bubble.SetFloat("_ZWrite", 0f);
            bubble.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            bubble.SetOverrideTag("RenderType", "Transparent");
            bubble.renderQueue = (int)RenderQueue.Transparent;
        }

        private static Material Lit(string name, Color color)
        {
            string path = PrefabFolder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0.2f);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material Glow(string name, Color color, float strength)
        {
            Material material = Lit(name, color);
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            material.SetColor("_EmissionColor", color * strength);
            return material;
        }

        private static Transform Empty(string name, Transform parent, Vector3 position)
        {
            Transform item = new GameObject(name).transform;
            item.SetParent(parent, false);
            item.localPosition = position;
            return item;
        }

        // Collisions are calculated in CourseCollision, so no shape needs a physics collider.
        private static GameObject Shape(PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            Object.DestroyImmediate(item.GetComponent<Collider>());
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = scale;
            item.GetComponent<Renderer>().sharedMaterial = material;
            return item;
        }

        private static GameObject SavePrefab(GameObject item)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(item, PrefabFolder + "/" + item.name + ".prefab");
            Object.DestroyImmediate(item);
            return prefab;
        }

        private static void Set(Object owner, string field, Object value)
        {
            var serialized = new SerializedObject(owner);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray(Object owner, string field, params Object[] values)
        {
            var serialized = new SerializedObject(owner);
            SerializedProperty array = serialized.FindProperty(field);
            array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
