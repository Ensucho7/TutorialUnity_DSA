using UnityEngine;
using TMPro;

public class Computer : Interactable
{
    [SerializeField]
    private TextMeshProUGUI screen;
    private TrackService trackService;
    private bool loading;

    void Start()
    {
        trackService = GetComponent<TrackService>();
    }

    protected override void Interact()
    {
        //si ja he fet la petició espero que acabi
        if (loading)
            return;

        loading = true;
        screen.text = "Carregant...";
        StartCoroutine(trackService.GetTracks(ShowTracks));
    }

    private void ShowTracks(Track[] tracks)
    {
        loading = false;
        if (tracks == null)
        {
            screen.text = "No s'han pogut carregar les cançons";
            return;
        }

        if (tracks.Length == 0)
        {
            screen.text = "No hi ha cançons";
            return;
        }

        //cada cop que premo la E torno a posar la llista
        screen.text = "";
        for (int i = 0; i < tracks.Length; i++)
        {
            if (i > 0)
                screen.text += "\n";
            screen.text += (i + 1) + ". " + tracks[i].title + " - " + tracks[i].singer;
        }
    }
}
