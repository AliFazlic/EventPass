using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPass.Application.DTOs.EventDTOs
{
    public class EventSearchResultDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string BannerURL { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string PerformerName { get; set; }
        public string CategoryName { get; set; }
        public string OrganizerName { get; set; }
        public int Rank { get; set; }
    }
}
