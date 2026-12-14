using UnityEngine;
namespace Keez {
 public sealed class BoardPreview : MonoBehaviour {
 void Start() {
 var cam=new GameObject("Camera").AddComponent<Camera>(); cam.tag="MainCamera";
 cam.transform.position=new Vector3(0,12,-9); cam.transform.LookAt(Vector3.zero); cam.orthographic=true; cam.orthographicSize=7;
 var light=new GameObject("Light").AddComponent<Light>(); light.type=LightType.Directional; light.transform.rotation=Quaternion.Euler(50,-30,0);
 Make(PrimitiveType.Cylinder,Vector3.zero,new Vector3(11,.35f,11),new Color(.45f,.24f,.11f));
 Color[] colors={Color.red,Color.blue,Color.green,Color.yellow};
 for(int i=0;i<64;i++){float a=i*Mathf.PI*2/64; Make(PrimitiveType.Cylinder,new Vector3(Mathf.Cos(a)*4.6f,.2f,Mathf.Sin(a)*4.6f),new Vector3(.35f,.04f,.35f),new Color(.18f,.09f,.04f));}
 for(int p=0;p<4;p++) for(int i=0;i<4;i++){
 float a=p*Mathf.PI/2; var v=new Vector3(Mathf.Cos(a)*3,.45f,Mathf.Sin(a)*3)+new Vector3(-Mathf.Sin(a),0,Mathf.Cos(a))*(i-1.5f)*.55f;
 Make(PrimitiveType.Cylinder,v,new Vector3(.4f,.3f,.4f),colors[p]); Make(PrimitiveType.Sphere,v+Vector3.up*.35f,new Vector3(.3f,.35f,.3f),colors[p]);
 }
 }
 void Make(PrimitiveType t,Vector3 pos,Vector3 scale,Color color){var g=GameObject.CreatePrimitive(t);g.transform.position=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().material.color=color;}
 void OnGUI(){GUI.Label(new Rect(20,20,400,40),"Keez 3D - technisch bordprototype");}
 }
}