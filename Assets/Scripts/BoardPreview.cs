using UnityEngine;
using System.Collections.Generic;
namespace Keez {
 public sealed class BoardPreview : MonoBehaviour {
 BoardState board; CardDeck deck; AdaptiveBot bot=new AdaptiveBot();
 int players=4,turn,selected=-1,cardIndex=-1; bool playing; string status="Kies het aantal spelers"; float nextBot;
 List<int>[] hands; GameObject[,] pieces; GameObject stage; Camera cam; float zoom=7;
 Color[] colors={new Color(.65f,.12f,.09f),new Color(.08f,.28f,.65f),new Color(.12f,.48f,.22f),new Color(.85f,.65f,.08f),new Color(.55f,.15f,.65f),new Color(.9f,.4f,.12f)};
 Material Wood(Color tint) {
 var m=new Material(Shader.Find("Standard")); var t=new Texture2D(256,256);
 for(int y=0;y<256;y++) for(int x=0;x<256;x++){
 float n=Mathf.PerlinNoise(x*.065f,y*.009f);
 float grain=.68f+.24f*n+.08f*Mathf.Sin(x*.55f+8*n);
 t.SetPixel(x,y,new Color(tint.r*grain,tint.g*grain,tint.b*grain));}
 t.Apply();m.mainTexture=t;m.SetFloat("_Glossiness",.28f);return m;
 }
 void Start(){
 cam=new GameObject("Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.orthographic=true;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.12f,.10f,.08f);
 var light=new GameObject("Sun").AddComponent<Light>();light.type=LightType.Directional;light.shadows=LightShadows.Soft;light.transform.rotation=Quaternion.Euler(55,-30,0);
 RenderSettings.ambientLight=new Color(.55f,.55f,.55f); Build();
 }
 Vector3 Ring(int index,float radius=4.65f){float a=index*Mathf.PI*2/board.Length;return new Vector3(Mathf.Cos(a)*radius,.25f,Mathf.Sin(a)*radius);}
 GameObject Shape(PrimitiveType type,Vector3 pos,Vector3 scale,Material mat,Transform parent){var g=GameObject.CreatePrimitive(type);g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=mat;return g;}
 void Build(){
 if(stage)Destroy(stage);stage=new GameObject("Wooden board");board=new BoardState(players);deck=new CardDeck();hands=new List<int>[players];pieces=new GameObject[players,4];
 var wood=Wood(new Color(.65f,.37f,.18f));var dark=Wood(new Color(.25f,.13f,.06f));
 Shape(PrimitiveType.Cylinder,Vector3.zero,new Vector3(11,.22f,11),wood,stage.transform);
 Shape(PrimitiveType.Cylinder,new Vector3(0,-.17f,0),new Vector3(10.9f,.08f,10.9f),dark,stage.transform);
 float hole=Mathf.Min(.33f,26f/board.Length);
 for(int i=0;i<board.Length;i++)Shape(PrimitiveType.Cylinder,Ring(i),new Vector3(hole,.015f,hole),dark,stage.transform);
 for(int p=0;p<players;p++){
 hands[p]=new List<int>();for(int j=0;j<5;j++)hands[p].Add(deck.Draw());
 var mat=Wood(colors[p]);for(int i=0;i<4;i++){
 var finish=Ring(p*16,3.8f-i*.52f);Shape(PrimitiveType.Cylinder,finish,new Vector3(.35f,.015f,.35f),mat,stage.transform);
 var pawn=new GameObject("Pion "+(i+1));pawn.transform.SetParent(stage.transform);pieces[p,i]=pawn;
 Shape(PrimitiveType.Cylinder,Vector3.zero,new Vector3(.34f,.09f,.34f),mat,pawn.transform);
 Shape(PrimitiveType.Capsule,Vector3.up*.22f,new Vector3(.22f,.30f,.22f),mat,pawn.transform);
 Shape(PrimitiveType.Sphere,Vector3.up*.55f,new Vector3(.28f,.28f,.28f),mat,pawn.transform);
 }}
 Refresh();turn=0;selected=cardIndex=-1;
 }
 void Refresh(){for(int p=0;p<players;p++)for(int i=0;i<4;i++){int n=board.Pawns[p,i];Vector3 v;if(n<0){v=Ring(p*16,2.4f);v+=new Vector3(-v.z,0,v.x).normalized*(i-1.5f)*.48f;}else if(n>=board.Length)v=Ring(p*16,3.8f-(n-board.Length)*.52f);else v=Ring(board.Absolute(p,n));pieces[p,i].transform.position=v+Vector3.up*.14f;}}
 int Steps(int c)=>c==4?-4:c==1?1:c;
 bool Act(int p,int i,int ci){int c=hands[p][ci];bool ok=board.Pawns[p,i]<0?(c==1||c==13)&&board.Enter(p,i):board.Move(p,i,Steps(c));if(ok){hands[p].RemoveAt(ci);Advance();}return ok;}
 void Advance(){Refresh();if(board.Finished(turn)){status="Speler "+(turn+1)+" wint!";playing=false;return;}if(hands[turn].Count==0)for(int j=0;j<5;j++)hands[turn].Add(deck.Draw());turn=(turn+1)%players;selected=cardIndex=-1;status=turn==0?"Jouw beurt":"Speler "+(turn+1)+" denkt na";nextBot=Time.time+.8f;}
 void Update(){cam.transform.position=new Vector3(0,12,-9);cam.transform.LookAt(Vector3.zero);cam.orthographicSize=zoom;if(!playing||turn==0||Time.time<nextBot)return;int p=turn;for(int c=0;c<hands[p].Count;c++){int rank=hands[p][c];if(rank==1||rank==13)for(int i=0;i<4;i++)if(board.Pawns[p,i]<0&&Act(p,i,c))return;int best=bot.Choose(board,p,Steps(rank));if(best>=0&&Act(p,best,c))return;}hands[p].RemoveAt(0);Advance();}
 void OnGUI(){float scale=Mathf.Max(.65f,Mathf.Min(Screen.width/640f,Screen.height/420f));GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));float w=Screen.width/scale,h=Screen.height/scale;GUI.skin.label.fontSize=18;GUI.skin.button.fontSize=17;GUI.Label(new Rect(12,8,w-24,35),status);if(!playing){for(int i=0;i<3;i++){int n=2+i*2;if(GUI.Button(new Rect(12+i*100,48,95,42),n+" spelers")){players=n;Build();playing=true;status="Jouw beurt";}}}else if(turn==0){for(int i=0;i<hands[0].Count;i++){int c=hands[0][i];string label=c==1?"A":c==11?"B":c==12?"V":c==13?"H":c.ToString();if(GUI.Button(new Rect(12+i*62,h-110,58,48),(cardIndex==i?"* ":"")+label))cardIndex=i;}for(int i=0;i<4;i++)if(GUI.Button(new Rect(12+i*80,h-55,76,45),"Pion "+(i+1))&&cardIndex>=0){if(!Act(0,i,cardIndex))status="Deze zet kan niet";}if(GUI.Button(new Rect(w-105,8,95,40),"Pas")){hands[0].RemoveAt(cardIndex>=0?cardIndex:0);Advance();}}zoom=GUI.HorizontalSlider(new Rect(w-125,60,110,30),zoom,5.5f,10f);}
 }
}
