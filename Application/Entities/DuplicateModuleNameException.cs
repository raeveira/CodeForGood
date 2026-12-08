namespace Application.Modules;

public sealed class DuplicateModuleNameException : Exception
{
    public DuplicateModuleNameException() : base("A module with this name already exists.")
    {
    }
}
