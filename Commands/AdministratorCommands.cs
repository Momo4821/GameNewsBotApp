using System.Linq;
using System.Threading.Tasks;
using DSharpPlus;
using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.Entities;
using GameNewsBotApp.CreateChannels;
using GameNewsBotApp.Logging;
using Serilog;

namespace GameNewsBotApp.Commands
{
public static class AdministratorCommands
{
  public class SetLogLevelDebugModule : BaseCommandModule
  {
   [Command("Debug")]
   [Description("Set LogLevel Debug")]
   [RequirePrefixes("!")]
   public async Task ExecuteAsync(CommandContext context)
   {
    DiscordMember member = context.Member;
    if(!IsAdmin(member))
    {
     Log.Warning("User {User} has tried to run the SetLogLevelDebug Command but doesn't have the correct permissions",member);
     return;
    }
    if(CreateChannelsService.Instance.ModLogChannelId == context.Channel.Id)
    {
     LoggingData.SetLogLevelDebug();
     Log.Information("Log Level has been switched to Debug");
     
    }
    else
    {
     await context.RespondAsync("This command can only be used in the designated channel for Mod Logs");
     Log.Warning("Bot has warned user {User} that this command can't be used in {Channel}",member,context.Channel);
    }
   }
   }
  
   public class SetLogLevelInfoModule : BaseCommandModule
   {
    [Command("info")]
    [Description("Set LogLevel Information")]
    [RequirePrefixes("!")]
    public async Task ExecuteAsync(CommandContext context)
    {
   
     DiscordMember member= context.Member;
     if(!IsAdmin(member))
     {
      Log.Warning("User {User} attempted to run SetLogLevelInfoCommand without sufficient permissions", member);
      return;
     }
     
     
     if(CreateChannelsService.Instance.ModLogChannelId == context.Channel.Id)
     {
     
      LoggingData.SetInformationLogLevel();
      
      Log.Information("Log Level has been swtiched to Information");
      
      }
     else
     {
      await context.RespondAsync("This command can only be used in the designated channel for Mod Logs");
      Log.Warning("Bot has warned user {User} that this command can't be used in {Channel}",member,context.Channel);
     }
    }
   }
   
   public class BanModule : BaseCommandModule
   {
    [Command("ban")]
    [RequirePrefixes("!")]
    [RequirePermissions(Permissions.BanMembers)]
    [Description("Ban a user from the server")]
    
    public async Task ExecuteAsync(CommandContext context, [RemainingText] string reason)
    {
     DiscordMember moderator = context.Member;
     DiscordUser targetUser = context.Message.MentionedUsers.FirstOrDefault();
     
     if(CreateChannelsService.Instance.BannedUserChannelId != context.Channel.Id)
     {
      await context.RespondAsync("This command can only be used in the designated channel for Bans");
      Log.Warning("User {User} has tried to run the Ban Command in {Channel} but this command can only be used in the designated channel for Bans",moderator,context.Channel);
      return;
     }
     
     if(context.Message.MentionedUsers.Count == 0 || context.Message.MentionedUsers.Count > 1)
     {
      await context.RespondAsync("Please mention only one user to ban");
      Log.Warning("User {User} has tried to run the Ban Command but didn't mention a user",moderator);
      return;
     }
     if(string.IsNullOrWhiteSpace(reason))
     {
      await context.RespondAsync("Please provide a reason for the ban");
      Log.Warning("User {User} has tried to run the Ban Command but didn't provide a reason",moderator);
      return;
     }
 
 
     await context.Guild.BanMemberAsync(targetUser.Id, 0, reason);
     await context.RespondAsync($"User {targetUser.Username} has been banned for: {reason}");
     Log.Information("User {User} has banned {BannedUser} for: {Reason}",moderator,targetUser,reason);
    }
   }

   public class MuteModule : BaseCommandModule
   {
    [Command("mute")]
    [RequirePrefixes("!")]
    [RequirePermissions(Permissions.MuteMembers)]
    [Description("Mute a user in the server")]
    public async Task ExecuteAsync(CommandContext context, [RemainingText] string reason)
    {
     DiscordMember moderator = context.Member;
     DiscordUser targetUser = context.Message.MentionedUsers.FirstOrDefault();
     
     if(context.Message.MentionedUsers.Count == 0 || context.Message.MentionedUsers.Count > 1)
     {
      await context.RespondAsync("Please mention only one user to ban");
      Log.Warning("User {User} has tried to run the Ban Command but didn't mention a user",moderator);
      return;
     }
     
     
     
     
     
    }
    
    
   }
   
 
   
   public static bool IsAdmin(DiscordMember member)
   {
    return member.Permissions.HasPermission(Permissions.Administrator);
    
   }
   
   public static bool CanRunCommand(CommandContext context, DiscordMember member)
   {
    if(member.IsBot)
    {
     Log.Warning("A Bot Can't run a Command For Another Bot");
     return false;    
    }
    
    if(!context.Member.Permissions.HasPermission(permission:Permissions.BanMembers))
    {
     
     Log.Warning("{User} Doesn't Have the correct permission to run this command,",member);
    return false;
    }
    
    return true;
   }
   
   
}
}