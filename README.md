Movie Ticket Booking Seat Management System Backend

Overview
This project is a backend-only system responsible for managing seat availability and booking for movie shows. The system is designed to handle concurrent booking requests and ensure that seats are never overbooked. The focus of this project is correctness, reliability, and handling real-world edge cases related to seat booking.

This project was developed as part of the Fantacode hiring task.

Problem Description
Each movie show has a limited number of seats. Multiple users may attempt to book seats for the same show at the same time. The system must ensure accurate seat availability and prevent double booking.

This system only handles seat management. The following features are intentionally excluded:
User authentication
Payment processing
Movie listing management
Theatre management
Frontend or UI

Key Challenges Handled

Multiple users booking seats simultaneously
Seats being held but not confirmed
Expired seat holds becoming available again
Repeated requests due to refresh or retries
Booking success without client response
System restarts during booking operations

At no point does the system allow booking more seats than available.

Technology Stack

Programming Language: C#
Framework: ASP.NET Core Web API
Database: SQL Server
ORM: Entity Framework Core
Architecture Pattern: Repository Pattern
API Testing Tool: Postman

Project Structure

MovieSeatManagementSystem
Controllers
SeatsController.cs

Models
Show.cs
Seat.cs
SeatStatus.cs
HoldSeatsRequest.cs
ConfirmBookingRequest.cs

Repository
ISeatRepository.cs
SeatRepositoryImpl.cs

Database
MovieSeatDBContext.cs
DataSeeder.cs

Migrations

Program.cs
appsettings.json
README.md

Database Design

Show Table
ShowId: Primary key
MovieName: Name of the movie
TotalSeats: Total number of seats

Seat Table
SeatId: Primary key
ShowId: Foreign key
Status: Available, Held, or Booked
HeldByUser: User holding the seat
HoldUntil: Expiration time for seat hold

Seat Lifecycle

Seats start as Available
Seats can be temporarily Held by a user
Seats are Booked after confirmation
Expired holds return seats to Available state

Concurrency Handling

Seat operations are handled using database transactions
Seats are validated before holding or booking
Hold expiration is enforced using timestamps
Concurrent requests for the same seat are safely handled

API Endpoints

Hold Seats
POST /api/seats/hold

Request Body
{
"showId": 1,
"seatIds": [1, 2, 3],
"userId": "user1"
}

Response
Seats held successfully

Confirm Booking
POST /api/seats/confirm

Request Body
{
"seatIds": [1, 2, 3],
"userId": "user1"
}

Response
Booking confirmed

Seat Status
GET /api/seats/status/{showId}

Response
{
"available": 10,
"held": 2,
"booked": 5
}

Seat Hold Expiration

Seats are held for a limited duration
If booking is not confirmed within the hold time, seats automatically become available again

Failure Handling

Duplicate requests are handled safely
Lost responses do not affect booking consistency
System restarts do not corrupt booking data
Only the first valid request can book a seat

How to Run the Project

Clone the repository
Update the SQL Server connection string in appsettings.json
Run database migrations using dotnet ef database update
Start the application using dotnet run
Test the APIs using Postman

Assumptions and Limitations

Single show per booking request
Seat IDs are pre-generated
No authentication or authorization
Backend-only implementation
Designed for assessment and demonstration purposes

Author

Adithya A L
Backend Developer ASP.NET Core
GitHub: https://github.com/adithya-al

Submission

This repository is submitted as part of the Fantacode hiring task.
