using System.Net;
using StudentManagement.Common;
using System.Text.Json.Serialization;

namespace StudentManagement.Entity
{
    public class APIResponse<T>
    {
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string Status { get; set; }
        public HttpStatusCode StatusCode { get; set; }    
        public string Message { get; set; }               
        public T Result { get; set; }                    
    }
}
