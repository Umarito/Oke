namespace Domain;
public class BaseEntity
{
    public int Id {get;set;}
    public DateTime Created_at{get;set;}=DateTime.Now;
}