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
        internal CampusVisibility Visibility { get; private set; }
        public Light Torch { get; private set; }
        public readonly string[] Slots = new string[4];
        public int Selected=-1;
        public string Equipped => Selected>=0 && Selected<Slots.Length ? Slots[Selected] : null;
        internal bool Visiting { get; set; }
        internal bool FastVisit { get; set; } = true;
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
        internal Footsteps Steps { get; private set; }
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
            LoadOptions();
            Instance = this;
            session=gameObject.AddComponent<LocalSession>();
            Application.runInBackground=true;
            if(DirectStart()) BeginMatch();
            else OpenTitle();
        }
        internal void BeginMatch()
        {
            if(Player) return;
            ReleaseStudio();
            if(titleCamera) { titleCamera.gameObject.SetActive(false); Destroy(titleCamera.gameObject); }
            if(shade) Destroy(shade);
            ui?.ReleaseTitle();
            PlayerPrefs.Save();
            options=false;
            var cameraObject = new GameObject("First person camera");
            Visibility=cameraObject.AddComponent<CampusVisibility>();
            CampusWorld.Build(this);
            var player = new GameObject("Player");
            Player = player.transform;
            Player.position = CampusWorld.MapPoint(new Vector3(0, .15f, 39));
            Player.rotation=Quaternion.Euler(0,yaw,0);
            controller = player.AddComponent<CharacterController>();
            CampusPatrol.AllowPassage(controller);
            Steps=player.AddComponent<Footsteps>();
            controller.height = 1.8f; controller.center = new Vector3(0,.9f,0);
            controller.stepOffset = .36f; controller.radius = .32f;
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
            distances[CampusWorld.IndoorFixtures]=96;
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
            session.Initialize(this);
            hands=new StudentHands(View.transform);
            voice=gameObject.AddComponent<VoiceChat>();
            voice.Initialize(session);
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--title-check")>=0) voice.enabled=false;
            gameObject.AddComponent<RadiationEffects>().Initialize(this);
            Lock(true);
            quickCall=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--roll-call")>=0;
            if(quickCall) ReturnToCall();
            RoomPreviewCapture.StartIfRequested(this);
            StartHudPreview();
        }

        void Lock(bool value)
        {
            StopPush();
            EndCut();
            ReleaseDoor();
            if(value && paused && options) PlayerPrefs.Save();
            paused = !value;
            RefreshFrameLimit();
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
            else if(kind=="roll") Calling=true;
            else if(kind=="answered")
            {
                Calling=false; Answered=true;
                Message("Перекличка окончена. Забери тетрадь");
            }
            else if(kind=="archive") CampusWorld.OpenArchive();
            else if(kind=="doorOpen" || kind=="doorClosed")
            {
                var opposite=(kind=="doorOpen"?"doorClosed":"doorOpen")+"|"+id;
                shared.Remove(opposite); history.Remove(opposite);
                HingedDoor.SetState(id,kind=="doorOpen");
            }
            else if(kind=="won") { Won=true; CloseTablet(); Lock(false); }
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
            session.DropGear("Батарейка",true);
        }
        internal void BatteryInstalled()
        {
            int flashlight=System.Array.IndexOf(Slots,"Фонарик");
            if(flashlight<0) return;
            Charge=Mathf.Min(MaxCharge,Charge+BatteryCharge); Selected=flashlight; torchOn=true;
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
            if(!Player) { TitleInput(); return; }
            if(hudPreview) return;
            UpdateFrameCounter();
            CampusWorld.UpdateLights(monitor?monitor.transform.position:Player.position);
            if (Won) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if(tabletOpen) CloseTablet(); else if(repairing) StopRepair(); else Lock(paused);
                return;
            }
            if (!tabletOpen && Input.GetKeyDown(KeyCode.Tab) && (Playing || inventory) && !Busy && !session.Ladder.Carrying)
            {
                if(inventory) Lock(true); else OpenInventory();
                return;
            }
            if(inventory)
            {
                for(int i=0;i<Slots.Length;i++)
                    if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) inspected=i;
                if(Input.GetKeyDown(KeyCode.Q)) { Discard(inspected); return; }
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
            Haunting(p);
            if(TabletInput()) { EndCut(); return; }
            if(UpdateSpecial()) return;
            yaw += Input.GetAxis("Mouse X") * sensitivity;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * sensitivity,-85,85);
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
            bool quiet=crouch || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            float speed = crouch ? 1.6f : quiet ? 2 : 4.2f;
            if(Visiting && FastVisit) speed*=2.5f;
            Vector3 move = Vector3.ClampMagnitude(Player.right*Input.GetAxisRaw("Horizontal") + Player.forward*Input.GetAxisRaw("Vertical"),1);
            if(session.Ladder.Carrying) { move=session.Ladder.Limit(move); speed=Mathf.Min(speed,2.65f); }
            if (controller.isGrounded && velocity < 0) velocity = -2;
            if (controller.isGrounded && !crouch && !session.Ladder.Carrying && Input.GetKeyDown(KeyCode.Space)) velocity = 7;
            velocity -= 22 * Time.deltaTime;
            controller.Move((move*speed + Vector3.up*velocity)*Time.deltaTime);
            if(move.sqrMagnitude>0) CheckGlass(p);
            if(move.sqrMagnitude>0 && Steps.Travel(Player.position-p,controller.isGrounded,quiet)) session.Step();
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
            if(Input.GetKeyDown(KeyCode.Q)) { Discard(Selected); return; }
            if(Input.GetKeyDown(KeyCode.R)) ReplaceBattery();
            SyncHeld();
            if(Torch.enabled) Charge=Mathf.Max(0,Charge-Time.deltaTime);
            canKey=CampusPatrol.Guard && CampusPatrol.Guard.CanTakeKey(Player.position);
            focus=null;
            cabinet=null;
            if(!canKey && Physics.Raycast(View.transform.position,View.transform.forward,out RaycastHit hit,3.2f))
            {
                focus=hit.collider.GetComponentInParent<WorldAction>();
                if(!focus && DeskTarget(hit)) { EndCut(); return; }
                var door=hit.collider.GetComponentInParent<HingedDoor>();
                if(door && door.IsCabinet && door.CanEnter(Player.position)) cabinet=door;
                DoorInput(door);
                if(holding) return;
                if(door && door.Heavy && !door.Locked && !door.IsOpen && ForwardUse &&
                    door.Pusher<0 && door.WithinReach(Player.position))
                {
                    TryDoor(door);
                    if(pressing) return;
                }
            }
            if(cabinet && Input.GetKeyDown(KeyCode.H)) { HideIn(cabinet); return; }
            if(canKey && Input.GetKey(KeyCode.E))
            {
                KeyProgress+=Time.deltaTime;
                if(KeyProgress>=5)
                {
                    session.ClaimGear("guard-key");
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
            GateInput();
            if (focus && focus.Kind!="gate" && Input.GetKeyDown(KeyCode.E))
            {
                focus.Use(this);
                focus=null;
            }
        }

        public void Teleport(Vector3 p)
        {
            CancelMovement();
            controller.enabled=false; Player.position=p; controller.enabled=true; velocity=0;
            CampusPatrol.AllowPassage(controller);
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
        public string Prompt => Kind=="gate"?CampusGame.Instance.GatePrompt:Kind=="device"?"Взять · "+Id:Kind=="key"?"Подобрать ключ КПП":Door ? Door.Prompt : Kind=="flashlight"?"Подобрать фонарик":
            Kind=="book" && Id=="2-0" && !CampusGame.Instance.Answered && !CampusGame.Instance.Visiting?"Перекличка":
            Kind=="book"?"Подобрать тетрадь":Kind=="page"?"Подобрать страницу":
            Kind=="cloak"?"Надеть защитный плащ":Kind=="toilet"?"Сбросить радиацию":Kind=="power"?CampusGame.Instance.GeneratorPrompt(this):
            Kind=="ladder"?CampusGame.Instance.Session.Ladder.Prompt:Kind=="battery"?"Подобрать батарейку":
            Kind=="exit"?"Выйти с территории":"Отвлечь патруль";
        public void Use(CampusGame game)
        {
            if(Door) { Door.Toggle(game); return; }
            switch(Kind)
            {
                case "book": if(Id=="2-0") game.TouchBook(); else game.Take(Id,Kind); break;
                case "page": game.Take(Id,Kind); break;
                case "cloak": case "key": case "device": case "battery": case "flashlight": game.Session.ClaimGear(Id); break;
                case "toilet":
                    if(Stall && Stall.Contains(game.Player.position)) game.Decontaminate();
                    else game.Message("Зайди в кабинку"); break;
                case "power": game.StartRepair(this); break;
                case "ladder": game.Session.LadderAction("take"); break;

                case "exit": game.Exit(); break;
            }
        }
    }
}
