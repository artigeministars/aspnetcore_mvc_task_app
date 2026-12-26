using System.ComponentModel.DataAnnotations;

namespace aspnetcore_mvc_task_app.Models
{
    public class Assignment
    {

        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Topic { get; set; }
        [DataType(DataType.Date)]
        public DateTime AssignmentDate { get; set; }
        [DataType(DataType.Date)]
        public DateTime CompletedDate { get; set; }
       

    }
}
