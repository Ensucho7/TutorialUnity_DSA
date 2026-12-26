using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class TrackService : MonoBehaviour
{
    private string url = "http://localhost:8080/dsaApp/tracks/";

    public IEnumerator GetTracks(System.Action<Track[]> result)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = 5;
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                result(null);
                yield break;
            }

            //el servidor ens retorna un array i el JsonUtility necessita un objecte
            string json = "{\"tracks\":" + request.downloadHandler.text + "}";
            TrackList list = JsonUtility.FromJson<TrackList>(json);
            result(list.tracks);
        }
    }
}
