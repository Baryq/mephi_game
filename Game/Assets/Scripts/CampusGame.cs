using UnityEngine;
using System.Collections.Generic;

namespace LastLecture
{
    public sealed class CampusGame : MonoBehaviour
    {
        public const int BooksPerBuilding = 3, PagesPerBook = 2;
        public int Books { get; private set; }
        public int Pages { get; private set; }
        public float Radiation { get; private set; }
        public bool Power { get; private set; }
        public bool Won { get; private set; }
        public Transform Player { get; private set; }
        public Camera View { get; private set; }
        public Light Torch { get; private set; }
        public readonly string[] Slots = new string[4];
        public int Selected;
        public bool LadderPlaced;
        public float NoticeUntil;
        public string Notice = "";
        public static CampusGame Instance { get; private set; }
        bool paused;
        float yaw, pitch, velocity;
        bool crouch;
        CharacterController controller;
        readonly HashSet<string> shared = new HashSet<string>();
        readonly List<string> history = new List<string>();
        LocalSession session;
        string address = "127.0.0.1";
        GUIStyle panel, heading;
        Vector3 ladderPoint = new Vector3(43, 0, 7);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartGame()
        {
            if (FindObjectOfType<CampusGame>()) return;
            new GameObject("Last Lecture").AddComponent<CampusGame>();
        }

        void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 60;
            CampusWorld.Build(this);
            var player = new GameObject("Player");
            Player = player.transform;
            Player.position = new Vector3(0, .15f, 9);
            controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f; controller.center = new Vector3(0,.9f,0);
            controller.stepOffset = .36f; controller.radius = .32f;
            var cameraObject = new GameObject("First person camera");
            cameraObject.transform.SetParent(Player, false);
            cameraObject.transform.localPosition = new Vector3(0,1.58f,0);
            View = cameraObject.AddComponent<Camera>();
            View.tag = "MainCamera"; View.fieldOfView = 72; View.farClipPlane = 110;
            var torchObject = new GameObject("Flashlight");
            torchObject.transform.SetParent(cameraObject.transform, false);
            Torch = torchObject.AddComponent<Light>();
            Torch.type = LightType.Spot; Torch.range = 21; Torch.spotAngle = 52;
            Torch.intensity = 4; Torch.shadows = LightShadows.Soft;
            Slots[0] = "Фонарик";
            session = gameObject.AddComponent<LocalSession>();
            Lock(true);
        }

        void Lock(bool value)
        {
            paused = !value;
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
                foreach(var a in FindObjectsOfType<WorldAction>())
                    if(a.Kind==kind && a.Id==id) Destroy(a.gameObject);
            }
            else if(kind=="power") RestorePower();
            else if(kind=="ladderPlaced" && !LadderPlaced)
            {
                LadderPlaced=true; CampusWorld.PlaceLadder(ladderPoint);
            }
            else if(kind=="ladderTaken")
            {
                foreach(var a in FindObjectsOfType<WorldAction>())
                    if(a.Kind=="ladder") Destroy(a.gameObject);
            }
            else if(kind=="won") { Won=true; Lock(false); }
            return true;
        }

        public bool TakeTool(string name)
        {
            for (int i=0;i<4;i++) if (string.IsNullOrEmpty(Slots[i]))
            { Slots[i]=name; Message("Подобрано: " + name); return true; }
            Message("Инвентарь заполнен"); return false;
        }

        public void RestorePower() { Power = true; CampusWorld.SetPower(); Message("Электричество в корпусе Б восстановлено"); }
        public void Decontaminate() { Radiation = 0; Message("Радиация сброшена"); }
        public void Exit()
        {
            if (Books >= 9 && Pages >= 18)
            { Commit("won"); }
            else Message("Нужно собрать все тетради и страницы");
        }

        void Update()
        {
            if (!Player) return;
            if (Input.GetKeyDown(KeyCode.Escape) && !Won) Lock(paused);
            if (paused || Won) return;
            yaw += Input.GetAxis("Mouse X") * 2.4f;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 2.4f,-85,85);
            Player.rotation = Quaternion.Euler(0,yaw,0);
            View.transform.localRotation = Quaternion.Euler(pitch,0,0);
            if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl))
            {
                if (!crouch || !Physics.CheckSphere(Player.position + Vector3.up*1.52f,.28f))
                    crouch = !crouch;
                controller.height = crouch ? 1.05f : 1.8f;
                controller.center = Vector3.up * controller.height * .5f;
                View.transform.localPosition = Vector3.up * (crouch ? .83f : 1.58f);
            }
            float speed = crouch ? 1.6f : Input.GetKey(KeyCode.LeftShift) ? 2 : 4.2f;
            Vector3 move = Vector3.ClampMagnitude(Player.right*Input.GetAxisRaw("Horizontal") + Player.forward*Input.GetAxisRaw("Vertical"),1);
            if (controller.isGrounded && velocity < 0) velocity = -2;
            if (controller.isGrounded && !crouch && Input.GetKeyDown(KeyCode.Space)) velocity = 7;
            velocity -= 22 * Time.deltaTime;
            controller.Move((move*speed + Vector3.up*velocity)*Time.deltaTime);
            for (int i=0;i<4;i++) if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) Selected=i;
            if (Input.GetKeyDown(KeyCode.F)) Torch.enabled = !Torch.enabled;
            if (Input.GetKeyDown(KeyCode.G))
            {
                Vector3 point=View.transform.position+View.transform.forward*9;
                if(Physics.Raycast(View.transform.position,View.transform.forward,out RaycastHit noiseHit,9))
                    point=noiseHit.point+noiseHit.normal*.2f;
                CampusPatrol.Distraction(point); Message("Шум отвлёк ближайший патруль");
            }
            if (Input.GetKeyDown(KeyCode.E) && Physics.Raycast(View.transform.position,View.transform.forward,out RaycastHit hit,3.2f))
            {
                var target = hit.collider.GetComponentInParent<WorldAction>();
                if (target) target.Use(this);
            }
            Vector3 p = Player.position;
            bool inA = Mathf.Abs(p.x+29)<14 && Mathf.Abs(p.z)<8 && p.y<15;
            Radiation = Mathf.Clamp(Radiation + Time.deltaTime*(inA ? 1.5f : .18f),0,100);
            if (Radiation >= 100) { Radiation=35; Teleport(new Vector3(0,.2f,9)); Message("Потеря сознания. Возврат на площадь."); }
            if (Input.GetKeyDown(KeyCode.Q) && Slots[Selected] == "Стремянка")
            {
                if (Vector3.Distance(Player.position,ladderPoint)<5 && !LadderPlaced)
                { Slots[Selected]=null; Commit("ladderPlaced"); Message("Стремянка установлена"); }
                else Message("Подойди к отметке стремянки в корпусе Б");
            }
        }

        public void Teleport(Vector3 p)
        {
            controller.enabled=false; Player.position=p; controller.enabled=true; velocity=0;
        }

        void OnGUI()
        {
            if (panel == null)
            {
                panel = new GUIStyle(GUI.skin.box) { fontSize=15, alignment=TextAnchor.MiddleCenter };
                panel.normal.textColor = new Color(.86f,.91f,.86f);
                heading = new GUIStyle(GUI.skin.label) { fontSize=20, fontStyle=FontStyle.Bold };
                heading.normal.textColor = new Color(.83f,.9f,.8f);
            }
            if (!View) return;
            GUI.Box(new Rect(16,16,268,75),"");
            GUI.Label(new Rect(28,20,250,27),"ПОСЛЕДНЯЯ ЛЕКЦИЯ",heading);
            GUI.Label(new Rect(28,52,250,25),"Тетради  "+Books+"/9     Страницы  "+Pages+"/18");
            GUI.Box(new Rect(Screen.width-228,16,212,51),"");
            GUI.Label(new Rect(Screen.width-216,20,200,22),"Радиация  "+Mathf.RoundToInt(Radiation)+"%");
            GUI.color = new Color(.85f,.55f,.19f);
            GUI.DrawTexture(new Rect(Screen.width-216,46,185*Radiation/100,6),Texture2D.whiteTexture);
            GUI.color = Color.white;
            if (Radiation>65)
            {
                GUI.color = new Color(.12f,.03f,.01f,(Radiation-65)/130);
                GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture); GUI.color=Color.white;
            }
            for(int i=0;i<4;i++)
                GUI.Box(new Rect(Screen.width/2-210+i*105,Screen.height-53,100,38),(i==Selected?"▶ ":"")+(i+1)+"  "+(Slots[i]??"—"),panel);
            if (!paused)
            {
                GUI.Label(new Rect(Screen.width/2-5,Screen.height/2-12,20,24),"•",heading);
                if (Physics.Raycast(View.transform.position,View.transform.forward,out RaycastHit hit,3.2f))
                {
                    var action=hit.collider.GetComponentInParent<WorldAction>();
                    if(action) GUI.Box(new Rect(Screen.width/2-180,Screen.height*.65f,360,35),"E — "+action.Prompt,panel);
                }
            }
            if(Time.time<NoticeUntil) GUI.Box(new Rect(Screen.width/2-230,Screen.height*.77f,460,35),Notice,panel);
            if(paused)
            {
                GUI.Box(new Rect(Screen.width/2-245,Screen.height/2-220,490,440),"",panel);
                GUI.Label(new Rect(Screen.width/2-210,Screen.height/2-198,430,35),Won?"Вы выбрались":"Пауза",heading);
                GUI.Label(new Rect(Screen.width/2-210,Screen.height/2-155,430,100),
                    Won?"Все записи вынесены с территории.":"WASD — движение   Shift — тихий шаг\nCtrl — присесть   Space — прыжок\nE — взаимодействие   F — фонарь\n1–4 — слоты   Q — поставить стремянку\nG — отвлечь шумом");
                if(!Won)
                {
                    float x=Screen.width/2, y=Screen.height/2;
                    GUI.Label(new Rect(x-210,y-40,420,22),"Локальная игра · "+session.Status);
                    address=GUI.TextField(new Rect(x-210,y-12,420,26),address);
                    if(!session.Active)
                    {
                        if(GUI.Button(new Rect(x-210,y+22,200,30),"Создать игру")) session.Host();
                        if(GUI.Button(new Rect(x+10,y+22,200,30),"Подключиться")) session.Join(address);
                    }
                    else if(GUI.Button(new Rect(x-100,y+22,200,30),"Отключиться")) session.Stop();
                    if(GUI.Button(new Rect(x-100,y+75,200,35),"Продолжить")) Lock(true);
                }
            }
        }
    }

    public sealed class WorldAction : MonoBehaviour
    {
        public string Kind, Id;
        public string Prompt => Kind=="book"?"Подобрать тетрадь":Kind=="page"?"Подобрать страницу":
            Kind=="toilet"?"Сбросить радиацию":Kind=="power"?"Включить генератор":
            Kind=="ladder"?"Подобрать стремянку":Kind=="climb"?"Подняться по стремянке":
            Kind=="exit"?"Выйти с территории":"Отвлечь патруль";
        public void Use(CampusGame game)
        {
            switch(Kind)
            {
                case "book": case "page": game.Take(Id,Kind); break;
                case "toilet": game.Decontaminate(); break;
                case "power": game.Commit("power"); break;
                case "ladder": if(game.TakeTool("Стремянка")) game.Commit("ladderTaken"); break;
                case "climb": if(game.LadderPlaced) game.Teleport(new Vector3(41.3f,3.65f,0)); break;
                case "exit": game.Exit(); break;
            }
        }
    }
}
