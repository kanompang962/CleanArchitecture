dotnet ef migrations add AddRefreshToken \
  --project CleanArchitecture.Infrastructure \
  --startup-project CleanArchitecture.Api

dotnet ef database update \
  --project CleanArchitecture.Infrastructure \
  --startup-project CleanArchitecture.Api
