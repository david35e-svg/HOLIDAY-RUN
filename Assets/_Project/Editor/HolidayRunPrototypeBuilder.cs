#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HolidayRun.EditorTools
{
    public static class HolidayRunPrototypeBuilder
    {
        private const string Root = "Assets/_Project";
        private const string PrefabFolder = Root + "/Prefabs/Generated";
        private const string SceneFolder = Root + "/Scenes";

        [MenuItem("HOLIDAY RUN/Build Playable Prototype Scene")]
        public static void BuildPrototype()
        {
            EnsureFolders();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var managerObject = new GameObject("GameManager");
            var manager = managerObject.AddComponent<GameManager>();
            var managerSerialized = new SerializedObject(manager);
            managerSerialized.FindProperty("initialState").enumValueIndex = (int)GameState.Playing;
            managerSerialized.ApplyModifiedPropertiesWithoutUndo();

            GameObject trackPrefab = CreateTrackPrefab();
            var trackObject = new GameObject("TrackSpawner");
            var trackSpawner = trackObject.AddComponent<TrackSpawner>();
            var trackSerialized = new SerializedObject(trackSpawner);
            trackSerialized.FindProperty("segmentPrefabs").arraySize = 1;
            trackSerialized.FindProperty("segmentPrefabs").GetArrayElementAtIndex(0).objectReferenceValue = trackPrefab.GetComponent<TrackSegment>();
            trackSerialized.FindProperty("segmentsAhead").intValue = 6;
            trackSerialized.FindProperty("segmentsBehind").intValue = 1;
            trackSerialized.ApplyModifiedPropertiesWithoutUndo();

            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 1f, 2f);
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            var characterController = player.AddComponent<CharacterController>();
            characterController.height = 2f;
            characterController.radius = 0.45f;
            player.AddComponent<PlayerRunnerController>();
            player.AddComponent<RunnerMotor>();

            trackSerialized = new SerializedObject(trackSpawner);
            trackSerialized.FindProperty("player").objectReferenceValue = player.transform;
            trackSerialized.ApplyModifiedPropertiesWithoutUndo();

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 65f;
            cameraObject.AddComponent<AudioListener>();
            var follow = cameraObject.AddComponent<FollowCamera>();
            var followSerialized = new SerializedObject(follow);
            followSerialized.FindProperty("target").objectReferenceValue = player.transform;
            followSerialized.ApplyModifiedPropertiesWithoutUndo();
            cameraObject.transform.position = new Vector3(0f, 5f, -6f);

            var scoreObject = new GameObject("RunScore");
            var score = scoreObject.AddComponent<RunScore>();
            var scoreSerialized = new SerializedObject(score);
            scoreSerialized.FindProperty("player").objectReferenceValue = player.transform;
            scoreSerialized.ApplyModifiedPropertiesWithoutUndo();

            var difficultyObject = new GameObject("DifficultyDirector");
            var difficulty = difficultyObject.AddComponent<DifficultyDirector>();
            var difficultySerialized = new SerializedObject(difficulty);
            difficultySerialized.FindProperty("runner").objectReferenceValue = player.GetComponent<PlayerRunnerController>();
            difficultySerialized.ApplyModifiedPropertiesWithoutUndo();

            CreateDemoCoin(new Vector3(0f, 1f, 12f));
            CreateDemoCoin(new Vector3(-2.5f, 1f, 18f));
            CreateDemoObstacle(new Vector3(2.5f, 1f, 24f));

            string scenePath = SceneFolder + "/Prototype.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            AddSceneToBuildSettings(scenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("HOLIDAY RUN", "Prototype scene created. Press Play to test. Use WASD/arrows/space, or swipe on a touch device.", "OK");
        }

        private static GameObject CreateTrackPrefab()
        {
            GameObject track = GameObject.CreatePrimitive(PrimitiveType.Cube);
            track.name = "TrackSegment_30m";
            track.transform.localScale = new Vector3(8f, 0.5f, 30f);
            track.GetComponent<Renderer>().sharedMaterial = CreateMaterial("TrackMaterial", new Color(0.22f, 0.25f, 0.30f));
            track.AddComponent<TrackSegment>();
            var serialized = new SerializedObject(track.GetComponent<TrackSegment>());
            serialized.FindProperty("length").floatValue = 30f;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            string path = PrefabFolder + "/TrackSegment_30m.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(track, path);
            Object.DestroyImmediate(track);
            return prefab;
        }

        private static void CreateDemoCoin(Vector3 position)
        {
            GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            coin.name = "DemoCoin";
            coin.transform.position = position;
            coin.transform.localScale = Vector3.one * 0.45f;
            coin.GetComponent<Renderer>().sharedMaterial = CreateMaterial("CoinMaterial", new Color(1f, 0.72f, 0.12f));
            var collider = coin.GetComponent<SphereCollider>();
            collider.isTrigger = true;
            coin.AddComponent<CoinCollectible>();
        }

        private static void CreateDemoObstacle(Vector3 position)
        {
            GameObject obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obstacle.name = "DemoObstacle";
            obstacle.transform.position = position;
            obstacle.transform.localScale = new Vector3(1.4f, 2f, 1f);
            obstacle.GetComponent<Renderer>().sharedMaterial = CreateMaterial("ObstacleMaterial", new Color(0.75f, 0.18f, 0.16f));
            obstacle.GetComponent<BoxCollider>().isTrigger = true;
            obstacle.AddComponent<Obstacle>();
        }

        private static Material CreateMaterial(string name, Color color)
        {
            string path = PrefabFolder + "/" + name + ".mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { name = name, color = color };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets/_Project/Prefabs", "Generated");
            EnsureFolder("Assets/_Project", "Scenes");
        }

        private static void EnsureFolder(string parent, string child)
        {
            string path = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(parent, child);
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!scenes.Exists(s => s.path == scenePath))
                scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
#endif
