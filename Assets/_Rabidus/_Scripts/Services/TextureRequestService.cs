using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;

public class TextureRequestService
{
    private CancellationTokenSource _loopCts;
    private string _id;

    public TextureRequestService()
    {
        if (_loopCts != null)
            StopRequest();

        _loopCts = new CancellationTokenSource();
    }

    public async UniTask<Texture2D> ProducerAsync(string id, string url)
    {
        try
        {
            _id = id;
            var task = RequestQueueHub.Textures.Enqueue(id, ct => LoadImageAsync(url, ct));

            try
            {
                //DEBUG DELAY
                await UniTask.WaitForSeconds(1.5f, cancellationToken: _loopCts.Token);

                Texture2D tex = await task.AttachExternalCancellation(_loopCts.Token);
                return tex;
            }
            catch (OperationCanceledException)
            {
                Debug.Log("[INFO] Request canceled");
                return null;
            }
            catch (Exception e)
            {
                Debug.LogError("[ERROR] Request failed: " + e.Message);
                return null;
            }
        }
        catch (OperationCanceledException)
        {
            return default;
        }
    }


    private async UniTask<Texture2D> LoadImageAsync(string url, CancellationToken token)
    {
        using var webRequest = UnityWebRequestTexture.GetTexture(url, nonReadable: false);

        await webRequest.SendWebRequest().WithCancellation(token);

        switch (webRequest.result)
        {
            case UnityWebRequest.Result.ConnectionError:
            case UnityWebRequest.Result.DataProcessingError:
                throw new Exception("Network/Data Error: " + webRequest.error);

            case UnityWebRequest.Result.ProtocolError:
                throw new Exception("HTTP Error: " + webRequest.error);

            case UnityWebRequest.Result.Success:
                return DownloadHandlerTexture.GetContent(webRequest);

            default:
                throw new Exception("Unknown UnityWebRequest result");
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
