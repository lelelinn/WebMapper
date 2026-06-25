# WebMapper

Lightweight AutoMapper alternative for Blazor and ASP.NET Core.
Zero external dependencies. Pure C# with compiled Expression trees.

## Install

```bash
dotnet add package WebMapper
```

---

## Quick Start

### 1. Define your Profile

```csharp
using WebMapper;

public class ReportMapper : MapperProfile
{
    public ReportMapper()
    {
        // Child maps FIRST
        CreateMap<ApproverModel, ApproverTranModel>()
            .AutoMapProperties();

        // Root map — auto match + custom ForMember
        CreateMap<ReportModel, ReportTranModel>()
            .AutoMapProperties()
            .ForMember(dest => dest.Authors)
            .MapFrom(src => src.Authors?.Select(x => x.Key).ToList()
                            ?? new List<Guid>())
            .ForMember(dest => dest.Approver)
            .MapFrom(src =>
                GetMapper<ApproverModel, ApproverTranModel>()
                    .Map(src.Approver));
    }
}
```

### 2. Register in Program.cs

```csharp
using WebMapper.Extensions;

builder.Services.AddWebMapper(cfg => cfg
    .AddProfile<ReportMapper>()
    .AddProfile<AnotherMapper>());
```

### 3. Inject IMapper

```csharp
// Blazor page
public partial class ReportPage : ComponentBase
{
    [Inject] private IMapper Mapper { get; set; }

    protected override async Task OnInitializedAsync()
    {
        _tranModel = Mapper.Map<ReportModel, ReportTranModel>(source);
        _tranList  = Mapper.MapList<ReportModel, ReportTranModel>(sources);
    }
}

// Service constructor
public class ReportService
{
    private readonly IMapper _mapper;
    public ReportService(IMapper mapper) => _mapper = mapper;

    public ReportTranModel Convert(ReportModel m)
        => _mapper.Map<ReportModel, ReportTranModel>(m);
}
```

---

## Profile Rules

| Rule | Reason |
|------|--------|
| `CreateMap()` inside constructor | `GetMaps()` called right after `new Profile()` |
| Child maps before parent | Parent's `GetMapper<>()` needs child registered first |
| `AutoMapProperties()` before `ForMember()` | Custom mappings override auto ones |
| `AddProfile()` before `CreateMapper()` | Configuration reads maps at build time |

---

## API Reference

### MapperProfile
| Method | Description |
|--------|-------------|
| `CreateMap<TSource, TDest>()` | Register a map, returns `Mapper<>` for chaining |
| `GetMapper<TSource, TDest>()` | Get registered child mapper for delegation |

### Mapper\<TSource, TDest\>
| Method | Description |
|--------|-------------|
| `.AutoMapProperties()` | Auto-match by name + type, compiled once |
| `.ForMember(dest => dest.Prop)` | Begin fluent member override |
| `.Map(source)` | Map single object |
| `.MapList(sources)` | Map list |

### IMapper
| Method | Description |
|--------|-------------|
| `.Map<TSource, TDest>(source)` | Map single object |
| `.MapList<TSource, TDest>(sources)` | Map list |

### MapperConfiguration
| Method | Description |
|--------|-------------|
| `.AddProfile<TProfile>()` | Register profile by type |
| `.AddProfile(instance)` | Register profile by instance |
| `.CreateMapper()` | Build IMapper — call last |
| `MapperConfiguration.Build(cfg => ...)` | Static shorthand |
