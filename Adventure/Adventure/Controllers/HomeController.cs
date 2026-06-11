using System.Diagnostics;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;
using Adventure.Data;
using Adventure.Models;
using Adventure.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Adventure.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }


        public async Task<IActionResult> Index()
        {
            List<People> people = await _context.Peoples.Where(p => !p.IsDelete).ToListAsync();

           PeopleVM vM = new()
           {
               Peoples= people
           };


            return View(vM);
        }


    }
}
