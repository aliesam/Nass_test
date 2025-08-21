using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NuGet.Common;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Serialization;

namespace Nass__Frontend.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult _login()
        {
            if (HttpContext.Session.GetString("login")=="true")
            {
                return LocalRedirect("/Login/_logout");

            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> login_a(string username, string password)
        {
            var client = new HttpClient();
             
                var url = "Login/Login";

                login_user lo=new login_user() { username=username,password=password};
                var json =JsonConvert.SerializeObject(lo);

                 var content = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    
                    var response = await client.PostAsync(Parameters.Backend_URL+ url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        HttpContext.Session.SetString("login", "true");
                        var responseBody = await response.Content.ReadAsStringAsync();
                        HttpContext.Session.SetString("tok", responseBody);
                    }
                     
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error calling API: " + ex.Message);
                }
            
       
            return LocalRedirect("/Home/Index");
            
        }
        public IActionResult _logout()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> logout_a()
        {
            var client = new HttpClient();

            var url = "Login/logout";
            try
            {
                client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("tok"));
                var response = await client.PostAsync(Parameters.Backend_URL + url, null);

                if (response.IsSuccessStatusCode)
                {
                    HttpContext.Session.SetString("login", "false");                     
                    HttpContext.Session.SetString("tok", "");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }

            return LocalRedirect("/Login/_login");
        }
    }
}

public class login_user
{
    public string username { get; set; }
    public string password { get; set; }
}
