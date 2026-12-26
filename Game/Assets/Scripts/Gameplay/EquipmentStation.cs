using UnityEngine;

namespace LastLecture
{
    public static partial class CampusWorld
    {
        static void ProtectiveEquipment()
        {
            // The right stone pier as viewed on approach from the square.
            var saved=frame;
            frame=Matrix4x4.Translate(new Vector3(-10.2f,.44f,89.94f));
            Box("Кронштейн СИЗ",new Vector3(0,1.76f,.19f),new Vector3(.075f,.065f,.55f),metal,false);
            Box("Стенд СИЗ",new Vector3(0,2.1f,0),new Vector3(1.13f,.32f,.09f),trim,false);
            Box("Полоса СИЗ",new Vector3(0,1.95f,.055f),new Vector3(1.12f,.025f,.02f),paper,false);
            FrontText("ЗАЩИТНЫЙ ПЛАЩ",new Vector3(0,2.1f,.055f),.095f,new Color(1,.76f,.31f));

            var pickup=new GameObject("Защитный плащ");
            pickup.transform.SetParent(root,false);
            pickup.transform.position=frame.MultiplyPoint3x4(new Vector3(0,.14f,.38f));
            var action=pickup.AddComponent<WorldAction>();
            action.Kind="cloak";
            action.Id="main-right";
            var collider=pickup.AddComponent<BoxCollider>();
            collider.center=new Vector3(0,.86f,0);
            collider.size=new Vector3(1.04f,1.68f,.53f);
            PropModels.Create("cloak",pickup.transform);

            var bulb=new GameObject("Дежурный свет");
            bulb.transform.SetParent(root,false);
            bulb.transform.position=frame.MultiplyPoint3x4(new Vector3(0,2.54f,1.45f));
            var light=bulb.AddComponent<Light>();
            light.type=LightType.Point;
            light.range=4.4f;
            light.intensity=.93f;
            light.color=new Color(1,.82f,.55f);
            RegisterLight(light);
            frame=saved;
        }
    }
}
