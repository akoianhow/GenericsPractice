// See https://aka.ms/new-console-template for more information
using System.Security.AccessControl;

Console.WriteLine("Hello, World!");

var xx = new Repository<BasketballPlayer>();
xx.Update(new BasketballPlayer());
xx.Update(new VolleyBallPlayer());


public interface IRepository<T> where T : IPerson
{
    IPerson GetById(int id);
    IEnumerable<IPerson> GetAll();
    void Add(IPerson entity);
    void Update(IPerson entity);

    void Delete(IPerson entity);
}
public class Repository<T> : IRepository<T> where T : IPerson
{
    private readonly List<string> _data = new List<string>();

    public void Add(IPerson entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(IPerson entity)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<IPerson> GetAll()
    {
        throw new NotImplementedException();
    }

    public IPerson GetById(int id)
    {
        throw new NotImplementedException();
    }

    public void Update(IPerson entity)
    {
        entity.Talk(entity.Name);
    }


}

public interface IPerson
{
    public string Name { get; set; }
    public string Nick { get; set; }
    public void Talk(string msg);
}

public class BasketballPlayer : IPerson
{
    public string Name { get; set; } = "";
    public string Nick { get; set; } = "";
    public void Talk(string msg)
    {
        Console.WriteLine($"Basket {msg}");
    }
}
public class VolleyBallPlayer : IPerson
{
    public string Name { get; set; } = "";
    public string Nick { get; set; } = "";
    public void Talk(string msg)
    {
        Console.WriteLine($"Volley {msg}");
    }
}
