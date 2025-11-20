using GraphQLSample.Models;

namespace GraphQLSample.Actions
{
    public class ContactMutation
    {

        public Contact AddContact(Models.Contact contact, [Service] Data.AppDbContext dbContext)
        {
            dbContext.Contacts.Add(contact);
            dbContext.SaveChanges();
            return contact;
        }

        public Contact DeactivateContact(int contactId, [Service] Data.AppDbContext dbContext)
        {
            var contact = dbContext.Contacts.Find(contactId);
            if (contact != null)
            {
                contact.IsActive = false;
                dbContext.SaveChanges();
            }
            return contact;
        }

        public bool DeleteContact(int contactId, [Service] Data.AppDbContext dbContext)
        {
            var contact = dbContext.Contacts.Find(contactId);
            if (contact != null)
            {
                dbContext.Contacts.Remove(contact);
                dbContext.SaveChanges();
            }
            return true;
        }
    }
}
