# The application runs on .NET 11, a standard-term support release

The application and its tests target `net11.0`, with Entity Framework Core and `Microsoft.AspNetCore.Mvc.Testing` on 11.0 (issue #17). We leave .NET 10, which is a long-term support (LTS) release, for .NET 11, which is a standard-term support (STS) release: Microsoft supports an STS release for two years and an LTS release for three.

## Consequences

- Moving from LTS to STS does not buy a longer support period. Plan the move to .NET 12, the next LTS release, before support for .NET 11 ends.
- Building and running the application needs the .NET 11 SDK.
- The database needs no change: one created by the .NET 10 version opens as it is.
- The test tools keep their versions, which run on .NET 11.
