using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public sealed partial class CampusGame : MonoBehaviour
    {
        public const int BooksPerBuilding = 3, PagesPerBook = 2;
        public const int ChargeSegments=3;
        public const float MaxCharge=75f, BatteryCharge=MaxCharge/ChargeSegments;
        public int Books { get; private set; }
        public int Pages { get; private set; }
        public float Radiation { get; private set; }
        public bool Power { get; private set; }
        public bool Won { get; private set; }
        public Transform Player { get; private set; }
        public Camera View { get; private set; }
        public Light Torch { get; private set; }
        public readonly string[] Slots = new string[4];
        public int Selected=-1;
        public string Equipped => Selected>=0 && Selected<Slots.Length ? Slots[Selected] : null;
        internal bool Visiting { get; set; }
        public bool Playing => !paused && !Won;
        public bool LadderPlaced => session && session.Ladder.Installed;
        internal LocalSession Session => session;
        public bool HasKey { get; private set; }
        public float Charge { get; private set; }
        public float KeyProgress { get; private set; }
        HeldItems held;
        bool torchOn=true, collapsed;
        float radiationClock;
        public float NoticeUntil;
        public string Notice = "";
        public static CampusGame Instance { get; private set; }
        bool paused;
        float yaw=180, pitch, velocity;
        bool crouch;
        CharacterController controller;
        readonly HashSet<string> shared = new HashSet<string>();
        readonly List<string> history = new List<string>();
        LocalSession session;
        string address = "127.0.0.1";
        public bool HasCloak { get; private set; }
        public bool WearingCloak { get; private set; }
        bool inventory;
        int inspected;
        VoiceChat voice;
        WorldAction focus;
        bool canKey;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartGame()
        {
            if (FindAnyObjectByType<CampusGame>()) return;
            new GameObject("Last Lecture").AddComponent<CampusGame>();
        }

        void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 60;
            CampusWorld.Build(this);
            var player = new GameObject("Player");
            Player = player.transform;
            Player.position = CampusWorld.MapPoint(new Vector3(0, .15f, 39));
            Player.rotation=Quaternion.Euler(0,yaw,0);
            controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f; controller.center = new Vector3(0,.9f,0);
            controller.stepOffset = .36f; controller.radius = .32f;
            var cameraObject = new GameObject("First person camera");
            cameraObject.transform.SetParent(Player, false);
            cameraObject.transform.localPosition = new Vector3(0,1.58f,0);
            View = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            View.tag = "MainCamera"; View.fieldOfView = 72; View.farClipPlane = 315; View.nearClipPlane=.055f;
            // Each corridor has several local luminaires. Deferred lighting evaluates them
            // per pixel instead of choosing four lights for an entire combined floor mesh.
            View.renderingPath=RenderingPath.DeferredShading;
            var distances=new float[32];
            distances[CampusWorld.SmallDetails]=24;
            distances[CampusWorld.Furnishings]=42;
            View.layerCullDistances=distances;
            View.layerCullSpherical=true;
            View.backgroundColor=RenderSettings.fogColor;
            var torchObject = new GameObject("Flashlight");
            torchObject.transform.SetParent(cameraObject.transform, false);
            Torch = torchObject.AddComponent<Light>();
            Torch.type = LightType.Spot; Torch.range = 21; Torch.spotAngle = 52;
            Torch.cullingMask=~(1<<2);
            Torch.intensity = 2.45f; Torch.shadows = LightShadows.Soft;
            held=View.gameObject.AddComponent<HeldItems>();
            held.Show(Equipped);
            session = gameObject.AddComponent<LocalSession>();
            session.Initialize(this);
            hands=new StudentHands(View.transform);
            voice=gameObject.AddComponent<VoiceChat>();
            voice.Initialize(session);
            gameObject.AddComponent<RadiationEffects>().Initialize(this);
            Lock(true);
            RoomPreviewCapture.StartIfRequested(this);
            StartHudPreview();
        }

        void Lock(bool value)
        {
            paused = !value;
            inventory=false;
            KeyProgress=0;
            focus=null;
            canKey=false;
            Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !value;
        }

        public void Message(string message)
        {
            Notice = message; NoticeUntil = Time.time + 3.5f;
        }

        public void Take(string id, string kind)
        {
            Commit(kind,id);
        }

        public void Commit(string kind,string id="")
        {
            string entry=kind+"|"+id;
            if(!ApplyShared(entry)) return;
            if(session) session.Publish(entry);
        }

        public void Replay(string entry) { ApplyShared(entry); }
        public IEnumerable<string> History => history;

        bool ApplyShared(string entry)
        {
            if(!shared.Add(entry)) return false;
            history.Add(entry);
            string[] parts=entry.Split('|');
            string kind=parts[0], id=parts.Length>1?parts[1]:"";
            if(kind=="book" || kind=="page")
            {
                if(kind=="book") { Books++; Message("Тетрадь найдена"); }
                else { Pages++; Message("Страница восстановлена"); }
                foreach(var a in FindObjectsByType<WorldAction>())
                    if(a.Kind==kind && a.Id==id) Destroy(a.gameObject);
            }
            else if(kind=="archive") CampusWorld.OpenArchive();
            else if(kind=="doorOpen" || kind=="doorClosed")
            {
                var opposite=(kind=="doorOpen"?"doorClosed":"doorOpen")+"|"+id;
                shared.Remove(opposite); history.Remove(opposite);
                HingedDoor.SetState(id,kind=="doorOpen");
            }
            else if(kind=="flashlightTaken")
            {
                foreach(var a in FindObjectsByType<WorldAction>())
                    if(a.Kind=="flashlight" && a.Id==id) Destroy(a.gameObject);
            }
            else if(kind=="batteryTaken")
            {
                foreach(var a in FindObjectsByType<WorldAction>(FindObjectsInactive.Include))
                    if(a.Kind=="battery" && a.Id==id) Destroy(a.gameObject);
            }
            else if(kind=="key") { HasKey=true; CampusPatrol.RemoveGuardKey(); }
            else if(kind=="won") { Won=true; Lock(false); }
            return true;
        }

        public bool TakeTool(string name)
        {
            for (int i=0;i<Slots.Length;i++) if (string.IsNullOrEmpty(Slots[i]))
            { Slots[i]=name; Selected=i; Message("Подобрано: " + name); return true; }
            Message("Инвентарь заполнен"); return false;
        }

        public void SelectSlot(int index)
        {
            if(index<0 || index>=Slots.Length) return;
            Selected=Selected==index ? -1 : index;
        }

        public void TakeCloak()
        {
            if(HasCloak) return;
            HasCloak=true;
            ToggleCloak();
        }

        public void ToggleCloak()
        {
            if(!HasCloak) { Message("Плащ у правого входа в главный корпус"); return; }
            WearingCloak=!WearingCloak;
            Message(WearingCloak ? "Плащ надет. Доза больше не растёт" : "Плащ снят. Радиация накапливается");
        }

        void OpenInventory()
        {
            Lock(false);
            inventory=true;
            inspected=Selected>=0 && Equipped!=null ? Selected : HasCloak ? Slots.Length :
                Mathf.Max(0,System.Array.FindIndex(Slots,item=>item!=null));
        }

        public void ReplaceBattery()
        {
            int flashlight=System.Array.IndexOf(Slots,"Фонарик");
            if(flashlight<0) { Message("Сначала найди фонарик"); return; }
            if(Charge>=MaxCharge) { Message("Заряд ещё полный"); return; }
            int battery=System.Array.IndexOf(Slots,"Батарейка");
            if(battery<0) { Message("Нужна батарейка"); return; }
            Slots[battery]=null; Charge=Mathf.Min(MaxCharge,Charge+BatteryCharge); Selected=flashlight; torchOn=true;
            Message("Батарейка заменена");
        }

        public void Decontaminate() { Radiation = 0; radiationClock=0; collapsed=false; Message("Радиация сброшена"); }
        public void AdvanceRadiation(float seconds)
        {
            if(WearingCloak || Radiation>=100 || seconds<=0) return;
            radiationClock+=seconds;
            int ticks=Mathf.FloorToInt(radiationClock/1.8f);
            if(ticks>0)
            {
                Radiation=Mathf.Min(100,Radiation+ticks);
                radiationClock-=ticks*1.8f;
            }
        }
        public void Exit()
        {
            if (Books >= 9 && Pages >= 18 && HasKey)
            { Commit("won"); }
            else Message("Нужны все записи и ключ КПП");
        }

        void Update()
        {
            if (!Player || hudPreview) return;
            UpdateFrameCounter();
            CampusWorld.UpdateLights(Player.position);
            if (Won) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if(repairing) StopRepair(); else Lock(paused);
                return;
            }
            if (Input.GetKeyDown(KeyCode.Tab) && (Playing || inventory) && !Busy && !session.Ladder.Carrying)
            {
                if(inventory) Lock(true); else OpenInventory();
                return;
            }
            if(inventory)
            {
                for(int i=0;i<Slots.Length;i++)
                    if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) inspected=i;
                if(Input.GetKeyDown(KeyCode.C)) { inspected=Slots.Length; ToggleCloak(); }
                else if(Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return)) UseInspected();
                return;
            }
            if (paused || Won) return;
            Vector3 p = Player.position;
            CampusWorld.SetBlackout(!Power && CampusWorld.InBuildingB(p));
            if(!Visiting) AdvanceRadiation(Time.deltaTime);
            if (Radiation >= 100 && !collapsed)
            {
                collapsed=true;
                Message("Радиация 100%. Найди туалет для дезактивации.");
            }
            if(UpdateSpecial()) return;
            yaw += Input.GetAxis("Mouse X") * 2.4f;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 2.4f,-85,85);
            Player.rotation = Quaternion.Euler(0,yaw,0);
            View.transform.localRotation = Quaternion.Euler(pitch,0,0);
            if (!session.Ladder.Carrying && (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl)))
            {
                if (!crouch || !Physics.CheckSphere(Player.position + Vector3.up*1.52f,.28f))
                    crouch = !crouch;
                controller.height = crouch ? 1.05f : 1.8f;
                controller.center = Vector3.up * controller.height * .5f;
            }
            View.transform.localPosition=Vector3.MoveTowards(View.transform.localPosition,Vector3.up*(crouch?.83f:1.58f),4*Time.deltaTime);
            if(TraversalInput()) return;
            float speed = crouch ? 1.6f : Input.GetKey(KeyCode.LeftShift) ? 2 : 4.2f;
            Vector3 move = Vector3.ClampMagnitude(Player.right*Input.GetAxisRaw("Horizontal") + Player.forward*Input.GetAxisRaw("Vertical"),1);
            if(session.Ladder.Carrying) { move=session.Ladder.Limit(move); speed=2.65f; }
            if (controller.isGrounded && velocity < 0) velocity = -2;
            if (controller.isGrounded && !crouch && !session.Ladder.Carrying && Input.GetKeyDown(KeyCode.Space)) velocity = 7;
            velocity -= 22 * Time.deltaTime;
            controller.Move((move*speed + Vector3.up*velocity)*Time.deltaTime);
            if(session.Ladder.Carrying || braced)
            {
                Stow();
                float lift=0;
                if(braced) foreach(var other in session.Students)
                    if(other.Pose==StudentPose.Boost && Vector3.Distance(other.Feet,Player.position)<2.6f)
                        lift=Mathf.Sin(Mathf.Clamp01(other.Progress*1.65f)*Mathf.PI);
                PoseTime=lift;
                hands.Animate(Pose,lift);
                return;
            }
            hands.Hide();
            PoseTime=0;
            for (int i=0;i<Slots.Length;i++)
                if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) SelectSlot(i);
            if (Input.GetKeyDown(KeyCode.C)) ToggleCloak();
            if (Input.GetKeyDown(KeyCode.F))
            {
                if(System.Array.IndexOf(Slots,"Фонарик")<0) Message("Сначала найди фонарик");
                else if(Charge<=0) Message("Нужна батарейка — R");
                else torchOn=!torchOn;
            }
            if(Input.GetKeyDown(KeyCode.R)) ReplaceBattery();
            SyncHeld();
            if(Torch.enabled) Charge=Mathf.Max(0,Charge-Time.deltaTime);
            canKey=CampusPatrol.Guard && CampusPatrol.Guard.CanTakeKey(Player.position);
            focus=null;
            cabinet=null;
            if(!canKey && Physics.Raycast(View.transform.position,View.transform.forward,out RaycastHit hit,3.2f))
            {
                focus=hit.collider.GetComponentInParent<WorldAction>();
                var door=hit.collider.GetComponentInParent<HingedDoor>();
                if(door && door.IsCabinet && door.CanEnter(Player.position)) cabinet=door;
            }
            if(cabinet && Input.GetKeyDown(KeyCode.H)) { HideIn(cabinet); return; }
            if(canKey && Input.GetKey(KeyCode.E))
            {
                KeyProgress+=Time.deltaTime;
                if(KeyProgress>=5)
                {
                    if(TakeTool("Ключ КПП")) Commit("key");
                    KeyProgress=0;
                }
            }
            else KeyProgress=0;
            if (Input.GetKeyDown(KeyCode.G))
            {
                Vector3 point=View.transform.position+View.transform.forward*9;
                if(Physics.Raycast(View.transform.position,View.transform.forward,out RaycastHit noiseHit,9))
                    point=noiseHit.point+noiseHit.normal*.2f;
                session.Noise(point); Message("Шум отвлёк ближайший патруль");
            }
            if (focus && Input.GetKeyDown(KeyCode.E))
            {
                focus.Use(this);
                focus=null;
            }
        }

        public void Teleport(Vector3 p)
        {
            CancelMovement();
            controller.enabled=false; Player.position=p; controller.enabled=true; velocity=0;
        }

        void SyncHeld()
        {
            Torch.enabled=Equipped=="Фонарик" && torchOn && Charge>0;
            if(Torch.enabled)
            {
                // Dim the hotspot on nearby pickups and doors.
                bool close=Physics.Raycast(View.transform.position,View.transform.forward,out RaycastHit surface,8);
                Torch.intensity=close ? Mathf.Lerp(.55f,3.8f,Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.3f,8,surface.distance))) : 3.8f;
            }
            held.Show(Equipped);
        }
    }

    public sealed class WorldAction : MonoBehaviour
    {
        public string Kind, Id;
        public RestroomStall Stall;
        public HingedDoor Door;
        public string Prompt => Door ? (Door.Locked?"Двери закрыты":(Door.IsOpen?"Закрыть":"Открыть")+(Door.IsCabinet?" шкаф":" дверь")) : Kind=="flashlight"?"Подобрать фонарик":Kind=="book"?"Подобрать тетрадь":Kind=="page"?"Подобрать страницу":
            Kind=="cloak"?"Надеть защитный плащ":Kind=="toilet"?"Сбросить радиацию":Kind=="power"?(CampusGame.Instance.Power?"Генератор работает":"Запустить генератор"):
            Kind=="ladder"?CampusGame.Instance.Session.Ladder.Prompt:Kind=="battery"?"Подобрать батарейку":
            Kind=="exit"?"Выйти с территории":"Отвлечь патруль";
        public void Use(CampusGame game)
        {
            if(Door) { Door.Toggle(game); return; }
            switch(Kind)
            {
                case "book": case "page": game.Take(Id,Kind); break;
                // Personal equipment. Every participant can take their own cloak.
                case "cloak": game.TakeCloak(); gameObject.SetActive(false); break;
                case "toilet":
                    if(Stall && Stall.Contains(game.Player.position)) game.Decontaminate();
                    else game.Message("Зайди в кабинку"); break;
                case "power": game.StartRepair(this); break;
                case "ladder": game.Session.LadderAction("take"); break;
                case "flashlight": if(game.TakeTool("Фонарик")) game.Commit("flashlightTaken",Id); break;
                case "battery": if(game.TakeTool("Батарейка")) game.Commit("batteryTaken",Id); break;
                case "exit": game.Exit(); break;
            }
        }
    }
}
