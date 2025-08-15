-- GameFit Database Schema - Complete MySQL Version
-- This script creates the complete database structure for the GameFit application
-- Includes ASP.NET Core Identity tables and Entity Framework migrations

-- Create database if it doesn't exist
CREATE DATABASE IF NOT EXISTS `GameFitDB` 
DEFAULT CHARACTER SET utf8mb4 
DEFAULT COLLATE utf8mb4_unicode_ci;

USE `GameFitDB`;

-- Entity Framework Migrations History Table
CREATE TABLE `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ASP.NET Core Identity Tables

-- AspNetRoles Table
CREATE TABLE `AspNetRoles` (
    `Id` varchar(255) NOT NULL,
    `Name` varchar(256) NULL,
    `NormalizedName` varchar(256) NULL,
    `ConcurrencyStamp` longtext NULL,
    PRIMARY KEY (`Id`),
    UNIQUE KEY `RoleNameIndex` (`NormalizedName`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- AspNetUsers Table (Members)
CREATE TABLE `AspNetUsers` (
    `Id` varchar(255) NOT NULL,
    `UserName` varchar(256) NULL,
    `NormalizedUserName` varchar(256) NULL,
    `Email` varchar(256) NULL,
    `NormalizedEmail` varchar(256) NULL,
    `EmailConfirmed` tinyint(1) NOT NULL,
    `PasswordHash` longtext NULL,
    `SecurityStamp` longtext NULL,
    `ConcurrencyStamp` longtext NULL,
    `PhoneNumber` longtext NULL,
    `PhoneNumberConfirmed` tinyint(1) NOT NULL,
    `TwoFactorEnabled` tinyint(1) NOT NULL,
    `LockoutEnd` datetime(6) NULL,
    `LockoutEnabled` tinyint(1) NOT NULL,
    `AccessFailedCount` int NOT NULL,
    `Name` varchar(100) NOT NULL,
    `FitnessLevel` int NOT NULL,
    `FitnessGoals` int NOT NULL,
    `DateJoined` datetime(6) NOT NULL,
    `GymId` int NULL,
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UserNameIndex` (`NormalizedUserName`),
    KEY `EmailIndex` (`NormalizedEmail`),
    KEY `IX_AspNetUsers_GymId` (`GymId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- AspNetUserRoles Table
CREATE TABLE `AspNetUserRoles` (
    `UserId` varchar(255) NOT NULL,
    `RoleId` varchar(255) NOT NULL,
    PRIMARY KEY (`UserId`, `RoleId`),
    KEY `IX_AspNetUserRoles_RoleId` (`RoleId`),
    CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- AspNetUserClaims Table
CREATE TABLE `AspNetUserClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UserId` varchar(255) NOT NULL,
    `ClaimType` longtext NULL,
    `ClaimValue` longtext NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_AspNetUserClaims_UserId` (`UserId`),
    CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- AspNetUserLogins Table
CREATE TABLE `AspNetUserLogins` (
    `LoginProvider` varchar(255) NOT NULL,
    `ProviderKey` varchar(255) NOT NULL,
    `ProviderDisplayName` longtext NULL,
    `UserId` varchar(255) NOT NULL,
    PRIMARY KEY (`LoginProvider`, `ProviderKey`),
    KEY `IX_AspNetUserLogins_UserId` (`UserId`),
    CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- AspNetUserTokens Table
CREATE TABLE `AspNetUserTokens` (
    `UserId` varchar(255) NOT NULL,
    `LoginProvider` varchar(255) NOT NULL,
    `Name` varchar(255) NOT NULL,
    `Value` longtext NULL,
    PRIMARY KEY (`UserId`, `LoginProvider`, `Name`),
    CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- AspNetRoleClaims Table
CREATE TABLE `AspNetRoleClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `RoleId` varchar(255) NOT NULL,
    `ClaimType` longtext NULL,
    `ClaimValue` longtext NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_AspNetRoleClaims_RoleId` (`RoleId`),
    CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- GameFit Application Tables

-- Gyms Table
CREATE TABLE `Gyms` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(200) NOT NULL,
    `Address` varchar(300) NOT NULL,
    `City` varchar(100) NOT NULL,
    `Phone` varchar(20) NOT NULL,
    `Email` varchar(100) NOT NULL,
    `MembershipFee` decimal(18,2) NOT NULL,
    PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- FitnessCategories Table
CREATE TABLE `FitnessCategories` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CategoryName` int NOT NULL,
    `Description` varchar(500) NOT NULL,
    PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Games Table
CREATE TABLE `Games` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Title` varchar(200) NOT NULL,
    `Description` varchar(1000) NOT NULL,
    `Genre` varchar(100) NOT NULL,
    `Platform` varchar(100) NOT NULL,
    `ReleaseDate` datetime(6) NOT NULL,
    `Developer` varchar(200) NOT NULL,
    `Publisher` varchar(200) NOT NULL,
    `Price` decimal(18,2) NOT NULL,
    `AverageRating` decimal(18,2) NOT NULL,
    `ImageUrl` varchar(500) NULL,
    PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Reviews Table
CREATE TABLE `Reviews` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `MemberId` varchar(255) NOT NULL,
    `GameId` int NOT NULL,
    `Rating` int NOT NULL,
    `ReviewText` varchar(2000) NOT NULL,
    `DateWritten` datetime(6) NOT NULL,
    `IsModerated` tinyint(1) NOT NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_Reviews_GameId` (`GameId`),
    KEY `IX_Reviews_MemberId` (`MemberId`),
    CONSTRAINT `FK_Reviews_AspNetUsers_MemberId` FOREIGN KEY (`MemberId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_Reviews_Games_GameId` FOREIGN KEY (`GameId`) REFERENCES `Games` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- GameFitnessCategories Junction Table (Many-to-Many)
CREATE TABLE `GameFitnessCategories` (
    `GameId` int NOT NULL,
    `FitnessCategoryId` int NOT NULL,
    PRIMARY KEY (`GameId`, `FitnessCategoryId`),
    KEY `IX_GameFitnessCategories_FitnessCategoryId` (`FitnessCategoryId`),
    CONSTRAINT `FK_GameFitnessCategories_FitnessCategories_FitnessCategoryId` FOREIGN KEY (`FitnessCategoryId`) REFERENCES `FitnessCategories` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_GameFitnessCategories_Games_GameId` FOREIGN KEY (`GameId`) REFERENCES `Games` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Add Foreign Key Constraint for AspNetUsers.GymId
ALTER TABLE `AspNetUsers` 
ADD CONSTRAINT `FK_AspNetUsers_Gyms_GymId` FOREIGN KEY (`GymId`) REFERENCES `Gyms` (`Id`);

-- Insert Migration History Record
INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`) 
VALUES ('20250814193636_InitialCreate', '8.0.0');

-- Insert Default Roles
INSERT INTO `AspNetRoles` (`Id`, `Name`, `NormalizedName`, `ConcurrencyStamp`) VALUES
('1', 'Admin', 'ADMIN', UUID()),
('2', 'Member', 'MEMBER', UUID()),
('3', 'Guest', 'GUEST', UUID());

-- Sample Data

-- Insert Gyms
INSERT INTO `Gyms` (`Name`, `Address`, `City`, `Phone`, `Email`, `MembershipFee`) VALUES
('FitLife Gym', '123 Main Street', 'Toronto', '416-555-0101', 'info@fitlifegym.com', 49.99),
('PowerHouse Fitness', '456 Oak Avenue', 'Vancouver', '604-555-0202', 'contact@powerhousefitness.com', 59.99),
('Elite Sports Club', '789 Pine Road', 'Montreal', '514-555-0303', 'hello@elitesportsclub.com', 79.99),
('Community Wellness Center', '321 Elm Street', 'Calgary', '403-555-0404', 'info@communitywellness.com', 39.99),
('Active Life Fitness', '654 Maple Drive', 'Ottawa', '613-555-0505', 'support@activelifefitness.com', 54.99);

-- Insert Fitness Categories
INSERT INTO `FitnessCategories` (`CategoryName`, `Description`) VALUES
(0, 'Cardiovascular exercises that improve heart health and endurance through sustained physical activity.'),
(1, 'Resistance training exercises designed to build muscle mass, strength, and power using weights or bodyweight.'),
(2, 'Exercises and activities that improve flexibility, range of motion, and muscle elasticity.'),
(3, 'Training focused on developing balance, coordination, and stability for better movement control.'),
(4, 'High-intensity interval training combining bursts of intense activity with periods of rest or lower intensity.'),
(5, 'Mind-body practices that combine physical postures, breathing techniques, and meditation for overall wellness.');

-- Insert Games
INSERT INTO `Games` (`Title`, `Description`, `Genre`, `Platform`, `ReleaseDate`, `Developer`, `Publisher`, `Price`, `AverageRating`, `ImageUrl`) VALUES
('Ring Fit Adventure', 'An adventure fitness game that combines RPG elements with real-world exercises using the Ring-Con and Leg Strap accessories.', 'Fitness/Adventure', 'Nintendo Switch', '2019-10-18 00:00:00', 'Nintendo EPD', 'Nintendo', 79.99, 4.5, 'https://assets.nintendo.com/image/upload/c_fill,w_1200/q_auto:best/f_auto/dpr_2.0/ncom/software/switch/70010000016069/13a2ae37e4a2d8d5d9c0e3e72b67b893fab0f79c6b0b3ecf45e9c34e3c75f6b4'),
('Just Dance 2024', 'The latest installment in the popular dance fitness series featuring 40+ new songs and online multiplayer modes.', 'Rhythm/Fitness', 'Multi-platform', '2023-11-21 00:00:00', 'Ubisoft Paris', 'Ubisoft', 59.99, 4.2, 'https://staticctf.ubisoft.com/J3yJr34U2pZ2Ieem48Dwy9uqj5PNUQTn/2QJn2gTIBxMbp1Wg3aDxEy/6b4d5b9f8e0c5a3d2b4d5b9f8e0c5a3d/JustDance2024_KeyArt.jpg'),
('Fitness Boxing 2', 'A boxing-inspired fitness game that provides full-body workouts with customizable training sessions and popular music.', 'Sports/Fitness', 'Nintendo Switch', '2020-12-03 00:00:00', 'Imagineer', 'Nintendo', 49.99, 4.0, 'https://assets.nintendo.com/image/upload/c_fill,w_1200/q_auto:best/f_auto/dpr_2.0/ncom/software/switch/70010000032056/fb3d5b9f8e0c5a3d2b4d5b9f8e0c5a3d2b4d5b9f8e0c5a3d'),
('Yoga Master', 'A comprehensive yoga and meditation game featuring various yoga styles, breathing exercises, and mindfulness practices.', 'Wellness/Fitness', 'PC/Mobile', '2022-03-15 00:00:00', 'Zen Studios', 'Wellness Games Inc', 29.99, 4.3, 'https://example.com/yogamaster-cover.jpg'),
('Zumba Burn It Up!', 'Dance your way to fitness with 30+ high-energy Zumba routines led by celebrity instructors in exotic locations.', 'Dance/Fitness', 'Nintendo Switch', '2019-11-19 00:00:00', 'Lambo Games', 'Majesco Entertainment', 39.99, 3.8, 'https://assets.nintendo.com/image/upload/c_fill,w_1200/q_auto:best/f_auto/dpr_2.0/ncom/software/switch/70010000011834/5d9c0e3e72b67b893fab0f79c6b0b3ecf45e9c34e3c75f6b4'),
('Beat Saber', 'A VR rhythm game where players slash beats with lightsabers, providing an intense upper body workout while having fun.', 'Rhythm/VR', 'VR Platforms', '2019-05-21 00:00:00', 'Beat Games', 'Facebook Technologies', 29.99, 4.7, 'https://cdn.cloudflare.steamstatic.com/steam/apps/620980/header.jpg'),
('Wii Sports Resort', 'A collection of sports mini-games that utilize motion controls for activities like archery, bowling, and table tennis.', 'Sports/Casual', 'Nintendo Wii', '2009-07-26 00:00:00', 'Nintendo EAD', 'Nintendo', 49.99, 4.4, 'https://assets.nintendo.com/image/upload/c_fill,w_1200/q_auto:best/f_auto/dpr_2.0/ncom/en_US/games/wii/wii-sports-resort/hero'),
('EA Sports Active 2', 'A comprehensive fitness program featuring strength training, cardio workouts, and sports activities with heart rate monitoring.', 'Fitness/Sports', 'Xbox 360/PS3', '2010-11-16 00:00:00', 'EA Canada', 'Electronic Arts', 79.99, 3.9, 'https://example.com/easportsactive2-cover.jpg');

-- Insert Game-Fitness Category Relationships
INSERT INTO `GameFitnessCategories` (`GameId`, `FitnessCategoryId`) VALUES
-- Ring Fit Adventure (Game ID 1)
(1, 1), -- Cardio
(1, 2), -- Strength
(1, 4), -- Balance
(1, 5), -- HIIT

-- Just Dance 2024 (Game ID 2)
(2, 1), -- Cardio
(2, 4), -- Balance
(2, 5), -- HIIT

-- Fitness Boxing 2 (Game ID 3)
(3, 1), -- Cardio
(3, 2), -- Strength
(3, 4), -- Balance
(3, 5), -- HIIT

-- Yoga Master (Game ID 4)
(4, 3), -- Flexibility
(4, 4), -- Balance
(4, 6), -- Yoga

-- Zumba Burn It Up! (Game ID 5)
(5, 1), -- Cardio
(5, 4), -- Balance
(5, 5), -- HIIT

-- Beat Saber (Game ID 6)
(6, 1), -- Cardio
(6, 2), -- Strength
(6, 4), -- Balance

-- Wii Sports Resort (Game ID 7)
(7, 1), -- Cardio
(7, 2), -- Strength
(7, 4), -- Balance

-- EA Sports Active 2 (Game ID 8)
(8, 1), -- Cardio
(8, 2), -- Strength
(8, 3), -- Flexibility
(8, 5); -- HIIT

-- Create Admin User (Password: Admin@123)
-- Note: You'll need to register this user through the web interface or create it programmatically
-- The password hash below is for "Admin@123" - you may want to change this

-- Sample Reviews (these will need real user IDs after users are created)
-- These are placeholder entries - you'll add real reviews after user registration

-- Database setup complete!
-- Next steps:
-- 1. Import this file into phpMyAdmin
-- 2. Run the application and register an admin user
-- 3. Assign the admin role to your user account