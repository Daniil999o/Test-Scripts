using YG;

public static class PlayerStat
{
    public static int UserLevel {
        get => YandexGame.savesData.unlockedLevels;
        set {
            YandexGame.savesData.unlockedLevels = value;
            YandexGame.SaveProgress();
        }
    }

    public static bool AllLevelsUnlocked {
        get => YandexGame.savesData.allLevels;
        set {
            YandexGame.savesData.allLevels = value;
            YandexGame.SaveProgress();
        }
    }
    
    public static int Money {
        get => YandexGame.savesData.money;
        set {
            YandexGame.savesData.money = value;
            YandexGame.SaveProgress();
            
            MoneyInfo.UpdateInfos();
        }
    }

    public static int Kills {
        get => YandexGame.savesData.kills;
        set {
            YandexGame.savesData.kills = value;
            YandexGame.SaveProgress();
            
            YandexGame.NewLeaderboardScores("kills", Kills);
        }
    }

    public static void SetKills(int value) {
        if (value < Kills) return;
        
        Kills = value;
    }
}