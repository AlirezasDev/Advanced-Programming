using System;
using System.IO;

namespace A8_cs
{
    public enum ObserverType { Create, Delete }

    public class DirectoryWatcher : IDisposable
    {
        private readonly FileSystemWatcher _watcher;
        private Action<string> _onCreate;
        private Action<string> _onDelete;

        public DirectoryWatcher(string directoryPath)
        {
            _watcher = new FileSystemWatcher(directoryPath)
            {
                EnableRaisingEvents = true
            };
            _watcher.Created += (sender, args) => _onCreate?.Invoke(args.FullPath);
            _watcher.Deleted += (sender, args) => _onDelete?.Invoke(args.FullPath);
        }

        public void Register(Action<string> callback, ObserverType type)
        {
            if (type == ObserverType.Create)
            {
                _onCreate += callback;
            }
            else if (type == ObserverType.Delete)
            {
                _onDelete += callback;
            }
        }

        public void Unregister(Action<string> callback, ObserverType type)
        {
            if (type == ObserverType.Create)
            {
                _onCreate -= callback;
            }
            else if (type == ObserverType.Delete)
            {
                _onDelete -= callback;
            }
        }

        public void Dispose()
        {
            _watcher?.Dispose();
        }
    }
}
