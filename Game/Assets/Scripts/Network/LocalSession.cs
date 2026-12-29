using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace LastLecture
{
    // Local cooperative play. Start or join explicitly from the pause menu.
    public sealed partial class LocalSession : MonoBehaviour
    {
        const int Port=27641;
        sealed class Peer
        {
            public TcpClient Socket;
            public StreamWriter Writer;
            public int Id;
            public void Send(string line)
            {
                try { lock(this) Writer.WriteLine(line); }
                catch { }
            }
            public void Close() { try { Socket.Close(); } catch { } }
        }
        readonly List<Peer> peers=new List<Peer>();
        readonly Dictionary<int,RemoteStudent> avatars=new Dictionary<int,RemoteStudent>();
        internal IEnumerable<RemoteStudent> Students => avatars.Values;
        internal bool IsClient => upstream!=null;
        internal bool Multiplayer => IsClient || (host && peers.Count!=0);
        internal int Self => Mathf.Max(0,myId);
        internal Transform Participant(int id) => id==Self ? CampusGame.Instance.Player : Avatar(id);
        readonly ConcurrentQueue<Action> inbox=new ConcurrentQueue<Action>();
        TcpListener listener;
        Peer upstream;
        bool host, connecting;
        int nextId=1, myId=-1, epoch;
        float nextUpdate;
        public bool Active => host || upstream!=null || connecting;
        public string Status { get; private set; }="одиночная игра";

        static Peer Wrap(TcpClient socket,int id)
        {
            socket.NoDelay=true;
            return new Peer { Socket=socket, Id=id,
                Writer=new StreamWriter(socket.GetStream()) { AutoFlush=true } };
        }
        void Read(Peer p,int generation)
        {
            var thread=new Thread(() => {
                try
                {
                    using(var reader=new StreamReader(p.Socket.GetStream()))
                    {
                        string line;
                        while((line=reader.ReadLine())!=null)
                        {
                            string message=line;
                            inbox.Enqueue(() => { if(generation==epoch) Receive(p,message); });
                        }
                    }
                }
                catch { }
                inbox.Enqueue(() => {
                    if(generation!=epoch) return;
                    if(host)
                    {
                        waiting.Remove(p); p.Close();
                        if(!peers.Remove(p)) return;
                        if(CampusGame.Instance.Player) { Departed(p.Id); RemoveAvatar(p.Id); Broadcast("D|"+p.Id,null); }
                        if(room>=0) Roster(); else Status="хост · "+(peers.Count+1)+"/6";
                    }
                    else { Stop(); Status="соединение закрыто"; }
                });
            });
            thread.IsBackground=true; thread.Start();
        }
        public void Host()
        {
            if(Active) return;
            try
            {
                listener=new TcpListener(IPAddress.Any,Port); listener.Start();
                host=true; myId=0; nextId=1; int generation=++epoch;
                Status="хост · 1/6 · порт "+Port;
                var server=listener;
                var thread=new Thread(() => {
                    try
                    {
                        while(true)
                        {
                            TcpClient socket=server.AcceptTcpClient();
                            inbox.Enqueue(() => {
                                if(generation!=epoch || !host || waiting.Count>=12 || room<0 && peers.Count>=5) { socket.Close(); return; }
                                Peer p=Wrap(socket,nextId++);
                                if(room>=0) waiting.Add(p,Time.unscaledTime+6);
                                else { peers.Add(p); Enter(p); Status="хост · "+(peers.Count+1)+"/6"; }
                                Read(p,generation);
                            });
                        }
                    }
                    catch { }
                });
                thread.IsBackground=true; thread.Start();
            }
            catch(Exception e) { Stop(); Status="Не удалось создать игру: "+e.Message; }
        }
        public void Join(string address)
        {
            if(Active) return;
            connecting=true; Status="подключение"; int generation=++epoch;
            var thread=new Thread(() => {
                TcpClient socket=new TcpClient();
                try
                {
                    var task=socket.ConnectAsync(address,Port);
                    if(!task.Wait(4000) || !socket.Connected) throw new IOException("время ожидания истекло");
                    inbox.Enqueue(() => {
                        if(generation!=epoch) { socket.Close(); return; }
                        connecting=false; upstream=Wrap(socket,-1); Status="клиент";
                        if(room>=0) upstream.Send("JOIN|"+room);
                        Read(upstream,generation);
                    });
                }
                catch(Exception e)
                {
                    socket.Close(); string message=e.Message;
                    inbox.Enqueue(() => { if(generation==epoch) { connecting=false; Status=room>=0?"Хост недоступен. Проверьте сеть и код":"Ошибка: "+message; ClearRoom(); } });
                }
            });
            thread.IsBackground=true; thread.Start();
        }
        public void Publish(string entry)
        {
            if(host) Broadcast("E|"+entry,null);
            else if(upstream!=null) upstream.Send("E|"+entry);
        }
        internal int RadioPartner(int sender)
        {
            if(sender<0 || !gear.TryGetValue(CampusGame.First,out var a) || !gear.TryGetValue(CampusGame.Second,out var b)) return -1;
            int receiver=a.holder==sender?b.holder:b.holder==sender?a.holder:-1;
            return receiver>=0 && receiver!=sender && !radioOff.Contains(sender) && !radioOff.Contains(receiver)?receiver:-1;
        }
        void RelayVoice(int sender,string data,bool radio)
        {
            int listener=radio?RadioPartner(sender):-1;
            if(listener>=0) SpeakerNoise(listener);
            foreach(var peer in peers)
                if(peer.Id!=sender) peer.Send((peer.Id==listener?"v|":"V|")+sender+"|"+data);
        }
        public void PublishVoice(string data,bool radio=false)
        {
            if(host) RelayVoice(Self,data,radio);
            else upstream?.Send((radio?"v|":"V|")+data);
        }
        public Transform Avatar(int id) => avatars.TryGetValue(id,out var avatar) && avatar ? avatar.transform : null;
        void Broadcast(string line,Peer except)
        {
            foreach(var p in peers) if(p!=except) p.Send(line);
        }
        void Receive(Peer p,string line)
        {
            if(RoomMessage(p,line) || ReceiveInteraction(p,line)) return;
            if(line.StartsWith("V|",StringComparison.Ordinal) || line.StartsWith("v|",StringComparison.Ordinal))
            {
                bool radio=line[0]=='v';
                if(host)
                {
                    string data=line.Substring(2);
                    if(owner.GetComponent<VoiceChat>().Receive(p.Id,data,radio && RadioPartner(p.Id)==Self))
                        RelayVoice(p.Id,data,radio);
                }
                else
                {
                    int split=line.IndexOf('|',2);
                    if(split>2 && int.TryParse(line.Substring(2,split-2),out int id))
                        CampusGame.Instance.GetComponent<VoiceChat>().Receive(id,line.Substring(split+1),radio);
                }
            }
            else if(line.StartsWith("E|",StringComparison.Ordinal))
            {
                string entry=line.Substring(2);
                if(host && (entry.StartsWith("doorOpen|") || entry.StartsWith("doorClosed|")))
                {
                    var door=HingedDoor.Find(entry.Split('|')[1]);
                    if(!door || !door.IsCabinet) return;
                }
                CampusGame.Instance.Replay(entry);
                if(host) Broadcast(line,p);
            }
            else if(host && line.StartsWith("P|",StringComparison.Ordinal))
            {
                string data=p.Id+"|"+line.Substring(2);
                UpdateAvatar(data); Broadcast("R|"+data,p);
            }
            else if(!host && line.StartsWith("R|",StringComparison.Ordinal)) UpdateAvatar(line.Substring(2));
            else if(!host && line.StartsWith("D|",StringComparison.Ordinal) && int.TryParse(line.Substring(2),out int departed))
                RemoveAvatar(departed);
            else if(!host && line.StartsWith("I|",StringComparison.Ordinal))
            {
                LeaveGear(Self);
                int.TryParse(line.Substring(2),out myId);
                foreach(string entry in CampusGame.Instance.History) upstream.Send("E|"+entry);
            }
        }
        void UpdateAvatar(string data)
        {
            string[] a=data.Split('|');
            if((a.Length!=7 && a.Length!=8) || !int.TryParse(a[0],out int id) || id==myId ||
                !int.TryParse(a[5],out int pose) || !int.TryParse(a[6],out int phase)) return;
            float[] v=new float[4];
            for(int i=0;i<4;i++)
                if(!float.TryParse(a[i+1],NumberStyles.Float,CultureInfo.InvariantCulture,out v[i]) || !(Mathf.Abs(v[i])<1000)) return;
            if(!avatars.TryGetValue(id,out var avatar) || !avatar)
            {
                avatar=new GameObject("Игрок "+id).AddComponent<RemoteStudent>();
                int look=0;
                if(a.Length==8) int.TryParse(a[7],out look);
                avatar.Initialize(id,look);
                avatars[id]=avatar;
            }
            avatar.SetPose(new Vector3(v[0],v[1],v[2]),v[3],(StudentPose)pose,phase*.001f);
        }
        void RemoveAvatar(int id)
        {
            if(CampusGame.Instance) CampusGame.Instance.GetComponent<VoiceChat>()?.Remove(id);
            if(avatars.TryGetValue(id,out var g)) { if(g) Destroy(g.gameObject); avatars.Remove(id); }
        }
        void Update()
        {
            while(inbox.TryDequeue(out Action action)) action();
            PollRoom();
            var game=CampusGame.Instance;
            if(game && game.Player) TickInteractions(game);
            if(!Active || myId<0 || !game || !game.Player || Time.unscaledTime<nextUpdate) return;
            nextUpdate=Time.unscaledTime+.067f;
            Vector3 p=game.Player.position;
            string pos=string.Format(CultureInfo.InvariantCulture,"{0:F2}|{1:F2}|{2:F2}|{3:F1}|{4}|{5}",
                p.x,p.y,p.z,game.Player.eulerAngles.y,(int)game.Pose,Mathf.RoundToInt(game.PoseTime*1000))+"|"+StudentLook.Selected;
            if(host) Broadcast("R|0|"+pos,null);
            else upstream?.Send("P|"+pos);
            if(host && peers.Count>0) Broadcast(CampusPatrol.Snapshot(),null);
        }
        public void Stop()=>Shutdown(true);
        void Shutdown(bool keepWorld)
        {
            if(keepWorld && CampusGame.Instance && CampusGame.Instance.Player) ResetInteractions();
            ClearRoom();
            epoch++; host=false; connecting=false; myId=-1;
            try { listener?.Stop(); } catch { } listener=null;
            upstream?.Close(); upstream=null;
            foreach(var p in peers) p.Close(); peers.Clear();
            foreach(int id in new List<int>(avatars.Keys)) RemoveAvatar(id);
            Status="одиночная игра";
        }
        void OnDestroy() { Shutdown(false); }
    }
}
