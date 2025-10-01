using Microsoft.EntityFrameworkCore;
using iPalmsAccess.Shared.EFCoreUtilities;
using iPalmsAccess.Entity.Context;

namespace iPalmsAccess.AuthService
{
    public static class Utilities
    {
        #region HttpHeaders
        public static string GetSessionString(this IHeaderDictionary headers)
        {
            string result;
            try
            {
                result = headers["X-Session"];
            }
            catch { result = string.Empty; }
            return result;
        }

        public static string GetTokenString(this IHeaderDictionary headers)
        {
            string result;
            try
            {
                result = headers["Authorization"].ToArray()[0];
                if (result.ToLower().StartsWith("bearer "))
                    result = result.Substring(7);
                else
                    result = string.Empty;
            }
            catch { result = string.Empty; }
            return result;
        }
        #endregion

        #region Auto Number

        public static int GetCurrentDocumentNumber(string code, PMSContext context)
        {

            if (string.IsNullOrWhiteSpace(code))
                throw new Exception("Invalid auto number code");
            int result = 0;
            try
            {
                result = context.MRUNNUMBER.FirstOrDefault(d => d.CODE.Equals(code)).NUMBER;
                
            }
            catch { }
            result++;
            return result;
        }
        public static int GetCurrentDocumentNumber(this PMSContext context,string code)
        {
            return GetCurrentDocumentNumber(code, context);
        }
        public static int GetLastDocumentNumber(string code, PMSContext context)
        {

            if (string.IsNullOrWhiteSpace(code))
                throw new Exception("Invalid auto number code");
            int result = 0;
            try
            {
                result = context.MRUNNUMBER.FirstOrDefault(d => d.CODE.Equals(code)).NUMBER;
                

            }
            catch { }
            if (result == 0)
                result++;
            return result;
        }
        public static int GetLastDocumentNumber(this PMSContext context, string code)
        {
            return GetLastDocumentNumber(code, context);
        }
        public static void IncreaseRunningNumber(string code, DbContext context)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new Exception("Invalid auto number code");
            try
            {
                context.Database.ExecuteSql($"Exec sp_RunNo_Increase {code}");
            }
            catch (Exception ex) { throw ex; }
        }
        public static void IncreaseRunningNumber(this DbContext context,string code)
        {
            IncreaseRunningNumber(code, context);
        }

        #endregion

        public static DateTime GetServerTime(this DbContext context)
        {
            DateTime dateTime;
            try
            {
                context.LoadStoredProc("sp_Helper_GetDateTime")
                        .AddParam("Version", 0)
                        .ExecScalar<DateTime>(out dateTime);
                return dateTime;
            }
            catch 
            {
                try
                {
                    context.ExecuteSqlText("Select GETDATE()")
                            .ExecScalar<DateTime>(out dateTime);
                    return dateTime;
                }
                catch { }


            }

            return DateTime.Now;
        }

        #region config
        public static string GetMConfigValue(this DbContext context,string name)
        {
            try
            {
                var ctx = context as PMSContext;
                return ctx.MCONFIG.FirstOrDefault(d => d.NAME.Equals(name)).VALUE;
            }
            catch(Exception ex) 
            { 
                return string.Empty; 
            }
            
        }

        


        public static void SetMConfigValue(this DbContext context, string name, string value)
        {
            context.Database.ExecuteSql($"Exec sp_Config_SetValue {name},{value}");
        }
        #endregion config

        #region DHS
        public static void DHSUpdateMaster(this PMSContext context,string by, DateTime datetime, string note)
        {
            try
            {
                context.Database.ExecuteSql($"Exec sp_DHSValues_UpdateMaster {by},{datetime},{note}");
            }
            catch (Exception ex) { throw ex; }
        }
        #endregion

        public static string GetRecordStatus(string status)
        {
            if (status == "A") return "Approved";
            if (status == "C") return "Canceled";
            if (status == "D") return "Deleted";
            if (status == "P") return "Processed";
            if (status == "F") return "Finished";
            if (status == "I") return "Ignored";
            if (status == "N") return "Open";
            if (status == "R") return "Re-Open";
            if (status == "S") return "Ask Approval Finish";
            if (status == "G") return "Ask Approval Ignore";
            return "";
        }


        
        public static bool IsValidCoordinate(double? latitude, double? longitude, double minLat, double maxLat, double minLong, double maxLong)
        {
            if (!latitude.HasValue || !longitude.HasValue)
                return false;
            if (longitude.Value < minLong || longitude.Value > maxLong || latitude.Value < minLat || latitude.Value > maxLat)
                return false;
            return true;
        }

        public static bool IsValidCoordinate(double? latitude, double? longitude)
        {
            return IsValidCoordinate(latitude, longitude, Constants.MinLatitude, Constants.MaxLatitude, Constants.MinLongitude, Constants.MaxLongitude);
        }


    }
}
