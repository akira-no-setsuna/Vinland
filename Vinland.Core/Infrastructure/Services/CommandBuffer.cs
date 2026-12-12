using System.Collections.Concurrent;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Core.Infrastructure.Services;

public class CommandBuffer
{
    readonly Queue<CoreCommand> _processing = new();
    readonly ConcurrentQueue<CoreCommand> _incoming = new();

    public void Enqueue(in CoreCommand cmd) => _incoming.Enqueue(cmd);
    public bool TryDequeue(out CoreCommand cmd) => _processing.TryDequeue(out cmd);
    public Queue<CoreCommand> Current() => _processing;
    
    public void Swap()
    {
        while (_incoming.TryDequeue(out var c)) _processing.Enqueue(c);
    } 
}