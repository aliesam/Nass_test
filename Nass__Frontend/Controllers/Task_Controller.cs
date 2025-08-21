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
    public class Task_Controller : Controller
    {
         

        // GET: Task_
        public    IActionResult Index()
        {
            if (HttpContext.Session.GetString("login") == null)
            {
                return LocalRedirect("/Login/_login");

            }
            else if (HttpContext.Session.GetString("login") != "true")
            {
                return LocalRedirect("/Login/_login");

            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index1(string isComplete)
        {
            var client = new HttpClient();

            var url = "Tasks?IsComplete=";
            try
            {
                client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("tok"));
                var response = await client.GetAsync(Parameters.Backend_URL + url+isComplete);
                

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var re = JsonConvert.DeserializeObject<List<Task_>>(responseBody);
                    return PartialView("_View", re);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }

            return LocalRedirect("/Login/_login");
        }
        // GET: Task_/Details/5
        

        // GET: Task_/Create
        public async Task<IActionResult> Create()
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
                     ViewData["UsersList"]= new SelectList(re, "Id", "Username");
                     

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }
            return View();
        }

        // POST: Task_/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(  Task_ task_)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
           new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("tok"));
            var url = "Tasks";

            var json = JsonConvert.SerializeObject(task_);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {

                var response = await client.PostAsync(Parameters.Backend_URL + url, content);

                if (response.IsSuccessStatusCode)
                {
                    return LocalRedirect("/Task_/Index");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }
             
            return View(task_);
        }

        // GET: Task_/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            var client = new HttpClient();

            var url1 = "Users";
            try
            {
                client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("tok"));
                var response = await client.GetAsync(Parameters.Backend_URL + url1);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    List<User> re = JsonConvert.DeserializeObject<List<User>>(responseBody);
                    ViewData["UsersList"] = new SelectList(re, "Id", "Username");


                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }
          
            var url = "Tasks/";

            try
            {

                var response = await client.GetAsync(Parameters.Backend_URL + url + id);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var re = JsonConvert.DeserializeObject<Task_>(responseBody);
                    return View(re);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }
            return View();
        }

        // POST: Task_/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id,  Task_ task_)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
           new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("tok"));
            var url = "Tasks/";

            var json = JsonConvert.SerializeObject(task_);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {

                var response = await client.PutAsync(Parameters.Backend_URL + url + id, content);

                if (response.IsSuccessStatusCode)
                {
                    return LocalRedirect("/Task_/Index");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }
             
            return View(task_);
        }

        // GET: Task_/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            var client = new HttpClient();

           
            var url = "Tasks/";

            try
            {

                var response = await client.GetAsync(Parameters.Backend_URL + url + id);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var re = JsonConvert.DeserializeObject<Task_>(responseBody);
                    return View(re);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling API: " + ex.Message);
            }
            return View();
        }

        // POST: Task_/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
           new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("tok"));
            var url = "Tasks/";

            try
            {

                var response = await client.DeleteAsync(Parameters.Backend_URL + url + id);

                if (response.IsSuccessStatusCode)
                {
                    return LocalRedirect("/Task_/Index");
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
