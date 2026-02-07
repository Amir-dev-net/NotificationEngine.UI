# NotifyHub.Web - Separate MVC Dashboard

A completely separate .NET Core 8 MVC web application that consumes Notification Engine API via HTTP.

## 🎯 Architecture

```
┌─────────────────────┐          HTTP/REST          ┌─────────────────────┐
│                     │  ◄─────────────────────────► │                     │
│  NotifyHub.Web      │      GET /Templates         │  NotificationEngine │
│  (MVC Frontend)     │      POST /Notifications    │  (API Backend)      │
│  Port: 5051         │      POST /Templates        │  Port: 7200         │
│                     │                              │                     │
└─────────────────────┘                              └─────────────────────┘
```

## 📁 Project Structure

```
NotifyHub.Web/
├── Controllers/
│   └── DashboardController.cs          # MVC controllers
├── Models/
│   └── DashboardViewModels.cs          # View models for Razor views
├── Services/
│   └── NotificationApiService.cs       # HTTP client service for API calls
├── Views/
│   ├── Shared/
│   │   └── _Layout.cshtml              # Main layout
│   ├── Dashboard/
│   │   ├── Index.cshtml                # Dashboard view
│   │   ├── Notifications.cshtml        # Notifications view
│   │   ├── Templates.cshtml            # Templates view
│   │   └── Analytics.cshtml            # Analytics view
│   ├── _ViewStart.cshtml
│   └── _ViewImports.cshtml
├── wwwroot/
│   ├── css/
│   │   └── site.css
│   └── js/
│       └── site.js
├── appsettings.json                    # Configuration (API URL)
├── appsettings.Development.json
├── Program.cs
└── NotificationEngine.UI.csproj
```

## 🚀 Quick Start

### Prerequisites

1. **.NET 8 SDK** installed
2. **Your Notification Engine API** running on `http://localhost:7200`

### Step 1: Create the Project

```bash
# Create new directory
mkdir NotificationEngine.UI.Web
cd NotificationEngine.UI.Web

# Copy all files from the provided structure
```

### Step 2: Configure API URL

Edit `appsettings.json`:

```json
{
  "NotificationApi": {
    "BaseUrl": "http://localhost:7200"
  }
}
```

Change to your API URL if different.

### Step 3: Run the Application

```bash
# Restore packages (if needed)
dotnet restore

# Run the application
dotnet run
```

The web app will start on:
- **HTTPS**: `https://localhost:7088`
- **HTTP**: `http://localhost:5051` (if not in use)

### Step 4: Access the Dashboard

Open browser to: `https://localhost:5051`

## 🔧 Configuration

### API Connection

The application uses `HttpClient` to communicate with your API. Configuration is in `appsettings.json`:

```json
{
  "NotificationApi": {
    "BaseUrl": "http://localhost:7200"  // Your API URL
  }
}
```

### Different Environments

**Development:**
```json
// appsettings.Development.json
{
  "NotificationApi": {
    "BaseUrl": "http://localhost:5000"
  }
}
```

**Production:**
```json
// appsettings.Production.json
{
  "NotificationApi": {
    "BaseUrl": "https://api.yourcompany.com"
  }
}
```

## 📡 API Communication

### Service Layer: `NotificationApiService`

This service handles all HTTP communication with your API:

```csharp
// Get templates
var templates = await _apiService.GetTemplatesAsync();

// Get notifications
var notifications = await _apiService.GetNotificationsAsync();

// Create notification
var success = await _apiService.CreateNotificationAsync(request);

// Create template
var success = await _apiService.CreateTemplateAsync(request);
```

### API Endpoints Used

| Method | Endpoint | Purpose |
|--------|----------|---------|
| GET | `/Templates` | Fetch all templates |
| GET | `/Notifications` | Fetch all notifications* |
| POST | `/Notifications` | Create new notification |
| POST | `/Templates` | Create new template |

**Note:** The `GET /Notifications` endpoint doesn't exist in your original API. The service includes fallback to mock data if this endpoint is unavailable.

## ✨ Features

### 1. **Dashboard (Home)**
- Real-time statistics
- Success rate visualization
- Recent activity feed
- Key performance metrics

### 2. **Notifications Management**
- Search by recipient
- Filter by channel (Email, SMS, Push)
- Create new notifications
- View status (Sent, Pending, Failed)

### 3. **Templates Library**
- Browse all templates
- View template content
- Create new templates
- Channel-specific templates

### 4. **Analytics**
- Channel distribution charts
- Status breakdown
- Performance metrics
- Visual data representation


### Enable CORS in API (Important!)

Add to your **NotificationEngine** `Program.cs`:

```csharp
// Before var app = builder.Build();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebApp",
        policy => policy
            .WithOrigins("https://localhost:5001", "http://localhost:5000")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// After var app = builder.Build();
app.UseCors("AllowWebApp");
```

## 🎨 Customization

### Change Branding

Edit `Views/Shared/_Layout.cshtml`:

```cshtml
<!-- Change app name -->
<h1 class="brand-title">YourBrand</h1>
<p class="brand-subtitle">YOUR TAGLINE</p>
```

### Change Colors

In `_Layout.cshtml`, find and modify:

```css
/* Primary gradient */
background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);

/* Background */
background: linear-gradient(135deg, #0a0e27 0%, #1a1f3a 50%, #0f1419 100%);
```

### Add Custom Styles

Add to `wwwroot/css/site.css`:

```css
/* Your custom styles */
.custom-class {
    /* Your styles */
}
```

## 🐛 Troubleshooting

### "Cannot connect to API"

**Check:**
1. Is your NotificationEngine API running?
2. Is it on the correct port (default: 5000)?
3. Check `appsettings.json` API URL
4. Check browser console for CORS errors

**Fix CORS:**
```csharp
// In NotificationEngine API Program.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});
app.UseCors("AllowAll");
```

### "Mock data showing"

This means the GET /Notifications endpoint isn't available.

**Solution:** Add the endpoint to your API (see above).

### Views not loading

**Check:**
1. Views folder is in project root
2. All .cshtml files are present
3. _ViewStart.cshtml exists
4. _ViewImports.cshtml exists

### Port conflict

Change port in `Properties/launchSettings.json`:

```json
{
  "profiles": {
    "https": {
      "commandName": "Project",
      "launchBrowser": true,
      "applicationUrl": "https://localhost:7001;http://localhost:5002",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

## 🚀 Deployment

### Deploy Both Projects

You need to deploy **both** projects:

1. **NotificationEngine API** → Backend server
2. **NotifyHub.Web** → Frontend web server

### Example: Deploy to Azure

**API (Backend):**
```bash
# Publish API
cd NotificationEngine
dotnet publish -c Release -o ./publish

# Deploy to Azure App Service
az webapp deploy --resource-group myRG --name myapi --src-path ./publish.zip
```

**Web (Frontend):**
```bash
# Publish Web
cd NotifyHub.Web
dotnet publish -c Release -o ./publish

# Update appsettings.Production.json with production API URL
# Deploy to Azure App Service
az webapp deploy --resource-group myRG --name myweb --src-path ./publish.zip
```

### Docker Deployment

**API Dockerfile:**
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY ./NotificationEngine/publish .
EXPOSE 80
ENTRYPOINT ["dotnet", "NotificationEngine.dll"]
```

**Web Dockerfile:**
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY ./NotifyHub.Web/publish .
EXPOSE 80
ENTRYPOINT ["dotnet", "NotifyHub.Web.dll"]
```

**docker-compose.yml:**
```yaml
version: '3.8'
services:
  api:
    build:
      context: .
      dockerfile: Dockerfile.api
    ports:
      - "5000:80"
    environment:
      - ConnectionStrings__PostgresDb=Host=db;Database=notificationdb;Username=postgres;Password=yourpass
    depends_on:
      - db
  
  web:
    build:
      context: .
      dockerfile: Dockerfile.web
    ports:
      - "5001:80"
    environment:
      - NotificationApi__BaseUrl=http://api
    depends_on:
      - api
  
  db:
    image: postgres:15
    environment:
      - POSTGRES_PASSWORD=yourpass
      - POSTGRES_DB=notificationdb
    volumes:
      - pgdata:/var/lib/postgresql/data

volumes:
  pgdata:
```

## 📊 Data Flow

```
User Action
    ↓
Dashboard Controller
    ↓
NotificationApiService
    ↓
HttpClient → POST/GET
    ↓
NotificationEngine API
    ↓
Database (PostgreSQL)
    ↓
Response ← NotificationEngine API
    ↓
NotificationApiService
    ↓
Dashboard Controller
    ↓
View (Razor)
    ↓
User sees result
```

## 🔐 Security Best Practices

### For Production:

1. **Add Authentication:**
```csharp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie();

[Authorize]
public class DashboardController : Controller { }
```

2. **Secure API Communication:**
```csharp
// Use HTTPS
client.BaseAddress = new Uri("https://api.yourcompany.com");

// Add API key authentication
client.DefaultRequestHeaders.Add("X-API-Key", "your-secret-key");
```

3. **Enable HTTPS Only:**
```csharp
app.UseHttpsRedirection();
app.UseHsts();
```

4. **Input Validation:**
Already implemented with `[Required]` attributes and ModelState validation.

## 📈 Performance

### Caching

Add response caching:

```csharp
builder.Services.AddResponseCaching();
app.UseResponseCaching();
```

### Resilience

Add retry policies with Polly:

```bash
dotnet add package Microsoft.Extensions.Http.Polly
```

```csharp
builder.Services.AddHttpClient<NotificationApiService>()
    .AddTransientHttpErrorPolicy(policy => 
        policy.WaitAndRetryAsync(3, _ => TimeSpan.FromSeconds(2)));
```

## 🎯 Benefits of Separation

✅ **Independent deployment** - Deploy frontend without touching backend  
✅ **Technology flexibility** - Could swap frontend to React/Angular later  
✅ **Scalability** - Scale frontend and backend separately  
✅ **Team organization** - Frontend and backend teams work independently  
✅ **Security** - API can be internal, web app public-facing  
✅ **Cleaner architecture** - Clear separation of concerns  

## 📝 License

This separate web application is provided as-is for your notification engine project.

---

**Built with .NET Core 8 MVC** - Separate frontend consuming REST API 🚀
