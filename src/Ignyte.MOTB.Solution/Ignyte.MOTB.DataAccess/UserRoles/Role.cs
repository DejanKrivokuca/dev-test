namespace Ignyte.MOTB.DataAccess.UserRoles;

public class Role
{
    public string Name { get; private set; }
    public Guid Id { get; private set; }

    public Role(string name, Guid id)
    {
        Name = name;
        Id = id;
    }
}