using System;
using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using System.Threading.Tasks;
using DSharpPlus.Entities;
using Serilog;
namespace GameNewsBotApp.Commands
{
    public class BasicCommands
    { 
        
        public class PingModule : BaseCommandModule
        {
            [Command("Ping")]
            [Description("Ping Command that pings user and displays latency")]
            [RequirePrefixes("!")]

            public async Task ExecuteAsync(CommandContext context)
            {
                await context.RespondAsync($"Pong! latency is {context.Client.Ping}ms. From {context.User.Username}");
                Log.Information($"{context.User} has used the Ping Command");

            }

        }
        
        // Greet Command
        public class GreetModule : BaseCommandModule
        {
            [Command("Greet")]
            [Description("Great users in Multiple Channels")]
            [RequirePrefixes("!")]
            
            public async Task ExecuteAsync(CommandContext context)
            {
                if (context.Member != null)
                    await context.RespondAsync(
                        $"Hello, {context.Member.Mention}! Welcome to the Game News Bot!");
                Log.Information($"{context.User} has used the Greet Commmand");
                
            }
            
        }
        
        public class BotInfoModule : BaseCommandModule
        {
            [Command("BotInfo")]
            [Description("BotInfo Command that displays bot information")]
            [RequirePrefixes("!")]
            public async Task ExecuteAsync (CommandContext context)
            {
                
                var msg = new DiscordEmbedBuilder()
                    .WithAuthor("Game News Bot")
                    .WithTitle("Game News Bot Information")
                    .WithDescription(@"Discord Bot that will retrieve the latest game news. If you want a specific Game please let me know :)")
                    .WithFooter("Powered by DSharpPlus")
                    .WithColor(DiscordColor.DarkBlue);
                await  context.RespondAsync(msg);
                
                Log.Information($"{context.User} has used the BotInfo Command");
            }
            
        }
        
        public class CoinFlipModule : BaseCommandModule
        {
            [Command("Flip")]
            [Description("Flips a coin and displays the result")]
            [RequirePrefixes("!")]
            public async Task ExecuteAsync(CommandContext context)
            {
                Random random = new Random();
                int flipResult = random.Next(0, 2);
                string resultMessage = flipResult == 0 ? "Heads!" : "Tails!";
                await context.RespondAsync(resultMessage);
                Log.Information($"{context.User} has used the CoinFlip Command and got {resultMessage}");
            }
        }
    }
}