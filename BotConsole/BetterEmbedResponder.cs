using Microsoft.Extensions.Logging;
using Remora.Discord.API.Abstractions.Gateway.Events;
using Remora.Discord.API.Abstractions.Objects;
using Remora.Discord.API.Abstractions.Rest;
using Remora.Discord.Gateway.Responders;
using Remora.Results;
using System.Text.RegularExpressions;

namespace BotConsole
{
    public class BetterEmbedResponder : IResponder<IMessageCreate>
    {
        private readonly IDiscordRestChannelAPI _channelAPI;
        private readonly ILogger<BetterEmbedResponder> _logger;

        private readonly Regex _twitterRegex = new Regex(@"https?:\/\/(?:www\.)?(x|twitter)\.com\/\w+\/status\/\d+(\/photos\/\d)?", RegexOptions.Compiled);
        private readonly Regex _tiktokRegex = new Regex(@"https?:\/\/(?:www\.)?tiktok.com\/(@\w+\/video\/\d+|t\/\w+)", RegexOptions.Compiled);
        private readonly Regex _tiktokVMRegex = new Regex(@"https?:\/\/(?:www\.)?vm.tiktok.com\/\w+", RegexOptions.Compiled);
        private readonly Regex _redditRegex = new Regex(@"https?:\/\/(?:www\.)?reddit.com\/r\/\w+\/[^\s]+", RegexOptions.Compiled);
        private readonly Regex _ytShortsRegex = new Regex(@"https?:\/\/(?:www\.)?youtube.com\/shorts\/(\w|-)+", RegexOptions.Compiled);
        private readonly Regex _instagramRegex = new Regex(@"https?:\/\/(?:www\.)?instagram.com\/reel\/(?:\w|-)+", RegexOptions.Compiled);

        public BetterEmbedResponder(IDiscordRestChannelAPI channelAPI, ILogger<BetterEmbedResponder> logger)
        {
            _channelAPI = channelAPI;
            _logger = logger;
        }

        public async Task<Result> RespondAsync(IMessageCreate gatewayEvent, CancellationToken ct = default)
        {
            if (gatewayEvent.Author.IsBot is { HasValue: true, Value: true } || gatewayEvent.WebhookID.HasValue)
            {
                return Result.FromSuccess();
            }

            var twitterMatch = _twitterRegex.Match(gatewayEvent.Content);
            if (twitterMatch.Success)
            {
                await Task.Delay(1000, ct); // Wait a second for slow twitter to get an embed

                await _channelAPI.EditMessageAsync(gatewayEvent.ChannelID, gatewayEvent.ID, embeds: null, flags: MessageFlags.SuppressEmbeds); // Remove the original embed

                _logger.LogInformation($"Converting twitter link {twitterMatch.Value}");

                string replacedText = "";

                if (twitterMatch.Value.ToLower().Contains("twitter.com"))
                {
                    replacedText = twitterMatch.Value.Replace("twitter.com", "fixupx.com");
                }
                else
                {
                    replacedText = twitterMatch.Value.Replace("x.com", "fixupx.com");
                }

                return (Result)await _channelAPI.CreateMessageAsync
                (
                    gatewayEvent.ChannelID,
                    content: $"It's dangerous to go alone! Here, take this (better) embed: {replacedText}",
                    ct: ct
                );
            }
            var redditMatch = _redditRegex.Match(gatewayEvent.Content);
            var enableReddit = true; // Whether or not reddit links should be replaced
            if (enableReddit && redditMatch.Success)
            {
                await Task.Delay(500, ct); // Wait a second for slow tiktok to get an embed

                await _channelAPI.EditMessageAsync(gatewayEvent.ChannelID, gatewayEvent.ID, embeds: null, flags: MessageFlags.SuppressEmbeds); // Remove the original embed

                _logger.LogInformation($"Converting reddit link {redditMatch.Value}");

                return (Result)await _channelAPI.CreateMessageAsync
                (
                    gatewayEvent.ChannelID,
                    content: $"It's dangerous to go alone! Here, take this (better) embed: {redditMatch.Value.Replace("reddit.com", "vxreddit.com")}",
                    ct: ct
                );
            }
            var tiktokMatch = _tiktokRegex.Match(gatewayEvent.Content);
            if (tiktokMatch.Success)
            {
                await Task.Delay(1000, ct); // Wait a second for slow tiktok to get an embed

                await _channelAPI.EditMessageAsync(gatewayEvent.ChannelID, gatewayEvent.ID, embeds: null, flags: MessageFlags.SuppressEmbeds); // Remove the original embed

                _logger.LogInformation($"Converting tiktok link {tiktokMatch.Value}");

                return (Result)await _channelAPI.CreateMessageAsync
                (
                    gatewayEvent.ChannelID,
                    content: $"It's dangerous to go alone! Here, take this (better) embed: {tiktokMatch.Value.Replace("tiktok.com", "tnktok.com")}",
                    ct: ct
                );
            }
            var tiktokVMMatch = _tiktokVMRegex.Match(gatewayEvent.Content);
            if (tiktokVMMatch.Success)
            {
                await Task.Delay(1000, ct); // Wait a second for slow tiktok to get an embed

                await _channelAPI.EditMessageAsync(gatewayEvent.ChannelID, gatewayEvent.ID, embeds: null, flags: MessageFlags.SuppressEmbeds); // Remove the original embed

                _logger.LogInformation($"Converting tiktok link {tiktokVMMatch.Value}");

                return (Result)await _channelAPI.CreateMessageAsync
                (
                    gatewayEvent.ChannelID,
                    content: $"It's dangerous to go alone! Here, take this (better) embed: {tiktokVMMatch.Value.Replace("tiktok.com", "tnktok.com")}",
                    ct: ct
                );
            }
            var ytShortsMatch = _ytShortsRegex.Match(gatewayEvent.Content);
            if (ytShortsMatch.Success) 
            {
                //await Task.Delay(500, ct); // Wait a bit for slow yt to get an embed
                //var editResult = await _channelAPI.EditMessageAsync(gatewayEvent.ChannelID, gatewayEvent.ID, embeds: null, flags: MessageFlags.SuppressEmbeds); // Remove the original embed
                //_logger.LogInformation($"Edit result: {editResult.IsSuccess} - {editResult.Error?.Message}");

                _logger.LogInformation($"Converting yt shorts link {ytShortsMatch.Value}");
                return (Result)await _channelAPI.CreateMessageAsync
                (
                    gatewayEvent.ChannelID,
                    //content: $"It's dangerous to go alone! Here, take this (better) embed: {ytShortsMatch.Value.Replace("youtube.com", "koutube.com")}?shorts",
                    content: $"{ytShortsMatch.Value.Replace("youtube.com", "koutube.com")}?shorts",
                    ct: ct
                );
            }
            var instagramMatch = _instagramRegex.Match(gatewayEvent.Content);
            if (instagramMatch.Success && false)
            {
                await Task.Delay(500, ct); // Wait a bit for slow insta to get an embed


                var editResult = await _channelAPI.EditMessageAsync(gatewayEvent.ChannelID, gatewayEvent.ID, embeds: null, flags: MessageFlags.SuppressEmbeds); // Remove the original embed
                _logger.LogInformation($"Edit result: {editResult.IsSuccess} - {editResult.Error?.Message}");
                _logger.LogInformation($"Converting instagram link {instagramMatch.Value}");
                return (Result)await _channelAPI.CreateMessageAsync
                (
                    gatewayEvent.ChannelID,
                    content: $"It's dangerous to go alone! Here, take this (better) embed: {instagramMatch.Value.Replace("instagram.com", "kkinstagram.com")}",
                    ct: ct
                );
            }


            return Result.FromSuccess();

        }
    }

}