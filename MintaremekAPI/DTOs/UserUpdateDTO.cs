namespace MintaremekAPI.DTOs
{
    public class UserUpdateDTO
    {
        public string Name { get; set; }

        public string LoginName { get; set; }

        public string Status { get; set; } 

        public bool Active { get; set; }

        public string Address { get; set; } 

        public string Email { get; set; } 

        public string? Phone { get; set; }

        public string Image { get; set; }

        public int Permission { get; set; }
    }
}
