using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class UserCoupon
{
    public long UserCouponId { get; set; }

    public long UserId { get; set; }

    public int CouponId { get; set; }

    public DateTime? UsedAt { get; set; }

    public virtual Coupon Coupon { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
