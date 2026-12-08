using System.Text.Json.Serialization;
using GameOver.Common.Interfaces;

namespace GameOver.Common.Models;

public abstract class Person : IEntity
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }

    [JsonIgnore]
    public string FullName => $"{FirstName} {LastName}";

    protected Person()
    {
        Id = Guid.NewGuid();
        RegisteredAt = DateTime.Now;
    }

    protected Person(string firstName, string lastName, string email) : this()
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
    }

    public abstract string GetRole();

    public virtual string GetInfo() => $"{FullName} <{Email}>, роль: {GetRole()}";

    public override string ToString() => GetInfo();
}
