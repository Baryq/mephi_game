using UnityEngine;

namespace LastLecture
{
    public sealed partial class CampusGame
    {
        const int DisplayLayer=30;
        Camera fittingCamera;
        RemoteStudent displayedStudent;
        RenderTexture previewImage;
        float turn,zoom,pan,enteredAt;
        bool dragging,turned;

        void CreateStudio()
        {
            var stage=new GameObject("Осмотр персонажа").transform;
            stage.SetParent(titleCamera.transform,false);
            fittingCamera=new GameObject("Осмотр").AddComponent<Camera>();
            fittingCamera.transform.SetParent(stage,false);
            fittingCamera.transform.localRotation=Quaternion.Euler(0,180,0);
            fittingCamera.clearFlags=CameraClearFlags.SolidColor;
            fittingCamera.backgroundColor=new Color32(38,46,59,255);
            fittingCamera.orthographic=true;
            fittingCamera.farClipPlane=7;
            fittingCamera.cullingMask=1<<DisplayLayer;
            fittingCamera.allowHDR=false;
            previewImage=new RenderTexture(908,804,24) { name="Примерка",antiAliasing=2 };
            fittingCamera.targetTexture=previewImage;
            StudioLight(stage,new Vector3(1.6f,2.4f,2.7f),1.5f,Color.white);
            StudioLight(stage,new Vector3(-2,1.3f,1.7f),.85f,new Color(.84f,.92f,1));
            StudioLight(stage,new Vector3(-1,2,-1.7f),1.45f,new Color(.86f,.91f,1));
        }
        static void StudioLight(Transform stage,Vector3 position,float brightness,Color color)
        {
            var lamp=new GameObject("Свет").AddComponent<Light>();
            lamp.transform.SetParent(stage,false);
            lamp.transform.localPosition=position;
            lamp.type=LightType.Point;
            lamp.range=10;
            lamp.color=color;
            lamp.intensity=brightness;
            lamp.cullingMask=1<<DisplayLayer;
            lamp.renderMode=LightRenderMode.ForcePixel;
        }
        void ReleaseStudio()
        {
            if(fittingCamera)
            {
                fittingCamera.targetTexture=null;
                var stage=fittingCamera.transform.parent.gameObject;
                stage.SetActive(false);
                Destroy(stage);
                fittingCamera=null;
                displayedStudent=null;
            }
            if(previewImage) { previewImage.Release(); Destroy(previewImage); previewImage=null; }
            dragging=false;
            zoom=0;
        }
        void UpdateStudio()
        {
            if(page!=Page.Solo && page!=Page.Lobby) { ReleaseStudio(); return; }
            if(!fittingCamera) CreateStudio();
            int id=StudentLook.Selected;
            if(!displayedStudent || displayedStudent.Look!=id)
            {
                if(displayedStudent)
                {
                    displayedStudent.gameObject.SetActive(false);
                    Destroy(displayedStudent.gameObject);
                }
                displayedStudent=new GameObject("Модель").AddComponent<RemoteStudent>();
                displayedStudent.transform.SetParent(fittingCamera.transform.parent,false);
                displayedStudent.Initialize(0,id,true);
                foreach(var child in displayedStudent.GetComponentsInChildren<Transform>()) child.gameObject.layer=DisplayLayer;
                enteredAt=Time.unscaledTime;
                turn=pan=0;
                dragging=turned=false;
            }
            float elapsed=Time.unscaledTime-enteredAt;
            if(!turned) turn=24*Mathf.Exp(-3*elapsed)+9*Mathf.Sin(elapsed*.68f);
            float height=StudentLook.Get(id).Height;
            // Keep the ground and scale fixed so differences in height are visible.
            float radius=Mathf.Lerp(.99f,.218f,zoom);
            float top=height+.075f-radius;
            float center=Mathf.Lerp(.915f,top,Mathf.Clamp01(zoom*5));
            pan=Mathf.Clamp(pan,Mathf.Min(0,radius-.1f-center),Mathf.Max(0,top-center));
            fittingCamera.orthographicSize=radius;
            fittingCamera.transform.localPosition=new Vector3(0,center+pan,3);
            displayedStudent.Rest(elapsed);
            displayedStudent.transform.localRotation=Quaternion.Euler(0,turn,0);
        }
        void DrawStudentModel(Rect area)
        {
            if(!previewImage || !fittingCamera) return;
            GUI.DrawTexture(area,previewImage,ScaleMode.StretchToFill,false);
            var e=Event.current;
            bool over=area.Contains(e.mousePosition);
            if(over && e.type==EventType.ScrollWheel)
            {
                zoom=Mathf.Clamp01(zoom-e.delta.y*.04f);
                e.Use();
            }
            if(e.button!=0) return;
            if(over && e.type==EventType.MouseDown)
            {
                dragging=turned=true;
                e.Use();
            }
            if(dragging && e.type==EventType.MouseDrag)
            {
                turn-=e.delta.x*360/area.width;
                pan+=e.delta.y*2*fittingCamera.orthographicSize/area.height;
                e.Use();
            }
            if(e.rawType==EventType.MouseUp) dragging=false;
        }
    }
}
