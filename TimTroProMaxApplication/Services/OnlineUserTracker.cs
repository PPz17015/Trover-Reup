using System.Collections.Concurrent;

namespace TimTroProMaxApplication.Services
{
    public interface IOnlineUserTracker
    {
        void Touch(string key, DateTime utcNow);
        int GetOnlineCount(TimeSpan window);
    }

    public sealed class OnlineUserTracker : IOnlineUserTracker
    {
        private readonly ConcurrentDictionary<string, DateTime> _lastSeen = new();
        private readonly TimeSpan _pruneWindow = TimeSpan.FromMinutes(10);

        public void Touch(string key, DateTime utcNow)
        {
            if (string.IsNullOrWhiteSpace(key)) return;
            _lastSeen[key] = utcNow;
            Prune(utcNow);
        }

        public int GetOnlineCount(TimeSpan window)
        {
            var cutoff = DateTime.UtcNow - window;
            var count = 0;
            foreach (var kv in _lastSeen)
                if (kv.Value >= cutoff) count++;
            return count;
        }

        private void Prune(DateTime now)
        {
            var cutoff = now - _pruneWindow;
            foreach (var kv in _lastSeen)
            {
                if (kv.Value < cutoff)
                    _lastSeen.TryRemove(kv.Key, out _);
            }
        }
    }
}