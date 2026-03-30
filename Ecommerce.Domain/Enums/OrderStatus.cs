using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Enums
{
    public enum OrderStatus
    {
        pending = 0,
        Confirmed = 1,
        Processing = 2,
        shipped = 3,
        Delivered = 4,
        Cancelled = 5,
        Refunded = 6,
    }
}
