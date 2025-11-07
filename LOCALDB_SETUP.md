# LocalDB Configuration for MS_Example

## ? Configuration Complete!

Your application has been successfully configured to use **SQL Server LocalDB**. LocalDB is a lightweight version of SQL Server Express that's perfect for development.

## What Was Configured

1. **Connection String** - Updated `appsettings.json` to use LocalDB:
   ```
   Server=(localdb)\\mssqllocaldb;Database=ProductDb;Trusted_Connection=True
   ```

2. **AutoMapper** - Added AutoMapper configuration and mapping profile between `Product` and `dBProduct`

3. **Database Initialization** - Added code in `Program.cs` to automatically create the database when the application starts

## How to Run the Application

### Option 1: Run from Visual Studio
1. Press **F5** or click the **Run** button
2. The database will be created automatically on first run
3. Swagger UI will open in your browser at `https://localhost:xxxx/swagger`

### Option 2: Run from Command Line
```bash
cd MS_Example
dotnet run
```

## Testing Your API

Once the application is running, you can test it using Swagger UI or these curl commands:

### Get all products (GET)
```bash
curl https://localhost:7xxx/api/products
```

### Create a product (POST)
```bash
curl -X POST https://localhost:7xxx/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Test Product","price":29.99}'
```

## Database Location

Your LocalDB database file will be created at:
```
C:\Users\YourUsername\AppData\Local\Microsoft\Microsoft SQL Server Local DB\Instances\MSSQLLocalDB\
```

## Useful LocalDB Commands

### Start LocalDB instance
```bash
sqllocaldb start MSSQLLocalDB
```

### Stop LocalDB instance
```bash
sqllocaldb stop MSSQLLocalDB
```

### View LocalDB instances
```bash
sqllocaldb info
```

### View instance details
```bash
sqllocaldb info MSSQLLocalDB
```

## Connect to Database with SQL Server Management Studio (SSMS)

If you want to view your database:
1. Open SSMS
2. Server name: `(localdb)\\mssqllocaldb`
3. Authentication: **Windows Authentication**
4. Click **Connect**

## Troubleshooting

### If the database doesn't create:
1. Check the console output for errors
2. Verify LocalDB is running: `sqllocaldb info MSSQLLocalDB`
3. If not running: `sqllocaldb start MSSQLLocalDB`

### If you get connection errors:
- Make sure you're using the correct connection string from `appsettings.json`
- Try restarting LocalDB: `sqllocaldb stop MSSQLLocalDB` then `sqllocaldb start MSSQLLocalDB`

## Next Steps

Your application is ready to run! The database will be automatically created with the `Products` table when you start the application for the first time.

Try adding some products through the Swagger UI and see them persist in your LocalDB database! ??
