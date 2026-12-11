using System;
using System.IO;
using System.Data.SQLite;
using System.Linq;
using System.Numerics;
using DSharpPlus.Entities;
using Serilog;


namespace GameNewsBotApp.SQLConnection
{
    public class DiscordDatabase 
    {
        
        private SQLiteConnection _connection {get;set;}
        private static string _databaseName = "GameNewsBot.db";
        private static string _directory = Path.Combine(AppContext.BaseDirectory,"Database",_databaseName);
        
        private SQLiteCommand _command {get;set;}
        private  string _connectionString = $"Data Source={_directory};Version=3;";
        public static DiscordDatabase _instance {get;} = new DiscordDatabase();
        
        private DiscordDatabase ()

        {

           try
        {
            
            var membersTable = @"CREATE TABLE IF NOT EXISTS Members (
                MemberId BIGINT PRIMARY KEY,
                UserName TEXT NOT NULL,
                JoinDate DATETIME NOT NULL
            )";
            
            var commandTable = @"CREATE TABLE IF NOT EXISTS Commands (
                CommandId INT PRIMARY KEY,
                CommandName VARCHAR NOT NULL,
                UsageCount INT NOT NULL
                MemberId BIGINT, FOREIGN KEY (MemberId) REFERENCES Members(MemberId)        
            )";
            
            
            
            
            using (_connection  = new SQLiteConnection(_connectionString))
            {
              _connection.Open();
              Log.Debug("Connecting to database");
             
              using(_command = _connection.CreateCommand())
              {
                  _command.CommandText = membersTable;
                  _command.ExecuteNonQuery();
                  Log.Debug("Members table created or already exists");
                  
                  _command.CommandText = commandTable;
                  _command.ExecuteNonQuery();
                  Log.Debug("Commands table created or already exists");
                  
                  
                  
                  
                  
              }
            }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error initializing the database");
            }
}
        
        
        
        public void InsertMember(DiscordGuild guild)
        {
            try
            {

            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                throw;
            }
            using(_connection = new SQLiteConnection(_connectionString))
            {
               
                _connection.Open();
                
                using(_command = _connection.CreateCommand())
                {

                    foreach (var member in guild.Members)
                    {
                        if(member.Value.Username == _connectionString)
                        {
                            Log.Debug("Member {Member} already exists in database {DatabaseName}", member.Value.Username, _databaseName);
                            continue;
                        }
                        _command.CommandText = @"INSERT INTO Members (MemberId, UserName, JoinDate) VALUES (@MemberId, @UserName, @JoinDate)";
                        _command.Parameters.AddWithValue("@MemberId", member.Value.Id);
                        _command.Parameters.AddWithValue("@UserName", member.Value.Username);
                        _command.Parameters.AddWithValue("@JoinDate", member.Value.JoinedAt);
                        _command.ExecuteNonQuery();
                        Log.Debug("Inserting members {Member} into database {DatabaseName}", member.Value.Username, _databaseName);
                    }
                    
              
                    
                    
                }
            }
            
            
            
        }
        
        
        public void InsertCommandUsage(DiscordGuild guild)
        {
            
            
            
        }
        
        }
    }
        
    

    

    
    
    
