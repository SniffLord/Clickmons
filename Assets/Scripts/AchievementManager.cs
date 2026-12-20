using UnityEngine;

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager instance;

    //im feeling lazy rn js make spaghetti
    public AchievementEntry[] achievementEntries;

    private void Awake()
    {
        instance = this;
    }

    public void checkAchievements()
    {
        foreach(AchievementEntry ae in achievementEntries){
            switch (ae.type)
            {
                case AchievementEntry.AchievementType.money:
                    if (CurrencyManager.instance.money > ae.condition) {
                        ae.unlock();
                    }

                    break;
            }

        }
    }
    
}
