using System;
using System.Data;
using WordMaster.Common;
using WordMaster.Interface;
using System.Data.SqlClient;

namespace WordMaster.Service
{
    public class SettingsService : ISettingsService
    {
        
        public string UpdateDailyWordCount(int userId, int newDailyCount)
        {
            try
            {
                using (SqlConnection conn = SConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("dbo.sp_InsertOrUpdateDailyGoals", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@DailyWordCount", newDailyCount);
                        cmd.ExecuteNonQuery();
                    }
                }
                SCurrentUser.DailyWordCount = newDailyCount;
                return "OK";
            }
            catch (Exception ex)
            {
                Log.Error("Ayarlar kaydedilemedi", ex);
                return "Hata: " + ex.Message;
            }
        }

        public string UpdateDailyWordGoal(int userId, int newDailyCount)
        {
            
            return UpdateDailyWordCount(userId, newDailyCount);
        }
    }
}