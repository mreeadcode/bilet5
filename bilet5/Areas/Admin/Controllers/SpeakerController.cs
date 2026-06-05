using System.Numerics;
using System.Threading.Tasks;
using bilet5.Areas.Admin.ViewModels.Speaker;
using bilet5.DAL;
using bilet5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Areas.Admin.Utilities.Enums;
using WebApplication1.Areas.Admin.Utilities.Extentions;

namespace bilet5.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SpeakerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public SpeakerController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Speaker> speakers = await _context.Speakers.ToListAsync();
            return View(speakers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateSpeakerVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            bool IsExists = await _context.Speakers.AnyAsync( x=> x.Name == vm.Name);

            if (IsExists) {
                ModelState.AddModelError("Name", "Bu adda speaker movcuddur");
                return View(vm);
            }

            if (!vm.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "Yuklenen fayl sekil olamlidir!!");
                return View(vm);

            }

            if (!vm.Photo.ValidateSize(22, FileSizeType.MB))
            {
                ModelState.AddModelError("Photo", "Yuklenen fayl max 22mb olamlidir!!");
                return View(vm);
            }


            Speaker speaker = new Speaker()
            {
                Name = vm.Name,
                Designation = vm.Designation,
                Image = await vm.Photo.CreateFileAsync(_env.WebRootPath, "assets", "images")

            };
            await _context.Speakers.AddAsync(speaker);
            await _context.SaveChangesAsync();


            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if(id == null || id < 1)
            {
                return BadRequest();
            }

            Speaker speaker = await _context.Speakers.FirstOrDefaultAsync(x => x.Id == id);
            
            if(speaker == null)
            {
                return NotFound();
            }

            UpdateSpeakerVM vm = new UpdateSpeakerVM
            {
                Name = speaker.Name,
                Designation = speaker.Designation,
                Image = speaker.Image
            };

            return View(vm);
        }

        [HttpPost]


        public async Task<IActionResult> Update(int? id, UpdateSpeakerVM vm)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid) 
            {
                return View(vm);
            }

            Speaker speaker = await _context.Speakers.FirstOrDefaultAsync(x => x.Id == id);

            if (speaker == null)
            {
                return NotFound();
            }

            bool IsExists = await _context.Speakers.AnyAsync(x => x.Name == vm.Name && x.Id != id);
            if (IsExists) 
            {
                vm.Image = speaker.Image;
                ModelState.AddModelError("Name", "Bu adda istifadeci movcuddur");
                return View(vm);
            }


            if(vm.Photo != null)
            {
                if (!vm.Photo.ValidateType("image/"))
                {
                    vm.Image = speaker.Image;
                    ModelState.AddModelError("Photo", "Yuklenen fayl sekil olamlidir!!");
                    return View(vm);

                }

                if (!vm.Photo.ValidateSize(22, FileSizeType.MB))
                {
                    vm.Image = speaker.Image;
                    ModelState.AddModelError("Photo", "Yuklenen fayl max 22mb olamlidir!!");
                    return View(vm);
                }
                if(speaker.Image != null) { 
                    speaker.Image.DeleteFile(_env.WebRootPath, "assets", "images");
                }
                speaker.Image = await vm.Photo.CreateFileAsync(_env.WebRootPath, "assets", "images");
            }

            speaker.Name = vm.Name;
            speaker.Designation = vm.Designation;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
            


        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            Speaker speaker = await _context.Speakers.FirstOrDefaultAsync(x => x.Id == id);

            if (speaker is null)
            {
                return NotFound();
            }

            _context.Speakers.Remove(speaker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Detail(int? id)
        {

            if(id == null || id < 1)
            {
                return BadRequest();
            }
            
            Speaker speaker = _context.Speakers.FirstOrDefault(x => x.Id == id);

            if (speaker == null)
            {
                return NotFound();
            }

            return View(speaker);

        }
    }
}
