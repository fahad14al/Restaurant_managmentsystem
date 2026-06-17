# Restaurant Ordering System (QR-Based Workflow Portal)

An enterprise-grade ASP.NET Core MVC orchestration platform designed for contactless dining. Customers can instantly view menus and place orders by scanning table QR codes without needing to create or log into an account.

---

## 🍽️ System Concepts & Operational Workflow

The platform aligns kitchen operations, waiting services, payment processing, and system administration into a seamless dining workflow:

```mermaid
sequenceDiagram
    autonumber
    actor Customer
    actor Kitchen as Kitchen Staff (Chef)
    actor Waiter as Waiter Staff
    actor Manager as Manager
    actor Admin as System Admin

    Customer->>Table QR Code: Scans QR Code
    Note over Customer: No Login Required
    Customer->>Table Session: Starts 1-Hour Session
    Customer->>Menu: Browses and Places Order
    Note over Customer: Active Session (1 Hour Max)
    Kitchen->>Kitchen Dashboard: Receives Order Notification
    Kitchen->>Kitchen Dashboard: Accepts and Cooks Dish (Preparing -> Ready)
    Kitchen->>Waiter Queue: Completes Cook (Triggers Waiter Alert)
    Waiter->>Waiter Queue: Marks Dish as Served
    Manager->>Register Register: Views Slip, Prints Slip, Accepts Cash Payment
    Admin->>Admin Console: Manages Users, Configures System Settings
```

### 1. The Customer Flow (Contactless Ordering)
- **No Authentication Required**: Customers scan the table QR code to browse the menu and order immediately.
- **1-Hour Time-Box Session**: Placing the initial order activates a **1-hour dining session** associated with that table session ID. All subsequent items ordered during this window are added to the table bill.
- **Review and Feedback**: Customers can view their active order progress and leave reviews on menu items.

### 2. The Staff Roles & Flow
- **Kitchen Staff (Chefs)**:
  - Monitor the incoming active cooking queue.
  - Advance orders from `Pending` ➡️ `Preparing` (lock-in) ➡️ `Ready` (cook complete).
- **Waiter Staff**:
  - Automatically receive visual and audio notifications when a table's food is `Ready`.
  - Deliver food to the corresponding table and mark it as `Served`.
- **Managers**:
  - Control register operations, view unpaid kitchen-confirmed orders, print order slips, and process cash or card payments.
  - Can cancel or adjust table sessions if needed.
- **Administrators**:
  - Hold complete system oversight.
  - Register and manage staff accounts, adjust roles, view detailed sales dashboards, and manage categories and menu items.

---

## 💾 Database Design & Schema

The application uses Entity Framework Core to interact with the database. The entity relationship diagram (ERD) is detailed below:

```mermaid
erDiagram
    ApplicationUser ||--o{ Order : places
    ApplicationUser ||--o| Cart : owns
    ApplicationUser ||--o{ Review : writes
    
    Cart ||--o{ CartItem : contains
    MenuItem ||--o{ CartItem : references
    
    Category ||--o{ MenuItem : categorizes
    MenuItem ||--o{ Review : receives
    
    Table ||--o{ TableSession : hosts
    TableSession ||--o{ Order : tracks
    
    Order ||--o{ OrderDetail : contains
    MenuItem ||--o{ OrderDetail : details
    Order ||--o| Payment : generates
```

### 🗄️ Database Tables (Entities)

#### 1. `Table`
Represents physical dining tables in the restaurant.
- `Id` (int, PK)
- `TableNumber` (string) - Unique identifier for the table (e.g. "Table 1").
- `QrCodeUrl` (string) - Endpoint scanned by customers to access the menu.

#### 2. `TableSession`
Manages the temporary customer session for a table.
- `Id` (int, PK)
- `SessionId` (string/GUID) - Unique session key.
- `TableId` (int, FK) - Associated physical table.
- `StartTime` (DateTime) - Session activation timestamp.
- `ExpiryTime` (DateTime) - Auto-calculated 1-hour expiration timestamp.
- `IsActive` (bool) - Active status flag.
- `IsCancelled` (bool) - Cancellation flag.
- `CancelledBy` (string?) - Actor who ended the session (Admin, Waiter, Customer).

#### 3. `Order`
Maintains records of customer food purchases.
- `Id` (int, PK)
- `UserId` (string, FK) - Customer user ID (if registered) or anonymous session marker.
- `TableId` (int) - Target delivery table.
- `TableSessionId` (int, FK) - Session window link.
- `OrderDate` (DateTime) - Timestamp of order submission.
- `TotalAmount` (decimal) - Sum total of ordered details.
- `Status` (string) - Active lifecycle status (`Pending`, `Preparing`, `Ready`, `Served`, `Completed`, `Cancelled`).

#### 4. `OrderDetail`
Line items within an Order.
- `Id` (int, PK)
- `OrderId` (int, FK) - Host order.
- `MenuItemId` (int, FK) - Ordered dish.
- `Quantity` (int) - Unit count.
- `Price` (decimal) - Unit price captured at checkout.

#### 5. `Payment`
Tracks financial transactions.
- `Id` (int, PK)
- `OrderId` (int, FK) - Associated order.
- `Amount` (decimal) - Paid total.
- `PaymentMethod` (string) - E.g., Cash, Card, Mobile.
- `PaymentDate` (DateTime) - Transaction timestamp.

#### 6. `MenuItem` & `Category`
Product catalog metadata.
- **Category**: `Id` (PK), `Name`, `Description`.
- **MenuItem**: `Id` (PK), `Name`, `Description`, `Price`, `ImageUrl`, `IsAvailable`, `CategoryId` (FK).

#### 7. `ApplicationUser`
Standard identity framework schema extending basic profile data (`FullName`, `Address`).

---

## 🚀 Setup & Installation

### 1. Prerequisites
- **SDK**: Install [.NET 9.0 SDK](https://dotnet.microsoft.com/download) or higher.
- **Database**: LocalDB or SQL Server instances.

### 2. Running local environment
1. Clone the project files.
2. Ensure database configuration connection strings match in `appsettings.json`.
3. Execute the database creation and project startup:
   ```bash
   dotnet run
   ```
4. Navigating to the localhost URL printed in the terminal launches the web app interface. Migrations and initial user setups are run automatically on startup.
