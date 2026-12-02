using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class DinoAnimationSetup
{
    private const string AnimFolder = "Assets/Animations";

    [MenuItem("Tools/DinoRun/Setup Animations")]
    public static void SetupAnimations()
    {
        if (!AssetDatabase.IsValidFolder(AnimFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Animations");
        }

        // Tạo các AnimationClip cho Dino
        AnimationClip runClip = CreateSpriteClip("Dino_Run", 10f, true,
            "Assets/Sprites/dino_run_1.png",
            "Assets/Sprites/dino_run_2.png");

        AnimationClip jumpClip = CreateSpriteClip("Dino_Jump", 10f, false,
            "Assets/Sprites/dino_jump.png");

        AnimationClip duckClip = CreateSpriteClip("Dino_Duck", 10f, true,
            "Assets/Sprites/dino_duck_1.png",
            "Assets/Sprites/dino_duck_2.png");

        AnimationClip deadClip = CreateSpriteClip("Dino_Dead", 10f, false,
            "Assets/Sprites/dino_dead.png");

        // Tạo AnimatorController cho Dino
        AnimatorController dinoController = CreateDinoController(runClip, jumpClip, duckClip, deadClip);

        // Gắn Animator + Controller lên Dino trong Scene hiện tại
        DinoController dino = Object.FindObjectOfType<DinoController>();
        if (dino != null)
        {
            Animator anim = dino.GetComponent<Animator>();
            if (anim == null) anim = dino.gameObject.AddComponent<Animator>();
            anim.runtimeAnimatorController = dinoController;
            EditorUtility.SetDirty(dino.gameObject);
            EditorSceneManager.MarkSceneDirty(dino.gameObject.scene);
        }

        // Tạo Animation + Controller cho Bird (nếu có Prefab Bird)
        AnimationClip birdClip = CreateSpriteClip("Bird_Fly", 8f, true,
            "Assets/Sprites/bird_1.png",
            "Assets/Sprites/bird_2.png");

        AnimatorController birdController = AnimatorController.CreateAnimatorControllerAtPath($"{AnimFolder}/Bird.controller");
        birdController.AddMotion(birdClip);

        GameObject birdPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bird.prefab");
        if (birdPrefab != null)
        {
            Animator birdAnim = birdPrefab.GetComponent<Animator>();
            if (birdAnim == null) birdAnim = birdPrefab.AddComponent<Animator>();
            birdAnim.runtimeAnimatorController = birdController;
            PrefabUtility.SavePrefabAsset(birdPrefab);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[DinoRun] Đã tạo xong toàn bộ Animation và Animator Controller!");
    }

    [MenuItem("Tools/DinoRun/Auto Balance Heights")]
    public static void AutoBalanceHeights()
    {
        // Tìm mặt trên cùng của Ground trong Scene hiện tại
        GameObject ground = GameObject.FindGameObjectWithTag("Ground");
        if (ground == null)
        {
            Debug.LogError("[DinoRun] Không tìm thấy object có Tag 'Ground' trong Scene!");
            return;
        }

        BoxCollider2D groundCol = ground.GetComponent<BoxCollider2D>();
        float groundTopY = groundCol != null ? groundCol.bounds.max.y : ground.transform.position.y + 0.16f;

        // 1. Cân chỉnh lực nhảy và trọng lực cho Dino (nhảy cao ~2.14 units: dư sức qua Cactus, không qua được đỉnh Bird)
        DinoController dino = Object.FindObjectOfType<DinoController>();
        if (dino != null)
        {
            Rigidbody2D rb = dino.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.gravityScale = 5f;
                EditorUtility.SetDirty(rb);
            }

            SerializedObject so = new SerializedObject(dino);
            SerializedProperty jumpProp = so.FindProperty("jumpForce");
            if (jumpProp != null)
            {
                jumpProp.floatValue = 14.5f;
                so.ApplyModifiedProperties();
            }

            EditorUtility.SetDirty(dino.gameObject);
            EditorSceneManager.MarkSceneDirty(dino.gameObject.scene);
        }

        // 2. Đặt Cactus gọn (Scale 0.9) đứng sát mặt đất, hitbox hơi nhỏ hơn hình 1 chút để nhảy cho sướng
        GameObject cactusPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Cactus.prefab");
        if (cactusPrefab != null)
        {
            cactusPrefab.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
            BoxCollider2D col = cactusPrefab.GetComponent<BoxCollider2D>();
            float halfHeight = 0.486f;
            if (col != null)
            {
                col.size = new Vector2(0.55f, 0.95f);
                halfHeight = (col.size.y * 0.9f * 0.5f) - (col.offset.y * 0.9f);
            }
            Vector3 pos = cactusPrefab.transform.position;
            pos.y = groundTopY + halfHeight;
            cactusPrefab.transform.position = pos;
            PrefabUtility.SavePrefabAsset(cactusPrefab);
        }

        // 3. Đặt Bird bay ở độ cao bắt buộc phải cúi (đáy cách đất 0.75, đỉnh ~2.19 > tầm nhảy 2.14)
        GameObject birdPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bird.prefab");
        if (birdPrefab != null)
        {
            birdPrefab.transform.localScale = new Vector3(1.3f, 2.0f, 1f);
            BoxCollider2D col = birdPrefab.GetComponent<BoxCollider2D>();
            float halfHeight = col != null ? (col.size.y * 2.0f * 0.5f - col.offset.y * 2.0f) : 0.72f;
            Vector3 pos = birdPrefab.transform.position;
            pos.y = groundTopY + 0.75f + halfHeight;
            birdPrefab.transform.position = pos;
            PrefabUtility.SavePrefabAsset(birdPrefab);
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"[DinoRun] Đã cân chỉnh lại! GroundTopY={groundTopY:F2}, Dino jumpForce=14.5, Gravity=5.");
    }

    private static AnimationClip CreateSpriteClip(string clipName, float sampleRate, bool loop, params string[] spritePaths)
    {
        string path = $"{AnimFolder}/{clipName}.anim";
        AnimationClip clip = new AnimationClip { frameRate = sampleRate };

        EditorCurveBinding binding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = "",
            propertyName = "m_Sprite"
        };

        ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[spritePaths.Length];
        for (int i = 0; i < spritePaths.Length; i++)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePaths[i]);
            keyframes[i] = new ObjectReferenceKeyframe
            {
                time = i / sampleRate,
                value = sprite
            };
        }

        AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

        SerializedObject serializedClip = new SerializedObject(clip);
        SerializedProperty settings = serializedClip.FindProperty("m_AnimationClipSettings");
        if (settings != null)
        {
            settings.FindPropertyRelative("m_LoopTime").boolValue = loop;
            serializedClip.ApplyModifiedProperties();
        }

        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    private static AnimatorController CreateDinoController(
        AnimationClip runClip,
        AnimationClip jumpClip,
        AnimationClip duckClip,
        AnimationClip deadClip)
    {
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath($"{AnimFolder}/Dino.controller");

        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsDucking", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Dead", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;

        AnimatorState runState = sm.AddState("Dino_Run");
        runState.motion = runClip;
        sm.defaultState = runState;

        AnimatorState jumpState = sm.AddState("Dino_Jump");
        jumpState.motion = jumpClip;

        AnimatorState duckState = sm.AddState("Dino_Duck");
        duckState.motion = duckClip;

        AnimatorState deadState = sm.AddState("Dino_Dead");
        deadState.motion = deadClip;

        // Run <-> Jump
        AddTransition(runState, jumpState, AnimatorConditionMode.IfNot, 0f, "IsGrounded");
        AddTransition(jumpState, runState, AnimatorConditionMode.If, 0f, "IsGrounded");

        // Run <-> Duck
        AddTransition(runState, duckState, AnimatorConditionMode.If, 0f, "IsDucking");
        AddTransition(duckState, runState, AnimatorConditionMode.IfNot, 0f, "IsDucking");

        // Any State -> Dead
        AnimatorStateTransition deadTransition = sm.AddAnyStateTransition(deadState);
        deadTransition.hasExitTime = false;
        deadTransition.duration = 0f;
        deadTransition.AddCondition(AnimatorConditionMode.If, 0f, "Dead");

        return controller;
    }

    private static void AddTransition(
        AnimatorState from,
        AnimatorState to,
        AnimatorConditionMode mode,
        float threshold,
        string paramName)
    {
        AnimatorStateTransition t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = 0f;
        t.AddCondition(mode, threshold, paramName);
    }
}
