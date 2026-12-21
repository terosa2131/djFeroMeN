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
    const string PlayerModel = "Assets/ASHFALL/Characters/plate-armour-knight.glb";
    const string EnemyModel = "Assets/ASHFALL/Characters/black-knight.glb";

    [MenuItem("ASHFALL/02 - Build Knight Mobile Style Scene")]
    public static void Build()
    {
        if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Random.InitState(34034);

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.48f,.58f,.69f);
        RenderSettings.ambientEquatorColor = new Color(.39f,.43f,.37f);
        RenderSettings.ambientGroundColor = new Color(.19f,.20f,.17f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.58f,.65f,.69f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = .0018f;

        var sun = new GameObject("ASHFALL Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sun.color = new Color(1f,.91f,.78f);
        sun.transform.rotation = Quaternion.Euler(38f,-28f,0f);
        sun.shadows = LightShadows.Soft;

        Material grass = Mat("Valley grass", new Color(.72f,.76f,.64f), .05f);
        ApplyTexture(grass, "Assets/ASHFALL/Textures/grass_ground_diff_1k.jpg", new Vector2(32f,32f));
        Material path = Mat("Worn earth path", new Color(.47f,.39f,.28f), .05f);
        Material stone = Mat("Weathered fortress stone", new Color(.66f,.67f,.65f), .18f);
        ApplyTexture(stone, "Assets/ASHFALL/Textures/stone_brick_wall_001_diff_1k.jpg", new Vector2(4f,3f));
        Material wood = Mat("Old timber", new Color(.23f,.14f,.085f), .12f);
        Material leaves = Mat("Muted green foliage", new Color(.25f,.34f,.22f), .08f);
        Material banner = Mat("ASHFALL crimson", new Color(.30f,.025f,.04f), .25f);
        Material iron = Mat("Forged iron", new Color(.075f,.09f,.10f), .55f);

        BuildTerrain(grass);
        BuildRoad(path);
        BuildDistantRidges(stone);
        BuildTreeLine(wood, leaves, stone);
        BuildOutpost(stone, wood, banner, iron);

        GameObject player = CreateKnight(PlayerModel, "ASHFALL Warrior - Rigged Plate Armour",
            new Vector3(0f, 0f, 5f), Quaternion.identity);
        if (player == null)
        {
            player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "TEMPORARY PLACEHOLDER - import a rigged knight model";
            player.transform.position = new Vector3(0f,1f,5f);
            player.GetComponent<Renderer>().sharedMaterial = Mat("Temporary steel placeholder", new Color(.16f,.19f,.22f), .5f);
            var capsule = player.GetComponent<CapsuleCollider>();
            if (capsule != null) Object.DestroyImmediate(capsule);
            Debug.LogWarning("ASHFALL: Knight model is missing. Run the free model downloader, then rebuild.");
        }
        SetupCharacterController(player);

        var cameraObject = new GameObject("Third Person Camera");
        var camera = cameraObject.AddComponent<Camera>();
        camera.transform.position = player.transform.position + new Vector3(0f,4.1f,7.2f);
        camera.transform.LookAt(player.transform.position + Vector3.up*1.35f);
        camera.fieldOfView = 58f;
        camera.tag = "MainCamera";
        var cameraRig = cameraObject.AddComponent<ASHFALLThirdPersonCamera>();
        cameraRig.target = player.transform;

        var mover = player.AddComponent<ASHFALLPlayerController>();
        mover.viewCamera = camera;
        mover.animator = player.GetComponentInChildren<Animator>();

        for (int i=0;i<3;i++)
        {
            Vector3 pos = new Vector3((i-1)*3.4f,0f,-9f);
            GameObject guard = CreateKnight(EnemyModel, "ASHFALL Training Guard",
                pos, Quaternion.Euler(0f,180f,0f));
            if (guard != null)
            {
                Animator a = guard.GetComponentInChildren<Animator>();
                if (a != null) a.applyRootMotion = false;
            }
        }

        EditorSceneManager.SaveScene(scene, ScenePath);
        Selection.activeObject = player;
        Debug.Log("ASHFALL open valley prototype scene created: " + ScenePath);
    }

    static void BuildTerrain(Material material)
    {
        const int cells = 100;
        const float size = 240f;
        var vertices = new Vector3[(cells+1)*(cells+1)];
        var uv = new Vector2[vertices.Length];
        var triangles = new int[cells*cells*6];
        for (int z=0;z<=cells;z++)
        for (int x=0;x<=cells;x++)
        {
            float wx = (x/(float)cells-.5f)*size;
            float wz = (z/(float)cells-.5f)*size;
            float n1 = Mathf.PerlinNoise((wx+400f)*.018f,(wz+200f)*.018f);
            float n2 = Mathf.PerlinNoise((wx+100f)*.055f,(wz+500f)*.055f);
            float height = (n1-.48f)*5.5f + (n2-.5f)*.65f;
            // Keep the playable starting meadow broad and mostly level.
            float flatten = Mathf.Clamp01(1f-Mathf.Max(Mathf.Abs(wx)/34f,Mathf.Abs(wz-1f)/30f));
            height = Mathf.Lerp(height,0f,flatten*.9f);
            int index=z*(cells+1)+x;
            vertices[index]=new Vector3(wx,height,wz);
            uv[index]=new Vector2(x/(float)cells*32f,z/(float)cells*32f);
            if(x<cells && z<cells)
            {
                int t=z*cells*6+x*6;
                int a=index, b=index+cells+1, c=index+1, d=index+cells+2;
                triangles[t]=a; triangles[t+1]=b; triangles[t+2]=c;
                triangles[t+3]=c; triangles[t+4]=b; triangles[t+5]=d;
            }
        }
        var mesh=new Mesh { name="ASHFALL rolling meadow terrain", indexFormat=UnityEngine.Rendering.IndexFormat.UInt32 };
        mesh.vertices=vertices; mesh.uv=uv; mesh.triangles=triangles; mesh.RecalculateNormals();
        var terrain=new GameObject("Open rolling grassland");
        terrain.transform.position=new Vector3(0f,-.15f,0f);
        terrain.AddComponent<MeshFilter>().sharedMesh=mesh;
        terrain.AddComponent<MeshRenderer>().sharedMaterial=material;
        terrain.AddComponent<MeshCollider>().sharedMesh=mesh;
    }

    static void BuildRoad(Material material)
    {
        // A broad dirt track leads from the player meadow toward the distant keep.
        var road=GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name="Winding approach road";
        road.transform.position=new Vector3(0f,.025f,-36f);
        road.transform.localScale=new Vector3(7f,.08f,92f);
        road.transform.rotation=Quaternion.Euler(0f,-4f,0f);
        road.GetComponent<Renderer>().sharedMaterial=material;
    }

    static void BuildDistantRidges(Material rock)
    {
        for(int i=0;i<9;i++)
        {
            float x=-105f+i*26f;
            float z=Random.Range(75f,103f);
            var hill=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hill.name="Distant mountain ridge";
            hill.transform.position=new Vector3(x,Random.Range(12f,19f),z);
            hill.transform.localScale=new Vector3(Random.Range(25f,38f),Random.Range(18f,29f),Random.Range(19f,28f));
            hill.GetComponent<Renderer>().sharedMaterial=rock;
        }
    }

    static void BuildTreeLine(Material wood, Material leaves, Material rock)
    {
        // Keep the central combat lane clear; use irregular tree clusters at the edges.
        for(int i=0;i<58;i++)
        {
            float side=Random.value<.5f?-1f:1f;
            float x=side*Random.Range(15f,82f);
            float z=Random.Range(-65f,68f);
            CreateTree(new Vector3(x,0f,z),wood,leaves);
        }
        for(int i=0;i<45;i++)
        {
            float x=Random.Range(-88f,88f), z=Random.Range(-75f,65f);
            if(Mathf.Abs(x)<12f && z>-48f && z<18f) continue;
            var boulder=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            boulder.name="Meadow boulder";
            boulder.transform.position=new Vector3(x,Random.Range(.15f,.5f),z);
            boulder.transform.localScale=new Vector3(Random.Range(.7f,2.6f),Random.Range(.35f,1.15f),Random.Range(.8f,2.4f));
            boulder.transform.rotation=Quaternion.Euler(Random.Range(-8f,8f),Random.Range(0f,360f),Random.Range(-8f,8f));
            boulder.GetComponent<Renderer>().sharedMaterial=rock;
        }
    }

    static void BuildOutpost(Material stone, Material wood, Material cloth, Material iron)
    {
        // Small original training outpost on the right edge, not a closed courtyard.
        Vector3 p=new Vector3(23f,0f,-27f);
        Cube("Outpost stone foundation",p+new Vector3(0f,.35f,0f),new Vector3(13f,.7f,10f),stone);
        Cube("Outpost rear wall",p+new Vector3(0f,2.5f,-4.4f),new Vector3(13f,5f,.7f),stone);
        Cube("Outpost left post",p+new Vector3(-5.8f,2.6f,0f),new Vector3(.8f,5.2f,9f),wood);
        Cube("Outpost right post",p+new Vector3(5.8f,2.6f,0f),new Vector3(.8f,5.2f,9f),wood);
        Cube("Outpost timber beam",p+new Vector3(0f,5.1f,0f),new Vector3(13f,.7f,9f),wood);
        for(int i=0;i<3;i++)
        {
            var support=Cube("Outpost roof support",p+new Vector3(-4f+i*4f,6f,-1f),new Vector3(.22f,2.2f,.22f),iron);
            support.transform.rotation=Quaternion.Euler(0f,0f,-12f);
        }
        var flag=Cube("Crimson outpost banner",p+new Vector3(0f,7.1f,4.5f),new Vector3(1.7f,2.8f,.12f),cloth);
        flag.transform.rotation=Quaternion.Euler(0f,0f,-4f);
    }

    static GameObject CreateKnight(string path,string objectName,Vector3 position,Quaternion rotation)
    {
        GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if(prefab==null) return null;
        GameObject character=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
        character.name=objectName;
        character.transform.SetPositionAndRotation(position,rotation);
        character.transform.localScale=Vector3.one;
        ConfigureKnightAnimation(character,path,objectName.Replace(" ","_"));
        return character;
    }

    static void SetupCharacterController(GameObject character)
    {
        var controller=character.GetComponent<CharacterController>();
        if(controller==null) controller=character.AddComponent<CharacterController>();
        controller.height=1.82f; controller.radius=.31f;
        controller.center=new Vector3(0f,.91f,0f);
        controller.stepOffset=.28f; controller.slopeLimit=48f;
        controller.skinWidth=.06f; controller.minMoveDistance=0f;
    }

    static void ConfigureKnightAnimation(GameObject character,string modelPath,string controllerName)
    {
        Animator animator=character.GetComponentInChildren<Animator>();
        if(animator==null) return;
        AnimationClip[] clips=AssetDatabase.LoadAllAssetsAtPath(modelPath)
            .OfType<AnimationClip>().Where(c=>c!=null && c.length>0f).ToArray();
        AnimationClip idle=clips.FirstOrDefault(c=>c.name.IndexOf("idle",System.StringComparison.OrdinalIgnoreCase)>=0);
        AnimationClip walk=clips.FirstOrDefault(c=>c.name.IndexOf("walk",System.StringComparison.OrdinalIgnoreCase)>=0);
        AnimationClip run=clips.FirstOrDefault(c=>c.name.IndexOf("run",System.StringComparison.OrdinalIgnoreCase)>=0);
        if(idle==null) idle=clips.FirstOrDefault();
        if(idle==null) return;
        const string folder="Assets/ASHFALL/Animation";
        if(!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        string path=folder+"/"+controllerName+".controller";
        if(AssetDatabase.LoadAssetAtPath<AnimatorController>(path)!=null) AssetDatabase.DeleteAsset(path);
        AnimatorController controller=AnimatorController.CreateAnimatorControllerAtPath(path);
        if(controller==null) return;
        controller.AddParameter("MoveSpeed",AnimatorControllerParameterType.Float);
        BlendTree blend=new BlendTree { name=controllerName+" Blend Tree",blendType=BlendTreeType.Simple1D,blendParameter="MoveSpeed",useAutomaticThresholds=false };
        blend.AddChild(idle,0f);
        if(walk!=null) blend.AddChild(walk,.5f);
        if(run!=null) blend.AddChild(run,1.55f);
        AssetDatabase.AddObjectToAsset(blend,controller);
        AnimatorState state=controller.layers[0].stateMachine.AddState("Locomotion");
        state.motion=blend; controller.layers[0].stateMachine.defaultState=state;
        animator.runtimeAnimatorController=controller; animator.applyRootMotion=false;
    }

    static void CreateTree(Vector3 p,Material wood,Material leaves)
    {
        float height=Random.Range(3.8f,6.5f);
        var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name="Natural tree trunk"; trunk.transform.position=p+Vector3.up*(height*.38f);
        trunk.transform.localScale=new Vector3(.35f,height*.38f,.35f);
        trunk.GetComponent<Renderer>().sharedMaterial=wood;
        for(int j=0;j<3;j++)
        {
            var crown=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name="Tree foliage cluster";
            crown.transform.position=p+Vector3.up*(height*.72f+j*.7f);
            crown.transform.localScale=new Vector3(2.8f-j*.25f,2.3f+j*.12f,2.7f-j*.2f);
            crown.transform.rotation=Quaternion.Euler(Random.Range(-8f,8f),Random.Range(0f,360f),Random.Range(-8f,8f));
            crown.GetComponent<Renderer>().sharedMaterial=leaves;
        }
    }

    static void ApplyTexture(Material material,string texturePath,Vector2 tiling)
    {
        Texture2D texture=AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if(texture==null) return;
        material.mainTexture=texture; material.mainTextureScale=tiling; material.color=Color.white;
    }

    static Material Mat(string name,Color color,float smooth)
    {
        Shader shader=Shader.Find("Universal Render Pipeline/Lit");
        if(shader==null) shader=Shader.Find("Standard");
        var material=new Material(shader){name=name,color=color};
        if(material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness",smooth);
        return material;
    }

    static GameObject Cube(string name,Vector3 position,Vector3 scale,Material material)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name=name; go.transform.position=position; go.transform.localScale=scale;
        go.GetComponent<Renderer>().sharedMaterial=material;
        return go;
    }
}