namespace CrmApp;

public interface ICustomerService
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer c);
    void Update(Customer c);
    void Delete(int id);
    void Archive(int id);
    List<Customer> Search(string q);
    double GetTotalValue();
}

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customers;

    public CustomerService(ICustomerRepository customers)
    {
        _customers = customers;
    }

    public List<Customer> GetAll() => _customers.GetAll();

    public Customer? GetById(int id) => _customers.GetById(id);

    public void Add(Customer c)
    {
        if (_customers.GetAll().Any(x => x.Email == c.Email))
            throw new InvalidOperationException("E-post finns redan");
        _customers.Add(c);
    }

    public void Update(Customer c)
    {
        var old = GetById(c.Id);
        if (old == null) return;
        if (c.Email.Contains("@") == false)
            throw new InvalidOperationException("Ogiltig e-post");
        if (c.Name == "")
            throw new InvalidOperationException("Namn saknas");
        old.Name = c.Name;
        old.Email = c.Email;
        old.Company = c.Company;
        old.DealValue = c.DealValue;
    }

    public void Delete(int id)
    {
        _customers.Delete(id);
    }

    public void Archive(int id)
    {
        GetById(id)?.Archive();
    }

    public List<Customer> Search(string q)
    {
        return _customers.GetAll()
             .Where(c => c.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                 || c.Company.Contains(q, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public double GetTotalValue() => _customers.GetAll().Sum(c => c.DealValue);
}
