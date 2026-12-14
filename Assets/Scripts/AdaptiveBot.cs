namespace Keez {
 public sealed class AdaptiveBot {
 double aggression=0.5;
 public void Observe(bool capture) { aggression=0.9*aggression+0.1*(capture?1:0); }
 public int Choose(BoardState b,int player,int steps) {
 int best=-1; double score=double.NegativeInfinity;
 for(int i=0;i<4;i++) if(b.CanMove(player,i,steps)) {
 int to=b.Pawns[player,i]+steps; if(to<0) to+=b.Length;
 double s=to>=b.Length?30:steps;
 if(b.Track(to)) for(int q=0;q<b.Players;q++) if(q!=player) for(int j=0;j<4;j++) {
 int pos=b.Pawns[q,j]; if(!b.Track(pos)) continue;
 int gap=(b.Absolute(player,to)-b.Absolute(q,pos)+b.Length)%b.Length;
 if(gap==0) s+=12; else if(gap<=13) s-=aggression*2;
 }
 if(s>score) {score=s;best=i;}
 }
 return best;
 }
 }
}