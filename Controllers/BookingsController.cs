using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HotelManagementSystem.Data;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Controllers
{
     public class BookingsController : Controller
     {
          private readonly ApplicationDbContext _context;

          public BookingsController(ApplicationDbContext context)
          {
               _context = context;
          }

          // GET: Bookings
          public async Task<IActionResult> Index()
          {
               var bookings = await _context.Bookings
                   .Include(b => b.Guest)
                   .Include(b => b.Room)
                   .OrderByDescending(b => b.CreatedAt)
                   .ToListAsync();

               return View(bookings);
          }

          // GET: Bookings/Details/5
          public async Task<IActionResult> Details(int? id)
          {
               if (id == null)
               {
                    return NotFound();
               }

               var booking = await _context.Bookings
                   .Include(b => b.Guest)
                   .Include(b => b.Room)
                   .FirstOrDefaultAsync(m => m.BookingId == id);

               if (booking == null)
               {
                    return NotFound();
               }

               return View(booking);
          }

          // GET: Bookings/Create
          public async Task<IActionResult> Create()
          {
               // Get available rooms (not booked)
               var bookedRoomIds = await _context.Bookings
                   .Where(b => b.Status != "Checked Out")
                   .Select(b => b.RoomId)
                   .ToListAsync();

               ViewData["GuestId"] = new SelectList(_context.Guests, "GuestId", "FullName");
               ViewData["RoomId"] = new SelectList(
                   await _context.Rooms
                       .Where(r => !bookedRoomIds.Contains(r.RoomId))
                       .ToListAsync(),
                   "RoomId",
                   "RoomInfo"
               );

               // Set default dates
               ViewBag.Today = DateTime.Today.ToString("yyyy-MM-dd");
               ViewBag.Tomorrow = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

               return View();
          }

          // POST: Bookings/Create
          [HttpPost]
          [ValidateAntiForgeryToken]
          public async Task<IActionResult> Create([Bind("GuestId,RoomId,CheckInDate,CheckOutDate")] Booking booking)
          {
               if (ModelState.IsValid)
               {
                    try
                    {
                         // Validate dates
                         if (booking.CheckInDate >= booking.CheckOutDate)
                         {
                              ModelState.AddModelError("CheckOutDate", "Check-out date must be after check-in date");
                              return await CreateWithViewData();
                         }

                         // Get room price
                         var room = await _context.Rooms.FindAsync(booking.RoomId);
                         if (room == null)
                         {
                              ModelState.AddModelError("RoomId", "Selected room not found");
                              return await CreateWithViewData();
                         }

                         // Calculate total amount
                         int days = (booking.CheckOutDate - booking.CheckInDate).Days;
                         booking.TotalAmount = room.PricePerNight * days;

                         // Set status
                         booking.Status = "Confirmed";

                         _context.Add(booking);
                         await _context.SaveChangesAsync();

                         TempData["SuccessMessage"] = "Booking created successfully!";
                         return RedirectToAction(nameof(Index));
                    }
                    catch (Exception ex)
                    {
                         ModelState.AddModelError("", $"Error creating booking: {ex.Message}");
                         return await CreateWithViewData();
                    }
               }

               return await CreateWithViewData();
          }

          private async Task<IActionResult> CreateWithViewData()
          {
               var bookedRoomIds = await _context.Bookings
                   .Where(b => b.Status != "Checked Out")
                   .Select(b => b.RoomId)
                   .ToListAsync();

               ViewData["GuestId"] = new SelectList(_context.Guests, "GuestId", "FullName");
               ViewData["RoomId"] = new SelectList(
                   await _context.Rooms
                       .Where(r => !bookedRoomIds.Contains(r.RoomId))
                       .ToListAsync(),
                   "RoomId",
                   "RoomInfo"
               );

               ViewBag.Today = DateTime.Today.ToString("yyyy-MM-dd");
               ViewBag.Tomorrow = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

               return View("Create");
          }

          // GET: Bookings/Edit/5
          public async Task<IActionResult> Edit(int? id)
          {
               if (id == null)
               {
                    return NotFound();
               }

               var booking = await _context.Bookings
                   .Include(b => b.Guest)
                   .Include(b => b.Room)
                   .FirstOrDefaultAsync(b => b.BookingId == id);

               if (booking == null)
               {
                    return NotFound();
               }

               ViewData["GuestId"] = new SelectList(_context.Guests, "GuestId", "FullName", booking.GuestId);
               ViewData["RoomId"] = new SelectList(_context.Rooms, "RoomId", "RoomInfo", booking.RoomId);

               return View(booking);
          }

          // POST: Bookings/Edit/5
          [HttpPost]
          [ValidateAntiForgeryToken]
          public async Task<IActionResult> Edit(int id, [Bind("BookingId,GuestId,RoomId,CheckInDate,CheckOutDate,TotalAmount,Status")] Booking booking)
          {
               if (id != booking.BookingId)
               {
                    return NotFound();
               }

               if (ModelState.IsValid)
               {
                    try
                    {
                         // Validate dates
                         if (booking.CheckInDate >= booking.CheckOutDate)
                         {
                              ModelState.AddModelError("CheckOutDate", "Check-out date must be after check-in date");

                              ViewData["GuestId"] = new SelectList(_context.Guests, "GuestId", "FullName", booking.GuestId);
                              ViewData["RoomId"] = new SelectList(_context.Rooms, "RoomId", "RoomInfo", booking.RoomId);

                              return View(booking);
                         }

                         // Recalculate total if room changed
                         var room = await _context.Rooms.FindAsync(booking.RoomId);
                         if (room != null)
                         {
                              int days = (booking.CheckOutDate - booking.CheckInDate).Days;
                              booking.TotalAmount = room.PricePerNight * days;
                         }

                         _context.Update(booking);
                         await _context.SaveChangesAsync();

                         TempData["SuccessMessage"] = "Booking updated successfully!";
                         return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                         if (!BookingExists(booking.BookingId))
                         {
                              return NotFound();
                         }
                         else
                         {
                              throw;
                         }
                    }
                    catch (Exception ex)
                    {
                         ModelState.AddModelError("", $"Error updating booking: {ex.Message}");

                         ViewData["GuestId"] = new SelectList(_context.Guests, "GuestId", "FullName", booking.GuestId);
                         ViewData["RoomId"] = new SelectList(_context.Rooms, "RoomId", "RoomInfo", booking.RoomId);

                         return View(booking);
                    }
               }

               ViewData["GuestId"] = new SelectList(_context.Guests, "GuestId", "FullName", booking.GuestId);
               ViewData["RoomId"] = new SelectList(_context.Rooms, "RoomId", "RoomInfo", booking.RoomId);

               return View(booking);
          }

          // GET: Bookings/Delete/5
          public async Task<IActionResult> Delete(int? id)
          {
               if (id == null)
               {
                    return NotFound();
               }

               var booking = await _context.Bookings
                   .Include(b => b.Guest)
                   .Include(b => b.Room)
                   .FirstOrDefaultAsync(m => m.BookingId == id);

               if (booking == null)
               {
                    return NotFound();
               }

               return View(booking);
          }

          // POST: Bookings/Delete/5
          [HttpPost, ActionName("Delete")]
          [ValidateAntiForgeryToken]
          public async Task<IActionResult> DeleteConfirmed(int id)
          {
               var booking = await _context.Bookings.FindAsync(id);
               if (booking != null)
               {
                    try
                    {
                         _context.Bookings.Remove(booking);
                         await _context.SaveChangesAsync();

                         TempData["SuccessMessage"] = "Booking deleted successfully!";
                    }
                    catch (Exception ex)
                    {
                         TempData["ErrorMessage"] = $"Error deleting booking: {ex.Message}";
                    }
               }

               return RedirectToAction(nameof(Index));
          }

          // GET: Bookings/Checkout/5
          public async Task<IActionResult> Checkout(int? id)
          {
               if (id == null)
               {
                    return NotFound();
               }

               var booking = await _context.Bookings
                   .Include(b => b.Guest)
                   .Include(b => b.Room)
                   .FirstOrDefaultAsync(m => m.BookingId == id);

               if (booking == null)
               {
                    return NotFound();
               }

               return View(booking);
          }

          // POST: Bookings/Checkout/5
          [HttpPost, ActionName("Checkout")]
          [ValidateAntiForgeryToken]
          public async Task<IActionResult> CheckoutConfirmed(int id)
          {
               var booking = await _context.Bookings.FindAsync(id);
               if (booking != null)
               {
                    try
                    {
                         // Update booking status
                         booking.Status = "Checked Out";

                         // Set actual checkout date to today if not already passed
                         if (booking.CheckOutDate > DateTime.Today)
                         {
                              booking.CheckOutDate = DateTime.Today;

                              // Recalculate total amount
                              var room = await _context.Rooms.FindAsync(booking.RoomId);
                              if (room != null)
                              {
                                   int days = (booking.CheckOutDate - booking.CheckInDate).Days;
                                   booking.TotalAmount = room.PricePerNight * days;
                              }
                         }

                         _context.Update(booking);
                         await _context.SaveChangesAsync();

                         TempData["SuccessMessage"] = "Guest checked out successfully!";
                    }
                    catch (Exception ex)
                    {
                         TempData["ErrorMessage"] = $"Error during checkout: {ex.Message}";
                    }
               }

               return RedirectToAction(nameof(Index));
          }

          private bool BookingExists(int id)
          {
               return _context.Bookings.Any(e => e.BookingId == id);
          }
     }
}