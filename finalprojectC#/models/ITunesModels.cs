namespace finalprojectC_.models
{
    public class ITunesResponse
    {
        public List<ITunesSong> results { get; set; }
    }

    public class ITunesSong
    {
        public string trackName { get; set; }
        public string artistName { get; set; }
        public string collectionName { get; set; }
        public string artworkUrl100 { get; set; }
    }
}
