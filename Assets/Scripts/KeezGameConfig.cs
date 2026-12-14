namespace Keez {
 public sealed class GameConfig {
 public int PlayerCount = 4;
 public int MinimumHumans = 2;
 public bool Online = false;
 public bool AutoStart = false;
 public bool Teams = true;
 public bool FillWithBots = true;
 public bool BotTakeover = true;
 public bool IsValid() => (PlayerCount == 2 || PlayerCount == 4 || PlayerCount == 6) && MinimumHumans >= 1 && MinimumHumans <= PlayerCount;
 }
}
