using DSharpPlus;
using DSharpPlus.CommandsNext;
using GameNewsBotApp.Commands;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;
using Discord.Commands;
using DSharpPlus.Entities;
using GameNewsBotApp.ConfigToken;
using GameNewsBotApp.CreateChannels;
using GameNewsBotApp.Logging;
using GameNewsBotApp.SQLConnection;
using Serilog;



namespace GameNewsBotApp
{


    internal class Program
    {
        private static DiscordClient _client;
        private static DiscordConfiguration _discordconifig;
        private static CommandsNextExtension Commands { get; set; }
        private  static CreateChannelsService _createChannels;
        private static LoggingData _loggingData;
        private static DiscordDatabase _discordDatabase;

      
       static async Task Main(string[] args)
        {
            
            _loggingData = LoggingData.LoggingDataInstance;
            var loggerfactory = new LoggerFactory().AddSerilog();
            _createChannels = CreateChannelsService.Instance;
            _discordDatabase = DiscordDatabase._instance;
            var Tokenprovider = new GetToken();
            var token = Tokenprovider.token;
            Environment.SetEnvironmentVariable("BOT_TOKEN", "Token"); //Bot Token set for security
            if (string.IsNullOrEmpty(token))
            {
                return; 
            }
            
            _discordconifig = new DiscordConfiguration()
            {
                Intents = DiscordIntents.All,
                Token = token,
                TokenType = TokenType.Bot,
                AutoReconnect = true,
                MessageCacheSize = 1000,   
                MinimumLogLevel = LogLevel.Debug,
                LoggerFactory = loggerfactory
            };
            
            _client = new DiscordClient(_discordconifig);
            
          //  prefix = new string[] {"!"};
            var discordBotCommands = new CommandsNextConfiguration()
            {
                
                StringPrefixes = new[] { "!","/" },
                CaseSensitive = false,
                EnableMentionPrefix = true,
                EnableDms = true,
                EnableDefaultHelp = false,
                DmHelp = true,
            };
            
            Commands = _client.UseCommandsNext(discordBotCommands);
            
            //Basic Commands
            Commands.RegisterCommands<BasicCommands.PingModule>();
            Commands.RegisterCommands<BasicCommands.GreetModule>();
            Commands.RegisterCommands<BasicCommands.BotInfoModule>();
            Commands.RegisterCommands<BasicCommands.CoinFlipModule>();
            
            
            
            //News Commands
            Commands.RegisterCommands<NewsCommand.Tf2Module>();
            Commands.RegisterCommands<NewsCommand.MarvelRivalsModule>();
            Commands.RegisterCommands<NewsCommand.RiskOfRainModule>();
            Commands.RegisterCommands<NewsCommand.PalWorldModule>();
            
          
            //Administrator Commands
      
            Commands.RegisterCommands<AdministratorCommands.SetLogLevelDebugModule>();
            Commands.RegisterCommands<AdministratorCommands.SetLogLevelInfoModule>();
            
         
            await _client.ConnectAsync();
                
            _client.GuildAvailable += async (sender, eventArgs) =>
            {
              Log.Debug("GuildAvaialble Event Hanlder Invoked For Guild {GuildName}", eventArgs.Guild.Name);

           
              
              _discordDatabase.InsertMember(eventArgs.Guild);
           
                
                
            };
            
         
       
            
            _client.GuildCreated += async (sender, eventArgs) =>
            {
               Log.Debug("GuildCreated Event Handler");
                
       
     
            };
            
            _client.ChannelDeleted += async (sender, eventArgs) =>
            { 
                
            Log.Warning("ChannelDeleted Event Handler: User: {DiscordMemeber} has deleted channels: {Channels}", 
                eventArgs.Guild.CurrentMember, eventArgs.Channel);

         
                await _createChannels.CreateChannelAsync(eventArgs.Guild);
                await _createChannels.CreateLogChannelAsync(eventArgs.Guild);
                _= _createChannels.StoreChannelInformationAsync(eventArgs.Guild);
            
            
            };
    
            _client.ChannelUpdated += async (sender, eventArgs) =>
            {   
                await _createChannels.CreateChannelAsync(eventArgs.Guild);
                await _createChannels.CreateLogChannelAsync(eventArgs.Guild);
                _= _createChannels.StoreChannelInformationAsync(eventArgs.Guild);

               
                
              
            };
            
            
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                Log.Fatal(e.ExceptionObject.ToString());
                
            };
            
            
            TaskScheduler.UnobservedTaskException += (sender, e) =>
            {
                Log.Fatal(e.Exception, "UnobservedTaskException:");
                
            };
         
            
            
            
            Console.WriteLine(AppContext.BaseDirectory);
            
            Log.Information("Bot is running in guild {GuildName}", _client.Guilds.Values.Select( C => C.Name));
            await Task.Delay(-1);  // Wait indefinitely to keep the application running
            
         
    
    }
    }
    }