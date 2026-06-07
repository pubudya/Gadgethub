# GadgethubClient - ASP.NET Web Forms Application

This is the client application for "The Gadget Hub" system, built using ASP.NET Web Forms (.NET Framework 4.8).

## Project Structure

```
GadgethubClient/
├── App_Code/
│   └── ApiHelper.cs              # API communication utility
├── CustomerDashboard/
│   ├── Default.aspx              # Customer main dashboard
│   ├── Default.aspx.cs           # Dashboard code-behind
│   ├── Default.aspx.designer.cs  # Designer file
│   ├── Products.aspx             # Products browsing page
│   ├── Products.aspx.cs          # Products code-behind
│   └── Products.aspx.designer.cs # Designer file
├── DistributorDashboard/
│   ├── Default.aspx              # Distributor main dashboard
│   ├── Default.aspx.cs           # Dashboard code-behind
│   └── Default.aspx.designer.cs  # Designer file
├── Login/
│   ├── Default.aspx              # Unified login page
│   ├── Default.aspx.cs           # Login code-behind
│   └── Default.aspx.designer.cs  # Designer file
├── Properties/
│   └── AssemblyInfo.cs           # Assembly information
├── Global.asax                   # Application-level events
├── Global.asax.cs                # Global.asax code-behind
├── web.config                    # Application configuration
├── packages.config               # NuGet package references
├── GadgethubClient.csproj        # Project file
├── GadgethubClient.sln           # Solution file
└── README.md                     # This file
```

## Prerequisites

- Visual Studio 2019 or later
- .NET Framework 4.8
- IIS Express (included with Visual Studio)
- The GadgetHubAPI must be running (see main README.md)

## Setup Instructions

1. **Open the Solution**
   - Open `GadgethubClient.sln` in Visual Studio
   - Restore NuGet packages if prompted

2. **Configure API Endpoint**
   - Open `web.config`
   - Update the `ApiBaseUrl` in the `appSettings` section:
   ```xml
   <add key="ApiBaseUrl" value="https://localhost:7001/api" />
   ```
   - Make sure this matches your API's URL and port

3. **Build the Project**
   - Build the solution (Ctrl+Shift+B)
   - Ensure there are no compilation errors

4. **Run the Application**
   - Press F5 or click "Start Debugging"
   - The application will open in your default browser
   - Default URL: `http://localhost:port/Login/Default.aspx`

## Features

### Customer Features
- **Login/Registration**: Customer authentication
- **Dashboard**: Overview with stats and recent activity
- **Products**: Browse and search products
- **Cart**: Add/remove items, manage quantities
- **Orders**: View order history and status
- **Notifications**: View system notifications

### Distributor Features
- **Login**: Distributor authentication
- **Dashboard**: Overview with pending quotations and orders
- **Quotations**: View and respond to quotation requests
- **Orders**: Manage and confirm orders
- **Notifications**: View system notifications

## API Integration

The client application communicates with the backend API through the `ApiHelper` class in `App_Code/ApiHelper.cs`. This utility class provides:

- HTTP GET, POST, PUT, DELETE operations
- JSON serialization/deserialization
- Error handling and timeout management
- Request/response models for API communication

## Authentication

The application uses session-based authentication:
- Customer sessions store: `CustomerID`, `CustomerName`, `UserType`
- Distributor sessions store: `DistributorID`, `DistributorName`, `UserType`
- Sessions are cleared on logout or timeout

## Configuration

### web.config Settings
- **ApiBaseUrl**: Backend API endpoint
- **ApiTimeout**: Request timeout in seconds
- **Session timeout**: 20 minutes
- **Authentication**: Forms authentication with login redirect

### NuGet Packages
- **Newtonsoft.Json**: JSON handling
- **Microsoft.AspNet.WebApi.Client**: HTTP client functionality
- **Microsoft.AspNet.Web.Optimization**: Web optimization

## Development Notes

### Code-Behind Files
Each ASPX page has corresponding `.cs` and `.designer.cs` files:
- `.cs`: Business logic and event handlers
- `.designer.cs`: Control declarations (auto-generated)

### Error Handling
- API errors are caught and displayed to users
- Session validation on each page load
- Graceful fallbacks for failed API calls

### Session Management
- Automatic redirect to login for unauthenticated users
- Session cleanup on logout
- User type validation for page access

## Troubleshooting

### Common Issues

1. **API Connection Failed**
   - Verify the API is running
   - Check `ApiBaseUrl` in web.config
   - Ensure CORS is configured on the API

2. **Build Errors**
   - Restore NuGet packages
   - Check .NET Framework version
   - Verify all required assemblies are referenced

3. **Runtime Errors**
   - Check browser console for JavaScript errors
   - Verify session state is working
   - Check API response format

### Debug Mode
- Set `debug="true"` in web.config for detailed error messages
- Use browser developer tools for client-side debugging
- Check Visual Studio Output window for server-side errors

## Deployment

### IIS Deployment
1. Build the project in Release mode
2. Copy the output to IIS web directory
3. Configure IIS application pool for .NET Framework 4.8
4. Update web.config for production settings

### Azure Deployment
1. Create Azure Web App
2. Configure for .NET Framework 4.8
3. Deploy using Visual Studio or Azure DevOps
4. Update configuration settings in Azure

## Security Considerations

- Passwords are transmitted in plain text (as per requirements)
- Session timeout prevents unauthorized access
- Input validation on all forms
- SQL injection prevention through parameterized queries (API side)

## Future Enhancements

- Customer registration page
- Cart management page
- Order details page
- Quotation response page for distributors
- Enhanced error handling and user feedback
- Responsive design improvements
- Real-time notifications using SignalR 