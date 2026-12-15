using System.IO;
using Combat.Effects;
using Demo;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Combat.Effects.Editor
{
    public static class HitEffectDemoSetup
    {
        private const string MenuPath = "Tools/Hit Effect Sparks/Build Demo Scene & Assets";
        private const string MaterialsFolder = "Assets/Materials";
        private const string PrefabsFolder = "Assets/Prefabs";
        private const string ConfigsFolder = "Assets/Configs";
        private const string ScenesFolder = "Assets/Scenes";

        private const string SparkMaterialPath = "Assets/Materials/MAT_SparkAdditive.mat";
        private const string DefaultHitMaterialPath = "Assets/Materials/MAT_DefaultHit.mat";
        private const string MetalTargetMaterialPath = "Assets/Materials/MAT_MetalTarget.mat";
        private const string DefaultTargetMaterialPath = "Assets/Materials/MAT_DefaultTarget.mat";

        private const string MetalSparksPrefabPath = "Assets/Prefabs/VFX_HitSparks_Metal.prefab";
        private const string DefaultHitPrefabPath = "Assets/Prefabs/VFX_HitDefault.prefab";
        private const string ConfigAssetPath = "Assets/Configs/DefaultHitEffectConfig.asset";
        private const string MainScenePath = "Assets/Scenes/MainScene.unity";

        private const string UrpParticlesUnlitShader = "Universal Render Pipeline/Particles/Unlit";
        private const string FallbackParticlesShader = "Particles/Standard Unlit";
        private const string UrpLitShader = "Universal Render Pipeline/Lit";
        private const string FallbackLitShader = "Standard";

        private const string BaseColorProperty = "_BaseColor";
        private const string SurfaceProperty = "_Surface";
        private const string BlendProperty = "_Blend";
        private const string MetallicProperty = "_Metallic";
        private const string SmoothnessProperty = "_Smoothness";

        private const float TransparentSurfaceValue = 1f;
        private const float AdditiveBlendValue = 2f;
        private const float AlphaBlendValue = 0f;

        private const float SparkDuration = 0.5f;
        private const float SparkMinLifetime = 0.15f;
        private const float SparkMaxLifetime = 0.35f;
        private const float SparkMinSpeed = 4.5f;
        private const float SparkMaxSpeed = 9.5f;
        private const float SparkMinSize = 0.05f;
        private const float SparkMaxSize = 0.12f;
        private const float SparkGravity = 1.6f;
        private const float SparkConeAngle = 42f;
        private const float SparkConeRadius = 0.03f;
        private const float SparkVelocityScale = 0.08f;
        private const float SparkLengthScale = 1.5f;
        private const short SparkBurstMinCount = 24;
        private const short SparkBurstMaxCount = 36;

        private const float DefaultHitDuration = 0.35f;
        private const float DefaultHitMinLifetime = 0.12f;
        private const float DefaultHitMaxLifetime = 0.25f;
        private const float DefaultHitMinSpeed = 1.5f;
        private const float DefaultHitMaxSpeed = 3.5f;
        private const float DefaultHitMinSize = 0.08f;
        private const float DefaultHitMaxSize = 0.18f;
        private const short DefaultHitBurstCount = 12;

        private const string CompletionLog = "[HitEffectDemoSetup] Demo assets and MainScene generated successfully. Open Assets/Scenes/MainScene.unity and enter Play Mode to test.";

        [MenuItem(MenuPath)]
        public static void BuildDemoAssetsAndScene()
        {
            EnsureFolderExists(MaterialsFolder);
            EnsureFolderExists(PrefabsFolder);
            EnsureFolderExists(ConfigsFolder);
            EnsureFolderExists(ScenesFolder);

            Material sparkMaterial = CreateParticleMaterial(SparkMaterialPath, new Color(1f, 0.72f, 0.2f, 1f), AdditiveBlendValue);
            Material defaultHitMaterial = CreateParticleMaterial(DefaultHitMaterialPath, new Color(0.85f, 0.85f, 0.85f, 0.85f), AlphaBlendValue);
            Material metalTargetMaterial = CreateSurfaceMaterial(MetalTargetMaterialPath, new Color(0.55f, 0.6f, 0.66f, 1f), 0.9f, 0.75f);
            Material defaultTargetMaterial = CreateSurfaceMaterial(DefaultTargetMaterialPath, new Color(0.65f, 0.58f, 0.5f, 1f), 0.05f, 0.25f);

            HitEffectInstance metalSparksPrefab = CreateMetalSparksPrefab(sparkMaterial);
            HitEffectInstance defaultHitPrefab = CreateDefaultHitPrefab(defaultHitMaterial);
            HitEffectConfig configAsset = CreateOrUpdateConfigAsset(defaultHitPrefab, metalSparksPrefab);

            CreateMainScene(configAsset, metalTargetMaterial, defaultTargetMaterial);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log(CompletionLog);
        }

        private static void EnsureFolderExists(string assetFolderPath)
        {
            if (AssetDatabase.IsValidFolder(assetFolderPath))
            {
                return;
            }

            string parentFolder = Path.GetDirectoryName(assetFolderPath)?.Replace("\\", "/");
            string newFolderName = Path.GetFileName(assetFolderPath);
            if (string.IsNullOrEmpty(parentFolder) == false && string.IsNullOrEmpty(newFolderName) == false)
            {
                AssetDatabase.CreateFolder(parentFolder, newFolderName);
            }
        }

        private static Material CreateParticleMaterial(string assetPath, Color tintColor, float blendMode)
        {
            Shader shader = Shader.Find(UrpParticlesUnlitShader) ?? Shader.Find(FallbackParticlesShader);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(assetPath);

            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, assetPath);
            }
            else
            {
                material.shader = shader;
            }

            material.SetColor(BaseColorProperty, tintColor);
            material.SetFloat(SurfaceProperty, TransparentSurfaceValue);
            material.SetFloat(BlendProperty, blendMode);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material CreateSurfaceMaterial(string assetPath, Color baseColor, float metallic, float smoothness)
        {
            Shader shader = Shader.Find(UrpLitShader) ?? Shader.Find(FallbackLitShader);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(assetPath);

            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, assetPath);
            }
            else
            {
                material.shader = shader;
            }

            material.SetColor(BaseColorProperty, baseColor);
            material.SetFloat(MetallicProperty, metallic);
            material.SetFloat(SmoothnessProperty, smoothness);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static HitEffectInstance CreateMetalSparksPrefab(Material sparkMaterial)
        {
            GameObject rootObject = new GameObject("VFX_HitSparks_Metal");
            ParticleSystem particleSystem = rootObject.AddComponent<ParticleSystem>();
            HitEffectInstance effectInstance = rootObject.AddComponent<HitEffectInstance>();

            ParticleSystem.MainModule main = particleSystem.main;
            main.duration = SparkDuration;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(SparkMinLifetime, SparkMaxLifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(SparkMinSpeed, SparkMaxSpeed);
            main.startSize = new ParticleSystem.MinMaxCurve(SparkMinSize, SparkMaxSize);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.95f, 0.7f, 1f), new Color(1f, 0.55f, 0.1f, 1f));
            main.gravityModifier = SparkGravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = particleSystem.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, SparkBurstMinCount, SparkBurstMaxCount) });

            ParticleSystem.ShapeModule shape = particleSystem.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = SparkConeAngle;
            shape.radius = SparkConeRadius;

            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleSystem.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient fadeGradient = new Gradient();
            fadeGradient.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(1f, 0.95f, 0.75f), 0f),
                    new GradientColorKey(new Color(1f, 0.45f, 0.05f), 0.65f),
                    new GradientColorKey(new Color(0.8f, 0.15f, 0f), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(1f, 0.6f),
                    new GradientAlphaKey(0f, 1f)
                });
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(fadeGradient);

            ParticleSystemRenderer renderer = rootObject.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = SparkVelocityScale;
            renderer.lengthScale = SparkLengthScale;
            renderer.sharedMaterial = sparkMaterial;

            SerializedObject serializedInstance = new SerializedObject(effectInstance);
            serializedInstance.FindProperty("rootParticleSystem").objectReferenceValue = particleSystem;
            serializedInstance.ApplyModifiedPropertiesWithoutUndo();

            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(rootObject, MetalSparksPrefabPath);
            Object.DestroyImmediate(rootObject);
            return savedPrefab.GetComponent<HitEffectInstance>();
        }

        private static HitEffectInstance CreateDefaultHitPrefab(Material defaultHitMaterial)
        {
            GameObject rootObject = new GameObject("VFX_HitDefault");
            ParticleSystem particleSystem = rootObject.AddComponent<ParticleSystem>();
            HitEffectInstance effectInstance = rootObject.AddComponent<HitEffectInstance>();

            ParticleSystem.MainModule main = particleSystem.main;
            main.duration = DefaultHitDuration;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(DefaultHitMinLifetime, DefaultHitMaxLifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(DefaultHitMinSpeed, DefaultHitMaxSpeed);
            main.startSize = new ParticleSystem.MinMaxCurve(DefaultHitMinSize, DefaultHitMaxSize);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = particleSystem.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, DefaultHitBurstCount) });

            ParticleSystem.ShapeModule shape = particleSystem.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = SparkConeRadius;

            ParticleSystemRenderer renderer = rootObject.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sharedMaterial = defaultHitMaterial;

            SerializedObject serializedInstance = new SerializedObject(effectInstance);
            serializedInstance.FindProperty("rootParticleSystem").objectReferenceValue = particleSystem;
            serializedInstance.ApplyModifiedPropertiesWithoutUndo();

            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(rootObject, DefaultHitPrefabPath);
            Object.DestroyImmediate(rootObject);
            return savedPrefab.GetComponent<HitEffectInstance>();
        }

        private static HitEffectConfig CreateOrUpdateConfigAsset(HitEffectInstance defaultPrefab, HitEffectInstance metalPrefab)
        {
            HitEffectConfig config = AssetDatabase.LoadAssetAtPath<HitEffectConfig>(ConfigAssetPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<HitEffectConfig>();
                AssetDatabase.CreateAsset(config, ConfigAssetPath);
            }

            SerializedObject serializedConfig = new SerializedObject(config);
            serializedConfig.FindProperty("defaultEffectPrefab").objectReferenceValue = defaultPrefab;

            SerializedProperty entriesProperty = serializedConfig.FindProperty("entries");
            entriesProperty.arraySize = 1;
            SerializedProperty metalEntry = entriesProperty.GetArrayElementAtIndex(0);
            metalEntry.FindPropertyRelative("surfaceType").enumValueIndex = (int)HitSurfaceType.Metal;
            metalEntry.FindPropertyRelative("effectPrefab").objectReferenceValue = metalPrefab;
            serializedConfig.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(config);
            return config;
        }

        private static void CreateMainScene(HitEffectConfig configAsset, Material metalMaterial, Material defaultMaterial)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                mainCamera.transform.position = new Vector3(0f, 1.8f, -5.5f);
                mainCamera.transform.LookAt(new Vector3(0f, 1.0f, 0f));
            }

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.position = Vector3.zero;

            GameObject metalTarget = CreateTargetCube("Target_Metal", new Vector3(-1.2f, 1.0f, 0f), HitSurfaceType.Metal, metalMaterial);
            CreateTargetCube("Target_Default", new Vector3(1.2f, 1.0f, 0f), HitSurfaceType.Default, defaultMaterial);

            GameObject spawnerObject = new GameObject("HitEffectSpawner");
            HitEffectSpawner spawner = spawnerObject.AddComponent<HitEffectSpawner>();
            SerializedObject serializedSpawner = new SerializedObject(spawner);
            serializedSpawner.FindProperty("effectConfig").objectReferenceValue = configAsset;
            serializedSpawner.ApplyModifiedPropertiesWithoutUndo();

            GameObject demoTriggerObject = new GameObject("CombatHitDemoTrigger");
            CombatHitDemoTrigger demoTrigger = demoTriggerObject.AddComponent<CombatHitDemoTrigger>();
            SerializedObject serializedTrigger = new SerializedObject(demoTrigger);
            serializedTrigger.FindProperty("hitEffectSpawner").objectReferenceValue = spawner;
            serializedTrigger.FindProperty("targetCamera").objectReferenceValue = mainCamera;
            serializedTrigger.ApplyModifiedPropertiesWithoutUndo();

            Selection.activeGameObject = metalTarget;
            EditorSceneManager.SaveScene(scene, MainScenePath);
        }

        private static GameObject CreateTargetCube(string objectName, Vector3 position, HitSurfaceType surfaceType, Material material)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = objectName;
            cube.transform.position = position;
            cube.transform.localScale = new Vector3(1.4f, 1.8f, 1.4f);

            Renderer renderer = cube.GetComponent<Renderer>();
            if (renderer != null && material != null)
            {
                renderer.sharedMaterial = material;
            }

            SurfaceMaterial surface = cube.AddComponent<SurfaceMaterial>();
            SerializedObject serializedSurface = new SerializedObject(surface);
            serializedSurface.FindProperty("surfaceType").enumValueIndex = (int)surfaceType;
            serializedSurface.ApplyModifiedPropertiesWithoutUndo();

            return cube;
        }
    }
}
