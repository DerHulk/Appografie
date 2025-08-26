using System.Diagnostics;
using Appografie.Models;
using Microsoft.AspNetCore.Mvc;

namespace Appografie.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet("v1/getData")]        
        public IActionResult GetData()
        {
            var nodes = new List<NodeModel>();
            nodes.Add(new NodeModel() { Id = "AppA", Label = "App-A", Type = "app" });
            nodes.Add(new NodeModel() { Id = "AppB", Label = "App-B", Type = "app" });
            nodes.Add(new NodeModel() { Id = "AppC", Label = "App-C", Type = "app" });
            nodes.Add(new NodeModel() { Id = "DBAppA", Label = "DB-App-A", Type = "database" });
            nodes.Add(new NodeModel() { Id = "AuthService", Label = "Auth-Service", Type = "service" });


            var edges = new List<EdgeModel>();
            edges.Add(new EdgeModel() { Source = "AppA", Target = "AuthService" });
            edges.Add(new EdgeModel() { Source = "AppB", Target = "AuthService" });
            edges.Add(new EdgeModel() { Source = "AppC", Target = "AuthService" });
            edges.Add(new EdgeModel() { Source = "AppB", Target = "AppA" });
            edges.Add(new EdgeModel() { Source = "AppA", Target = "DBAppA" });

            var data = new List<DataModel>();

            foreach (var node in nodes)
                data.Add(new DataModel() { Data = node});

            foreach (var edge in edges)
                data.Add(new DataModel() { Data = edge});

            return this.Json(data.ToArray());
        }
        
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
