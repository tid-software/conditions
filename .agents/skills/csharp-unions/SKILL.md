---
name: csharp-unions
description: Use when modeling alternative outcomes in TIDS.Conditions .NET contracts or migrating Result and OneOf callers to native C# union declarations.
---

# Model alternative outcomes

Target net11.0 with SDK 11.0.100 or later. The target framework selects C# 15 by default. Check the SDK selected inside the checkout when the compiler rejects a declaration. [C# 15 release notes](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15)

Declare a named union at the boundary that owns the alternatives. Give cases with different meanings distinct types, even when both carry a string. Put metadata such as replay status on the successful case when only success can be replayed.

```csharp
internal sealed record Delivered(string Receipt, bool Replayed);
internal sealed record Rejected(string Reason);
internal union Delivery(Delivered, Rejected);

internal static class ReceiptText
{
    internal static string Describe(Delivery delivery) => delivery switch
    {
        Delivered receipt => receipt.Receipt,
        Rejected failure => failure.Reason
    };
}
```

Return case values directly from producers. Match the union in consumers so that adding a case exposes incomplete switches at build time. Avoid catch-all arms when all declared cases can be named. A default-initialized union can hold null. Check default values at boundaries where arrays, deserializers or generic code can supply them. [Union type reference](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union)

Trace callers before changing a public return type. Preserve status codes, error bodies, retry decisions and cancellation in the adapter that owns them. A serialized union writes its active case. Verify the old JSON shape and how the reader distinguishes alternatives before adopting a union in a transport contract. [System.Text.Json union support](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/union-types)
