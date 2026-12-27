using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DarkSchool
{
    [DefaultExecutionOrder(-100)]
    public class GameRuntimeBootstrap : MonoBehaviour
    {
        [SerializeField] private bool buildOnStart = true;
        private SchoolStoryDirector story;
        private Text subtitle;
        private SchoolGate _yardGate;
        private SchoolDoorController _mainDoor;
        private SchoolDoorController _classroomDoor;
        private Text objective;

        private void Start()
        {
            if (buildOnStart) BuildGame();
        }

        [ContextMenu("Build Karanlik Okul Gameplay")]
        public void BuildGame()
        {
            if (transform.childCount > 0) return;
            BuildWorld();
            BuildPlayerAndCamera();
            BuildInterface();
        }

        private void BuildWorld()
        {
            var world = new GameObject("School World");
            world.transform.SetParent(transform, false);
            var courtyard = world.AddComponent<SchoolCourtyardBootstrap>();
            courtyard.Build();

            // Replace the facade's solid centre with a genuine walk-through entrance.
            Transform facade = world.transform.Find("Main school facade");
            if (facade) Destroy(facade.gameObject);
            Cube(world.transform, "Left school wing", new Vector3(-10.1f, 5.1f, 13.5f), new Vector3(10.8f, 10f, 5f), ColorFor(0.66f,0.64f,0.57f));
            Cube(world.transform, "Right school wing", new Vector3(10.1f, 5.1f, 13.5f), new Vector3(10.8f, 10f, 5f), ColorFor(0.66f,0.64f,0.57f));
            Cube(world.transform, "Entrance lintel", new Vector3(0, 9.2f, 13.5f), new Vector3(9.4f, 1.8f, 5f), ColorFor(0.66f,0.64f,0.57f));

            SchoolDoorController mainDoor = MakeDoor(world.transform, "School entrance doors", new Vector3(0, 0, 10.95f), 2.5f, 3.5f);
            SchoolDoorController classDoor = MakeDoor(world.transform, "Classroom double doors", new Vector3(0, 0, 25f), 2.2f, 3.1f);
            _mainDoor = mainDoor; _classroomDoor = classDoor;
            BuildClassroom(world.transform);
            story = gameObject.AddComponent<SchoolStoryDirector>();

            var storyCanvas = CreateCanvas("Story UI");
            objective = MakeText(storyCanvas.transform, "Objective", new Vector2(0,1), new Vector2(0,1), new Vector2(22,-22), new Vector2(640,48), 18, TextAnchor.MiddleLeft);
            subtitle = MakeText(storyCanvas.transform, "Subtitle", new Vector2(.5f,1), new Vector2(.5f,1), new Vector2(0,-82), new Vector2(760,62), 20, TextAnchor.MiddleCenter);
            story.Configure(objective, subtitle);

            var friendZone = new GameObject("Friend story checkpoint");
            friendZone.transform.SetParent(world.transform, false);
            friendZone.transform.localPosition = new Vector3(0, 0, 1);
            var friendCollider = friendZone.AddComponent<BoxCollider>();
            friendCollider.size = new Vector3(8, 3, 5);
            friendZone.AddComponent<StoryCheckpoint>().Configure(StoryCheckpoint.CheckpointType.Friend, story);

            var yardGate = world.GetComponent<SchoolGate>();
            _yardGate = yardGate;
            var interaction = gameObject.AddComponent<PlayerInteraction>();
            interaction.Configure(null, yardGate, mainDoor, classDoor, story, subtitle);
            _pendingInteraction = interaction;
        }

        private PlayerInteraction _pendingInteraction;

        private void BuildPlayerAndCamera()
        {
            var player = new GameObject("Player — Student");
            player.transform.SetParent(transform, false);
            player.transform.position = new Vector3(0, 0, -20);
            var characterController = player.AddComponent<CharacterController>();
            characterController.height = 1.9f;
            characterController.radius = .34f;
            characterController.center = new Vector3(0, .95f, 0);
            characterController.slopeLimit = 45f;
            characterController.stepOffset = .3f;
            player.AddComponent<PlayerCharacterVisual>().Build();
            var pivot = new GameObject("Camera target").transform;
            pivot.SetParent(player.transform, false);
            pivot.localPosition = new Vector3(0, 1.45f, 0);

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 62;
            camera.nearClipPlane = .08f;
            camera.farClipPlane = 180;
            cameraObject.AddComponent<AudioListener>();
            var rig = cameraObject.AddComponent<ThirdPersonCameraRig>();
            rig.Configure(pivot);
            var controller = player.AddComponent<ThirdPersonMobileController>();
            _controller = controller;
            _cameraRig = rig;
            _playerTransform = player.transform;
            if (_pendingInteraction) _pendingInteraction.Configure(player.transform, _yardGate, _mainDoor, _classroomDoor, story, subtitle);
        }

        private ThirdPersonMobileController _controller;
        private ThirdPersonCameraRig _cameraRig;
        private Transform _playerTransform;

        private void BuildInterface()
        {
            var canvas = CreateCanvas("Mobile Controls");
            var stickBack = MakeImage(canvas.transform, "Movement joystick", new Vector2(0,0), new Vector2(0,0), new Vector2(105,112), new Vector2(142,142), new Color(.05f,.08f,.1f,.55f));
            var stickHandle = MakeImage(stickBack.transform, "Joystick handle", new Vector2(.5f,.5f), new Vector2(.5f,.5f), Vector2.zero, new Vector2(58,58), new Color(.85f,.9f,.92f,.85f));
            var joystick = stickBack.gameObject.AddComponent<MobileJoystick>();
            joystick.Configure(stickBack, stickHandle);
            if (_controller) _controller.Configure(joystick, _cameraRig.transform);

            var look = MakeImage(canvas.transform, "Camera look region", new Vector2(.48f,.22f), new Vector2(1,.91f), Vector2.zero, Vector2.zero, new Color(1,1,1,.001f));
            look.gameObject.AddComponent<MobileLookArea>().Configure(_cameraRig);

            var run = MakeButton(canvas.transform, "RUN", new Vector2(1,0), new Vector2(1,0), new Vector2(-90,112), new Vector2(94,94));
            run.gameObject.AddComponent<HoldRunButton>().Configure(_controller);
            var interact = MakeButton(canvas.transform, "ACTION", new Vector2(1,0), new Vector2(1,0), new Vector2(-205,112), new Vector2(94,94));
            interact.onClick.AddListener(() => { if (_pendingInteraction) _pendingInteraction.Interact(); });
            MakeText(canvas.transform, "Control hint", new Vector2(.5f,0), new Vector2(.5f,0), new Vector2(0,18), new Vector2(500,30), 13, TextAnchor.MiddleCenter).text = "SOL JOYSTICK: HAREKET   ·   SAĞ TARAF: KAMERA";
        }

        private void BuildClassroom(Transform parent)
        {
            Material floor = MakeMaterial("Classroom floor", new Color(.35f,.31f,.26f));
            Material wall = MakeMaterial("Classroom wall", new Color(.72f,.70f,.63f));
            Material wood = MakeMaterial("Desk wood", new Color(.35f,.22f,.13f));
            Material board = MakeMaterial("Chalkboard", new Color(.07f,.19f,.16f));
            Cube(parent, "Classroom floor", new Vector3(0,-.1f,38), new Vector3(18,.2f,20), floor);
            Cube(parent, "Classroom rear wall", new Vector3(0,4,48), new Vector3(18,8,.25f), wall);
            Cube(parent, "Classroom left wall", new Vector3(-9,4,38), new Vector3(.25f,8,20), wall);
            Cube(parent, "Classroom right wall", new Vector3(9,4,38), new Vector3(.25f,8,20), wall);
            Cube(parent, "Classroom ceiling", new Vector3(0,8,38), new Vector3(18,.2f,20), wall);
            Cube(parent, "Blackboard", new Vector3(0,3.2f,47.75f), new Vector3(7,2.3f,.12f), board);
            for (int row=0; row<3; row++)
            for (int col=0; col<4; col++)
            {
                float x=-6+col*4, z=34+row*3.4f;
                Cube(parent,"Student desk",new Vector3(x,.95f,z),new Vector3(1.8f,.16f,1),wood);
                Cube(parent,"Desk leg",new Vector3(x-.72f,.48f,z-.32f),new Vector3(.08f,.9f,.08f),wood);
                Cube(parent,"Desk leg",new Vector3(x+.72f,.48f,z+.32f),new Vector3(.08f,.9f,.08f),wood);
            }
            Cube(parent,"Teacher desk",new Vector3(0,1,44.7f),new Vector3(3,.18f,1.2f),wood);
            var lamp = new GameObject("Classroom ceiling light").AddComponent<Light>();
            lamp.transform.SetParent(parent,false);lamp.transform.position=new Vector3(0,7.2f,38);
            lamp.type=LightType.Point;lamp.range=22;lamp.intensity=2.2f;lamp.color=new Color(1f,.86f,.68f);
        }

        private SchoolDoorController MakeDoor(Transform parent,string label,Vector3 position,float halfWidth,float height)
        {
            Material doorMat=MakeMaterial(label+" wood",new Color(.25f,.16f,.11f));
            var root=new GameObject(label);root.transform.SetParent(parent,false);root.transform.localPosition=position;
            var left=new GameObject("Left leaf hinge").transform;left.SetParent(root.transform,false);left.localPosition=new Vector3(-halfWidth,0,0);
            var right=new GameObject("Right leaf hinge").transform;right.SetParent(root.transform,false);right.localPosition=new Vector3(halfWidth,0,0);
            Cube(left,"Left wooden door",new Vector3(halfWidth*.5f,height*.5f,0),new Vector3(halfWidth,height,.16f),doorMat);
            Cube(right,"Right wooden door",new Vector3(-halfWidth*.5f,height*.5f,0),new Vector3(halfWidth,height,.16f),doorMat);
            var controller=root.AddComponent<SchoolDoorController>();controller.Configure(left,right);
            return controller;
        }

        private Canvas CreateCanvas(string label)
        {
            var go=new GameObject(label,typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            if(!FindObjectOfType<EventSystem>())new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            return canvas;
        }

        private Image MakeImage(Transform parent,string label,Vector2 anchorMin,Vector2 anchorMax,Vector2 anchoredPosition,Vector2 size,Color color)
        {
            var go=new GameObject(label,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>();rect.anchorMin=anchorMin;rect.anchorMax=anchorMax;rect.pivot=new Vector2(.5f,.5f);rect.anchoredPosition=anchoredPosition;rect.sizeDelta=size;
            var image=go.GetComponent<Image>();image.color=color;image.raycastTarget=true;return image;
        }

        private Button MakeButton(Transform parent,string label,Vector2 min,Vector2 max,Vector2 pos,Vector2 size)
        {
            var image=MakeImage(parent,label,min,max,pos,size,new Color(.10f,.18f,.24f,.82f));
            var button=image.gameObject.AddComponent<Button>();button.targetGraphic=image;
            var text=MakeText(image.transform,"Label",new Vector2(0,0),new Vector2(1,1),Vector2.zero,Vector2.zero,18,TextAnchor.MiddleCenter);text.text=label;text.color=Color.white;
            return button;
        }

        private Text MakeText(Transform parent,string label,Vector2 min,Vector2 max,Vector2 pos,Vector2 size,int fontSize,TextAnchor alignment)
        {
            var go=new GameObject(label,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>();rect.anchorMin=min;rect.anchorMax=max;rect.pivot=new Vector2(.5f,.5f);rect.anchoredPosition=pos;rect.sizeDelta=size;
            var text=go.GetComponent<Text>();text.font=Resources.GetBuiltinResource<Font>("Arial.ttf");text.fontSize=fontSize;text.alignment=alignment;text.color=Color.white;text.horizontalOverflow=HorizontalWrapMode.Wrap;text.verticalOverflow=VerticalWrapMode.Overflow;text.text="";
            return text;
        }

        private Transform Cube(Transform parent,string label,Vector3 position,Vector3 scale,Material material)
        {
            var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);cube.name=label;cube.transform.SetParent(parent,false);cube.transform.localPosition=position;cube.transform.localScale=scale;cube.GetComponent<Renderer>().sharedMaterial=material;return cube.transform;
        }

        private Material MakeMaterial(string label,Color color)
        {
            Shader shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");
            return new Material(shader){name=label,color=color};
        }
        private Material ColorFor(float r,float g,float b)=>MakeMaterial("School facade",new Color(r,g,b));
    }
}