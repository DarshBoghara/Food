# Script to generate FoodOrdering.accdb
# Run this script AFTER installing Microsoft Access Database Engine.

$dbPath = Join-Path $PSScriptRoot "App_Data\FoodOrdering.accdb"
$provider = "Microsoft.ACE.OLEDB.16.0" 
$connString = "Provider=$provider;Data Source=$dbPath;"

try {
    $catalog = New-Object -ComObject ADOX.Catalog
} catch {
    Write-Host "Failed to create ADOX.Catalog. Make sure Microsoft Access Database Engine is installed." -ForegroundColor Red
    exit
}

if (Test-Path $dbPath) { Remove-Item $dbPath -Force }

try {
    $catalog.Create($connString)
    Write-Host "Created FoodOrdering.accdb successfully." -ForegroundColor Green
} catch {
    # Fallback to 12.0
    $provider = "Microsoft.ACE.OLEDB.12.0"
    $connString = "Provider=$provider;Data Source=$dbPath;"
    try {
        $catalog.Create($connString)
        Write-Host "Created FoodOrdering.accdb successfully (using 12.0)." -ForegroundColor Green
    } catch {
        Write-Host "Error creating database: $_" -ForegroundColor Red
        exit
    }
}

$conn = New-Object System.Data.OleDb.OleDbConnection($connString)
$conn.Open()

function Execute-SQL($sql) {
    $cmd = $conn.CreateCommand()
    $cmd.CommandText = $sql
    try {
        $cmd.ExecuteNonQuery() | Out-Null
    } catch {
        Write-Host "Error executing SQL: $sql" -ForegroundColor Red
        Write-Host $_ -ForegroundColor Red
    }
}

Execute-SQL "CREATE TABLE Admin ([AdminID] AUTOINCREMENT PRIMARY KEY, [Username] VARCHAR(255), [Password] VARCHAR(255))"
Execute-SQL "INSERT INTO Admin ([Username], [Password]) VALUES ('admin', 'admin123')"

Execute-SQL "CREATE TABLE Users ([UserID] AUTOINCREMENT PRIMARY KEY, [Name] VARCHAR(255), [Email] VARCHAR(255), [Password] VARCHAR(255), [Phone] VARCHAR(255), [Address] VARCHAR(255))"

Execute-SQL "CREATE TABLE Category ([CategoryID] AUTOINCREMENT PRIMARY KEY, [CategoryName] VARCHAR(255))"
$categories = @('Pizza', 'Burger', 'Gujarati', 'Chinese', 'South Indian', 'Beverages', 'Desserts')
foreach ($cat in $categories) { Execute-SQL "INSERT INTO Category ([CategoryName]) VALUES ('$cat')" }

Execute-SQL "CREATE TABLE Food ([FoodID] AUTOINCREMENT PRIMARY KEY, [FoodName] VARCHAR(255), [CategoryID] INT, [Price] CURRENCY, [Description] VARCHAR(255), [FoodImage] VARCHAR(255), CONSTRAINT FK_Food_Category FOREIGN KEY ([CategoryID]) REFERENCES Category([CategoryID]))"

$foods = @(
    "('Margherita Pizza', 1, 199, 'Classic cheese pizza', 'pizza.jpg')",
    "('Veg Burger', 2, 129, 'Fresh vegetable burger', 'burger.jpg')",
    "('Paneer Pizza', 1, 249, 'Paneer topped pizza', 'paneer-pizza.jpg')",
    "('Masala Dosa', 5, 120, 'Crispy dosa with masala', 'dosa.jpg')",
    "('Paneer Chinese', 4, 180, 'Paneer Chinese dish', 'chinese.jpg')",
    "('Cold Coffee', 6, 90, 'Chilled cold coffee', 'cold-coffee.jpg')",
    "('Gulab Jamun', 7, 80, 'Sweet Indian dessert', 'gulab-jamun.jpg')"
)
foreach ($f in $foods) { Execute-SQL "INSERT INTO Food ([FoodName], [CategoryID], [Price], [Description], [FoodImage]) VALUES $f" }

Execute-SQL "CREATE TABLE Orders ([OrderID] AUTOINCREMENT PRIMARY KEY, [UserID] INT, [OrderDate] DATETIME, [TotalAmount] CURRENCY, [Address] VARCHAR(255), [Status] VARCHAR(255), CONSTRAINT FK_Orders_Users FOREIGN KEY ([UserID]) REFERENCES Users([UserID]))"

Execute-SQL "CREATE TABLE OrderDetails ([OrderDetailID] AUTOINCREMENT PRIMARY KEY, [OrderID] INT, [FoodID] INT, [Quantity] INT, [Price] CURRENCY, CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY ([OrderID]) REFERENCES Orders([OrderID]), CONSTRAINT FK_OrderDetails_Food FOREIGN KEY ([FoodID]) REFERENCES Food([FoodID]))"

$conn.Close()

Write-Host "Database tables, relationships, and sample data have been created successfully!" -ForegroundColor Green
Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey('NoEcho,IncludeKeyDown')
