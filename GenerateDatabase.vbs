' VBScript to generate FoodOrdering.accdb on any PC with Microsoft Access installed
' Double-click this file to run it.

Dim fso, dbPath, provider, connString, catalog, conn

Set fso = CreateObject("Scripting.FileSystemObject")
' It will create the database in the same folder where this script is located
dbPath = fso.GetParentFolderName(WScript.ScriptFullName) & "\FoodOrdering.accdb"

' First try ACE 16.0 (Access 2016 / 365), then try ACE 12.0 (Access 2010 / 2013)
provider = "Microsoft.ACE.OLEDB.16.0"
connString = "Provider=" & provider & ";Data Source=" & dbPath & ";"

On Error Resume Next
Set catalog = CreateObject("ADOX.Catalog")
catalog.Create(connString)

' If 16.0 fails, try 12.0
If Err.Number <> 0 Then
    Err.Clear
    provider = "Microsoft.ACE.OLEDB.12.0"
    connString = "Provider=" & provider & ";Data Source=" & dbPath & ";"
    catalog.Create(connString)
End If

If Err.Number <> 0 Then
    MsgBox "Failed to create database. Please ensure Microsoft Access is installed on this PC.", vbCritical, "Error"
    WScript.Quit
End If
On Error GoTo 0

Set conn = CreateObject("ADODB.Connection")
conn.Open connString

Sub ExecuteSQL(sql)
    On Error Resume Next
    conn.Execute sql
    If Err.Number <> 0 Then
        MsgBox "Error executing SQL: " & sql & vbCrLf & Err.Description, vbExclamation, "SQL Error"
        Err.Clear
    End If
    On Error GoTo 0
End Sub

' 1. Admin Table - Wrap Password in brackets as it is a reserved word
ExecuteSQL "CREATE TABLE Admin ([AdminID] AUTOINCREMENT PRIMARY KEY, [Username] VARCHAR(255), [Password] VARCHAR(255))"
ExecuteSQL "INSERT INTO Admin ([Username], [Password]) VALUES ('admin', 'admin123')"

' 2. Users Table - Wrap Name and Password in brackets as they are reserved words
ExecuteSQL "CREATE TABLE Users ([UserID] AUTOINCREMENT PRIMARY KEY, [Name] VARCHAR(255), [Email] VARCHAR(255), [Password] VARCHAR(255), [Phone] VARCHAR(255), [Address] VARCHAR(255))"

' 3. Category Table
ExecuteSQL "CREATE TABLE Category ([CategoryID] AUTOINCREMENT PRIMARY KEY, [CategoryName] VARCHAR(255))"
Dim categories, i
categories = Array("Pizza", "Burger", "Gujarati", "Chinese", "South Indian", "Beverages", "Desserts")
For i = 0 To UBound(categories)
    ExecuteSQL "INSERT INTO Category ([CategoryName]) VALUES ('" & categories(i) & "')"
Next

' 4. Food Table
ExecuteSQL "CREATE TABLE Food ([FoodID] AUTOINCREMENT PRIMARY KEY, [FoodName] VARCHAR(255), [CategoryID] INT, [Price] CURRENCY, [Description] VARCHAR(255), [FoodImage] VARCHAR(255), CONSTRAINT FK_Food_Category FOREIGN KEY ([CategoryID]) REFERENCES Category([CategoryID]))"

ExecuteSQL "INSERT INTO Food ([FoodName], [CategoryID], [Price], [Description], [FoodImage]) VALUES ('Margherita Pizza', 1, 199, 'Classic cheese pizza', 'pizza.jpg')"
ExecuteSQL "INSERT INTO Food ([FoodName], [CategoryID], [Price], [Description], [FoodImage]) VALUES ('Veg Burger', 2, 129, 'Fresh vegetable burger', 'burger.jpg')"
ExecuteSQL "INSERT INTO Food ([FoodName], [CategoryID], [Price], [Description], [FoodImage]) VALUES ('Paneer Pizza', 1, 249, 'Paneer topped pizza', 'paneer-pizza.jpg')"
ExecuteSQL "INSERT INTO Food ([FoodName], [CategoryID], [Price], [Description], [FoodImage]) VALUES ('Masala Dosa', 5, 120, 'Crispy dosa with masala', 'dosa.jpg')"
ExecuteSQL "INSERT INTO Food ([FoodName], [CategoryID], [Price], [Description], [FoodImage]) VALUES ('Paneer Chinese', 4, 180, 'Paneer Chinese dish', 'chinese.jpg')"
ExecuteSQL "INSERT INTO Food ([FoodName], [CategoryID], [Price], [Description], [FoodImage]) VALUES ('Cold Coffee', 6, 90, 'Chilled cold coffee', 'cold-coffee.jpg')"
ExecuteSQL "INSERT INTO Food ([FoodName], [CategoryID], [Price], [Description], [FoodImage]) VALUES ('Gulab Jamun', 7, 80, 'Sweet Indian dessert', 'gulab-jamun.jpg')"

' 5. Orders Table
ExecuteSQL "CREATE TABLE Orders ([OrderID] AUTOINCREMENT PRIMARY KEY, [UserID] INT, [OrderDate] DATETIME, [TotalAmount] CURRENCY, [Address] VARCHAR(255), [Status] VARCHAR(255), CONSTRAINT FK_Orders_Users FOREIGN KEY ([UserID]) REFERENCES Users([UserID]))"

' 6. OrderDetails Table
ExecuteSQL "CREATE TABLE OrderDetails ([OrderDetailID] AUTOINCREMENT PRIMARY KEY, [OrderID] INT, [FoodID] INT, [Quantity] INT, [Price] CURRENCY, CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY ([OrderID]) REFERENCES Orders([OrderID]), CONSTRAINT FK_OrderDetails_Food FOREIGN KEY ([FoodID]) REFERENCES Food([FoodID]))"

conn.Close
MsgBox "FoodOrdering.accdb has been created successfully in this folder!" & vbCrLf & vbCrLf & "You can now copy it to your project's App_Data folder.", vbInformation, "Success"
