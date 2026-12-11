using System;
using System.Threading.Tasks;
using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;

namespace GameNewsBotApp.Slash_Commands
{
    public class SlashCommands
    {


   #region BasicCommands

        

       
      public class PingCountModule : BaseCommandModule
      {
          
          
          [Command ("pingcount")]
          [Description("Counts the number of times user has used pings in Guild")]
          [RequirePrefixes("/")]
          public async Task ExecuteAsync(CommandContext context)
          {
              
              
              
              
          }
          
          
      }
        
      
      public class GreetCountModule : BaseCommandModule
      {
          [Command("greetcount")]
          [Description("Counts the number of times user has used greet command in Guild")]
          [RequirePrefixes("/")]
          public async Task ExecuteAsync(CommandContext context)
          {
              
              
              
              
          }
          
          
      }
      
      public class BotinfoCountModule : BaseCommandModule
      {
          [Command("botinfocount")]
          [Description("Counts the number of times user has used botinfo command in Guild")]
          [RequirePrefixes("/")]
          public async Task ExecuteAsync(CommandContext context)
          {
              
              
              
              
          }
          
          
      }
        
       
      
      public class CoinFlipCountModule : BaseCommandModule
      {
          [Command("coinflipcount")]
          [Description("Counts the number of times user has used coinflip command in Guild")]
          [RequirePrefixes("/")]
          public async Task ExecuteAsync(CommandContext context)
          {
              
              
              
              
          }
          
          
      }

   #endregion




   #region AdministratorCommands

   public class DebugLevelCountModule : BaseCommandModule
    {
         [Command("debugcount")]
         [Description("Counts the number of times user has used debug command in Guild")]
         [RequirePrefixes("/")]
         public async Task ExecuteAsync(CommandContext context)
         {
              
              
              
              
         }
         
         
    }
   
   public class InfoLevelCountModule : BaseCommandModule
   {
        [Command("infocount")]
        [Description("Counts the number of times user has used info command in Guild")]
        [RequirePrefixes("/")]
        public async Task ExecuteAsync(CommandContext context)
        {
             
             
             
             
        }
        
        
   }

   public class BanCountModule : BaseCommandModule
   {
        [Command("bancount")]
        [Description("Counts the number of times user has used ban command in Guild")]
        [RequirePrefixes("/")]
        public async Task ExecuteAsync(CommandContext context)
        {
             
             
             Console.WriteLine();
             
        }
        
        
   }
   
   
   #endregion






   #region NewsCommands
    
   public class MarvelRivalsCountModule : BaseCommandModule
   {
        [Command("marvelcount")]
        [Description("Counts the number of times user has used marvel command in Guild")]
        [RequirePrefixes("/")]
        public async Task ExecuteAsync(CommandContext context)
        {
             
             
             
             
        }
        
        
   }
   
   
   public class RiskOfRainCountModule: BaseCommandModule
   {
        [Command("raincount")]
        [Description("Counts the number of times user has used rain command in Guild")]
        [RequirePrefixes("/")]
        public async Task ExecuteAsync(CommandContext context)
        {
        }
        
        
   }
   
   
    public class PalWorldCountModule : BaseCommandModule
    {
         [Command("palworldcount")]
         [Description("Counts the number of times user has used palworld command in Guild")]
         [RequirePrefixes("/")]
         public async Task ExecuteAsync(CommandContext context)
         {
              
              
              
              
         }
         
         
    }
   
   

   #endregion
   
   
   
   
        

    }
    
    
    }

    
   
   
   