namespace GraphQLSample.Actions
{
    public class ContactQuery
    {
        [UseFiltering]
        [UseSorting]
        public IQueryable<Models.Contact> GetContacts([Service] Data.AppDbContext dbContext)
        {
            return dbContext.Contacts.Where(c => c.IsActive);
        }
    }
}
