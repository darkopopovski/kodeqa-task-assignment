## Simple API Assignment
- Simple MVC API

### Endpoints
- GET /products – return a list of all products.
- GET /products/{id} – return the product with the given ID.
- POST /products – create a new product.
- PUT /products/{id} – update an existing product by ID.
- DELETE /products/{id} – delete the product by ID.

### Setup Docker DB
- docker command for container
```
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=Useruser1!" -p 1433:1433 --name sqlserver-express -d mcr.microsoft.com/mssql/server:2022-latest
```

### EF Commands

- run commands for database migration and update
```
dotnet ef migrations add CreateProduct
dotnet ef database update
```

- run commands for application
```
dotnet build
dotnet run
```

### Note

- If you dont have environment variable for connection string is already setup default


### SQL Script
- manual SQL script for Product creation
```
CREATE TABLE product (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(255) NULL,
    description NVARCHAR(255) NULL,
    quanitity INT NULL
);
```

```
INSERT INTO product (name, description, quantity) VALUES
('Monitor', 'very nice monitor', 10),
('Keyboard', 'very nice keyboard', 5),
('Mouse', 'very nice mouse', 20);
```

### Swagger
- Swagger can be found here on this URL
```
localhost:{port}/swagger/index.html
```