using Newtonsoft.Json;

namespace NASS_BackEnd.Controllers
{
    public static class BAse64_dc
    {
        public static Token_data Base64Decode(string base641)
        {
            string[] vs = base641.Split('.');
            var base64 = vs[1];
            base64 = base64.Replace(" ", "+");
            int mod4 = base64.Length % 4;
            if (mod4 > 0)
            {
                base64 += new string('=', 4 - mod4);
            }
            var base64Bytes = System.Convert.FromBase64String(base64);
            var re = JsonConvert.DeserializeObject<Token_data>(System.Text.Encoding.UTF8.GetString(base64Bytes));
            return re;
        }
    }
    public class Token_data
    {



        public string unique_name { get; set; }
        public string email { get; set; }
        public string primarysid { get; set; }//id
        public string primarygroupsid { get; set; }//id
        public int nbf { get; set; }
        public int exp { get; set; }
        public int iat { get; set; }



    }
}
