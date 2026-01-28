using Microsoft.EntityFrameworkCore;
    
namespace ContactsApp.Models
{
    public class ContactContext : DbContext
    {
        public ContactContext(DbContextOptions<ContactContext> options) : base(options) { }

        public DbSet<Name> Names { get; set; }
        public DbSet<PhoneNumber> PhoneNumbers { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Note> Notes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PhoneNumber>().HasData(
                new PhoneNumber
                {
                    PhoneNumberID = 1,
                    ContactName = "Jackson Smith",
                    ContactPhoneNumber = "515-872-8808",
                    StreetAddress = "1258 Country Road Polk City",
                    PersonalNote = "From work at Laundromat"
                },
                new PhoneNumber
                {
                    PhoneNumberID = 2,
                    ContactName = "Inara",
                    ContactPhoneNumber = "898-785-4052",
                    StreetAddress = null,
                    PersonalNote = "From FF"
                },
                new PhoneNumber
                {
                    PhoneNumberID = 3,
                    ContactName = "Vet",
                    ContactPhoneNumber = "515-987-6543",
                    StreetAddress = "1235 Hickman Road Waukee, IA 50266",
                    PersonalNote = null
                }


            );
        }
    }
}
