using System;
using System.IO;

namespace A8
{
    public static class A8NamespaceMarker { }
}

namespace A8_cs
{
    public class SingleFileWatcher : IDisposable
    {
        private readonly FileSystemWatcher _watcher;
        private Action _callbacks;

        public SingleFileWatcher(string filePath)
        {
            if (Directory.Exists(filePath))
            {
                _watcher = new FileSystemWatcher(filePath);
            }
            else
            {
                string dir = Path.GetDirectoryName(filePath);
                if (string.IsNullOrEmpty(dir))
                {
                    dir = Directory.GetCurrentDirectory();
                }
                string fileName = Path.GetFileName(filePath);
                _watcher = new FileSystemWatcher(dir, fileName);
            }

            _watcher.NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.FileName;
            _watcher.Changed += (sender, args) => _callbacks?.Invoke();
            _watcher.EnableRaisingEvents = false;
        }

        public void Register(Action callback)
        {
            _callbacks += callback;
            _watcher.EnableRaisingEvents = true;
        }

        public void Unregister(Action callback)
        {
            _callbacks -= callback;
            if (_callbacks == null)
            {
                _watcher.EnableRaisingEvents = false;
            }
        }

        public void Dispose()
        {
            _watcher?.Dispose();
        }
    }
}
