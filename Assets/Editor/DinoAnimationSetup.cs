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
