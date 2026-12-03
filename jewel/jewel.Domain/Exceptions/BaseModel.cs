namespace jewel.Domain.Exceptions;

public abstract class BaseModel
{
    public int Id { get; protected set; }
    
    /*public void AssignId(int id) // Facilita o auto incremento do ID
    {
        if (Id != 0) throw new DomainExceptions("O Identificador ja foi atribuído.");
        if (id <= 0) throw new DomainExceptions("O identificador deve ser maior que zero");

        Id = id;
    }*/
}