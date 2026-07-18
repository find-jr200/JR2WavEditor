namespace WavEditor
{
    internal static class Constant
    {
        public static readonly float ShortLimit2400 = 0.5f;
        public static readonly float LongLimit2400 = 1.5f;
        public static readonly float ShortLimit1200 = 0.75f;
        public static readonly float LongLimit1200 = 2.3f;
        public static readonly long FileSizeLimit = 500L * 1024 * 1024;
        public static readonly int MinAnchorInterval = 1;
        public static readonly int MaxAnchorInterval = 10;
        public static readonly int DefaultAnchorInterval = 3;
        public static readonly int MinDisplayInterval = 2;
        public static readonly int MaxDisplayInterval = 11;
        public static readonly int DefaultDisplayInterval = 2;
    }
}
