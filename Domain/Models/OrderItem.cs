using System.Diagnostics.Contracts;

namespace Domain;
public class OrderItem : BaseEntity
{
    public int Order_id{get;set;}
    public int Product_id{get;set;}
    public int Amount{get;set;}
}