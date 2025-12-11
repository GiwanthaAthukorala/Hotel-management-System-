using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelManagementSystem.Data;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Controllers
{
     public class RoomsController : Controller
     {
          private readonly ApplicationDbContext _context;

          public RoomsController(ApplicationDbContext context)
          {
               _context = context;
          }

          // GET: Rooms
          public async Task<IActionResult> Index()
          {
               return View(await _context.Rooms.ToListAsync());
          }

          // GET: Rooms/Details/5
          public async Task<IActionResult> Details(int? id)
          {
               if (id == null)
               {
                    return NotFound();
               }

               var room = await _context.Rooms
                   .FirstOrDefaultAsync(m => m.RoomId == id);

               if (room == null)
               {
                    return NotFound();
               }

               return View(room);
          }

          // GET: Rooms/Create
          public IActionResult Create()
          {
               return View();
          }

          // POST: Rooms/Create
          [HttpPost]
          [ValidateAntiForgeryToken]
          public async Task<IActionResult> Create([Bind("RoomNumber,RoomType,PricePerNight,Description")] Room room)
          {
               if (ModelState.IsValid)
               {
                    _context.Add(room);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
               }
               return View(room);
          }

          // GET: Rooms/Edit/5
          public async Task<IActionResult> Edit(int? id)
          {
               if (id == null)
               {
                    return NotFound();
               }

               var room = await _context.Rooms.FindAsync(id);
               if (room == null)
               {
                    return NotFound();
               }
               return View(room);
          }

          // POST: Rooms/Edit/5
          [HttpPost]
          [ValidateAntiForgeryToken]
          public async Task<IActionResult> Edit(int id, [Bind("RoomId,RoomNumber,RoomType,PricePerNight,IsAvailable,Description")] Room room)
          {
               if (id != room.RoomId)
               {
                    return NotFound();
               }

               if (ModelState.IsValid)
               {
                    try
                    {
                         _context.Update(room);
                         await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                         if (!RoomExists(room.RoomId))
                         {
                              return NotFound();
                         }
                         else
                         {
                              throw;
                         }
                    }
                    return RedirectToAction(nameof(Index));
               }
               return View(room);
          }

          // GET: Rooms/Delete/5
          public async Task<IActionResult> Delete(int? id)
          {
               if (id == null)
               {
                    return NotFound();
               }

               var room = await _context.Rooms
                   .FirstOrDefaultAsync(m => m.RoomId == id);

               if (room == null)
               {
                    return NotFound();
               }

               return View(room);
          }

          // POST: Rooms/Delete/5
          [HttpPost, ActionName("Delete")]
          [ValidateAntiForgeryToken]
          public async Task<IActionResult> DeleteConfirmed(int id)
          {
               var room = await _context.Rooms.FindAsync(id);
               if (room != null)
               {
                    _context.Rooms.Remove(room);
               }

               await _context.SaveChangesAsync();
               return RedirectToAction(nameof(Index));
          }

          private bool RoomExists(int id)
          {
               return _context.Rooms.Any(e => e.RoomId == id);
          }
     }
}