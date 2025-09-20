using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilidades
{
    public class Crypto
    {
        public static string HashConBcrypt (string p)
        {
            return BCrypt.Net.BCrypt.HashPassword(p,12);
        }

        public static bool VerificarHashConBcrypt(string p, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(p, hash);
        }
    }
}
