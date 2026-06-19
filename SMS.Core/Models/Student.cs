namespace SMS.Core.Models
{
    public class Student 
    {
        public int Id {get; set; }
        public string Name { get; set; } = "";
        public string Grade { get; set; } = "";
        public string ExternalData { get; set; } = "";
    }
}