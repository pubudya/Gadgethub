# The Gadget Hub - Ultimate Gadget Marketplace

A comprehensive e-commerce platform that connects customers with multiple distributors to get the best prices, fastest delivery, and highest quality products.

## 🚀 Features

### For Customers
- **Browse Products**: Explore a wide range of gadgets from smartphones to smart home devices
- **Smart Shopping Cart**: Add products to cart with quantity management
- **Automated Quotation System**: Get quotes from multiple distributors automatically
- **Best Price Guarantee**: System automatically selects the best offer based on price, availability, and delivery time
- **Order Tracking**: Track your orders from confirmation to delivery
- **Real-time Notifications**: Stay updated with order status and quotation responses

### For Distributors
- **Quotation Management**: Respond to customer quotation requests
- **Order Management**: Process and update order status
- **Inventory Management**: Update product availability and pricing
- **Customer Communication**: Direct communication with customers

## 🏗️ Architecture

- **Backend**: ASP.NET Core 8.0 Web API
- **Frontend**: ASP.NET Web Forms with Bootstrap 5
- **Database**: SQL Server (LocalDB for development)
- **Authentication**: Session-based authentication
- **API Communication**: RESTful API with JSON

## 📋 Prerequisites

- Visual Studio 2022 or later
- .NET 8.0 SDK
- SQL Server LocalDB (included with Visual Studio)
- PowerShell (for testing)

## 🛠️ Setup Instructions

### 1. Database Setup

1. **Open SQL Server Management Studio** or **SQL Server Object Explorer** in Visual Studio
2. **Connect to LocalDB**: `(localdb)\MSSQLLocalDB`
3. **Run the database script**:
   ```sql
   -- Open and execute the file: Database/GadgetHub_Database.sql
   ```
4. **Verify the database**:
   - Database name: `GadgetHubDB`
   - Tables created: Customers, Distributors, Products, Cart, Quotations, Orders, etc.
   - Sample data inserted: 3 distributors, 10 products, 1 sample customer

### 2. API Setup

1. **Open the solution** in Visual Studio: `Gadgethub.sln`
2. **Set GadgetHubAPI as startup project**
3. **Update connection string** (if needed) in `GadgetHubAPI/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=GadgetHubDB;Trusted_Connection=true;TrustServerCertificate=true;MultipleActiveResultSets=true"
     }
   }
   ```
4. **Build the solution** (Ctrl+Shift+B)
5. **Run the API** (F5 or Ctrl+F5)
   - API will start on: `https://localhost:57874` and `http://localhost:57875`
   - Health check endpoint: `http://localhost:57875/api/health`

### 3. Client Setup

1. **Set GadgethubClient as startup project** (if you want to run the client)
2. **Update API URL** in `GadgethubClient/web.config`:
   ```xml
   <appSettings>
     <add key="ApiBaseUrl" value="http://localhost:57875/api" />
   </appSettings>
   ```
3. **Build and run the client** (F5 or Ctrl+F5)
   - Client will start on: `http://localhost:port/Default.aspx`

## 🧪 Testing

### API Testing

Run the PowerShell test script to verify API functionality:

```powershell
.\test-api.ps1
```

This script will test:
- Health check endpoint
- Product retrieval
- Customer login
- Cart operations
- Distributor login
- Quotation management

### Manual Testing

1. **Start both API and Client**
2. **Navigate to**: `http://localhost:port/Default.aspx`
3. **Test Customer Flow**:
   - Click "Login" → Select "Customer"
   - Use sample credentials: `john.doe@email.com` / `password123`
   - Browse products and add to cart
   - Request quotations
4. **Test Distributor Flow**:
   - Click "Login" → Select "Distributor"
   - Use sample credentials: `techworld@gadgethub.com` / `password123`
   - View and respond to quotation requests

## 📊 Sample Data

### Sample Customer
- **Email**: `john.doe@email.com`
- **Password**: `password123`
- **Name**: John Doe

### Sample Distributors
1. **TechWorld**
   - Email: `techworld@gadgethub.com`
   - Password: `password123`
2. **ElectroCom**
   - Email: `electrocom@gadgethub.com`
   - Password: `password123`
3. **Gadget Central**
   - Email: `gadgetcentral@gadgethub.com`
   - Password: `password123`

### Sample Products
- iPhone 15 Pro ($999.99)
- Samsung Galaxy S24 ($899.99)
- MacBook Pro M3 ($1,999.99)
- Dell XPS 13 ($1,299.99)
- iPad Air ($599.99)
- And more...

## 🔧 API Endpoints

### Authentication
- `POST /api/auth/customer/login` - Customer login
- `POST /api/auth/customer/register` - Customer registration
- `POST /api/auth/distributor/login` - Distributor login

### Products
- `GET /api/product` - Get all products
- `GET /api/product/{id}` - Get product by ID

### Cart
- `GET /api/cart/{customerId}` - Get customer cart
- `POST /api/cart/add` - Add item to cart
- `PUT /api/cart/update` - Update cart item
- `DELETE /api/cart/{cartId}` - Remove item from cart

### Quotations
- `POST /api/quotation/create` - Create quotation from cart
- `GET /api/quotation/customer/{customerId}` - Get customer quotations
- `POST /api/quotation/distributor/respond` - Distributor respond to quotation

### Orders
- `GET /api/order/customer/{customerId}` - Get customer orders
- `POST /api/order/create` - Create order
- `PUT /api/order/{orderId}/status` - Update order status

### Notifications
- `GET /api/notification/customer/{customerId}` - Get customer notifications
- `GET /api/notification/distributor/{distributorId}` - Get distributor notifications

## 🚨 Troubleshooting

### Common Issues

1. **Database Connection Error**
   - Ensure SQL Server LocalDB is running
   - Check connection string in `appsettings.json`
   - Verify database exists: `GadgetHubDB`

2. **API Not Starting**
   - Check if port 57875 is available
   - Ensure .NET 8.0 SDK is installed
   - Check for build errors

3. **Client Can't Connect to API**
   - Verify API is running on correct port
   - Check `ApiBaseUrl` in `web.config`
   - Ensure CORS is properly configured

4. **Login Issues**
   - Verify sample data exists in database
   - Check email/password case sensitivity
   - Ensure user accounts are active

### Debug Mode

1. **Enable detailed error messages** in `web.config`:
   ```xml
   <system.web>
     <compilation debug="true" />
   </system.web>
   ```

2. **Check API logs** in console output for detailed error information

3. **Use browser developer tools** to inspect network requests and responses

## 📁 Project Structure

```
Gadgethub/
├── Database/
│   └── GadgetHub_Database.sql          # Database creation script
├── GadgetHubAPI/                       # Backend API
│   ├── Controllers/                    # API controllers
│   ├── Models/                         # Data models
│   ├── Services/                       # Business logic
│   ├── Data/                          # Database access
│   └── appsettings.json               # Configuration
├── GadgethubClient/                    # Frontend application
│   ├── CustomerDashboard/             # Customer pages
│   ├── Login/                         # Authentication pages
│   ├── App_Code/                      # Helper classes
│   └── web.config                     # Client configuration
├── test-api.ps1                       # API testing script
└── README.md                          # This file
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Support

If you encounter any issues or have questions:

1. Check the troubleshooting section above
2. Review the API logs for error details
3. Test with the provided PowerShell script
4. Verify all prerequisites are installed

## 🎯 Roadmap

- [ ] Add payment processing integration
- [ ] Implement real-time chat between customers and distributors
- [ ] Add product reviews and ratings
- [ ] Implement advanced search and filtering
- [ ] Add mobile app support
- [ ] Implement advanced analytics and reporting

---

**Happy Coding! 🚀** 