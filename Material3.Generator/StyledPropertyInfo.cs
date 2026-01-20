namespace Material3.Generator;

public interface IPropertyInfo { }

public record StyledPropertyInfo(string Name, string Type, string DefaultValue) : IPropertyInfo;

public record AttachedPropertyInfo(string Name, string Type, string OwnerType, string DefaultValue)
    : IPropertyInfo;
