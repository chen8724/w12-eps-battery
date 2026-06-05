namespace W12_EPS_Battery
{
    internal sealed class StatusLogEntry
    {
        public DateTime Timestamp { get; set; }

        public string Key { get; set; } = string.Empty;

        public string Text { get; set; } = string.Empty;

        public string Remark { get; set; } = string.Empty;
    }
}
