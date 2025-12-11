namespace HotelManagementSystem.Models
{
     public class Guest
     {
          public int GuestId { get; set; }
          public string FirstName { get; set; }
          public string LastName { get; set; }
          public string Email { get; set; }
          public string? Phone { get; set; }
          public string? Address { get; set; }
          public DateTime? DateOfBirth { get; set; }
          public DateTime CreatedAt { get; set; } = DateTime.Now;
     }
}