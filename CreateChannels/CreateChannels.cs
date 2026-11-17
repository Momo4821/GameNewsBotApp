using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DSharpPlus;
using DSharpPlus.Entities;
using Serilog;

namespace GameNewsBotApp.CreateChannels
{
 public interface ICreateChannels
 {
   
  Task CreateChannelAsync(DiscordGuild guild);
  Task StoreChannelInformationAsync(DiscordGuild guild);
  
  Task CreateLogChannelAsync(DiscordGuild guild);
  
  Task CreateBanChannelAsync(DiscordGuild guild);
  
 }
 public class CreateChannelsService : ICreateChannels
 {
  
  public static CreateChannelsService Instance {get;} = new CreateChannelsService();
 public Dictionary<string, ulong> CreatedChannelInformation {get;set;} = new Dictionary<string, ulong>();
 public ulong ModLogChannelId {get; private set;}
 public ulong BannedUserChannelId {get; private set;}
 
 
 
 public List<string> NewsChannelNames {get;} = new List<string>
 {
  "game-news-marvel-rivals",
  "game-news-risk-of-rain",
  "game-news-tf2",
  "game-news-palworld"
 };
   public async Task CreateChannelAsync(DiscordGuild guild)
   {
    string categoryName = "game-news"; 
    if(!guild.Channels.Values.Any(c => c.Name == categoryName && c.Type == ChannelType.Category))
    {
     await guild.CreateChannelCategoryAsync(
      categoryName,
      null,
      0,
      "category for news"
     ); 
     Log.Debug("News category {categoryname} created in guild: {guildName}",categoryName, guild.Name);
    }
    
    DiscordChannel category = guild.Channels.Values.Single(c => c.Name == categoryName);
    foreach (var channelName in NewsChannelNames)
    {
     if (!guild.Channels.Values.Any(c => c.Name == channelName))
     {
      await guild.CreateChannelAsync(
       name: channelName, 
       type: ChannelType.Text,
       parent: category,
       topic: null,
       nsfw: false);
      
      Log.Debug("Game News Channels {GameNewsChannelsNames} created in guild: {guildName}", channelName, guild.Name);
     }
    }
    
   }
   
   
   public async Task CreateLogChannelAsync(DiscordGuild guild)
   {
    string modLogCategoryName = "bot-logs";

    if (!guild.Channels.Values.Any(c => c.Name == modLogCategoryName && c.Type == ChannelType.Category))
    {
     await guild.CreateChannelCategoryAsync(
      name: modLogCategoryName,
      overwrites: null,
      position: 0,
      reason: "category for bot logs");
     Log.Debug("Bot log category created in guild: {guildName}", guild.Name); 
    }
  
   DiscordChannel modLogCategory = guild.Channels.Values.Single(c => c.Name == modLogCategoryName);
   string botLogChannelName = "logs";
   if (!guild.Channels.Values.Any(c => c.Name == botLogChannelName))
   {
    await guild.CreateChannelAsync(
     name: botLogChannelName,
     type: ChannelType.Text,
     parent: modLogCategory,
     topic: null,
     nsfw: false
    );
   }
    Log.Debug("{ChannelName} channel created in guild: {guild}",botLogChannelName, guild.Name);
    DiscordChannel modLogChannel = guild.Channels.Values.Single(c => c.Name == botLogChannelName);
    ModLogChannelId = modLogChannel.Id;
    }

   public async Task CreateBanChannelAsync(DiscordGuild guild)
   {
    var channelOverwrites = new List<DiscordOverwriteBuilder>
    {
     
     new DiscordOverwriteBuilder(guild.EveryoneRole)
      .Deny(Permissions.AccessChannels),
     
    };
    
    string channelName = "bans";
    if(!guild.Channels.Values.Any(channel => channel.Name == channelName))
    {
     await guild.CreateChannelAsync(
       name: channelName,
       type: ChannelType.Text,
       parent: null,
       topic: null,
       overwrites: channelOverwrites,
       nsfw: false
      );
    }
    DiscordChannel bannedUserChannel = guild.Channels.Values.Single(c => c.Name == channelName);
    BannedUserChannelId = bannedUserChannel.Id;
    Log.Debug("Channel {ChannelName} created in guild: {guild}", channelName, guild.Name);
   }
  
   public async Task StoreChannelInformationAsync (DiscordGuild guild)
   {
    foreach (DiscordChannel channel in guild.Channels.Values)
    {
     if(NewsChannelNames.Exists(c => c.Equals(channel.Name, StringComparison.OrdinalIgnoreCase)))
     {

      CreatedChannelInformation[channel.Name] = channel.Id;
      Log.Debug("Channel Names: {ChannelNames} and ChannelID: {ChannelID} added to the Dictionary", channel, channel.Id);
      
     }
    }
   
   }
   }
 }
 