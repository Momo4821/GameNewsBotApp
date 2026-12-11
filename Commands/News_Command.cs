
using System.Collections.Generic;
using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using GameNewsBotApp.CreateChannels;
using GameNewsBotApp.SQLConnection;
using Serilog;


namespace GameNewsBotApp.Commands
{
    public class NewsCommand
    {
     private static readonly HttpClient  HttpClient = new HttpClient();   
   
     
        public class Tf2Module : BaseCommandModule
        {
            [Command("tF2")]
            [Description("Team Fortress 2 Game News")]
            [Category("News")]
            [RequirePrefixes("!")]
            public async Task ExecuteAsync(CommandContext context)
            { 
             string  tf2Url = BuildNewsUrl(440);
            if (CreateChannelsService.Instance.CreatedChannelInformation.TryGetValue("game-news-tf2", out ulong channelId))
            {
                if(context.Channel.Id == channelId)
                {
                    await ParseJson(context,tf2Url);
                    Log.Information($"User {context.User} has used the TF2 Command");
                    
                }
                else
                {
                   await context.RespondAsync("This command can only be used in the designated channel for Team Fortress 2 news");
                   Log.Warning("Bot has warned User {User} that this command can't be used in {Channel}", context.User, context.Channel);
                   
                }
                
            }
            }
            }
        public class MarvelRivalsModule : BaseCommandModule
        {
         [Command("marvel")]
         [Description("Marvel Rivals News")]
         [Category("News")]
         [RequirePrefixes("!")]
            public async Task ExecuteAsync(CommandContext context)
            {
                string marvelRivalsUrl = BuildNewsUrl(2767030);
                if(CreateChannelsService.Instance.CreatedChannelInformation.TryGetValue("game-news-marvel-rivals", out ulong channelId))
                 if(context.Channel.Id == channelId)
                 {
                     await ParseJson(context, marvelRivalsUrl);
                     Log.Information($"{context.User} has used the MarvelRivals Command in channel {context.Channel}");
                     
                 }
                 else
                 {
                     await context.RespondAsync("This command can only be used in the designated channel for Marvel Rivals news");
                     Log.Warning($"Bot has warned user {context.User} that this command can't be used in {context.Channel}");
                 }
            }
        }
        public class RiskOfRainModule: BaseCommandModule
        {
            [Command("Rain")]
            [Description("Risk of rain news")] 
            [Category("News")]
            [RequirePrefixes("!")]
            public async Task ExecuteAsync(CommandContext context)
            {
                string riskOfRainUrl = BuildNewsUrl(632360);
                if(CreateChannelsService.Instance.CreatedChannelInformation.TryGetValue("game-news-risk-of-rain", out ulong channelId))
                if(context.Channel.Id == channelId)
                {
                    await ParseJson(context, riskOfRainUrl);
                    Log.Information("User {User} has used the Risk of Rain command in {Channel}", context.User, context.Channel);
                }
                else
                {
                    await context.RespondAsync("This command can only be used in the designated channel for Risk of Rain");
                    Log.Warning("Bot has warned user {User} that this command can't be used in {Channel}", context.User, context.Channel);
                }
            }
        }
        public class PalWorldModule : BaseCommandModule
        { 
        [Command("palworld")]    
        [Description("Palword News")]
        [Category("News")]
        [RequirePrefixes("!")]
        public async Task ExecuteAsync(CommandContext context)
        {
            string palWorldUrl = BuildNewsUrl(1623730);
            if(CreateChannelsService.Instance.CreatedChannelInformation.TryGetValue("game-news-palworld", out ulong channelid))
                if(context.Channel.Id == channelid)
                {
                    await ParseJson(context, palWorldUrl);
                    Log.Information($"User {context.User} has used the Palword Command");           
                    
                }
                else
                {
                    await context.RespondAsync("");
                    Log.Warning($"Bot has warned user {context.User} that this command can't be used in {context.Channel}");
                }
        }
        }
        public static async Task ParseJson(CommandContext context,string httpurl)
        {
            
           var response = await HttpClient.GetStringAsync(httpurl);
            JsonDocument doc = JsonDocument.Parse(response);
            JsonElement root = doc.RootElement;
            JsonElement appnews = root.GetProperty("appnews");
            List<string>finalList = new List<string>();
            
            foreach (JsonElement item in appnews.GetProperty("newsitems").EnumerateArray())
            {
                string title = item.GetProperty("title").GetString();
                string url = item.GetProperty("url").GetString();
                finalList.Add($"{title} \n {url}");
            }
            
            var final = string.Join("\n\n", finalList);
            await context.RespondAsync(final);
            
        }
        
        
        private static string BuildNewsUrl(int appid)
        {
            return $"https://api.steampowered.com/ISteamNews/GetNewsForApp/v0002/?appid={appid}&count=3&maxlength=300&format=json";
        }
        
        }
        }