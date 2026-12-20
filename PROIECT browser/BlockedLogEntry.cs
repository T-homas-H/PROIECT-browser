using System;
using System.Collections.Generic;
using System.Text;

namespace PROIECT_browser
{
    public class BlockedLogEntry
    {
        public int Id { get; set; }
        public string BlockedAt { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Keyword { get; set; } = string.Empty;
    }
}
