using System.Collections.Concurrent;
using Vinland.Core.Infrastructure.Channels;

namespace Vinland.Core.Infrastructure.Services;

public class CommandBuffer
{
    readonly Queue<IToMain> _processing = new();
    readonly ConcurrentQueue<IToMain> _incoming = new();

    public void Enqueue(in IToMain cmd) => _incoming.Enqueue(cmd);
    public bool TryDequeue(out IToMain cmd) => _processing.TryDequeue(out cmd);
    public Queue<IToMain> Current() => _processing;
    
    public void Swap()
    {
        while (_incoming.TryDequeue(out var c)) _processing.Enqueue(c);
    } 
}