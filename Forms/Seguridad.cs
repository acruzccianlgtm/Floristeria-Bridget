using System;
using System.Security.Cryptography;
using System.Text;

namespace FloristeriaBridget.Helpers
{
    
    public static class Seguridad
    {
        public static string HashPassword(string textoPlano)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(textoPlano));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
