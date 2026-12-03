namespace ECommerce.Identity;

public class Account
{
    public int Id {get; set;}
    public string Email {get; set;}
    public string MotDePasse {get; set;}
    public DateTimeOffset DateDeCreation {get; set;}
    public string Societe { get; set;}
}
