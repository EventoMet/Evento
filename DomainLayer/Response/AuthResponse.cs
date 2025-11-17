using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Response
{
    public class AuthResponse
    {
        public string Message { get; set; } = "";
        public bool Success { get; set; }
        public string Token { get; set; } = "";

    }
}
