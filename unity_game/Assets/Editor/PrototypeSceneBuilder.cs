using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class PrototypeSceneBuilder
{
    private static readonly Color NightSky = new Color(0.012f, 0.025f, 0.06f);
    private static readonly Color NeonCyan = new Color(0.1f, 0.85f, 1f);
    private static readonly Color NeonPink = new Color(1f, 0.08f, 0.48f);
    private static readonly Dictionary<string, Material> Materials =
        new Dictionary<string, Material>();

    private const string HumanModelPath =
        "Assets/MoCapCentral/MC_Sample/Demo/Characters/MCUnity/Meshes/rig_MCUnity.fbx";
    private const string ResidentHumanModelPath =
        "Assets/Imported/Human/HumanM_Model.fbx";
    private const string ResidentPenguinModelPath =
        "Assets/Dypsloom/DypThePenguin/Demo/Characters/Models/Dyp.fbx";
    private const string PenguinMaterialPath =
        "Assets/Dypsloom/DypThePenguin/Demo/Material/Mat_penguin.mat";
    private const string NicePenguinMaterialPath =
        "Assets/Dypsloom/DypThePenguin/Demo/Material/Mat_nice_penguin.mat";
    private const string BadPenguinMaterialPath =
        "Assets/Dypsloom/DypThePenguin/Demo/Material/Mat_Bad_penguin.mat";

    private const string IdleAnimationPath =
        "Assets/Blink/Art/Animations/Animations_Starter_Pack/Movement/Idle.fbx";
    private const string WalkAnimationPath =
        "Assets/Imported/Human/HumanM@Walk01_Forward.fbx";
    private const string RunAnimationPath =
        "Assets/Blink/Art/Animations/Animations_Starter_Pack/Movement/RunForward.fbx";
    private const string JumpAnimationPath =
        "Assets/Blink/Art/Animations/Animations_Starter_Pack/Movement/Jumps.fbx";
    private const string RunningJumpAnimationPath =
        "Assets/Blink/Art/Animations/Animations_Starter_Pack/Movement/JumpWhileRunning.fbx";
    private const string FallingAnimationPath =
        "Assets/Blink/Art/Animations/Animations_Starter_Pack/Movement/FallingLoop.fbx";
    private const string PlayerControllerPath = "Assets/Animations/Player.controller";
    private const string MinimapTexturePath = "Assets/Settings/CityMinimap.renderTexture";

    private struct CharacterConfig
    {
        public string name;
        public string modelPath;
        public string materialPath;
        public string materialName;
        public bool isHumanoid;
        public float targetHeight;
    }

    private static readonly CharacterConfig[] CharacterTypes = new[]
    {
        new CharacterConfig { name = "MCUnity Mannequin", modelPath = HumanModelPath, isHumanoid = true, targetHeight = 1.8f },
        new CharacterConfig { name = "HumanM Citizen", modelPath = ResidentHumanModelPath, isHumanoid = true, targetHeight = 1.8f },
        new CharacterConfig { name = "Cyber Neon Cyan", modelPath = HumanModelPath, materialName = "Cyan", isHumanoid = true, targetHeight = 1.8f },
        new CharacterConfig { name = "Cyber Neon Pink", modelPath = HumanModelPath, materialName = "Pink", isHumanoid = true, targetHeight = 1.8f },
        new CharacterConfig { name = "Dyp Standard Penguin", modelPath = ResidentPenguinModelPath, materialPath = PenguinMaterialPath, isHumanoid = false, targetHeight = 1.3f },
        new CharacterConfig { name = "Shackled Nice Penguin", modelPath = ResidentPenguinModelPath, materialPath = NicePenguinMaterialPath, isHumanoid = false, targetHeight = 1.3f },
        new CharacterConfig { name = "Bad Combat Penguin", modelPath = ResidentPenguinModelPath, materialPath = BadPenguinMaterialPath, isHumanoid = false, targetHeight = 1.3f }
    };

    [MenuItem("TerlineT/Build City Prototype Scene")]
    public static void Build()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        ConfigureRenderPipeline();
        var playerAnimatorController = ConfigureCharacterAssets();

        var scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene, NewSceneMode.Single);
        System.IO.Directory.CreateDirectory("Assets/Materials");
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.45f, 0.52f, 0.65f);
        RenderSettings.fog = false;

        CreateMaterial("Ground", new Color(0.3f, 0.35f, 0.45f));
        CreateMaterial("Road", new Color(0.25f, 0.28f, 0.35f));
        CreateMaterial("RoadMarking", new Color(0.2f, 0.85f, 1f), true);
        CreateMaterial("BuildingDark", new Color(0.4f, 0.45f, 0.55f));
        CreateMaterial("BuildingLight", new Color(0.65f, 0.7f, 0.8f));
        CreateMaterial("Cyan", NeonCyan, true);
        CreateMaterial("Pink", NeonPink, true);
        CreateMaterial("CarBody", new Color(0.15f, 0.45f, 0.8f));
        CreateMaterial("CarGlass", new Color(0.15f, 0.65f, 0.85f), true);
        CreateMaterial("Tire", new Color(0.1f, 0.1f, 0.12f));

        BuildCity();
        BuildCityResidents(playerAnimatorController);
        var player = BuildPlayer(playerAnimatorController);
        var vehicle = BuildVehicle(player.transform);
        var camera = BuildCamera(player.transform);
        player.Initialize(camera);
        BuildLighting();
        BuildPostProcessing();
        BuildMobileHud(player.transform, vehicle.transform);

        PlayerSettings.productName = "TerlineT Cyber City";
        PlayerSettings.companyName = "TerlineT";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

        const string scenePath = "Assets/Scenes/CityPrototype.unity";
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };
        AssetDatabase.SaveAssets();
        Debug.Log("TerlineT cyberpunk city prototype scene created.");
    }

    public static void BuildAndValidate()
    {
        Build();
        Validate();
    }

    [MenuItem("TerlineT/Build WebGL")]
    public static void BuildAndExportWebGL()
    {
        Build();
        Validate();

        var previousCompression = PlayerSettings.WebGL.compressionFormat;
        try
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            const string outputDir = "Builds/unity";
            System.IO.Directory.CreateDirectory(outputDir);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/CityPrototype.unity" },
                locationPathName = outputDir,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                throw new System.InvalidOperationException(
                    $"WebGL build failed: {report.summary.result}");
            Debug.Log($"WebGL build succeeded: {outputDir}");
        }
        finally
        {
            PlayerSettings.WebGL.compressionFormat = previousCompression;
        }
    }

    [MenuItem("TerlineT/Validate City Prototype Scene")]
    public static void Validate()
    {
        const string scenePath = "Assets/Scenes/CityPrototype.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var player = GameObject.Find("Player");
        var animator = player != null
            ? player.GetComponentInChildren<Animator>(true)
            : null;
        if (animator == null || animator.avatar == null ||
            !animator.avatar.isValid || !animator.avatar.isHuman ||
            animator.runtimeAnimatorController == null)
            throw new System.InvalidOperationException(
                "The imported MCUnity character or its animation controller is missing.");
        if (animator.runtimeAnimatorController.animationClips.Length < 5)
            throw new System.InvalidOperationException(
                "The character controller must include idle, run, jump, running jump, and fall animations.");
        var characterRenderers = animator.GetComponentsInChildren<Renderer>(true);
        if (characterRenderers.Length == 0)
            throw new System.InvalidOperationException(
                "The imported human character has no visible renderers.");

        var characterBounds = characterRenderers[0].bounds;
        foreach (var characterRenderer in characterRenderers)
        {
            characterBounds.Encapsulate(characterRenderer.bounds);
            Debug.Log(
                $"Character renderer {characterRenderer.name}: " +
                $"bounds={characterRenderer.bounds}, scale={characterRenderer.transform.lossyScale}, " +
                $"material={characterRenderer.sharedMaterial?.name}");
        }
        if (characterBounds.size.y < 1.4f || characterBounds.size.y > 2.2f)
            throw new System.InvalidOperationException(
                $"The character must be about 1.8 meters tall, but its rendered height is " +
                $"{characterBounds.size.y:F2} meters. Rebuild the scene to apply model fitting.");
        var cityResidents = GameObject.Find("City Residents");
        if (cityResidents == null || cityResidents.transform.childCount < 12)
            throw new System.InvalidOperationException(
                "The city must contain at least 12 resident characters.");
        foreach (Transform resident in cityResidents.transform)
        {
            if (resident.GetComponentsInChildren<Renderer>(true).Length == 0)
                throw new System.InvalidOperationException(
                    $"City resident {resident.name} has no visible character model.");
            if (resident.GetComponentsInChildren<Collider>(true).Length > 0)
                throw new System.InvalidOperationException(
                    $"City resident {resident.name} must not block player movement.");
        }
        var mainCamera = Camera.main;
        if (mainCamera == null ||
            mainCamera.GetComponent<PrototypeCameraFollow>() == null)
            throw new System.InvalidOperationException(
                "The main camera or its third-person follow component is missing.");
        Debug.Log(
            $"Prototype camera position={mainCamera.transform.position}, " +
            $"rotation={mainCamera.transform.rotation}, fov={mainCamera.fieldOfView}");

        var vehicle = GameObject.Find("Neon Coupe")?.GetComponent<VehicleController>();
        if (vehicle == null || vehicle.GetComponent<Rigidbody>() == null ||
            vehicle.GetComponent<Collider>() == null ||
            vehicle.GetComponentsInChildren<Renderer>(true).Length == 0)
            throw new System.InvalidOperationException(
                "The imported drivable car is incomplete.");
        var interactionPrompt = vehicle.GetComponent<VehicleInteractionPrompt>();
        if (interactionPrompt == null || !interactionPrompt.IsConfigured)
            throw new System.InvalidOperationException(
                "The vehicle's nearby interaction prompt is missing.");
        var minimap = GameObject.Find("City Minimap")?.GetComponent<CityMinimap>();
        if (minimap == null || !minimap.IsConfigured)
            throw new System.InvalidOperationException(
                "The city minimap or its player/destination markers are not configured.");
        var joystick = Object.FindObjectOfType<VirtualJoystick>();
        if (joystick == null || !joystick.IsConfigured)
            throw new System.InvalidOperationException(
                "The virtual joystick control is missing or incomplete.");

        var buildings = scene.GetRootGameObjects()
            .Count(gameObject => gameObject.name.StartsWith("City Building "));
        if (buildings < 20)
            throw new System.InvalidOperationException(
                $"Expected imported city buildings, but found only {buildings}.");
        var pipeline = GraphicsSettings.defaultRenderPipeline;
        if (!(pipeline is UniversalRenderPipelineAsset))
            throw new System.InvalidOperationException(
                "The Universal Render Pipeline is not active.");

        Debug.Log(
            $"Validated city scene: {buildings} imported buildings, " +
            $"{animator.runtimeAnimatorController.name} character controller, " +
            $"drivable imported car, and {pipeline.name}.");
    }

    private static void BuildCity()
    {
        CreatePrimitive("City Ground", PrimitiveType.Cube,
            new Vector3(0f, -0.3f, 0f), new Vector3(200f, 0.6f, 200f), "Ground");

        var roadCenters = new[] { -60f, -20f, 20f, 60f };
        foreach (var center in roadCenters)
        {
            CreatePrimitive("North-South Road", PrimitiveType.Cube,
                new Vector3(center, 0.015f, 0f), new Vector3(10f, 0.03f, 200f), "Road");
            CreatePrimitive("East-West Road", PrimitiveType.Cube,
                new Vector3(0f, 0.02f, center), new Vector3(200f, 0.03f, 10f), "Road");
        }

        foreach (var road in roadCenters)
        {
            for (var segment = -84f; segment <= 84f; segment += 24f)
            {
                CreatePrimitive("Road Neon Dash", PrimitiveType.Cube,
                    new Vector3(road, 0.045f, segment),
                    new Vector3(0.12f, 0.025f, 6f), "RoadMarking", false);
                CreatePrimitive("Road Neon Dash", PrimitiveType.Cube,
                    new Vector3(segment, 0.05f, road),
                    new Vector3(6f, 0.025f, 0.12f), "Pink", false);
            }
        }

        var buildingPaths = new[]
        {
            "Assets/Imported/Cartoon_City_Free/Prefabs/Buildings/Eco_Building_Grid.prefab",
            "Assets/Imported/Cartoon_City_Free/Prefabs/Buildings/Eco_Building_Terrace.prefab",
            "Assets/Imported/Cartoon_City_Free/Prefabs/Buildings/Regular_Building_TwistedTower_Large.prefab",
            "Assets/Imported/Cartoon_City_Free/Prefabs/Buildings/Eco_Building_Slope.prefab"
        };
        var buildingPrefabs = buildingPaths
            .Select(path => AssetDatabase.LoadAssetAtPath<GameObject>(path))
            .ToArray();
        if (buildingPrefabs.Any(prefab => prefab == null))
            throw new System.InvalidOperationException(
                "Could not load all imported cartoon city building prefabs.");

        var buildingIndex = 0;
        for (var blockX = -40f; blockX <= 40f; blockX += 40f)
        {
            for (var blockZ = -40f; blockZ <= 40f; blockZ += 40f)
            {
                for (var lotX = -7f; lotX <= 7f; lotX += 14f)
                {
                    for (var lotZ = -7f; lotZ <= 7f; lotZ += 14f)
                    {
                        var prefab = buildingPrefabs[buildingIndex % buildingPrefabs.Length];
                        var building = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
                        if (building == null)
                            throw new System.InvalidOperationException(
                                $"Could not instantiate city building prefab: {prefab.name}");
                        building.name = $"City Building {buildingIndex + 1}";
                        building.transform.SetPositionAndRotation(
                            new Vector3(blockX + lotX, 0f, blockZ + lotZ),
                            Quaternion.Euler(0f, (buildingIndex * 90f) % 360f, 0f));
                        buildingIndex++;
                    }
                }
            }
        }
    }

    private static GameObject CreateCharacterModelInstance(
        CharacterConfig config, Transform parent, RuntimeAnimatorController controller)
    {
        var modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(config.modelPath);
        if (modelPrefab == null)
            throw new System.InvalidOperationException(
                $"Could not load character model: {config.modelPath}");

        var container = new GameObject(config.name);
        container.transform.SetParent(parent, false);

        var model = PrefabUtility.InstantiatePrefab(modelPrefab) as GameObject;
        if (model == null)
            throw new System.InvalidOperationException(
                $"Could not instantiate model prefab: {config.modelPath}");

        model.transform.SetParent(container.transform, false);
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;

        if (!string.IsNullOrEmpty(config.materialPath))
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(config.materialPath);
            if (mat != null)
            {
                foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
                    renderer.sharedMaterial = mat;
            }
        }
        else if (!string.IsNullOrEmpty(config.materialName) && Materials.ContainsKey(config.materialName))
        {
            var mat = Materials[config.materialName];
            foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
                renderer.sharedMaterial = mat;
        }

        var animator = model.GetComponent<Animator>();
        if (animator == null && config.isHumanoid)
            animator = model.AddComponent<Animator>();

        if (config.isHumanoid && animator != null)
        {
            animator.avatar = LoadCharacterAvatar(config.modelPath);
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
        }
        else if (animator != null)
        {
            animator.enabled = false;
        }

        FitCharacterToController(container, config.targetHeight);
        return container;
    }

    private static void BuildCityResidents(RuntimeAnimatorController controller)
    {
        var residentRoot = new GameObject("City Residents");
        var positions = new[]
        {
            new Vector3(-14f, 0f, -14f),
            new Vector3(14f, 0f, -14f),
            new Vector3(-14f, 0f, 14f),
            new Vector3(14f, 0f, 14f),
            new Vector3(-54f, 0f, -14f),
            new Vector3(54f, 0f, -14f),
            new Vector3(-54f, 0f, 14f),
            new Vector3(54f, 0f, 14f),
            new Vector3(-14f, 0f, -54f),
            new Vector3(14f, 0f, -54f),
            new Vector3(-14f, 0f, 54f),
            new Vector3(14f, 0f, 54f),
            new Vector3(-34f, 0f, -34f),
            new Vector3(34f, 0f, -34f),
            new Vector3(-34f, 0f, 34f),
            new Vector3(34f, 0f, 34f),
            new Vector3(0f, 0f, -34f),
            new Vector3(0f, 0f, 34f),
            new Vector3(-34f, 0f, 0f),
            new Vector3(34f, 0f, 0f),
            new Vector3(0f, 0f, 0f)
        };

        for (var i = 0; i < positions.Length; i++)
        {
            var config = CharacterTypes[i % CharacterTypes.Length];
            var resident = new GameObject($"City Resident {i + 1:00} - {config.name}");
            resident.transform.SetParent(residentRoot.transform, false);
            resident.transform.SetPositionAndRotation(
                positions[i], Quaternion.Euler(0f, (i * 73f) % 360f, 0f));

            var visualRoot = new GameObject("Character Visual");
            visualRoot.transform.SetParent(resident.transform, false);

            var modelInstance = CreateCharacterModelInstance(config, visualRoot.transform, controller);
            modelInstance.SetActive(true);

            foreach (var col in resident.GetComponentsInChildren<Collider>(true))
                Object.DestroyImmediate(col);
        }
    }

    private static ThirdPersonMovement BuildPlayer(RuntimeAnimatorController controller)
    {
        var playerObject = new GameObject("Player");
        playerObject.transform.position = new Vector3(0f, 0f, -20f);
        var capsule = playerObject.AddComponent<CharacterController>();
        capsule.height = 1.9f;
        capsule.radius = 0.38f;
        capsule.center = new Vector3(0f, 0.95f, 0f);

        var visualRoot = new GameObject("Character Visual");
        visualRoot.transform.SetParent(playerObject.transform, false);

        for (var i = 0; i < CharacterTypes.Length; i++)
        {
            var instance = CreateCharacterModelInstance(CharacterTypes[i], visualRoot.transform, controller);
            instance.SetActive(i == 0);
        }

        return playerObject.AddComponent<ThirdPersonMovement>();
    }

    private static void FitCharacterToController(
        GameObject visualRoot, float targetHeight = 1.8f)
    {
        var renderers = visualRoot.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            throw new System.InvalidOperationException(
                "The imported human character has no visible renderers.");

        var bounds = renderers[0].bounds;
        foreach (var characterRenderer in renderers.Skip(1))
            bounds.Encapsulate(characterRenderer.bounds);

        if (bounds.size.y < 0.01f)
            throw new System.InvalidOperationException(
                "The imported human character has invalid model bounds.");

        var scale = targetHeight / bounds.size.y;
        var localBottom = visualRoot.transform.InverseTransformPoint(
            new Vector3(bounds.center.x, bounds.min.y, bounds.center.z)).y;
        var localCenter = visualRoot.transform.InverseTransformPoint(bounds.center);
        visualRoot.transform.localScale = Vector3.one * scale;
        visualRoot.transform.localPosition = new Vector3(
            -localCenter.x * scale,
            -localBottom * scale,
            -localCenter.z * scale);
    }

    private static VehicleController BuildVehicle(Transform player)
    {
        const string vehiclePrefabPath =
            "Assets/Imported/Cartoon_City_Free/Prefabs/Cars/Futuristic_Car_1.prefab";
        var vehiclePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(vehiclePrefabPath);
        if (vehiclePrefab == null)
            throw new System.InvalidOperationException(
                $"Could not load imported vehicle prefab: {vehiclePrefabPath}");
        var car = PrefabUtility.InstantiatePrefab(vehiclePrefab) as GameObject;
        if (car == null)
            throw new System.InvalidOperationException("Could not instantiate the vehicle prefab.");
        car.name = "Neon Coupe";
        car.transform.SetPositionAndRotation(
            new Vector3(3.2f, 0f, -20f), Quaternion.identity);
        PrefabUtility.UnpackPrefabInstance(
            car, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

        var renderers = car.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            throw new System.InvalidOperationException("The imported vehicle has no visible meshes.");
        var vehicleBounds = renderers[0].bounds;
        foreach (var vehicleRenderer in renderers.Skip(1))
            vehicleBounds.Encapsulate(vehicleRenderer.bounds);

        foreach (var vehicleCollider in car.GetComponentsInChildren<Collider>(true))
            Object.DestroyImmediate(vehicleCollider);

        var collider = car.AddComponent<BoxCollider>();
        collider.center = car.transform.InverseTransformPoint(vehicleBounds.center);
        collider.size = vehicleBounds.size;

        var bodyPhysics = car.AddComponent<Rigidbody>();
        bodyPhysics.mass = 1100f;
        bodyPhysics.drag = 1.5f;
        bodyPhysics.angularDrag = 3f;
        bodyPhysics.constraints = RigidbodyConstraints.FreezeRotationX |
                                  RigidbodyConstraints.FreezeRotationZ;
        var vehicle = car.AddComponent<VehicleController>();
        BuildVehicleInteractionPrompt(car, vehicleBounds, vehicle, player);
        return vehicle;
    }

    private static void BuildVehicleInteractionPrompt(GameObject car, Bounds vehicleBounds,
        VehicleController vehicle, Transform player)
    {
        var promptObject = new GameObject("Vehicle Interaction Prompt");
        promptObject.transform.SetParent(car.transform, false);
        promptObject.transform.position = new Vector3(
            vehicleBounds.center.x,
            vehicleBounds.max.y + 0.75f,
            vehicleBounds.center.z);

        var canvas = promptObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 20;
        var canvasRect = promptObject.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(420f, 92f);
        promptObject.transform.localScale = Vector3.one * 0.005f;

        var background = promptObject.AddComponent<Image>();
        background.color = new Color(0.008f, 0.035f, 0.065f, 0.92f);
        var outline = promptObject.AddComponent<Outline>();
        outline.effectColor = NeonCyan;
        outline.effectDistance = new Vector2(2f, -2f);

        var labelObject = CreateHudLabel(
            canvasRect, "PRESSIONE E PARA ENTRAR\nNO CARRO", 24, Color.white);
        labelObject.name = "Interaction Instructions";
        SetLayerRecursively(promptObject, 5);
        car.AddComponent<VehicleInteractionPrompt>().Initialize(vehicle, player, canvas);
    }

    private static void ConfigureRenderPipeline()
    {
        var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(
            "Assets/Settings/CityURP.asset");
        if (pipeline == null)
            throw new System.InvalidOperationException(
                "The city URP asset is missing. Restore Assets/Settings before building the scene.");
        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline;
    }

    private static RuntimeAnimatorController ConfigureCharacterAssets()
    {
        var characterImporter = AssetImporter.GetAtPath(HumanModelPath) as ModelImporter;
        if (characterImporter == null)
            throw new System.InvalidOperationException(
                $"Could not import the character model: {HumanModelPath}");

        var changed = false;
        if (characterImporter.animationType != ModelImporterAnimationType.Human)
        {
            characterImporter.animationType = ModelImporterAnimationType.Human;
            changed = true;
        }
        if (characterImporter.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel)
        {
            characterImporter.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            changed = true;
        }
        if (changed)
            characterImporter.SaveAndReimport();

        var avatar = LoadCharacterAvatar();
        ConfigureAnimationImport(IdleAnimationPath, true);
        ConfigureAnimationImport(WalkAnimationPath, true);
        ConfigureAnimationImport(RunAnimationPath, true);
        ConfigureAnimationImport(JumpAnimationPath, false);
        ConfigureAnimationImport(RunningJumpAnimationPath, false);
        ConfigureAnimationImport(FallingAnimationPath, true);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(
            PlayerControllerPath);
        System.IO.Directory.CreateDirectory("Assets/Animations");
        if (controller == null)
            controller = AnimatorController.CreateAnimatorControllerAtPath(PlayerControllerPath);

        var stateMachine = controller.layers[0].stateMachine;
        foreach (var state in stateMachine.states)
            stateMachine.RemoveState(state.state);
        foreach (var transition in stateMachine.anyStateTransitions)
            stateMachine.RemoveAnyStateTransition(transition);
        foreach (var transition in stateMachine.entryTransitions)
            stateMachine.RemoveEntryTransition(transition);
        for (var index = controller.parameters.Length - 1; index >= 0; index--)
            controller.RemoveParameter(index);

        controller.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsRunning", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);

        var idleClip = LoadAnimationClip(IdleAnimationPath);
        var walkClip = LoadAnimationClip(WalkAnimationPath);
        var runClip = LoadAnimationClip(RunAnimationPath);
        var jumpClip = LoadAnimationClip(JumpAnimationPath);
        var runningJumpClip = LoadAnimationClip(RunningJumpAnimationPath);
        var fallingClip = LoadAnimationClip(FallingAnimationPath);
        var idleState = stateMachine.AddState("Idle");
        idleState.motion = idleClip;
        var walkState = stateMachine.AddState("Walk");
        walkState.motion = walkClip;
        var runState = stateMachine.AddState("Run");
        runState.motion = runClip;
        var jumpState = stateMachine.AddState("Jump");
        jumpState.motion = jumpClip;
        var runningJumpState = stateMachine.AddState("Running Jump");
        runningJumpState.motion = runningJumpClip;
        var fallingState = stateMachine.AddState("Falling");
        fallingState.motion = fallingClip;
        stateMachine.defaultState = idleState;

        var startWalking = idleState.AddTransition(walkState);
        startWalking.hasExitTime = false;
        startWalking.duration = 0.12f;
        startWalking.AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");
        startWalking.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsRunning");

        var startRunning = idleState.AddTransition(runState);
        startRunning.hasExitTime = false;
        startRunning.duration = 0.12f;
        startRunning.AddCondition(AnimatorConditionMode.If, 0f, "IsRunning");
        startRunning.AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");

        AddLocomotionTransition(walkState, idleState,
            AnimatorConditionMode.Less, 0.1f, "MoveSpeed");
        AddLocomotionTransition(walkState, runState,
            AnimatorConditionMode.If, 0f, "IsRunning", true);
        AddLocomotionTransition(runState, idleState,
            AnimatorConditionMode.Less, 0.1f, "MoveSpeed");
        AddLocomotionTransition(runState, walkState,
            AnimatorConditionMode.IfNot, 0f, "IsRunning", true);

        var jumpFromIdle = stateMachine.AddAnyStateTransition(jumpState);
        ConfigureJumpTransition(jumpFromIdle, AnimatorConditionMode.IfNot);
        var jumpFromRun = stateMachine.AddAnyStateTransition(runningJumpState);
        ConfigureJumpTransition(jumpFromRun, AnimatorConditionMode.If);

        AddJumpLandTransitions(jumpState, idleState, walkState, runState);
        AddJumpLandTransitions(runningJumpState, idleState, walkState, runState);

        var enterFalling = jumpState.AddTransition(fallingState);
        ConfigureFallingTransition(enterFalling);
        enterFalling = runningJumpState.AddTransition(fallingState);
        ConfigureFallingTransition(enterFalling);
        AddFallingLandTransitions(fallingState, idleState, walkState, runState);

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return controller;
    }

    private static void ConfigureAnimationImport(string path, bool loop)
    {
        var importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer == null)
            throw new System.InvalidOperationException(
                $"Could not import character animation: {path}");

        var changed = false;
        if (importer.animationType != ModelImporterAnimationType.Human)
        {
            importer.animationType = ModelImporterAnimationType.Human;
            changed = true;
        }
        if (importer.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel ||
            importer.sourceAvatar != null)
        {
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.sourceAvatar = null;
            changed = true;
        }

        var clips = importer.defaultClipAnimations;
        foreach (var clip in clips)
        {
            if (clip.loopTime == loop)
                continue;
            clip.loopTime = loop;
            changed = true;
        }
        if (changed)
        {
            importer.clipAnimations = clips;
            importer.SaveAndReimport();
        }
    }

    private static void AddLocomotionTransition(AnimatorState source,
        AnimatorState destination, AnimatorConditionMode mode, float threshold,
        string parameter, bool requireMovement = false)
    {
        var transition = source.AddTransition(destination);
        transition.hasExitTime = false;
        transition.duration = 0.12f;
        transition.AddCondition(mode, threshold, parameter);
        if (requireMovement)
            transition.AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");
    }

    private static void ConfigureJumpTransition(AnimatorStateTransition transition,
        AnimatorConditionMode runningMode)
    {
        transition.hasExitTime = false;
        transition.duration = 0.08f;
        transition.AddCondition(AnimatorConditionMode.If, 0f, "Jump");
        transition.AddCondition(runningMode, 0f, "IsRunning");
    }

    private static void AddJumpLandTransitions(AnimatorState jumpState,
        AnimatorState idleState, AnimatorState walkState, AnimatorState runState)
    {
        AddLandingTransition(jumpState, idleState,
            AnimatorConditionMode.Less, 0.1f, "MoveSpeed");

        var walkLanding = jumpState.AddTransition(walkState);
        ConfigureLandingTransition(walkLanding);
        walkLanding.AddCondition(AnimatorConditionMode.If, 0f, "IsGrounded");
        walkLanding.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsRunning");
        walkLanding.AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");

        var runLanding = jumpState.AddTransition(runState);
        ConfigureLandingTransition(runLanding);
        runLanding.AddCondition(AnimatorConditionMode.If, 0f, "IsGrounded");
        runLanding.AddCondition(AnimatorConditionMode.If, 0f, "IsRunning");
        runLanding.AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");
    }

    private static void AddLandingTransition(AnimatorState jumpState,
        AnimatorState destination, AnimatorConditionMode mode, float threshold,
        string parameter)
    {
        var transition = jumpState.AddTransition(destination);
        ConfigureLandingTransition(transition);
        transition.AddCondition(AnimatorConditionMode.If, 0f, "IsGrounded");
        transition.AddCondition(mode, threshold, parameter);
    }

    private static void ConfigureLandingTransition(AnimatorStateTransition transition)
    {
        transition.hasExitTime = true;
        transition.exitTime = 0.8f;
        transition.duration = 0.12f;
    }

    private static void ConfigureFallingTransition(AnimatorStateTransition transition)
    {
        transition.hasExitTime = true;
        transition.exitTime = 0.8f;
        transition.duration = 0.12f;
        transition.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsGrounded");
    }

    private static void AddFallingLandTransitions(AnimatorState fallingState,
        AnimatorState idleState, AnimatorState walkState, AnimatorState runState)
    {
        AddImmediateLandingTransition(fallingState, idleState,
            AnimatorConditionMode.Less, 0.1f, "MoveSpeed");

        var walkLanding = fallingState.AddTransition(walkState);
        walkLanding.hasExitTime = false;
        walkLanding.duration = 0.12f;
        walkLanding.AddCondition(AnimatorConditionMode.If, 0f, "IsGrounded");
        walkLanding.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsRunning");
        walkLanding.AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");

        var runLanding = fallingState.AddTransition(runState);
        runLanding.hasExitTime = false;
        runLanding.duration = 0.12f;
        runLanding.AddCondition(AnimatorConditionMode.If, 0f, "IsGrounded");
        runLanding.AddCondition(AnimatorConditionMode.If, 0f, "IsRunning");
        runLanding.AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");
    }

    private static void AddImmediateLandingTransition(AnimatorState source,
        AnimatorState destination, AnimatorConditionMode mode, float threshold,
        string parameter)
    {
        var transition = source.AddTransition(destination);
        transition.hasExitTime = false;
        transition.duration = 0.12f;
        transition.AddCondition(AnimatorConditionMode.If, 0f, "IsGrounded");
        transition.AddCondition(mode, threshold, parameter);
    }

    private static Avatar LoadCharacterAvatar(string path = HumanModelPath)
    {
        var avatar = AssetDatabase.LoadAllAssetsAtPath(path)
            .OfType<Avatar>()
            .FirstOrDefault();
        if (avatar == null || !avatar.isValid || !avatar.isHuman)
            throw new System.InvalidOperationException(
                $"The character model did not import a valid Humanoid avatar: {path}");
        return avatar;
    }

    private static AnimationClip LoadAnimationClip(string path)
    {
        var clip = AssetDatabase.LoadAllAssetsAtPath(path)
            .OfType<AnimationClip>()
            .FirstOrDefault(candidate => !candidate.name.StartsWith("__preview__"));
        if (clip == null)
            throw new System.InvalidOperationException(
                $"No animation clip was found in {path}");
        return clip;
    }

    private static PrototypeCameraFollow BuildCamera(Transform target)
    {
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = target.position + new Vector3(0f, 3.2f, -6.5f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.25f, 0.45f, 0.75f);
        camera.fieldOfView = 65f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 350f;
        cameraObject.AddComponent<AudioListener>();
        var follow = cameraObject.AddComponent<PrototypeCameraFollow>();
        follow.SetTarget(target);
        return follow;
    }

    private static void BuildLighting()
    {
        var lightObject = new GameObject("Sunlight");
        lightObject.transform.rotation = Quaternion.Euler(50f, 30f, 0f);
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.96f, 0.9f);
        light.intensity = 1.0f;
    }

    private static void BuildPostProcessing()
    {
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(
            "Assets/Settings/CityPostProcessing.asset");
        if (profile == null)
            return;

        var volume = new GameObject("Cyberpunk Post Processing").AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = profile;
    }

    private static void BuildMobileHud(Transform player, Transform destination)
    {
        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();

        var canvasObject = new GameObject("Mobile HUD");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.GetComponent<CanvasScaler>().referenceResolution =
            new Vector2(1920f, 1080f);
        canvasObject.AddComponent<GraphicRaycaster>();

        BuildMinimap(canvas.transform, player, destination);

        CreateVirtualJoystick(canvas.transform,
            new Vector2(0f, 0f), new Vector2(185f, 185f), 240f, 96f, 88f);
        CreateHudButton(canvas.transform, "CHAR", MobileControlAction.SwapCharacter,
            new Vector2(1f, 0f), new Vector2(-175f, 590f), new Vector2(150f, 90f));
        CreateHudButton(canvas.transform, "SPRINT", MobileControlAction.Sprint,
            new Vector2(1f, 0f), new Vector2(-175f, 445f), new Vector2(150f, 90f));
        CreateHudButton(canvas.transform, "JUMP", MobileControlAction.Jump,
            new Vector2(1f, 0f), new Vector2(-175f, 300f), new Vector2(150f, 90f));
        CreateHudButton(canvas.transform, "ENTER / EXIT", MobileControlAction.Interact,
            new Vector2(1f, 0f), new Vector2(-175f, 155f), new Vector2(210f, 90f));

        var instructions = CreateHudButton(canvas.transform,
            "WASD / JOYSTICK  -  SHIFT: RUN  -  SPACE: JUMP  -  C: CHAR  -  E: CAR",
            MobileControlAction.Interact,
            new Vector2(0f, 1f), new Vector2(380f, -48f), new Vector2(680f, 52f));
        instructions.GetComponent<Button>().interactable = false;
    }

    private static GameObject CreateVirtualJoystick(
        Transform parent,
        Vector2 anchor,
        Vector2 position,
        float baseSize,
        float knobSize,
        float maxRadius)
    {
        var baseObject = new GameObject("Virtual Joystick");
        baseObject.transform.SetParent(parent, false);
        var baseRect = baseObject.AddComponent<RectTransform>();
        baseRect.anchorMin = anchor;
        baseRect.anchorMax = anchor;
        baseRect.pivot = new Vector2(0.5f, 0.5f);
        baseRect.anchoredPosition = position;
        baseRect.sizeDelta = new Vector2(baseSize, baseSize);

        var baseImage = baseObject.AddComponent<Image>();
        baseImage.color = new Color(0.015f, 0.07f, 0.13f, 0.48f);

        var ringObject = new GameObject("Joystick Ring");
        ringObject.transform.SetParent(baseObject.transform, false);
        var ringRect = ringObject.AddComponent<RectTransform>();
        ringRect.anchorMin = new Vector2(0.5f, 0.5f);
        ringRect.anchorMax = new Vector2(0.5f, 0.5f);
        ringRect.pivot = new Vector2(0.5f, 0.5f);
        ringRect.anchoredPosition = Vector2.zero;
        var ringDiameter = maxRadius * 2f + 22f;
        ringRect.sizeDelta = new Vector2(ringDiameter, ringDiameter);
        var ringImage = ringObject.AddComponent<Image>();
        ringImage.color = new Color(0.1f, 0.85f, 1f, 0.45f);
        ringImage.raycastTarget = false;

        var knobObject = new GameObject("Joystick Knob");
        knobObject.transform.SetParent(baseObject.transform, false);
        var knobRect = knobObject.AddComponent<RectTransform>();
        knobRect.anchorMin = new Vector2(0.5f, 0.5f);
        knobRect.anchorMax = new Vector2(0.5f, 0.5f);
        knobRect.pivot = new Vector2(0.5f, 0.5f);
        knobRect.anchoredPosition = Vector2.zero;
        knobRect.sizeDelta = new Vector2(knobSize, knobSize);
        var knobImage = knobObject.AddComponent<Image>();
        knobImage.color = new Color(0.92f, 0.98f, 1f, 0.84f);
        knobImage.raycastTarget = false;

        var joystick = baseObject.AddComponent<VirtualJoystick>();
        joystick.Initialize(
            baseRect, knobRect, baseImage, ringImage, knobImage, maxRadius);
        return baseObject;
    }

    private static void BuildMinimap(
        Transform canvas,
        Transform player,
        Transform destination)
    {
        var panelObject = new GameObject("City Minimap");
        panelObject.transform.SetParent(canvas, false);
        var panelRect = panelObject.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(1f, 1f);
        panelRect.anchorMax = new Vector2(1f, 1f);
        panelRect.pivot = new Vector2(1f, 1f);
        panelRect.anchoredPosition = new Vector2(-32f, -28f);
        panelRect.sizeDelta = new Vector2(264f, 292f);

        var panelImage = panelObject.AddComponent<Image>();
        panelImage.color = new Color(0.012f, 0.035f, 0.065f, 0.9f);
        var outline = panelObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.1f, 0.85f, 1f, 0.9f);
        outline.effectDistance = new Vector2(2f, -2f);

        var mapLabel = CreateHudLabel(
            panelRect, "CITY MAP  |  OBJECTIVE: CAR", 15, Color.white);
        var labelRect = mapLabel.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0f, 1f);
        labelRect.anchorMax = new Vector2(1f, 1f);
        labelRect.pivot = new Vector2(0.5f, 1f);
        labelRect.anchoredPosition = new Vector2(0f, -5f);
        labelRect.sizeDelta = new Vector2(-12f, 24f);

        var mapObject = new GameObject("Map View");
        mapObject.transform.SetParent(panelRect, false);
        var mapRect = mapObject.AddComponent<RectTransform>();
        mapRect.anchorMin = Vector2.zero;
        mapRect.anchorMax = Vector2.one;
        mapRect.offsetMin = new Vector2(8f, 8f);
        mapRect.offsetMax = new Vector2(-8f, -30f);
        var mapImage = mapObject.AddComponent<RawImage>();
        mapImage.color = Color.white;
        mapImage.raycastTarget = false;

        var minimapTexture = AssetDatabase.LoadAssetAtPath<RenderTexture>(
            MinimapTexturePath);
        if (minimapTexture == null)
        {
            minimapTexture = new RenderTexture(
                512, 512, 16, RenderTextureFormat.ARGB32)
            {
                name = "CityMinimap",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                useMipMap = false,
                autoGenerateMips = false,
                antiAliasing = 1
            };
            AssetDatabase.CreateAsset(minimapTexture, MinimapTexturePath);
        }
        mapImage.texture = minimapTexture;

        var mapCameraObject = new GameObject("Minimap Camera");
        var mapCamera = mapCameraObject.AddComponent<Camera>();
        mapCamera.transform.SetPositionAndRotation(
            new Vector3(0f, 150f, 0f), Quaternion.Euler(90f, 0f, 0f));
        mapCamera.orthographic = true;
        mapCamera.orthographicSize = 100f;
        mapCamera.nearClipPlane = 0.3f;
        mapCamera.farClipPlane = 300f;
        mapCamera.clearFlags = CameraClearFlags.SolidColor;
        mapCamera.backgroundColor = new Color(0.012f, 0.025f, 0.06f);
        mapCamera.cullingMask = ~(1 << 5 | 1 << 8);
        mapCamera.allowHDR = false;
        mapCamera.allowMSAA = false;
        mapCamera.targetTexture = minimapTexture;

        SetLayerRecursively(player.gameObject, 8);
        var playerMarker = CreateMapMarker(
            mapRect, "Player Marker", "▲", new Color(0.15f, 0.95f, 1f), 24);
        var destinationMarker = CreateMapMarker(
            mapRect, "Destination Marker", "◆", new Color(1f, 0.48f, 0.08f), 20);
        panelImage.transform.SetAsFirstSibling();
        panelObject.AddComponent<CityMinimap>().Initialize(
            mapCamera, player, destination, mapImage,
            playerMarker, destinationMarker);
    }

    private static RectTransform CreateMapMarker(
        RectTransform parent,
        string name,
        string symbol,
        Color color,
        int fontSize)
    {
        var marker = CreateHudLabel(parent, symbol, fontSize, color);
        marker.name = name;
        var rect = marker.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(36f, 36f);
        return rect;
    }

    private static GameObject CreateHudLabel(
        Transform parent,
        string content,
        int fontSize,
        Color color)
    {
        var textObject = new GameObject(content);
        textObject.transform.SetParent(parent, false);
        var textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        var label = textObject.AddComponent<Text>();
        label.text = content;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = fontSize;
        label.fontStyle = FontStyle.Bold;
        label.color = color;
        label.alignment = TextAnchor.MiddleCenter;
        label.raycastTarget = false;
        return textObject;
    }

    private static void SetLayerRecursively(GameObject gameObject, int layer)
    {
        gameObject.layer = layer;
        foreach (Transform child in gameObject.transform)
            SetLayerRecursively(child.gameObject, layer);
    }

    private static GameObject CreateHudButton(Transform parent, string caption,
        MobileControlAction action, Vector2 anchor, Vector2 position,
        Vector2? customSize = null)
    {
        var buttonObject = new GameObject(caption);
        buttonObject.transform.SetParent(parent, false);
        var rect = buttonObject.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = customSize ?? new Vector2(110f, 110f);

        var image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.015f, 0.08f, 0.13f, 0.78f);
        var button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.normalColor = new Color(0.04f, 0.2f, 0.3f, 0.9f);
        colors.highlightedColor = new Color(0.08f, 0.48f, 0.62f, 0.95f);
        colors.pressedColor = new Color(0.1f, 0.78f, 0.9f, 1f);
        button.colors = colors;

        var textObject = new GameObject("Label");
        textObject.transform.SetParent(buttonObject.transform, false);
        var textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(4f, 4f);
        textRect.offsetMax = new Vector2(-4f, -4f);
        var label = textObject.AddComponent<Text>();
        label.text = caption;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = caption.Length > 10 ? 16 : 28;
        label.fontStyle = FontStyle.Bold;
        label.color = Color.white;
        label.alignment = TextAnchor.MiddleCenter;
        label.raycastTarget = false;
        buttonObject.AddComponent<TouchControlButton>().Initialize(action, label);
        return buttonObject;
    }

    private static Material CreateMaterial(string name, Color color,
        bool emissive = false)
    {
        var assetPath = "Assets/Materials/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            throw new System.InvalidOperationException(
                "The URP Lit shader could not be found.");

        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, assetPath);
        }
        else if (material.shader != shader)
        {
            material.shader = shader;
        }

        material.name = name;
        material.color = color;
        if (emissive)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 1.5f);
        }
        EditorUtility.SetDirty(material);
        Materials[name] = material;
        return material;
    }

    private static GameObject CreatePrimitive(string name, PrimitiveType type,
        Vector3 position, Vector3 scale, string materialName,
        bool withCollider = true)
    {
        var primitive = GameObject.CreatePrimitive(type);
        primitive.name = name;
        primitive.transform.position = position;
        primitive.transform.localScale = scale;
        var renderer = primitive.GetComponent<Renderer>();
        renderer.sharedMaterial = GetMaterial(materialName);
        if (!withCollider)
            Object.DestroyImmediate(primitive.GetComponent<Collider>());
        return primitive;
    }

    private static Material GetMaterial(string name)
    {
        return Materials[name];
    }
}
