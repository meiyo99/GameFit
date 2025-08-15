# GameFit - Fitness Gaming Community Platform

## Overview

GameFit is a web-based fitness gaming community platform that allows users to discover, review, and engage with fitness-oriented games. The application serves as a central hub for fitness gaming enthusiasts to explore games across different platforms, share their experiences through reviews, and find local gyms that support their fitness gaming journey.

## Core Components

### Models
- **Game**: Fitness games with details like title, genre, platform, developer, price, and ratings
- **Member**: User accounts with authentication and profile information
- **Review**: User reviews and ratings for games
- **Gym**: Local fitness facilities information
- **FitnessCategory**: Categories like Cardio, Strength, Yoga, Balance, etc.

### Controllers
- **HomeController**: Main landing page and dashboard
- **GamesController**: Game management and display (MVC)
- **GymsController**: Gym management and listings (MVC)
- **ReviewsController**: Review submission and management
- **API Controllers**: RESTful endpoints for all entities

### Services & Data Access
- **Entity Framework Core**: Direct database access pattern
- **GameFitDbContext**: Database context with relationships and seeding
- **Data Transfer Objects (DTOs)**: Clean data transfer between layers

## Features

### Game Management
- Browse fitness games catalog
- View detailed game information
- Filter games by fitness categories
- See average ratings and review counts

### Review System
- Submit reviews and ratings (1-5 stars)
- View all reviews for games
- Immediate review posting (no approval needed)
- Member-specific review tracking

### Gym Directory
- Browse local fitness facilities
- View gym details including membership fees
- Admin management of gym listings

### User Authentication
- User registration and login
- Role-based access control
- Profile management

## User Roles

### Members (Regular Users)
**Capabilities:**
- Create account and login
- Browse games and gyms
- Submit reviews and ratings for games
- View detailed game and gym information
- Access personal review history

**Restrictions:**
- Cannot add, edit, or delete games
- Cannot manage gym listings
- Cannot moderate content

### Admin Users
**Capabilities:**
- All member capabilities
- **Game Management:**
  - Add new fitness games
  - Edit existing game details
  - Delete games from catalog
  - Manage game-fitness category relationships
- **Gym Management:**
  - Add new gym locations
  - Edit gym information
  - Delete gym listings
- **Content Control:**
  - Full CRUD access to all entities
  - System administration

### Default Admin Credentials
**Email:** admin@gamefit.com  
**Password:** Admin123!

## Project Structure

```
GameFit/
├── Controllers/          # MVC and API controllers
├── Models/              # Entity models
├── Views/               # Razor views and layouts
├── Areas/Identity/      # Authentication pages
├── Data/                # Database context and migrations
├── DTO/                 # Data transfer objects
├── wwwroot/            # Static files (CSS, JS, images)
├── Migrations/         # Entity Framework migrations
└── Properties/         # Launch settings
```

## API Endpoints

The application provides RESTful API endpoints for:
- `/api/games` - Game operations
- `/api/gyms` - Gym operations  
- `/api/reviews` - Review operations
- `/api/fitnesscategories` - Fitness category operations

## Database Schema

### Key Relationships
- **Games ↔ FitnessCategories**: Many-to-Many (via GameFitnessCategory)
- **Games ↔ Reviews**: One-to-Many
- **Members ↔ Reviews**: One-to-Many
- **Members ↔ Gyms**: Many-to-One (optional gym membership)


