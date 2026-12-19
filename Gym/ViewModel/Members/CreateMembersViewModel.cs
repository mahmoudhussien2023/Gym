using Gym.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModel.Members
{
    public class CreateMembersViewModel
    {
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and50 characters")]
        [RegularExpression(@"^[a-zA-z\s]+$", ErrorMessage = "Name can only contain letters and spaces ")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Email can't be longer than 100 characters")]
        [EmailAddress(ErrorMessage ="Invalid email format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required(ErrorMessage = "phone is Required")]
        [RegularExpression (@"^(011|010|012|015)\d{8}$",ErrorMessage = "Phone Number must be avalid ")]
        [DataType (DataType.PhoneNumber)]
        public string Phone {  get; set; }


        [Required(ErrorMessage = "Data Of Birth is Required")]
        [Display(Name= "Date Of Birth ")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }


        [Required(ErrorMessage = "Gender is Required")]
        [EnumDataType(typeof(Gender), ErrorMessage ="Gender is Required")]
        public Gender Gender { get; set; }


        [Required(ErrorMessage = "Building Number is Required")]
        [Range(1,9000, ErrorMessage ="Building Number must be Between 1 and 9000")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Building Number is Required")]
        [Range(1, 9000, ErrorMessage = "Building Number must be Between 1 and 9000")]
        public string Street { get; set; }

        [Required(ErrorMessage = "city is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "city must be between 2 and50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "city can only contain letters and spaces")]
        public string City { get; set; }
    }
}
