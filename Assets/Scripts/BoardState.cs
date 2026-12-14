using System;
namespace Keez {
 public sealed class BoardState {
 public readonly int Players, Length;
 public readonly int[,] Pawns;
 public BoardState(int players) {
 if(players!=2 && players!=4 && players!=6) throw new ArgumentException();
 Players=players; Length=players*16; Pawns=new int[players,4];
 for(int p=0;p<players;p++) for(int i=0;i<4;i++) Pawns[p,i]=-1;
 }
 public int Absolute(int p,int n) => (p*16+n+Length)%Length;
 public bool Track(int n) => n>=0 && n<Length;
 public bool CanMove(int p,int i,int steps) {
 int from=Pawns[p,i]; if(from<0 || steps==0 || (from>=Length && steps<0)) return false;
 int to=from+steps; if(to<0) to+=Length;
 if(to>=Length+4) return false;
 for(int j=0;j<4;j++) if(j!=i && (Pawns[p,j]==to || (to>=Length && Pawns[p,j]>=Length && Pawns[p,j]>from && Pawns[p,j]<to))) return false;
 return true;
 }
 public bool Move(int p,int i,int steps) {
 if(!CanMove(p,i,steps)) return false;
 int to=Pawns[p,i]+steps; if(to<0) to+=Length;
 Pawns[p,i]=to; Capture(p,to); return true;
 }
 public bool Enter(int p,int i) {
 if(Pawns[p,i]!=-1) return false;
 for(int j=0;j<4;j++) if(Pawns[p,j]==0) return false;
 Pawns[p,i]=0; Capture(p,0); return true;
 }
 void Capture(int p,int to) {
 if(!Track(to)) return;
 for(int q=0;q<Players;q++) if(q!=p) for(int j=0;j<4;j++)
 if(Track(Pawns[q,j]) && Absolute(q,Pawns[q,j])==Absolute(p,to)) Pawns[q,j]=-1;
 }
 public bool Finished(int p) { for(int i=0;i<4;i++) if(Pawns[p,i]<Length) return false; return true; }
 }
}