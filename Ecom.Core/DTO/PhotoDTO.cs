using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Core.DTO
{
    public record PhotoDTO
    {
        public string ImageName { get; set; } = null!;
        public int ProductId { get; set; }
    }
}
