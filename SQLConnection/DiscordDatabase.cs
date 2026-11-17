using System;
using System.IO;
using Serilog;
using System.Data.SQLite;
namespace GameNewsBotApp.SQLConnection
{
    public class DiscordDatabase 
    {
  
        public static DiscordDatabase DiscordDatabaseInstance { get;} = new DiscordDatabase();
        
    private DiscordDatabase()
    {
        
        
        string direcotry = Path.Combine( AppContext.BaseDirectory, "Database","GameNewsBot.Db");
        
        string connectionString = $"Data Source={direcotry};Version=3;";
        try
        {
            
            var _createMembersTable = @"CREATE TABLE Members(
                MemberId ULONG PRIMARY KEY,
                USERNAME VARCHAR(255), NOT NULL,
                XP ULONG,
                
                    
                    
                    
                    )";    
            using (var connection  = new SQLiteConnection(connectionString))
            {
              connection.Open();
              Log.Debug("Connecting to database");
             
              using(var command = connection.CreateCommand())
              {
                  command.CommandText = _createMembersTable;
                  command.ExecuteNonQuery();
                }
                 




              }
        }
        catch (Exception e)
        {
           Log.Fatal(e.Message);
            throw;
        }
        
        }
    
    }
    
    
    }
