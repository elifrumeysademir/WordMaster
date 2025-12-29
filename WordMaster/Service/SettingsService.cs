using System;
using System.Data;                  
using WordMaster.Common;
using WordMaster.Interface;
using System.Data.SqlClient;
namespace WordMaster.Service
{
    /// <summary>
    /// Kullanıcı ayarları servis sınıfı
    /// </summary>
    public class SettingsService : ISettingsService
    {
        /// <summary>
        /// Günlük kelime hedefini günceller
        /// </summary>
        /// <param name="userId">Kullanıcı ID</param>
        /// <param name="newDailyCount">Yeni günlük kelime hedefi</param>
        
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

                // Mevcut kullanıcı nesnesini de güncelle
                SCurrentUser.DailyWordCount = newDailyCount;

                return "OK";
            }
            catch (Exception ex)
            {
                return "Hata: " + ex.Message;
            }
        }
    }
}