using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Carvixx.Models;

namespace Carvixx.Data
{
    // Who is logged in right now. The Login and Sign up pages set CurrentUser.
    public static class Session
    {
        public static User? CurrentUser { get; set; }
    }
}