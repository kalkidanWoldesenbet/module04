using Microsoft.AspNetCore.Authorization.Infrastructure;

public static class OrderOperations
{
    public static readonly OperationAuthorizationRequirement Read =
        new()
        {
            Name = nameof(Read)
        };

    public static readonly OperationAuthorizationRequirement Write =
        new()
        {
            Name = nameof(Write)
        };

    public static readonly OperationAuthorizationRequirement Delete=
        new ()
        {
            Name = nameof(Delete)
        };
}