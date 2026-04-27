using System.ComponentModel.DataAnnotations;

namespace StudentProfileAPI.Models
{
    public class Hobby
    {
        [Key]
        public int Id { get; set; }
        public string HobbyName { get; set; }
        public string Category { get; set; }
        public int HoursPerWeek { get; set; }
        public string SkillLevel { get; set; }
        public string Notes { get; set; }
    }
}
