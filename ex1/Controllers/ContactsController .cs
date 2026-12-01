using Microsoft.AspNetCore.Mvc;

namespace ex1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<Contact>> Get()
        {
            return Ok(ContactsData.Contacts);
        }


        [HttpGet("{id}")]
        public ActionResult<Contact> GetById(string id)
        {
            Contact? contact = ContactsData.Contacts
                .FirstOrDefault(c => c.Id == id);

            if (contact == null)
            {
                return NotFound();
            }

            return Ok(contact);
        }

        [HttpPost]
        public ActionResult<Contact> Add(Contact contact)
        {
            if (string.IsNullOrWhiteSpace(contact.FirstName) ||
                string.IsNullOrWhiteSpace(contact.Email))
            {
                return BadRequest("FirstName and Email are required.");
            }

            contact.Id = Guid.NewGuid().ToString();

            ContactsData.Contacts.Add(contact);

            return CreatedAtAction(
                nameof(GetById),
                new { id = contact.Id },
                contact);
        }
        [HttpPut("{id}")]
        public ActionResult<Contact> Update(string id, Contact updatedContact)
        {
            Contact? contact = ContactsData.Contacts
                .FirstOrDefault(c => c.Id == id);

            if (contact == null)
            {
                return NotFound();
            }

            contact.FirstName = updatedContact.FirstName;
            contact.LastName = updatedContact.LastName;
            contact.Email = updatedContact.Email;
            contact.Phone = updatedContact.Phone;
            contact.Status = updatedContact.Status;

            return Ok(contact);
        }
        [HttpDelete("{id}")]
        public ActionResult Delete(string id)
        {
            Contact? contact = ContactsData.Contacts
                .FirstOrDefault(c => c.Id == id);

            if (contact == null)
            {
                return NotFound();
            }

            ContactsData.Contacts.Remove(contact);

            return NoContent();
        }
    }
}