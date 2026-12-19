#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.AI.Navigation;

namespace InfeccionFPS.EditorTools
{
    public static class OperationZeroBuilder
    {
        [MenuItem("INFECCION FPS/Generate Operation Zero Test Scene")]
        public static void Build()
        {
            Folder("Assets/Scenes"); Folder("Assets/Prefabs"); Folder("Assets/Materials");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            RenderSettings.fog=true; RenderSettings.fogColor=new Color(.22f,.25f,.27f); RenderSettings.fogDensity=.009f;
            RenderSettings.ambientLight=new Color(.28f,.3f,.32f);
            Material concrete=Mat("M_Concrete",new Color(.28f,.29f,.28f),.8f);
            Material dark=Mat("M_RustedSteel",new Color(.12f,.16f,.17f),.65f);
            Material sand=Mat("M_Sandbag",new Color(.38f,.32f,.23f),.9f);

            // Prefer a licensed modular production environment imported by the project owner.
            // Expected path: Assets/Resources/Environments/OperationZero_Environment.prefab
            var importedEnvironment=Resources.Load<GameObject>("Environments/OperationZero_Environment");
            if(importedEnvironment!=null){
                var environment=PrefabUtility.InstantiatePrefab(importedEnvironment) as GameObject;
                environment.name="OperationZero_ProductionEnvironment";
                Debug.Log("Loaded licensed Operation Zero production environment prefab.");
            }else{
                var ground=GameObject.CreatePrimitive(PrimitiveType.Plane);ground.name="Ground_OperationZero";ground.transform.localScale=new Vector3(12,1,12);ground.GetComponent<Renderer>().sharedMaterial=concrete;ground.isStatic=true;
                for(int i=0;i<14;i++){var b=GameObject.CreatePrimitive(PrimitiveType.Cube);b.name="Ruined_Wall_"+i;b.transform.position=new Vector3((i%5-2)*14,Random.Range(1.5f,3f), (i/5-1)*22);b.transform.localScale=new Vector3(Random.Range(5,9),Random.Range(3,6),Random.Range(1.5f,3));b.transform.rotation=Quaternion.Euler(0,Random.Range(-15,15),0);b.GetComponent<Renderer>().sharedMaterial=concrete;b.isStatic=true;}
                for(int i=0;i<22;i++){var o=GameObject.CreatePrimitive(i%2==0?PrimitiveType.Cube:PrimitiveType.Cylinder);o.name=i%2==0?"Concrete_Cover":"Oil_Drum";o.transform.position=new Vector3(Random.Range(-42,42),.6f,Random.Range(-42,42));o.transform.localScale=i%2==0?new Vector3(3.5f,1.2f,1.2f):new Vector3(.8f,1.2f,.8f);o.GetComponent<Renderer>().sharedMaterial=i%2==0?sand:dark;}
                Debug.LogWarning("Production environment missing. Import a licensed modular PBR environment to Assets/Resources/Environments/OperationZero_Environment.prefab.");
            }
            var light=new GameObject("Directional_Sun").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.15f;light.color=new Color(1,.83f,.7f);light.transform.rotation=Quaternion.Euler(42,-28,0);

            var player=new GameObject("Player");player.tag="Player";player.transform.position=new Vector3(0,1,-42);
            var cc=player.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.32f;cc.center=new Vector3(0,.9f,0);
            var ph=player.AddComponent<PlayerHealth>();
            var pivot=new GameObject("CameraPivot").transform;pivot.SetParent(player.transform,false);pivot.localPosition=new Vector3(0,1.55f,0);
            var camObj=new GameObject("Main Camera");camObj.tag="MainCamera";camObj.transform.SetParent(pivot,false);var cam=camObj.AddComponent<Camera>();cam.fieldOfView=78;camObj.AddComponent<AudioListener>();
            var fps=player.AddComponent<FPSPlayerController>();Ref(fps,"cameraPivot",pivot);Ref(fps,"playerCamera",cam);
            // Production weapon hook: place a licensed, first-person rifle prefab in Resources.
            // Expected path: Assets/Resources/Weapons/FirstPersonRifle.prefab
            var importedWeapon=Resources.Load<GameObject>("Weapons/FirstPersonRifle");
            var weapon=new GameObject(importedWeapon!=null?"Rifle_Production":"Rifle_Prototype");weapon.transform.SetParent(camObj.transform,false);weapon.transform.localPosition=new Vector3(.28f,-.24f,.55f);
            if(importedWeapon!=null){
                var model=PrefabUtility.InstantiatePrefab(importedWeapon,weapon.transform) as GameObject;
                model.transform.localPosition=Vector3.zero;model.transform.localRotation=Quaternion.identity;model.transform.localScale=Vector3.one;
            }else{
                var receiver=GameObject.CreatePrimitive(PrimitiveType.Cube);receiver.transform.SetParent(weapon.transform,false);receiver.transform.localScale=new Vector3(.14f,.13f,.62f);receiver.GetComponent<Renderer>().sharedMaterial=dark;Object.DestroyImmediate(receiver.GetComponent<Collider>());
                var barrel=GameObject.CreatePrimitive(PrimitiveType.Cylinder);barrel.transform.SetParent(weapon.transform,false);barrel.transform.localScale=new Vector3(.025f,.32f,.025f);barrel.transform.localRotation=Quaternion.Euler(90,0,0);barrel.transform.localPosition=new Vector3(0,.02f,.5f);barrel.GetComponent<Renderer>().sharedMaterial=dark;Object.DestroyImmediate(barrel.GetComponent<Collider>());
                Debug.LogWarning("Production rifle prefab missing. Import a licensed first-person rifle model to Assets/Resources/Weapons/FirstPersonRifle.prefab.");
            }
            var rifle=weapon.AddComponent<AssaultRifle>();Ref(rifle,"aimCamera",cam);Ref(rifle,"weaponRoot",weapon.transform);

            // Prefer a licensed, rigged production character when the project owner imports one.
            // Expected location: Assets/Resources/Characters/Infected/Infected_Character.prefab
            GameObject importedInfected=Resources.Load<GameObject>("Characters/Infected/Infected_Character");
            GameObject enemy;
            if(importedInfected!=null){
                enemy=(GameObject)PrefabUtility.InstantiatePrefab(importedInfected);
                enemy.name="Infected_Production";enemy.transform.position=new Vector3(0,-100,0);
                if(enemy.GetComponent<NavMeshAgent>()==null)enemy.AddComponent<NavMeshAgent>();
                enemy.GetComponent<NavMeshAgent>().speed=3.6f;
                if(enemy.GetComponent<EnemyHealth>()==null)enemy.AddComponent<EnemyHealth>();
                if(enemy.GetComponent<InfectedAI>()==null)enemy.AddComponent<InfectedAI>();
            }else{
                enemy=GameObject.CreatePrimitive(PrimitiveType.Capsule);enemy.name="Infected_Graybox";enemy.transform.position=new Vector3(0,-100,0);enemy.GetComponent<Renderer>().sharedMaterial=dark;enemy.AddComponent<NavMeshAgent>().speed=3.6f;enemy.AddComponent<EnemyHealth>();enemy.AddComponent<InfectedAI>();
                Debug.LogWarning("Production infected prefab missing. Import a licensed rigged model to Assets/Resources/Characters/Infected/Infected_Character.prefab.");
            }
            var prefab=PrefabUtility.SaveAsPrefabAsset(enemy,importedInfected!=null?"Assets/Prefabs/Infected_Production.prefab":"Assets/Prefabs/Infected_Graybox.prefab");Object.DestroyImmediate(enemy);
            var spawnerObj=new GameObject("EnemySpawner");var spawner=spawnerObj.AddComponent<EnemySpawner>();var spawn=new Transform[8];
            for(int i=0;i<spawn.Length;i++){var p=new GameObject("Spawn_"+i).transform;p.position=new Vector3(Mathf.Cos(i*Mathf.PI/4)*34,0,Mathf.Sin(i*Mathf.PI/4)*34);spawn[i]=p;}
            Ref(spawner,"infectedPrefab",prefab);ArrayRef(spawner,"spawnPoints",spawn);
            var navObj=new GameObject("NavMeshSurface");var nav=navObj.AddComponent<NavMeshSurface>();nav.collectObjects=CollectObjects.All;nav.BuildNavMesh();
            new GameObject("GameManager").AddComponent<GameManager>();
            BuildUI(player,rifle,ph);
            string scenePath="Assets/Scenes/OperationZero.unity";EditorSceneManager.SaveScene(scene,scenePath);EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scenePath,true)};AssetDatabase.SaveAssets();
            if (Application.isBatchMode) Debug.Log("INFECCIÓN FPS: scene generated as a graybox gameplay test."); else EditorUtility.DisplayDialog("INFECCIÓN FPS","Scene generated as a graybox gameplay test. Replace placeholder soldier, infected, rifle and environment geometry with licensed rigged assets before release.","OK");
        }

        static void BuildUI(FPSPlayerController player,AssaultRifle rifle,PlayerHealth health)
        {
            var c=new GameObject("MobileHUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));var canvas=c.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;var scaler=c.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);
            if(Object.FindObjectOfType<EventSystem>()==null)new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            var joy=Panel(c.transform,"Joystick",new Vector2(.13f,.19f),new Vector2(190,190),new Color(.05f,.07f,.08f,.4f));var knob=Panel(joy.transform,"Knob",new Vector2(.5f,.5f),new Vector2(75,75),new Color(.75f,.8f,.82f,.7f));var js=joy.AddComponent<MobileVirtualJoystick>();Ref(js,"background",joy.GetComponent<RectTransform>());Ref(js,"handle",knob.GetComponent<RectTransform>());Ref(js,"player",player);
            var look=Panel(c.transform,"LookTouchArea",new Vector2(.72f,.52f),new Vector2(800,900),new Color(1,1,1,.01f));Ref(look.AddComponent<MobileTouchLook>(),"player",player);
            var fire=Button(c.transform,"FIRE",new Vector2(.88f,.23f),new Vector2(150,150));Ref(fire.AddComponent<HoldFireButton>(),"rifle",rifle);
            AddButton(c.transform,"RELOAD",new Vector2(.88f,.43f),new Vector2(130,60),()=>rifle.Reload());
            var sprint=Button(c.transform,"SPRINT",new Vector2(.23f,.38f),new Vector2(130,60));Ref(sprint.AddComponent<MobileHoldSprint>(),"player",player);
            AddButton(c.transform,"CROUCH",new Vector2(.73f,.12f),new Vector2(130,60),()=>player.ToggleCrouch());
            AddButton(c.transform,"JUMP",new Vector2(.74f,.25f),new Vector2(110,60),()=>player.Jump());
            var holder=new GameObject("HUD_Labels").transform;holder.SetParent(c.transform,false);var w=Label(holder,"WAVE 1",new Vector2(.5f,.94f));var k=Label(holder,"KILLS 0",new Vector2(.5f,.89f));var a=Label(holder,"30 / 150",new Vector2(.88f,.08f));var h=Label(holder,"HP 100",new Vector2(.12f,.08f));var display=holder.gameObject.AddComponent<MobileHudDisplay>();Ref(display,"waveText",w);Ref(display,"killsText",k);Ref(display,"ammoText",a);Ref(display,"healthText",h);Ref(display,"rifle",rifle);Ref(display,"playerHealth",health);
        }
        static GameObject Panel(Transform parent,string name,Vector2 anchor,Vector2 size,Color color){var g=new GameObject(name,typeof(RectTransform),typeof(Image));g.transform.SetParent(parent,false);var r=g.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=anchor;r.sizeDelta=size;g.GetComponent<Image>().color=color;return g;}
        static GameObject Button(Transform parent,string text,Vector2 anchor,Vector2 size){var g=Panel(parent,text+"_Button",anchor,size,new Color(.12f,.17f,.2f,.78f));g.AddComponent<Button>();var t=Label(g.transform,text,new Vector2(.5f,.5f));t.rectTransform.sizeDelta=size;return g;}
        static void AddButton(Transform p,string text,Vector2 anchor,Vector2 size,UnityEngine.Events.UnityAction action){Button(p,text,anchor,size).GetComponent<Button>().onClick.AddListener(action);}
        static Text Label(Transform p,string value,Vector2 anchor){var g=new GameObject(value.Replace(" ","_"),typeof(RectTransform),typeof(Text));g.transform.SetParent(p,false);var r=g.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=anchor;r.sizeDelta=new Vector2(320,60);var t=g.GetComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.text=value;t.fontSize=28;t.color=Color.white;t.alignment=TextAnchor.MiddleCenter;return t;}
        static Material Mat(string name,Color color,float smooth){var shader=Shader.Find("Universal Render Pipeline/Lit");if(shader==null)shader=Shader.Find("Standard");var m=new Material(shader){name=name,color=color};if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",smooth);AssetDatabase.CreateAsset(m,"Assets/Materials/"+name+".mat");return m;}
        static void Folder(string path){if(AssetDatabase.IsValidFolder(path))return;var parent=System.IO.Path.GetDirectoryName(path).Replace("\\","/");var name=System.IO.Path.GetFileName(path);if(!AssetDatabase.IsValidFolder(parent))Folder(parent);AssetDatabase.CreateFolder(parent,name);}
        static void Ref(Object target,string field,Object value){var s=new SerializedObject(target);s.FindProperty(field).objectReferenceValue=value;s.ApplyModifiedPropertiesWithoutUndo();}
        static void ArrayRef(Object target,string field,Object[] values){var s=new SerializedObject(target);var p=s.FindProperty(field);p.arraySize=values.Length;for(int i=0;i<values.Length;i++)p.GetArrayElementAtIndex(i).objectReferenceValue=values[i];s.ApplyModifiedPropertiesWithoutUndo();}
    }
}
#endif