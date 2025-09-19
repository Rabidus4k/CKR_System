using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;

public class StringRequestService
{
    private CancellationTokenSource _loopCts;
    private string _id;

    public StringRequestService()
    {
        if (_loopCts != null)
            StopRequest();

        _loopCts = new CancellationTokenSource();
    }

    private async UniTask<string> FetchRequestAsync(string url, CancellationToken token)
    {
        using var webRequest = UnityWebRequest.Get(url);

        await webRequest.SendWebRequest().WithCancellation(token);

        switch (webRequest.result)
        {
            case UnityWebRequest.Result.ConnectionError:
            case UnityWebRequest.Result.DataProcessingError:
                throw new Exception("Network/Data Error: " + webRequest.error);

            case UnityWebRequest.Result.ProtocolError:
                throw new Exception("HTTP Error: " + webRequest.error);

            case UnityWebRequest.Result.Success:
                return webRequest.downloadHandler.text;

            default:
                throw new Exception("Unknown UnityWebRequest result");
        }
    }

    public async UniTask<string> ProducerAsync(string id, string url)
    {
        try
        {
            _id = id;
            var task = RequestQueueHub.Http.Enqueue(id, ct => FetchRequestAsync(url, ct));

            try
            {               
                //DEBUG DELAY
                await UniTask.WaitForSeconds(1.5f, cancellationToken: _loopCts.Token);

                string json = await task.AttachExternalCancellation(_loopCts.Token);
                return json;

            }
            catch (OperationCanceledException)
            {
                Debug.Log("[INFO] Request canceled");
                return default;
            }
            catch (Exception e)
            {
                Debug.LogError("[ERROR] Request failed: " + e.Message);
                return default;
            }
        }
        catch (OperationCanceledException) 
        {
            return default;
        }
    }

    public void StopRequest()
    {
        RequestQueueHub.Http.RemovePending(x => x.Equals(_id));

        if (_loopCts == null) return;

        _loopCts?.Cancel();
        _loopCts?.Dispose();
        _loopCts = null;
    }
}
