# The Gadget Hub - Project Structure

## Overview
This document outlines the complete project structure for The Gadget Hub quotation comparison system, organized as a Service-Oriented Architecture (SOA) solution.

## Root Directory Structure
```
Gadgethub/
├── Database/
│   └── GadgetHub_Database.sql
├── GadgetHubAPI/
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   ├── Services/
│   ├── appsettings.json
│   ├── GadgetHubAPI.csproj
│   └── Program.cs
├── CustomerDashboard/
│   ├── Default.aspx
│   ├── Products.aspx
│   ├── Cart.aspx
│   ├── MyOrders.aspx
│   └── Notifications.aspx
├── DistributorDashboard/
│   ├── Default.aspx
│   ├── Quotations.aspx
│   ├── Orders.aspx
│   └── Notifications.aspx
├── Login/
│   └── Default.aspx
├── README.md
└── PROJECT_STRUCTURE.md
```

## Detailed Structure

### 1. Database Layer
```
Database/
└── GadgetHub_Database.sql
    ├── Database Creation
    ├── Table Definitions
    ├── Sample Data
    ├── Stored Procedures
    └── Indexes
```

**Key Tables:**
- `Customers` - Customer information and authentication
- `Distributors` - Distributor information and authentication
- `Products` - Product catalog
- `Cart` - Shopping cart functionality
- `Quotations` - Customer quotation requests
- `QuotationItems` - Individual items in quotations
- `DistributorQuotations` - Distributor responses
- `Orders` - Final orders
- `OrderItems` - Order line items
- `Notifications` - System notifications

### 2. API Layer (.NET 8.0 Web API)
```
GadgetHubAPI/
├── Controllers/
│   ├── AuthController.cs          # Authentication endpoints
│   ├── QuotationController.cs     # Quotation management
│   ├── CartController.cs          # Cart operations
│   ├── OrderController.cs         # Order management
│   ├── ProductController.cs       # Product catalog
│   └── NotificationController.cs  # Notification system
├── Data/
│   └── DatabaseService.cs         # Database access layer
├── Models/
│   ├── Customer.cs               # Customer data models
│   ├── Distributor.cs            # Distributor data models
│   ├── Product.cs                # Product data models
│   ├── Quotation.cs              # Quotation data models
│   ├── Cart.cs                   # Cart data models
│   ├── Order.cs                  # Order data models
│   └── Notification.cs           # Notification data models
├── Services/
│   ├── CustomerService.cs        # Customer business logic
│   ├── DistributorService.cs     # Distributor business logic
│   ├── QuotationService.cs       # Quotation comparison logic
│   ├── OrderService.cs           # Order processing logic
│   └── NotificationService.cs    # Notification management
├── appsettings.json              # Configuration
├── GadgetHubAPI.csproj           # Project file
└── Program.cs                    # Application entry point
```

### 3. Client Applications (ASPX)

#### Customer Dashboard
```
CustomerDashboard/
├── Default.aspx                  # Main dashboard
├── Products.aspx                 # Product browsing
├── Cart.aspx                     # Shopping cart
├── MyOrders.aspx                 # Order history
├── Notifications.aspx            # Notification center
└── Code-behind files (.cs)
```

**Features:**
- Product browsing with filtering
- Shopping cart management
- Order tracking
- Real-time notifications
- Responsive design

#### Distributor Dashboard
```
DistributorDashboard/
├── Default.aspx                  # Main dashboard
├── Quotations.aspx               # Quotation management
├── Orders.aspx                   # Order processing
├── Notifications.aspx            # Notification center
└── Code-behind files (.cs)
```

**Features:**
- Pending quotation review
- Pricing submission
- Order confirmation
- Real-time notifications
- Performance metrics

#### Login System
```
Login/
└── Default.aspx                  # Unified login page
```

**Features:**
- Customer/Distributor login
- User type selection
- Registration for customers
- Error handling

## Service Architecture

### Core Services

1. **DatabaseService**
   - ADO.NET data access
   - Stored procedure execution
   - Connection management
   - Transaction handling

2. **CustomerService**
   - Authentication
   - Registration
   - Cart management
   - Profile management

3. **DistributorService**
   - Authentication
   - Quotation management
   - Order processing
   - Performance tracking

4. **QuotationService**
   - Quotation creation
   - Distributor comparison
   - Best distributor selection
   - Notification triggers

5. **OrderService**
   - Order creation
   - Status management
   - Order tracking
   - Delivery management

6. **NotificationService**
   - Notification creation
   - Read status management
   - Real-time updates
   - Email integration (future)

### API Endpoints

#### Authentication
- `POST /api/auth/customer/login`
- `POST /api/auth/customer/register`
- `POST /api/auth/distributor/login`

#### Quotations
- `POST /api/quotation/create-from-cart`
- `GET /api/quotation/items/{id}`
- `POST /api/quotation/distributor/submit`
- `GET /api/quotation/compare/{id}`
- `GET /api/quotation/pending/{distributorId}`

#### Cart Management
- `POST /api/cart/add`
- `GET /api/cart/{customerId}`
- `PUT /api/cart/update`
- `DELETE /api/cart/{id}`

#### Orders
- `POST /api/orders/create`
- `GET /api/orders/customer/{id}`
- `GET /api/orders/distributor/{id}`
- `PUT /api/orders/status`

#### Notifications
- `GET /api/notifications/customer/{id}`
- `GET /api/notifications/distributor/{id}`
- `PUT /api/notifications/read/{id}`

## Business Logic Flow

### Customer Journey
1. **Registration/Login** → CustomerService
2. **Browse Products** → ProductController
3. **Add to Cart** → CartController
4. **Checkout** → QuotationController
5. **Wait for Comparison** → QuotationService
6. **Receive Notification** → NotificationService
7. **Order Confirmation** → OrderController

### Distributor Journey
1. **Login** → DistributorService
2. **View Quotations** → QuotationController
3. **Submit Pricing** → QuotationController
4. **Receive Orders** → OrderController
5. **Confirm Orders** → OrderController

### Quotation Comparison Algorithm
1. **Collect Responses** → All distributor quotations
2. **Calculate Scores** → Price (40%) + Availability (30%) + Delivery (30%)
3. **Select Best** → Highest scoring distributor
4. **Create Order** → Automatic order generation
5. **Send Notifications** → Customer and selected distributor

## Technology Stack

### Backend
- **Framework**: .NET 8.0 Web API
- **Database**: SQL Server 2019+
- **Data Access**: ADO.NET with stored procedures
- **Authentication**: Simple email/password (as requested)
- **Documentation**: Swagger/OpenAPI

### Frontend
- **Framework**: ASP.NET Web Forms (ASPX)
- **UI Framework**: Bootstrap 5.1.3
- **Icons**: Font Awesome 6.0.0
- **JavaScript**: Vanilla JS with Bootstrap components

### Development Tools
- **IDE**: Visual Studio 2022
- **Database**: SQL Server Management Studio
- **Version Control**: Git
- **Documentation**: Markdown

## Configuration

### Database Connection
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DESKTOP-QV956SH;Database=GadgetHubDB;Trusted_Connection=true;TrustServerCertificate=true;MultipleActiveResultSets=true"
  }
}
```

### API Configuration
- CORS enabled for all origins
- Swagger documentation enabled
- Dependency injection configured
- Error handling middleware

## Deployment Structure

### Development Environment
```
Local Development/
├── SQL Server Instance
├── .NET 8.0 Runtime
├── Visual Studio 2022
└── IIS Express
```

### Production Environment
```
Production/
├── SQL Server Database
├── IIS Web Server
├── .NET 8.0 Runtime
└── Load Balancer (optional)
```

## Security Considerations

### Current Implementation
- Simple authentication (as requested)
- No password hashing (as specified)
- Input validation
- SQL injection prevention
- CORS configuration

### Future Enhancements
- JWT token authentication
- Password hashing (bcrypt)
- Role-based authorization
- HTTPS enforcement
- API rate limiting

## Performance Optimizations

### Database
- Indexed foreign keys
- Optimized stored procedures
- Connection pooling
- Query optimization

### API
- Async/await patterns
- Efficient data transfer
- Caching strategies
- Response compression

### Frontend
- Bootstrap CDN
- Optimized images
- Minimal JavaScript
- Responsive design

## Monitoring and Logging

### Current Implementation
- Basic error handling
- Console logging
- HTTP status codes
- User feedback

### Future Enhancements
- Structured logging (Serilog)
- Application insights
- Performance monitoring
- Error tracking

## Testing Strategy

### Manual Testing
- Customer flow testing
- Distributor flow testing
- API endpoint testing
- UI/UX testing

### Automated Testing (Future)
- Unit tests for services
- Integration tests for API
- End-to-end testing
- Performance testing

## Documentation

### Technical Documentation
- README.md (Setup and usage)
- PROJECT_STRUCTURE.md (This file)
- API documentation (Swagger)
- Database schema documentation

### User Documentation
- Customer user guide
- Distributor user guide
- System administrator guide
- Troubleshooting guide

---

This structure provides a comprehensive, scalable, and maintainable solution for The Gadget Hub quotation comparison system, following SOA principles and best practices for enterprise application development. 