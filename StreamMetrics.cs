using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Threading;
using System.Threading.Tasks;

namespace TwitchChatWindow
{
    internal sealed class StreamMetrics
    {
        private static readonly HttpClient Client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10),
            MaxResponseContentBufferSize = 512 * 1024
        };

        // IVR returns one user for a login, with a null stream when offline.
        [DataContract]
        private sealed class User
        {
            [DataMember(Name = "login", IsRequired = true)] public string Login { get; set; }
            [DataMember(Name = "stream", IsRequired = true)] public Broadcast Stream { get; set; }
        }

        [DataContract]
        private sealed class Broadcast
        {
            [DataMember(Name = "createdAt", IsRequired = true)] public string Started { get; set; }
            [DataMember(Name = "viewersCount", IsRequired = true)] public int Viewers { get; set; }
        }

        internal static readonly StreamMetrics Loading = new StreamMetrics("Checking stream…");
        private static readonly StreamMetrics Offline = new StreamMetrics("Stream offline");
        private static readonly StreamMetrics Unavailable = new StreamMetrics("Stream metrics unavailable");
        private readonly string status;
        private readonly DateTimeOffset started;
        private readonly int viewers;

        private StreamMetrics(string status) { this.status = status; }
        private StreamMetrics(DateTimeOffset started, int viewers)
        {
            this.started = started;
            this.viewers = viewers;
        }

        public string Display(DateTimeOffset now)
        {
            if (status != null) return status;
            var uptime = now > started ? now - started : TimeSpan.Zero;
            return String.Format(CultureInfo.CurrentCulture, "Live {0}:{1:00}:{2:00} · {3:N0} {4}",
                (int)uptime.TotalHours, uptime.Minutes, uptime.Seconds, viewers, viewers == 1 ? "viewer" : "viewers");
        }

        internal static StreamMetrics Parse(Stream json, string channel)
        {
            var serializer = new DataContractJsonSerializer(typeof(User[]));
            var users = (User[])serializer.ReadObject(json);
            if (users == null || users.Length != 1 || users[0] == null ||
                !String.Equals(users[0].Login, channel, StringComparison.OrdinalIgnoreCase))
                return Unavailable;
            var stream = users[0].Stream;
            if (stream == null) return Offline;
            DateTimeOffset start;
            if (stream.Viewers < 0 || !DateTimeOffset.TryParse(stream.Started, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out start))
                return Unavailable;
            return new StreamMetrics(start, stream.Viewers);
        }

        internal static async Task PollAsync(string channel, Action<StreamMetrics> update, CancellationToken stop)
        {
            while (!stop.IsCancellationRequested)
            {
                var delay = TimeSpan.FromMinutes(1);
                var result = Unavailable;
                try
                {
                    using (var response = await Client.GetAsync("https://api.ivr.fi/v2/twitch/user?login=" +
                        Uri.EscapeDataString(channel), stop).ConfigureAwait(false))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            using (var json = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                                result = Parse(json, channel);
                        }
                        else if ((int)response.StatusCode == 429 && response.Headers.RetryAfter != null)
                        {
                            var retry = response.Headers.RetryAfter;
                            var wait = retry.Delta ?? (retry.Date.GetValueOrDefault() - DateTimeOffset.UtcNow);
                            if (wait > delay) delay = TimeSpan.FromSeconds(Math.Min(wait.TotalSeconds, 86400));
                        }
                    }
                }
                catch (Exception error)
                {
                    if (!(error is HttpRequestException || error is IOException || error is SerializationException ||
                          error is System.Xml.XmlException || error is OperationCanceledException)) throw;
                    if (stop.IsCancellationRequested) return;
                }
                update(result);
                await Task.Delay(delay, stop).ConfigureAwait(false);
            }
        }
    }
}
