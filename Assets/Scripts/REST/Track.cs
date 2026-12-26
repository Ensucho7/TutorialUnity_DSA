using System;

[Serializable]
public class Track
{
    public string id;
    public string title;
    public string singer;
}

[Serializable]
public class TrackList
{
    public Track[] tracks;
}
