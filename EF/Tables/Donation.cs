using System;
using System.Collections.Generic;

namespace LabTask02.EF.Tables;

public partial class Donation
{
    public int DonationId { get; set; }

    public int DonorId { get; set; }

    public DateOnly DonationDate { get; set; }

    public int VolumeM1 { get; set; }

    public string CampName { get; set; } = null!;

    public virtual Donor Donor { get; set; } = null!;
}
