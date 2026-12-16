using System;
using System.IO;
using System.Globalization;
using UnityEngine;
[assembly:System.Reflection.AssemblyVersion("0.1.0.0")]

[KSPAddon(KSPAddon.Startup.Flight,false)]
public sealed class LunarEarthshine : MonoBehaviour {
    const string Tag="[LunarEarthshine] ";
    const string Key="LunarEarthshine_UI";
    const float DefaultPower=.23f;
    Light fill;
    float power=DefaultPower,sunAlt,earthAlt,gain;
    bool assist=true,on=true,panel,locked,dirty,ready;
    static bool announced;
    double saveAt;
    Rect rect=new Rect(110,100,380,263);
    static string PathName {get{return Path.Combine(KSPUtil.ApplicationRootPath,"GameData/LunarEarthshine/PluginData/settings.cfg");}}
    void Awake(){
        try {
            if(File.Exists(PathName)){
                ConfigNode n=ConfigNode.Load(PathName);
                bool b;float f;
                if(bool.TryParse(n.GetValue("enabled"),out b))on=b;
                if(bool.TryParse(n.GetValue("assist"),out b))assist=b;
                if(float.TryParse(n.GetValue("intensity"),NumberStyles.Float,CultureInfo.InvariantCulture,out f) && !float.IsNaN(f))power=Mathf.Clamp(f,0,.8f);
            }
        }catch(Exception e){Debug.LogWarning(Tag+e.Message);}
        Debug.Log(Tag+"Flight loaded | F8 controls");
    }
    void OnEnable(){
        Camera.onPreCull+=Pre;
        Camera.onPostRender+=Post;
    }
    void OnDisable(){
        Camera.onPreCull-=Pre;Camera.onPostRender-=Post;
        if(fill)fill.enabled=false;
        Close();Save();
    }
    void OnDestroy(){if(fill)Destroy(fill.gameObject);}
    void Close(){panel=false;SetLock(false);}
    void SetLock(bool value){
        if(locked==value)return;
        locked=value;
        if(value)InputLockManager.SetControlLock(ControlTypes.CAMERACONTROLS,Key);
        else InputLockManager.RemoveControlLock(Key);
    }
    void Save(){
        if(!dirty)return;
        dirty=false;
        try{
            Directory.CreateDirectory(Path.GetDirectoryName(PathName));
            var n=new ConfigNode();
            n.AddValue("enabled",on);n.AddValue("assist",assist);
            n.AddValue("intensity",power.ToString("R",CultureInfo.InvariantCulture));
            n.Save(PathName);
        }catch(Exception e){Debug.LogWarning(Tag+e.Message);}
    }
    static bool Lunar(Vessel v){
        return v && v.mainBody && (v.mainBody.bodyName=="Moon" || v.mainBody.name=="Moon");
    }
    static bool External(){
        return !MapView.MapIsEnabled && FlightCamera.fetch && CameraManager.Instance &&
               CameraManager.Instance.currentCameraMode==CameraManager.CameraMode.Flight;
    }
    void Update(){
        if(dirty && Time.realtimeSinceStartup>=saveAt)Save();
        if(!FlightGlobals.ready || !Lunar(FlightGlobals.ActiveVessel) || !External()){
            if(panel)Close();
            return;
        }
        if(Input.GetKeyDown(KeyCode.F8)){
            if(panel){Close();Save();}else panel=true;
        }
    }
    void LateUpdate(){
        ready=false;
        if(fill)fill.enabled=false;
        var v=FlightGlobals.ActiveVessel;
        if(!FlightGlobals.ready || !Lunar(v) || !External())return;
        if(v.altitude>40000 && !panel)return;
        var earth=FlightGlobals.GetHomeBody();
        var sun=Planetarium.fetch.Sun;
        if(!earth || !sun)return;
        Vector3d p=v.GetWorldPos3D();
        Vector3d up=(p-v.mainBody.position).normalized;
        Vector3d toEarth=(earth.position-p).normalized;
        Vector3d toSun=(sun.position-p).normalized;
        sunAlt=(float)(Math.Asin(Math.Max(-1,Math.Min(1,Vector3d.Dot(up,toSun))))*180/Math.PI);
        earthAlt=(float)(Math.Asin(Math.Max(-1,Math.Min(1,Vector3d.Dot(up,toEarth))))*180/Math.PI);
        double phaseCos=Vector3d.Dot((sun.position-earth.position).normalized,-toEarth);
        double reflection=Lighting.Earth(earthAlt,phaseCos);
        double height=v.LandedOrSplashed ? 0 : Math.Max(0,v.radarAltitude);
        gain=v.altitude>40000?0:(float)(Lighting.Night(sunAlt,height)*Lighting.Gain(reflection,assist));
        if(!announced && height<20000){
            announced=true;
            ScreenMessages.PostScreenMessage("月夜补光  ·  F8 调整亮度",5,ScreenMessageStyle.UPPER_CENTER);
            Debug.Log(Tag+"Moon detected, sun="+sunAlt+", Earth="+earthAlt+", AGL="+height);
        }
        if(!on || gain*power<.0001f)return;
        if(!fill){
            var obj=new GameObject("LunarEarthshine_LocalFill");
            obj.transform.SetParent(transform,false);
            fill=obj.AddComponent<Light>();fill.enabled=false;
            fill.type=LightType.Directional;fill.shadows=LightShadows.None;
            fill.cullingMask=(1<<15)|(1<<16)|(1<<17)|1;
            fill.color=new Color(.76f,.86f,1f);
            fill.renderMode=LightRenderMode.ForcePixel;
        }
        Vector3 source=assist?(Vector3)(up*.65+toEarth*reflection):(Vector3)toEarth;
        fill.transform.forward=-source.normalized;
        fill.intensity=power*gain;
        ready=true;
    }
    static bool Local(Camera c){
        var fc=FlightCamera.fetch;
        if(!fc || !c)return false;
        if(c==fc.mainCamera)return true;
        if(fc.cameras!=null)foreach(var child in fc.cameras)if(child==c)return true;
        return false;
    }
    void Pre(Camera c){if(fill)fill.enabled=ready && on && External() && Local(c);}
    void Post(Camera c){if(fill && fill.enabled)fill.enabled=false;}
    void OnGUI(){
        if(!panel)return;
        rect.x=Mathf.Clamp(rect.x,0,Mathf.Max(0,Screen.width-rect.width));
        rect.y=Mathf.Clamp(rect.y,0,Mathf.Max(0,Screen.height-rect.height));
        SetLock(rect.Contains(Event.current.mousePosition));
        var skin=GUI.skin;
        try{GUI.skin=HighLogic.Skin;rect=GUI.Window(GetInstanceID(),rect,Draw,"月夜补光   ·   F8");}
        finally{GUI.skin=skin;}
    }
    void Draw(int id){
        bool before=on,mode=assist;float old=power;
        if(GUI.Button(new Rect(16,36,102,30),on?"补光已开":"补光已关"))on=!on;
        if(GUI.Button(new Rect(126,36,235,30),assist?"模式   作业补光":"模式   地球反照"))assist=!assist;
        GUI.Label(new Rect(19,78,340,26),"亮度  "+power.ToString("F2")+"     实际强度  "+(on?gain*power:0).ToString("F3"));
        power=GUI.HorizontalSlider(new Rect(20,108,338,22),power,0,.8f);
        GUI.Label(new Rect(19,136,342,26),"太阳高度  "+sunAlt.ToString("F1")+"°     地球高度  "+earthAlt.ToString("F1")+"°");
        GUI.Label(new Rect(19,168,342,38),assist?"保留夜间基础亮度，白天自动关闭":"地球落下后关闭，亮度随地球相位变化");
        if(GUI.Button(new Rect(18,211,105,30),"暗光"))power=.09f;
        if(GUI.Button(new Rect(137,211,105,30),"默认")){power=DefaultPower;assist=true;on=true;}
        if(GUI.Button(new Rect(255,211,105,30),"关闭面板"))Close();
        if(old!=power || mode!=assist || before!=on){dirty=true;saveAt=Time.realtimeSinceStartup+.6;}
        GUI.DragWindow(new Rect(0,0,380,30));
    }
}

