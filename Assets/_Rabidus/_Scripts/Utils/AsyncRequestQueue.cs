using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;

public sealed class AsyncRequestQueue<T> : IDisposable
{
    private sealed class Item
    {
        public string Key;
        public Func<CancellationToken, UniTask<T>> Work;
        public CancellationTokenSource Cts;
        public UniTaskCompletionSource<T> Tcs;
    }

    private readonly Queue<Item> _queue = new();
    private Item _current;
    private bool _processing;

    public UniTask<T> Enqueue(string key, Func<CancellationToken, UniTask<T>> work)
    {
        var item = new Item
        {
            Key = key ?? string.Empty,
            Work = work ?? throw new ArgumentNullException(nameof(work)),
            Cts = new CancellationTokenSource(),
            Tcs = new UniTaskCompletionSource<T>()
        };

        _queue.Enqueue(item);
        if (!_processing)
        {
            _processing = true;
            _ = ProcessLoop();
        }

        return item.Tcs.Task;
    }

    public void CancelActiveAndClearPending()
    {
        _current?.Cts.Cancel();

        while (_queue.Count > 0)
        {
            var it = _queue.Dequeue();
            it.Tcs.TrySetCanceled();
            it.Cts.Dispose();
        }
    }

    public int RemovePending(Func<string, bool> predicate)
    {
        if (predicate == null) return 0;
        int removed = 0;
        if (_queue.Count == 0) return removed;

        var tmp = new Queue<Item>(_queue.Count);
        while (_queue.Count > 0)
        {
            var it = _queue.Dequeue();
            if (predicate(it.Key))
            {
                it.Tcs.TrySetCanceled();
                it.Cts.Dispose();
                removed++;
            }
            else tmp.Enqueue(it);
        }
        while (tmp.Count > 0) _queue.Enqueue(tmp.Dequeue());
        return removed;
    }

    private async UniTaskVoid ProcessLoop()
    {
        try
        {
            while (_queue.Count > 0)
            {
                _current = _queue.Dequeue();

                try
                {
                    var result = await _current.Work(_current.Cts.Token);
                    _current.Tcs.TrySetResult(result);
                }
                catch (OperationCanceledException)
                {
                    _current.Tcs.TrySetCanceled();
                }
                catch (Exception e)
                {
                    _current.Tcs.TrySetException(e);
                }
                finally
                {
                    _current.Cts.Dispose();
                    _current = null;
                }
            }
        }
        finally
        {
            _processing = false;
        }
    }

    public void Dispose()
    {
        CancelActiveAndClearPending();
    }
}