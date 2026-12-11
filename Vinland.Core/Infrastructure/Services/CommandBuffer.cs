using System.Collections.Concurrent;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Core.Infrastructure.Services;

public class CommandBuffer
{
    readonly ConcurrentQueue<CoreCommand> _incoming = new();
    readonly Queue<CoreCommand> _processing = new();

    public void Enqueue(in CoreCommand cmd) => _incoming.Enqueue(cmd);
    public bool TryDequeue(out CoreCommand cmd) => _incoming.TryDequeue(out cmd);
    
    public void Swap()
    {
        while (_incoming.TryDequeue(out var c)) _processing.Enqueue(c);
    } 
    
    public void Clear() => _processing.Clear();
}