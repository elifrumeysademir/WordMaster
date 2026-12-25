namespace WordMaster.Interface
{
    public interface ISettingsService
    {
      
        string UpdateDailyWordCount(int userId, int newDailyCount);

        
        string UpdateDailyWordGoal(int userId, int newDailyCount);
    }
}