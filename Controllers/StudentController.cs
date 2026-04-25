using System.Net.Http;
using System.Text;
using CrudAppUsingASPCoreWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;


namespace CrudAppUsingASPCoreWebAPI.Controllers
{
    public class StudentController : Controller
    {
        private string url = "https://localhost:7225/api/StudentApi";
        private HttpClient client = new HttpClient();
        [HttpGet]
        public IActionResult Index()
        {
            List<Student> students = new List<Student>();
            HttpResponseMessage response = client.GetAsync(url).Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<List<Student>>(result);
                if (data != null)
                {
                    students = data;
                }
            }



            return View(students);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();

        }
        [HttpPost]
        public IActionResult Create(Student std)
        {
            if(!ModelState.IsValid)
            {
                return View(std);
            }
            string data = JsonConvert.SerializeObject(std);
            StringContent Content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = client.PostAsync(url,Content).Result;
            if(response.IsSuccessStatusCode)
            {
                TempData["Insert_Message"] = "Student Added";
                ModelState.Clear();
                return RedirectToAction("Index");
               
            }
            return View();
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student std = new Student();
            HttpResponseMessage response = client.GetAsync(url + "/" + id).Result;
            if (response.IsSuccessStatusCode)
            { 
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<Student>(result);
                if (data != null)
                {
                    std = data;
                }
            }
            return View(std);

        }
        [HttpPost]
        public IActionResult Edit(Student std)
        {
            if (!ModelState.IsValid)
            {
                return View(std);
            }
            string data = JsonConvert.SerializeObject(std);
            StringContent Content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = client.PutAsync(url+"/"+std.Id, Content).Result;
            if (response.IsSuccessStatusCode)
            {
                TempData["Update_Message"] = "Student Updated Successfully";
                return RedirectToAction("Index");

            }
            return View(std);
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            Student std = new Student();
            HttpResponseMessage response = client.GetAsync(url + "/" + id).Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<Student>(result);
                if (data != null)
                {
                    std = data;
                }
            }
            return View(std);

        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            Student std = new Student();
            HttpResponseMessage response = client.GetAsync(url + "/" + id).Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<Student>(result);
                if (data != null)
                {
                    std = data;
                }
            }
            return View(std);

        }
        [HttpPost,ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            HttpResponseMessage response = client.DeleteAsync(url + "/" + id).Result;
            if (response.IsSuccessStatusCode)
            {
                TempData["Delete_Message"] = "student has been deleted";
                return RedirectToAction("Index");
            }
            return View();

        }



    }

}
