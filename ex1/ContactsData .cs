namespace ex1
{
    public static class ContactsData
    {
        public static List<Contact> Contacts { get; set; } = new List<Contact>
        {
            new Contact
            {
                Id = "1",
                FirstName = "דנה",
                LastName = "כהן",
                Email = "dana@example.com",
                Phone = "050-1111111",
                Status = ContactStatus.Active
            },

            new Contact
            {
                Id = "2",
                FirstName = "יוסי",
                LastName = "לוי",
                Email = "yossi@example.com",
                Phone = "050-2222222",
                Status = ContactStatus.Active
            },

            new Contact
            {
                Id = "3",
                FirstName = "רחל",
                LastName = "ישראלי",
                Email = "rachel@example.com",
                Phone = "050-3333333",
                Status = ContactStatus.Removed
            },

            new Contact
            {
                Id = "4",
                FirstName = "משה",
                LastName = "אברהם",
                Email = "moshe@example.com",
                Phone = "050-4444444",
                Status = ContactStatus.Active
            }
        };
    }
}