using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using System.IO;
using System.Linq;
using UnityEditor.Animations;

public static class ASHFALLSceneBuilder
{
    const string ScenePath = "Assets/Scenes/ASHFALL_Ardream_Prototype.unity";

    [MenuItem("ASHFALL/02 - Build Knight Mobile Style Scene")]
    public static void Build()
    {
        if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.43f,.49f,.57f);
        RenderSettings.ambientEquatorColor = new Color(.24f,.25f,.24f);
        RenderSettings.ambientGroundColor = new Color(.10f,.10f,.09f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.38f,.43f,.47f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = .0035f;

        var light = new GameObject("Sun - late afternoon").AddComponent<Light>();
        light.type = LightType.Directional; light.intensity = 1.25f;
        light.color = new Color(1f,.84f,.68f); light.transform.rotation = Quaternion.Euler(42,-32,0);
        light.shadows = LightShadows.Soft;

        var stone = Mat("Weathered limestone", new Color(.78f,.77f,.72f), .82f);
        ApplyTexture(stone, "Assets/ASHFALL/Textures/stone_brick_wall_001_diff_1k.jpg", new Vector2(3f, 2f));
        var edge = Mat("Worn stone edges", new Color(.72f,.70f,.64f), .78f);
        ApplyTexture(edge, "Assets/ASHFALL/Textures/stone_brick_wall_001_diff_1k.jpg", new Vector2(2f, 2f));
        var dark = Mat("Dark forged iron", new Color(.075f,.085f,.09f), .72f);
        var wood = Mat("Old timber", new Color(.20f,.105f,.055f), .85f);
        var red = Mat("Deep crimson cloth", new Color(.30f,.025f,.035f), .8f);
        var grass = Mat("Dry valley grass", new Color(.72f,.74f,.69f), 1f);
        ApplyTexture(grass, "Assets/ASHFALL/Textures/grass_ground_diff_1k.jpg", new Vector2(14f, 14f));
        var flagstone = Mat("Rough stone courtyard", new Color(.80f,.79f,.75f), .88f);
        ApplyTexture(flagstone, "Assets/ASHFALL/Textures/stone_brick_wall_001_diff_1k.jpg", new Vector2(7f, 7f));
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name="Ardream valley terrain"; ground.transform.localScale=new Vector3(18,1,18);
        ground.GetComponent<Renderer>().sharedMaterial=grass;

        // Courtyard flagstones and approach road.
        for(int z=-18;z<=12;z+=3) for(int x=-18;x<=18;x+=3)
        {
            var tile=Cube("Uneven flagstone",new Vector3(x,.035f,z),new Vector3(2.85f,.10f,2.85f),flagstone);
            tile.transform.rotation=Quaternion.Euler(0,Random.Range(-2f,2f),Random.Range(-.5f,.5f));
        }
        // Main curtain wall and gatehouse.
        WallRun("West curtain wall",new Vector3(-19,5,-20),new Vector3(38,10,2.2f),stone);
        WallRun("East curtain wall",new Vector3(19,5,-20),new Vector3(38,10,2.2f),stone);
        WallRun("Rear curtain wall",new Vector3(0,5,-39),new Vector3(40,10,2.2f),stone);
        Tower("West gate tower",new Vector3(-7,0,-20),stone,edge);
        Tower("East gate tower",new Vector3(7,0,-20),stone,edge);
        Cube("Gatehouse arch lintel",new Vector3(0,8,-20),new Vector3(14,3,4),edge);
        Cube("Portcullis",new Vector3(0,3.2f,-18.72f),new Vector3(5.2f,6.2f,.28f),dark);
        for(int x=-2;x<=2;x++) Cube("Portcullis iron bar",new Vector3(x,3.2f,-18.5f),new Vector3(.12f,6.4f,.12f),edge);
        for(int y=0;y<7;y++) Cube("Portcullis crossbar",new Vector3(0,y+.4f,-18.5f),new Vector3(5.4f,.10f,.12f),edge);
        // Battlements, merlons, crenellations and corner buttresses.
        for(int x=-19;x<=19;x+=2) { Cube("Wall merlon",new Vector3(x,10.8f,-20),new Vector3(1.15f,1.7f,2.25f),edge); Cube("Rear merlon",new Vector3(x,10.8f,-39),new Vector3(1.15f,1.7f,2.25f),edge); }
        for(int z=-38;z<=-2;z+=2) { Cube("West merlon",new Vector3(-19,10.8f,z),new Vector3(2.2f,1.7f,1.15f),edge); Cube("East merlon",new Vector3(19,10.8f,z),new Vector3(2.2f,1.7f,1.15f),edge); }
        // Stone courses add depth and scale.
        for(int y=1;y<10;y+=2) { Cube("West masonry course",new Vector3(-19,y,-20),new Vector3(38.2f,.12f,2.25f),edge); Cube("East masonry course",new Vector3(19,y,-20),new Vector3(38.2f,.12f,2.25f),edge); }
        // Gate banners and braziers.
        Banner("West crimson banner",new Vector3(-7,8.8f,-17.5f),wood,red);
        Banner("East crimson banner",new Vector3(7,8.8f,-17.5f),wood,red);
        Brazier(new Vector3(-9,0,-12),dark,edge); Brazier(new Vector3(9,0,-12),dark,edge);
        // Valley dressing.
        Random.InitState(34034);
        for(int i=0;i<95;i++)
        {
            float x=Random.Range(-48f,48f), z=Random.Range(-55f,32f);
            if(Mathf.Abs(x)<11 && z>-22 && z<15) continue;
            var rock=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name="Weathered valley boulder"; rock.transform.position=new Vector3(x,Random.Range(.2f,.65f),z);
            rock.transform.localScale=new Vector3(Random.Range(.5f,2f),Random.Range(.3f,1f),Random.Range(.5f,1.8f));
            rock.transform.rotation=Random.rotation; rock.GetComponent<Renderer>().sharedMaterial=stone;
        }
        for(int i=0;i<32;i++)
        {
            float x=Random.Range(-52f,52f),z=Random.Range(-60f,40f);
            if(Mathf.Abs(x)<12 && z>-25 && z<16) continue;
            Tree(new Vector3(x,0,z),wood,grass);
        }
        // Player: use a downloaded rigged plate-armour knight, never a cartoon capsule.
        const string playerAssetPath = "Assets/ASHFALL/Characters/plate-armour-knight.glb";
        const string enemyAssetPath = "Assets/ASHFALL/Characters/black-knight.glb";
        GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(playerAssetPath);
        GameObject player;

        if (playerPrefab != null)
        {
            player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.name = "ASHFALL Warrior - Rigged Plate Armour";
            player.transform.SetPositionAndRotation(new Vector3(0f, 0f, 5f), Quaternion.identity);
            player.transform.localScale = Vector3.one;
            SetupCharacterController(player);
            ConfigureKnightAnimation(player, playerAssetPath, "ASHFALL_Player_Locomotion");
        }
        else
        {
            player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "TEMPORARY PLACEHOLDER - download knight models first";
            player.transform.position = new Vector3(0f, 1f, 5f);
            player.GetComponent<Renderer>().sharedMaterial = Mat("Temporary dark steel placeholder", new Color(.16f,.19f,.22f), .55f);
            var capsuleCollider = player.GetComponent<CapsuleCollider>();
            if (capsuleCollider != null) Object.DestroyImmediate(capsuleCollider);
            SetupCharacterController(player);
            Debug.LogWarning("ASHFALL: Real knight GLB not found. Run ASHFALL > 01 - Download Free Realistic Knight Models, then rebuild.");
        }

        var camera = new GameObject("Third Person Camera").AddComponent<Camera>();
        camera.transform.position = player.transform.position + new Vector3(0f, 4.4f, 7.5f);
        camera.transform.LookAt(player.transform.position + Vector3.up * 1.35f);
        camera.fieldOfView = 58f;
        camera.tag = "MainCamera";
        var rig = camera.gameObject.AddComponent<ASHFALLThirdPersonCamera>();
        rig.target = player.transform;
        var mover = player.AddComponent<ASHFALLPlayerController>();
        mover.viewCamera = camera;
        mover.animator = player.GetComponentInChildren<Animator>();

        // Dark-armoured rigged opponents; reuse the black knight asset for the training line.
        GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(enemyAssetPath);
        for (int i = 0; i < 4; i++)
        {
            GameObject enemy;
            if (enemyPrefab != null)
            {
                enemy = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab);
                enemy.name = "ASHFALL Training Guard - Black Knight";
                enemy.transform.SetPositionAndRotation(
                    new Vector3((i - 1.5f) * 4f, 0f, -7f - Random.Range(0f, 3f)),
                    Quaternion.Euler(0f, 180f, 0f));
                enemy.transform.localScale = Vector3.one;
                ConfigureKnightAnimation(enemy, enemyAssetPath, "ASHFALL_Enemy_Idle");
                Animator enemyAnimator = enemy.GetComponentInChildren<Animator>();
                if (enemyAnimator != null) enemyAnimator.applyRootMotion = false;
            }
            else
            {
                enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                enemy.name = "TEMPORARY PLACEHOLDER - Black Knight asset not downloaded";
                enemy.transform.position = new Vector3((i - 1.5f) * 4f, 1f, -7f - Random.Range(0f, 3f));
                enemy.GetComponent<Renderer>().sharedMaterial = Mat("Enemy dark steel", new Color(.12f,.105f,.095f), .78f);
            }
        }
        EditorSceneManager.SaveScene(scene,ScenePath);
        Selection.activeObject=player;
        Debug.Log("ASHFALL first 3D scene created: "+ScenePath);
    }


    static void SetupCharacterController(GameObject character)
    {
        var controller = character.GetComponent<CharacterController>();
        if (controller == null) controller = character.AddComponent<CharacterController>();
        controller.height = 1.82f;
        controller.radius = .31f;
        controller.center = new Vector3(0f, .91f, 0f);
        controller.stepOffset = .28f;
        controller.slopeLimit = 48f;
        controller.skinWidth = .06f;
        controller.minMoveDistance = 0f;
    }

    static void ConfigureKnightAnimation(GameObject character, string modelPath, string controllerName)
    {
        Animator animator = character.GetComponentInChildren<Animator>();
        if (animator == null) return;

        AnimationClip[] clips = AssetDatabase.LoadAllAssetsAtPath(modelPath)
            .OfType<AnimationClip>()
            .Where(c => c != null && c.length > 0f)
            .ToArray();

        AnimationClip idle = clips.FirstOrDefault(c => c.name.IndexOf("idle", System.StringComparison.OrdinalIgnoreCase) >= 0);
        AnimationClip walk = clips.FirstOrDefault(c => c.name.IndexOf("walk", System.StringComparison.OrdinalIgnoreCase) >= 0);
        AnimationClip run = clips.FirstOrDefault(c => c.name.IndexOf("run", System.StringComparison.OrdinalIgnoreCase) >= 0);
        if (idle == null) idle = clips.FirstOrDefault();
        if (idle == null) return;

        const string animationFolder = "Assets/ASHFALL/Animation";
        if (!Directory.Exists(animationFolder)) Directory.CreateDirectory(animationFolder);
        string controllerPath = animationFolder + "/" + controllerName + ".controller";

        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath) != null)
            AssetDatabase.DeleteAsset(controllerPath);

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        if (controller == null) return;
        if (!controller.parameters.Any(p => p.name == "MoveSpeed"))
            controller.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);

        BlendTree locomotion = new BlendTree
        {
            name = controllerName + " Blend Tree",
            blendType = BlendTreeType.Simple1D,
            blendParameter = "MoveSpeed",
            useAutomaticThresholds = false
        };
        locomotion.AddChild(idle, 0f);
        if (walk != null) locomotion.AddChild(walk, .5f);
        if (run != null) locomotion.AddChild(run, 1.55f);
        AssetDatabase.AddObjectToAsset(locomotion, controller);

        AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
        AnimatorState state = stateMachine.AddState("Knight Locomotion");
        state.motion = locomotion;
        stateMachine.defaultState = state;
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
    }


    static void ApplyTexture(Material material, string texturePath, Vector2 tiling)
    {
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (texture == null) return;
        material.mainTexture = texture;
        material.mainTextureScale = tiling;
        material.color = Color.white;
    }

    static Material Mat(string name,Color color,float smooth)
    {
        var shader=Shader.Find("Universal Render Pipeline/Lit");
        if(shader==null) shader=Shader.Find("Standard");
        var m=new Material(shader){name=name,color=color};
        if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",smooth);
        return m;
    }
    static GameObject Cube(string n,Vector3 p,Vector3 s,Material m)
    { var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.position=p;g.transform.localScale=s;g.GetComponent<Renderer>().sharedMaterial=m;return g; }
    static void WallRun(string n,Vector3 p,Vector3 s,Material m)=>Cube(n,p,s,m);
    static void Tower(string n,Vector3 p,Material stone,Material trim)
    {
        var core=GameObject.CreatePrimitive(PrimitiveType.Cylinder);core.name=n;core.transform.position=p+new Vector3(0,6,0);core.transform.localScale=new Vector3(7,6,7);core.GetComponent<Renderer>().sharedMaterial=stone;
        var top=GameObject.CreatePrimitive(PrimitiveType.Cylinder);top.name=n+" parapet";top.transform.position=p+new Vector3(0,12,0);top.transform.localScale=new Vector3(8,1,8);top.GetComponent<Renderer>().sharedMaterial=trim;
        for(int i=0;i<8;i++){float a=i*Mathf.PI/4;Cube(n+" merlon",p+new Vector3(Mathf.Cos(a)*3.5f,13.1f,Mathf.Sin(a)*3.5f),new Vector3(1,1.4f,1),trim);}
        var roof=GameObject.CreatePrimitive(PrimitiveType.Cylinder);roof.name=n+" roof";roof.transform.position=p+new Vector3(0,14.2f,0);roof.transform.localScale=new Vector3(5.5f,1.3f,5.5f);roof.GetComponent<Renderer>().sharedMaterial=stone;
    }
    static void Banner(string n,Vector3 p,Material pole,Material cloth)
    {
        var a=Cube(n+" pole",p,new Vector3(.12f,5,.12f),pole);
        var b=Cube(n+" cloth",p+new Vector3(0,-1.25f,.15f),new Vector3(1.6f,2.4f,.08f),cloth);
        b.transform.rotation=Quaternion.Euler(0,0,-3);
    }
    static void Brazier(Vector3 p,Material iron,Material stone)
    {
        var leg=GameObject.CreatePrimitive(PrimitiveType.Cylinder);leg.name="Iron brazier";leg.transform.position=p+Vector3.up*.8f;leg.transform.localScale=new Vector3(.16f,.8f,.16f);leg.GetComponent<Renderer>().sharedMaterial=iron;
        var bowl=GameObject.CreatePrimitive(PrimitiveType.Cylinder);bowl.transform.position=p+Vector3.up*1.65f;bowl.transform.localScale=new Vector3(.75f,.2f,.75f);bowl.GetComponent<Renderer>().sharedMaterial=stone;
        var fire=GameObject.CreatePrimitive(PrimitiveType.Sphere);fire.name="Brazier ember";fire.transform.position=p+Vector3.up*2.05f;fire.transform.localScale=Vector3.one*.4f;
        var fm=Mat("Fire emissive",new Color(1f,.25f,.035f),0);fm.EnableKeyword("_EMISSION");fm.SetColor("_EmissionColor",new Color(1f,.16f,.01f)*3);fire.GetComponent<Renderer>().sharedMaterial=fm;
    }
    static void Tree(Vector3 p,Material wood,Material leaves)
    {
        var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);trunk.name="Valley tree trunk";trunk.transform.position=p+Vector3.up*1.5f;trunk.transform.localScale=new Vector3(.35f,1.5f,.35f);trunk.GetComponent<Renderer>().sharedMaterial=wood;
        for(int i=0;i<3;i++){var crown=GameObject.CreatePrimitive(PrimitiveType.Sphere);crown.name="Tree canopy";crown.transform.position=p+Vector3.up*(3+i*.65f);crown.transform.localScale=Vector3.one*(2.6f-i*.35f);crown.GetComponent<Renderer>().sharedMaterial=leaves;}
    }
}