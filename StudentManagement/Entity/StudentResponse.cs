namespace StudentManagement.Entity
{
    public class StudentResponse : BaseDataTableEntity
    {
        public long StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string StateName { get; set; }
        public string Subjects { get; set; }
        public string PhoneNumber { get; set; }
        public string PhotoPath { get; set; }
        public string CreatedDate { get; set; }
    }
    public class StudentRequestsEntity
    {
        public string StudentName { get; set; }
        public int Age { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int StateId { get; set; }
        public IFormFile? Photo { get; set; }   
        public string Subjects { get; set; }    
    }
}
