using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment._02.EF_Core
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendees { get; set; }

        public int OrgnizerId { get; set; }
        public Organizer Organizer { get; set; } = null!;
    }
}
