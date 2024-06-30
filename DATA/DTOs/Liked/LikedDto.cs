using Deli.DATA.DTOs.Item;

namespace Deli.DATA.DTOs
{

    public class LikedDto
    {
        public ICollection<ItemDto> items { get; set; }
        public ICollection<PackageDto> packages { get; set; }
        public int Count { get; set; }
    }
}
