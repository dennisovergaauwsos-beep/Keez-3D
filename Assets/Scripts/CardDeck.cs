using System;
using System.Collections.Generic;
namespace Keez {
 public sealed class CardDeck {
 readonly Random random = new Random();
 readonly List<int> cards = new List<int>();
 public int Draw() {
 if(cards.Count==0) for(int suit=0;suit<4;suit++) for(int rank=1;rank<=13;rank++) cards.Add(rank);
 int i=random.Next(cards.Count); int card=cards[i]; cards.RemoveAt(i); return card;
 }
 }
}