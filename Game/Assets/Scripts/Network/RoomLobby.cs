using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using UnityEngine;

namespace LastLecture
{
    public sealed partial class LocalSession
    {
        const string Digits="0123456789ABCDEFGHJKMNPQRSTVWXYZ";
        readonly Dictionary<Peer,float> waiting=new();
        int room=-1;
        float deadline;
        internal bool Hosting=>host;
        internal int Occupants { get; private set; }
        internal bool InRoom=>room>=0 && Occupants>0;
        internal string JoinedCode {get; private set;}
        static readonly Dictionary<string,string> names=new();
        internal static string Adapter(string ip)=>names.TryGetValue(ip,out var name)?name:"СЕТЬ";
        internal static List<string> Interfaces()
        {
            names.Clear();
            var addresses=new List<string>();
            try
            {
                foreach(var nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if(nic.OperationalStatus!=OperationalStatus.Up || nic.NetworkInterfaceType==NetworkInterfaceType.Loopback) continue;
                    foreach(var address in nic.GetIPProperties().UnicastAddresses)
                    {
                        string ip=address.Address.ToString();
                        if(address.Address.AddressFamily==AddressFamily.InterNetwork && !ip.StartsWith("169.254.") && !addresses.Contains(ip))
                        {
                            names[ip]=nic.Name.Length<=18?nic.Name:nic.Name.Substring(0,17)+"…";
                            if(nic.GetIPProperties().GatewayAddresses.Count>0) addresses.Insert(0,ip);
                            else addresses.Add(ip);
                        }
                    }
                }
            }
            catch(Exception) { }
            if(addresses.Count==0)
            {
                try { foreach(var ip in Dns.GetHostAddresses(Dns.GetHostName()))
                    if(ip.AddressFamily==AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip)) addresses.Add(ip.ToString()); }
                catch(SocketException) { }
            }
            if(addresses.Count==0) addresses.Add("127.0.0.1");
            return addresses;
        }
        // Five bits per symbol. IPv4 and a fresh 18-bit room number fit ten symbols.
        internal string Code(string address)
        {
            long value=room;
            foreach(byte b in IPAddress.Parse(address).GetAddressBytes()) value=(value<<8)|b;
            string code="";
            for(int i=0;i<10;i++) { code=Digits[(int)(value&31)]+code; value>>=5; }
            return code.Insert(5,"-");
        }
        internal void CreateRoom()
        {
            if(Active) return;
            room=UnityEngine.Random.Range(0,262144);
            Host();
            if(host) Occupants=1;
        }
        internal void JoinRoom(string input)
        {
            if(Active) return;
            var code=input.Trim().ToUpperInvariant().Replace("-","").Replace(" ","").Replace('O','0').Replace('I','1').Replace('L','1');
            long value=0;
            if(code.Length!=10) { Status="Введите 10 символов кода"; return; }
            foreach(char ch in code)
            {
                int i=Digits.IndexOf(ch);
                if(i<0) { Status="Проверьте символы кода"; return; }
                value=(value<<5)|((long)i);
            }
            byte[] ip=new byte[4];
            for(int i=3;i>=0;i--) { ip[i]=(byte)(value&255); value>>=8; }
            if(ip[0]==0 || ip[0]>=224) { Status="Недопустимый адрес комнаты"; return; }
            room=(int)value; JoinedCode=code.Insert(5,"-");
            deadline=Time.unscaledTime+9;
            Join(new IPAddress(ip).ToString());
        }
        void ClearRoom()
        {
            foreach(var peer in waiting.Keys) peer.Close();
            waiting.Clear(); room=-1; Occupants=0; JoinedCode=null;
        }
        void PollRoom()
        {
            if(room<0) return;
            if(!host && Active && Occupants==0 && Time.unscaledTime>deadline)
            { Stop(); Status="Нет ответа. Проверьте код и сеть"; return; }
            if(waiting.Count==0) return;
            foreach(var pair in waiting)
                if(Time.unscaledTime>pair.Value) { pair.Key.Close(); waiting.Remove(pair.Key); break; }
        }
        void Roster()
        {
            Occupants=peers.Count+1;
            Status="хост · "+Occupants+"/6";
            Broadcast("ROOM|"+Occupants,null);
        }
        void Enter(Peer p)
        {
            p.Send("I|"+p.Id);
            foreach(string entry in CampusGame.Instance.History) p.Send("E|"+entry);
            SendInteractions(p);
        }
        internal void LaunchRoom()
        {
            if(!host || !InRoom || CampusGame.Instance.Player) return;
            Broadcast("PLAY",null);
            CampusGame.Instance.BeginMatch();
            foreach(var p in peers) Enter(p);
        }
        bool RoomMessage(Peer peer,string line)
        {
            if(host && waiting.Remove(peer))
            {
                if(line!="JOIN|"+room || peers.Count>=5)
                { peer.Send(peers.Count>=5?"FULL":"INVALID"); peer.Close(); return true; }
                peers.Add(peer);
                Roster();
                if(CampusGame.Instance.Player) { peer.Send("PLAY"); Enter(peer); }
                return true;
            }
            if(host && !peers.Contains(peer)) return true;
            if(!host && room>=0)
            {
                if(line.StartsWith("ROOM|") && int.TryParse(line.Substring(5),out int n))
                { Occupants=Mathf.Clamp(n,1,6); return true; }
                if(line=="INVALID" || line=="FULL")
                { Stop(); Status=line=="FULL"?"В лобби нет мест":"Неверный код лобби"; return true; }
                if(line=="PLAY" && InRoom && !CampusGame.Instance.Player)
                { CampusGame.Instance.BeginMatch(); return true; }
            }
            return !CampusGame.Instance.Player;
        }
    }
}
