using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using System.IO;

public static class ASHFALLSceneBuilder
{
    const string ScenePath = "Assets/Scenes/ASHFALL_Ardream_Prototype.unity";

    [MenuItem("ASHFALL/Build First 3D Scene")]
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

        var stone = Mat("Weathered limestone", new Color(.39f,.39f,.36f), .92f);
        var edge = Mat("Worn stone edges", new Color(.52f,.49f,.43f), .88f);
        var dark = Mat("Iron dark", new Color(.075f,.085f,.09f), .72f);
        var wood = Mat("Old timber", new Color(.20f,.105f,.055f), .85f);
        var red = Mat("Karus crimson", new Color(.30f,.025f,.035f), .8f);
        var grass = Mat("Dry valley grass", new Color(.19f,.23f,.15f), 1f);
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name="Ardream valley terrain"; ground.transform.localScale=new Vector3(18,1,18);
        ground.GetComponent<Renderer>().sharedMaterial=grass;

        // Courtyard flagstones and approach road.
        for(int z=-18;z<=12;z+=3) for(int x=-18;x<=18;x+=3)
        {
            var tile=Cube("Uneven flagstone",new Vector3(x,.035f,z),new Vector3(2.85f,.10f,2.85f),stone);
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
        // Player test rig and camera.
        var player=GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name="ASHFALL Player Placeholder - replace with rigged hero";
        player.transform.position=new Vector3(0,1,5);
        player.GetComponent<Renderer>().sharedMaterial=Mat("Placeholder armor",new Color(.16f,.19f,.22f),.55f);
        player.AddComponent<CharacterController>();
        var camera=new GameObject("Third Person Camera").AddComponent<Camera>();
        camera.transform.position=new Vector3(0,5.5f,13); camera.transform.LookAt(player.transform.position+Vector3.up*1.2f);
        camera.fieldOfView=58; camera.tag="MainCamera";
        var rig=camera.gameObject.AddComponent<ASHFALLThirdPersonCamera>(); rig.target=player.transform;
        var mover=player.AddComponent<ASHFALLPlayerController>(); mover.viewCamera=camera;
        // Enemy stand-ins as temporary scene markers.
        for(int i=0;i<4;i++)
        {
            var enemy=GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name="Training Guard - replace with rigged enemy";
            enemy.transform.position=new Vector3((i-1.5f)*4,1,-7-Random.Range(0,3));
            enemy.GetComponent<Renderer>().sharedMaterial=Mat("Enemy dark steel",new Color(.24f,.12f,.10f),.65f);
        }
        EditorSceneManager.SaveScene(scene,ScenePath);
        Selection.activeObject=player;
        Debug.Log("ASHFALL first 3D scene created: "+ScenePath);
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