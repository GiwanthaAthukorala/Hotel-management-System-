namespace HotelManagementSystem.Models
{
     public class Room
     {
          public int RoomId { get; set; }
          public string RoomNumber { get; set; }
          public string RoomType { get; set; }
          public decimal PricePerNight { get; set; }
          public bool IsAvailable { get; set; } = true;
          public string? Description { get; set; }
          public DateTime CreatedAt { get; set; } = DateTime.Now;
     }
}