namespace finalprojectC_.models
{
    public class SongMetadata
    {
        public string FilePath { get; set; }
        public string TrackName { get; set; }
        public string ArtistName { get; set; }
        public string AlbumName { get; set; }
        public string ArtworkUrl { get; set; }

        // לתמונות שנוספות בעתיד בחלון העריכה
        public List<string> ExtraImages { get; set; } = new();
    }
}
