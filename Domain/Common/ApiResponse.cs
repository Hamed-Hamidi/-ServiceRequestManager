using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public class ApiResponse
    {
        public object Result { get; set; }
        public int ErrorCode { get; set; }
        public bool HasError { get; set; }
        public string ErrorMessage { get; set; }
        public Dictionary<string, string[]> ValidationErrors { get; set; }
    }
}
