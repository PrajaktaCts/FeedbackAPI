using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FeedbackAPI.Models
{
    public class UserComments
    {
        [Key]
        public int Id { get; set; }
        public string? Section { get; set; }= string.Empty;

        public int? Rating { get; set; }= 0;

        public string? Comments { get; set; }= string.Empty;

        public bool? Like {  get; set; }= false;
        public bool? Dislike { get; set; }= false;

        [DisplayName("CreatedByUserID")]
        public int User_ID { get; set; }
        [ForeignKey("User_ID")]
        //public Users user { get; set; }

        public string? Tag { get; set; } = string.Empty;

        public int? OverallRating { get; set; } = 0;

        //public string? UserSuggestion { get; set; } = string.Empty;

        public string? WorkedWell {  get; set; } = string.Empty;

        public string? Improved { get; set; } = string.Empty;

        //public string? AdditionalComment { get; set; } = string.Empty;

        public string? ContactByEmail { get; set; } = string.Empty;
        [BindNever]
        public string? Screenshot { get; set; } = string.Empty;


        public DateTime? CreatedTime { get; set; } = DateTime.Now;






    }
}
