using Adventure.Areas.ViewModel;
using Adventure.Data;
using Adventure.Models;
using Adventure.Utilities;
using Adventure.Utilities.size;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Threading.Tasks;

namespace Adventure.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PeopleController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _web;

        public PeopleController(AppDbContext context,IWebHostEnvironment web)
        {
            _context = context;
            _web = web;
        }
        public async Task<IActionResult> Index()
        {
            List<GetVM> vMs = await _context.Peoples.Where(p => !p.IsDelete).Select(p => new GetVM
            {
                ID = p.ID,
                Name = p.Name,
                Bio = p.Bio,
                Image = p.Image
            }).ToListAsync();

            return View(vMs);
        }

        public IActionResult Detail(int? id)
        {
            if (id == null) return BadRequest();

            People? people = _context.Peoples.FirstOrDefault(p => p.ID == id);
            if (people == null) return NotFound();

            DetailVM vm = new()
            {
                Bio = people.Bio,
                Image = people.Image,
                Name = people.Name

            };
            return View(vm);
        }


        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();

            People? people = _context.Peoples.FirstOrDefault(p => p.ID == id);

            if (people == null) return NotFound();

            people.Image.DeleteFile(_web.WebRootPath, "images");

            _context.Remove(people);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");


        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatVM creatVM)
        {
            if (!ModelState.IsValid) return View(creatVM);

            if (!creatVM.Photo.CheckFileType("image/"))
            {
                ModelState.AddModelError(nameof(creatVM.Photo), "File type incorret");
                return View(creatVM);
            }
            if (!creatVM.Photo.CheckFileSize(FileSize.Mb,1))
            {
                ModelState.AddModelError(nameof(creatVM.Photo), "File size incorret");
                return View(creatVM);
            }

            People people = new()
            {
                Bio = creatVM.Bio,
                Name = creatVM.Name,
                Image = await creatVM.Photo.CreateFileAsync(_web.WebRootPath, "images")
            };

            await _context.Peoples.AddAsync(people);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }


        public async Task<IActionResult> Update(int? id)
        {
            if (id == null) return BadRequest();

            People? people = _context.Peoples.FirstOrDefault(p => p.ID == id);

            if (people == null) return NotFound();

            UpdateVM updateVM = new()
            {
                Bio = people.Bio,
                Name = people.Name,
                Images = people.Image
            };
            return View(updateVM);

        }


        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateVM updateVM)
        {
            if (id == null) return BadRequest();

            People? people = _context.Peoples.FirstOrDefault(p => p.ID == id);

            if (people == null) return NotFound();
            if (!ModelState.IsValid) return View(updateVM);

            if (updateVM.Photo is not null)
            {
                if (!updateVM.Photo.CheckFileType("image/"))
                {
                    ModelState.AddModelError(nameof(updateVM.Photo), "File type incorret");
                    return View(updateVM);
                }
                if (!updateVM.Photo.CheckFileSize(FileSize.Mb, 1))
                {
                    ModelState.AddModelError(nameof(updateVM.Photo), "File size incorret");
                    return View(updateVM);
                }

                string filename = await updateVM.Photo.CreateFileAsync(_web.WebRootPath, "images");
                people.Image.DeleteFile(_web.WebRootPath, "images");
                people.Image = filename;
            }
            people.Name = updateVM.Name;
            people.Bio = updateVM.Bio;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }


    }
}
