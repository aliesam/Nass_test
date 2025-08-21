using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Nass__Frontend.Data;
using Nass__Frontend.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Nass__Frontend.Controllers
{
    public class UsersController : Controller
    {
        
        

        // GET: Users
        public async Task<IActionResult> Index()
        {
            var client = new HttpClient();

            var url = "Users";
            try
            {
                client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("tok"));
                var response = await client.GetAsync(Parameters.Backend_URL + url);

                if (response.IsSuccessStatusCode)
                {
                        var responseBody = await response.Content.ReadAsStringAsync();
                    List<User> re = JsonConvert.DeserializeObject<List<User>>(responseBody);
                    return View(re);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }

            return LocalRedirect("/Login/_login");
            
        }

        // GET: Users/Details/5
        //public async Task<IActionResult> Details(Guid? id)
        //{
        //    //if (id == null)
        //    //{
        //    //    return NotFound();
        //    //}

        //    //var user = await _context.User
        //    //    .FirstOrDefaultAsync(m => m.Id == id);
        //    //if (user == null)
        //    //{
        //    //    return NotFound();
        //    //}

        //    //return View(user);
        //}

        // GET: Users/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( User user)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
           new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("tok"));
            var url = "Users";

             var json = JsonConvert.SerializeObject(user);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {

                var response = await client.PostAsync(Parameters.Backend_URL + url, content);

                if (response.IsSuccessStatusCode)
                {
                    return LocalRedirect("/Users/Index");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }

            return View(user);
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
           new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("tok"));
            var url = "Users/";

            try
            {

                var response = await client.GetAsync(Parameters.Backend_URL + url + id);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var re = JsonConvert.DeserializeObject<User>(responseBody);
                    return View(re);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }
            return View();
        }

        // POST: Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id,   User user)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
           new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("tok"));
            var url = "Users/";

            var json = JsonConvert.SerializeObject(user);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {

                var response = await client.PutAsync(Parameters.Backend_URL + url+id, content);

                if (response.IsSuccessStatusCode)
                {
                    return LocalRedirect("/Users/Index");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }

            return View(user);
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {

            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
           new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("tok"));
            var url = "Users/";

            try
            {

                var response = await client.GetAsync(Parameters.Backend_URL + url + id);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var re = JsonConvert.DeserializeObject<User>(responseBody);
                    return View(re);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }
            return View();
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
           new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("tok"));
            var url = "Users/";
             
            try
            {

                var response = await client.DeleteAsync(Parameters.Backend_URL + url + id);

                if (response.IsSuccessStatusCode)
                {
                    return LocalRedirect("/Users/Index");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }

            
            return RedirectToAction(nameof(Index));
        }

         
    }
}
