# Bean Scene Reservation System

## Project Overview

The Bean Scene Reservation System is an ASP.NET Core MVC web application developed as part of the Diploma of Information Technology (Advanced Programming) course.

The application allows customers to make reservations and provides staff and management with tools to manage bookings, customers and restaurant tables.

## Technologies Used

- C#
- ASP.NET Core MVC
- Entity Framework Core
- Microsoft SQL Server
- ASP.NET Core Identity
- HTML, CSS and Bootstrap
- Visual Studio

## Main Features

- Customer registration and login
- Email confirmation
- Role-based access for Admin, Manager, Staff and Member
- Create, view, edit and delete reservations
- Customer management
- Table and area management
- Reservation table assignments
- Reservation searching and sorting
- Reports and reservation summaries
- Entity Framework Core eager and lazy loading
- Entity state management demonstrations
- Database transactions and rollback
- Optimistic concurrency handling

## How to Use the Web Application

### 1. Register an Account

1. Open the Bean Scene Reservation System in your browser.
2. Select the **Register** option.
3. Enter your required registration details, including your name, email address and password.
4. Submit the registration form.

### 2. Confirm Your Email Address

The application uses Gmail SMTP to send email confirmation links to newly registered users.

**Email configuration requirements:**

- A valid Google/Gmail account is required.
- A Google App Password must be generated for the Gmail account.
- The Gmail address and App Password must be configured in the application's email settings.
- The current implementation uses hardcoded email credentials in the application configuration.

**Confirmation process:**

1. Register an account using a valid email address.
2. Check the email inbox for the confirmation message.
3. Open the confirmation email.
4. Click the confirmation link.
5. Once confirmed, return to the application and log in.

**Important:** The email functionality will not work unless valid Gmail credentials and a Google App Password are configured. The current implementation stores these credentials directly in the application code, which is suitable only for development and testing. Credentials should be moved to secure configuration or environment variables before production deployment.

### 3. Log In

1. Return to the Bean Scene Reservation System.
2. Select **Login**.
3. Enter your registered email address and password.
4. Submit the login form.
5. Once authenticated, you can access the features available to your account.

### 4. Create a Reservation

1. Navigate to the reservation booking page.
2. Select an available sitting.
3. Choose your preferred reservation date and time.
4. Enter the number of guests.
5. Select the required reservation duration.
6. Enter your customer details if requested.
7. Select one or more available restaurant tables.
8. Enter any additional notes if required.
9. Submit the reservation form.

### 5. View Your Reservations

1. Navigate to **My Reservations**.
2. View your existing bookings.
3. Check reservation details and current booking status.
4. Use the available search functionality to find a reservation.

## Management Features

Depending on the assigned user role, authorised staff and management can:

- View and search reservations.
- Create, edit and cancel reservations.
- Manage customers.
- Manage restaurant tables and areas.
- View reservation reports and summaries.
- Manage reservation table assignments.

## Database

The application uses Microsoft SQL Server with Entity Framework Core.

Database name: `BeanSceneDB`

Database migrations are used to create and update the database structure.

## Running the Application

1. Clone or download the project.
2. Open the solution in Visual Studio.
3. Update the database connection string in `appsettings.json` if required.
4. Open the Package Manager Console.
5. Run the following command to apply database migrations:

   ```powershell
   Update-Database
   ```

6. Build the solution.
7. Run the application using Visual Studio.

## Developer

**Charlie Chen**

Diploma of Information Technology (Advanced Programming)
