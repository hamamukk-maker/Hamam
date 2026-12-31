using UnityEngine;
using System;
public class HamamPerformance : MonoBehaviour {
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  static void Init() {
    QualitySettings.vSyncCount = 0;
    Application.targetFrameRate = 90;
    Screen.sleepTimeout = SleepTimeout.NeverSleep;
    var go = new GameObject("HamamPerformance");
    DontDestroyOnLoad(go);
    go.AddComponent<HamamPerformance>();
  }
  bool night;
  void Start(){ int h=DateTime.Now.Hour; night = (h>=19||h<6); Apply(); }
  void Update(){
    if(Input.GetKeyDown(KeyCode.N)){ night=!night; Apply(); }
  }
  void Apply(){
    RenderSettings.ambientLight = night ? new Color(0.25f,0.3f,0.45f) : new Color(0.7f,0.7f,0.7f);
    foreach(var l in FindObjectsOfType<Light>()){
      if(l.type==LightType.Directional) l.intensity = night?0.35f:1.0f;
    }
    if(Camera.main!=null) Camera.main.backgroundColor = night?new Color(0.05f,0.07f,0.15f):new Color(0.53f,0.81f,0.92f);
  }
}
