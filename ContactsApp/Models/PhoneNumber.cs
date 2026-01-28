using System.ComponentModel.DataAnnotations;

namespace ContactsApp.Models
{
    public class PhoneNumber
    {
        public int PhoneNumberID { get; set; }

        [Required(ErrorMessage = "Please enter the contacts name.")]
        public string ContactName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a phone number.")]
        public string ContactPhoneNumber { get; set; } = string.Empty;

        public string? StreetAddress { get; set; }

        public string? PersonalNote { get; set; }

        public string Slug =>
            ContactName?.Replace(' ', '-').ToLower() + '-';

    }
}
