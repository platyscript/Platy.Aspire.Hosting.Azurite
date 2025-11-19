[![Build Project](https://github.com/tremorscript/Platy.Aspire.Hosting.Azurite/actions/workflows/ci.yml/badge.svg)](https://github.com/tremorscript/Platy.Aspire.Hosting.Azurite/actions/workflows/ci.yml)

[![NuGet Version](https://img.shields.io/nuget/v/Platy.Aspire.Hosting.Azurite?label=Platy.Aspire.Hosting.Azurite)](https://www.nuget.org/packages/Platy.Aspire.Hosting.Azurite/)

# Overview

Azurite support for Aspire.

# Usage

Add an Azurite instance with default ports:-
```c#
builder.AddAzuriteInstance();
```

Add an Azurite instance with container name:-
```c#
builder.AddAzuriteInstance(containerName: "test-azurite");
```

Adds an Azurite instance with ports:-
```c#
builder.AddAzurite("test-container-azurite", 5555, 5556, 55557);
```

Adds an Azurite instance with persistent lifetime:-
```c#
builder.AddAzuriteInstance(containerName: "test-azurite")
.WithLifetime(ContainerLifetime.Persistent);
```

