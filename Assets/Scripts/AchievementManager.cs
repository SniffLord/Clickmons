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

    public void checkAchievements(int check, int origin = 0)
    {
        foreach(AchievementEntry ae in achievementEntries){
            switch (ae.type)
            {
                case AchievementEntry.AchievementType.money:
                    if (CurrencyManager.instance.money > ae.condition) {
                        ae.unlock();
                    }

                    break;
                case AchievementEntry.AchievementType.unlockAbillity:       
                    if (check == 1&&origin==0) { ae.unlock(); }

                    break;
                case AchievementEntry.AchievementType.critStreak:
                    if (check >= ae.condition&&origin==1) { ae.unlock(); }

                    break;
                case AchievementEntry.AchievementType.monSlots:
                    if (check >= ae.condition && origin == 2) { ae.unlock(); }

                    break;

            }

        }
    }
}
