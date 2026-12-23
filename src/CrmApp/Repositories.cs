namespace CrmApp;


public interface ICustomerRepository
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer customer);
    void Delete(int id);
}

public interface INoteRepository
{
    List<Note> GetAll();
    void Add(Note note);
    void Delete(int id);
}

public class InMemoryCustomerRepository : ICustomerRepository
{
    public List<Customer> GetAll() => Store.Customers;

    public Customer? GetById(int id) => Store.Customers.FirstOrDefault(c => c.Id == id);

    public void Add(Customer customer)
    {
        customer.Id = Store.Customers.Count == 0 ? 1 : Store.Customers.Max(c => c.Id) + 1;
        Store.Customers.Add(customer);
    }

    public void Delete(int id) => Store.Customers.RemoveAll(c => c.Id == id);
}

public class InMemoryNoteRepository : INoteRepository
{
    public List<Note> GetAll() => Store.Notes;

    public void Add(Note note)
    {
        note.Id = Store.Notes.Count == 0 ? 1 : Store.Notes.Max(n => n.Id) + 1;
        Store.Notes.Add(note);
    }

    public void Delete(int id) => Store.Notes.RemoveAll(n => n.Id == id);
}
