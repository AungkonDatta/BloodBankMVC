using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BloodBankMVC.EF.Tables;

public partial class Donor
{
    public int DonorId { get; set; }

    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, ErrorMessage = "Name can't exceed 100 characters")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Blood group is required")]
    public string BloodGroup { get; set; }

    [Required(ErrorMessage = "Contact number is required")]
    [StringLength(20, MinimumLength = 6, ErrorMessage = "Enter a valid contact number")]
    public string ContactNo { get; set; }

    [Required(ErrorMessage = "City is required")]
    public string City { get; set; }

    public DateTime? LastDonationDate { get; set; }

    public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
