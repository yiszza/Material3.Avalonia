using System.Collections.Generic;

namespace Material3.Generator;

public sealed record ClassModel(string Namespace, string ClassName, List<IPropertyInfo> Properties);
