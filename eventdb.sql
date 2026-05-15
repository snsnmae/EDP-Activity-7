-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: May 15, 2026 at 07:23 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `eventdb`
--

DELIMITER $$
--
-- Procedures
--
CREATE DEFINER=`root`@`localhost` PROCEDURE `registerAttendee` (IN `fName` VARCHAR(50), IN `lName` VARCHAR(50))   begin
    insert into attendees (firstName, lastName) 
    values (fName, lName);
end$$

--
-- Functions
--
CREATE DEFINER=`root`@`localhost` FUNCTION `venueSizes` (`cap` INT) RETURNS VARCHAR(20) CHARSET utf8mb4 COLLATE utf8mb4_general_ci DETERMINISTIC begin
    if cap <= 300 then 
        return 'Small';
    elseif cap <= 800 then 
        return 'Standard';
    else 
        return 'Large';
    end if;
end$$

DELIMITER ;

-- --------------------------------------------------------

--
-- Table structure for table `attendees`
--

CREATE TABLE `attendees` (
  `attendeeID` int(11) NOT NULL,
  `firstName` varchar(50) DEFAULT NULL,
  `lastName` varchar(50) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `attendees`
--

INSERT INTO `attendees` (`attendeeID`, `firstName`, `lastName`) VALUES
(1, 'Grabriella', 'Montez'),
(2, 'Troy', 'Bolton'),
(3, 'Sharpay', 'Evans'),
(4, 'Mitchie', 'Torres'),
(5, 'Shane', 'Grey'),
(6, 'Tess', 'Tyler'),
(7, 'Ryan', 'Evans'),
(8, 'Chad', 'Danforth'),
(9, 'Kelsi', 'Nielsen'),
(10, 'Taylor', 'McKessie'),
(11, 'Angel', 'Canino'),
(12, 'Bella', 'Belen'),
(13, 'Alyssa ', 'Valdez'),
(14, 'Alyssa', 'Solomon'),
(15, 'Charise', 'Bataller');

-- --------------------------------------------------------

--
-- Table structure for table `bookings`
--

CREATE TABLE `bookings` (
  `bookingID` int(11) NOT NULL,
  `eventID` int(11) DEFAULT NULL,
  `attendeeID` int(11) DEFAULT NULL,
  `bookingDate` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `bookings`
--

INSERT INTO `bookings` (`bookingID`, `eventID`, `attendeeID`, `bookingDate`) VALUES
(1, 1, 10, '2026-05-09 14:59:15'),
(2, 2, 9, '2026-05-09 14:59:15'),
(3, 3, 8, '2026-05-09 14:59:15'),
(4, 4, 7, '2026-05-09 14:59:15'),
(5, 5, 6, '2026-05-09 14:59:15'),
(6, 6, 5, '2026-05-09 14:59:15'),
(7, 7, 4, '2026-05-09 14:59:15'),
(8, 8, 3, '2026-05-09 14:59:15'),
(9, 9, 2, '2026-05-09 14:59:15'),
(10, 10, 1, '2026-05-09 14:59:15'),
(11, 3, 11, '2026-05-15 22:05:33'),
(12, 1, 14, '2026-05-25 22:15:45'),
(13, 15, 15, '2026-05-29 00:28:08');

-- --------------------------------------------------------

--
-- Table structure for table `eventdetails`
--

CREATE TABLE `eventdetails` (
  `eventID` int(11) NOT NULL,
  `eventName` varchar(150) NOT NULL,
  `eventDate` date DEFAULT NULL,
  `venueID` int(11) DEFAULT NULL,
  `organizerID` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `eventdetails`
--

INSERT INTO `eventdetails` (`eventID`, `eventName`, `eventDate`, `venueID`, `organizerID`) VALUES
(1, 'Prom Night', '2026-06-12', 5, 3),
(2, 'Miss Universe 3030', '2026-07-15', 10, 2),
(3, 'Birthday Debut', '2026-08-20', 2, 6),
(4, 'Wedding Reception', '2026-09-05', 1, 10),
(5, 'Tech Expo 2026', '2026-05-10', 3, 1),
(6, 'Palarong Bicol 2026', '2026-10-10', 9, 4),
(7, 'Reunion Gathering', '2026-11-12', 7, 5),
(8, 'Engagement Party', '2026-12-01', 6, 8),
(9, 'Garden Party', '2026-05-20', 8, 7),
(10, 'Senior Night Ball', '2026-06-30', 4, 9),
(12, 'Regional IT Summit 2025', '2025-11-20', 3, NULL),
(13, 'Business Leadership Workshop', '2026-01-15', 1, NULL),
(14, 'LGU Inter-Barangay Finals', '2026-02-10', 4, NULL),
(15, 'BU Senior Ball 2026', '2026-03-05', 2, NULL),
(16, 'Tech Founders Networking', '2026-03-22', 1, NULL),
(17, 'Summer Music Fest', '2026-04-12', 4, NULL),
(18, 'Gender and Development Forum', '2026-04-18', 3, NULL),
(19, 'Batch 2026 Commencement', '2026-05-01', 3, NULL),
(20, 'Artistryx Platform Launch', '2026-05-08', 2, NULL),
(21, 'Capstone Preliminary Defense', '2026-05-12', 3, NULL),
(22, 'Bicol IT Summit 2026', '2026-06-10', 4, 1),
(23, 'Senior Night Ball', '2026-06-30', 2, 3),
(24, 'Miss Universe Albay 3030', '2026-07-15', 4, 2),
(25, 'Garden Party Debut', '2026-05-20', 1, 5),
(26, 'Tech Startup Expo', '2026-08-05', 5, 1),
(27, 'Magayon Festival Opening', '2026-04-01', 4, 2),
(28, 'BU Student Council General Assembly', '2026-03-15', 7, 4),
(29, 'Palarong Bicol 2026 Regional', '2026-02-10', 7, 1),
(30, 'Valentines Dinner Concert', '2026-02-14', 2, 5),
(31, 'New Year Corporate Gala', '2026-01-05', 8, 3),
(32, 'Artistryx Gallery Launch', '2026-06-01', 9, 2),
(33, 'Youth Leadership Training', '2026-05-25', 10, 4),
(34, 'Local Farmers Seminar', '2026-04-20', 1, 1),
(35, 'Bacacay Wedding Reception', '2026-07-01', 6, 5),
(36, 'Tabaco City Town Hall', '2026-05-18', 9, 3);

--
-- Triggers `eventdetails`
--
DELIMITER $$
CREATE TRIGGER `after_event_delete` AFTER DELETE ON `eventdetails` FOR EACH ROW BEGIN
    INSERT INTO event_audit_log (eventID, action, old_value)
    VALUES (OLD.eventID, 'DELETE', OLD.eventName);
END
$$
DELIMITER ;
DELIMITER $$
CREATE TRIGGER `after_event_insert` AFTER INSERT ON `eventdetails` FOR EACH ROW BEGIN
    INSERT INTO event_audit_log (eventID, action, new_value)
    VALUES (NEW.eventID, 'INSERT', NEW.eventName);
END
$$
DELIMITER ;
DELIMITER $$
CREATE TRIGGER `after_event_update` AFTER UPDATE ON `eventdetails` FOR EACH ROW BEGIN
    INSERT INTO event_audit_log (eventID, action, old_value, new_value)
    VALUES (OLD.eventID, 'UPDATE', OLD.eventName, NEW.eventName);
END
$$
DELIMITER ;

-- --------------------------------------------------------

--
-- Table structure for table `event_audit_log`
--

CREATE TABLE `event_audit_log` (
  `auditID` int(11) NOT NULL,
  `eventID` int(11) DEFAULT NULL,
  `action` varchar(50) DEFAULT NULL,
  `old_value` varchar(255) DEFAULT NULL,
  `new_value` varchar(255) DEFAULT NULL,
  `changeDate` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `event_audit_log`
--

INSERT INTO `event_audit_log` (`auditID`, `eventID`, `action`, `old_value`, `new_value`, `changeDate`) VALUES
(1, 11, 'INSERT', NULL, 'BU IT Festival', '2026-05-09 15:00:53'),
(2, 11, 'UPDATE', 'BU IT Festival', 'BU IT Festival Grand Finale', '2026-05-09 15:00:53'),
(3, 11, 'DELETE', 'BU IT Festival Grand Finale', NULL, '2026-05-09 15:00:53'),
(4, 12, 'INSERT', NULL, 'Regional IT Summit 2025', '2026-05-15 22:39:52'),
(5, 13, 'INSERT', NULL, 'Business Leadership Workshop', '2026-05-15 22:39:52'),
(6, 14, 'INSERT', NULL, 'LGU Inter-Barangay Finals', '2026-05-15 22:39:52'),
(7, 15, 'INSERT', NULL, 'BU Senior Ball 2026', '2026-05-15 22:39:52'),
(8, 16, 'INSERT', NULL, 'Tech Founders Networking', '2026-05-15 22:39:52'),
(9, 17, 'INSERT', NULL, 'Summer Music Fest', '2026-05-15 22:39:52'),
(10, 18, 'INSERT', NULL, 'Gender and Development Forum', '2026-05-15 22:39:52'),
(11, 19, 'INSERT', NULL, 'Batch 2026 Commencement', '2026-05-15 22:39:52'),
(12, 20, 'INSERT', NULL, 'Artistryx Platform Launch', '2026-05-15 22:39:52'),
(13, 21, 'INSERT', NULL, 'Capstone Preliminary Defense', '2026-05-15 22:39:52'),
(14, 22, 'INSERT', NULL, 'Bicol IT Summit 2026', '2026-05-16 00:00:38'),
(15, 23, 'INSERT', NULL, 'Senior Night Ball', '2026-05-16 00:00:38'),
(16, 24, 'INSERT', NULL, 'Miss Universe Albay 3030', '2026-05-16 00:00:38'),
(17, 25, 'INSERT', NULL, 'Garden Party Debut', '2026-05-16 00:00:38'),
(18, 26, 'INSERT', NULL, 'Tech Startup Expo', '2026-05-16 00:00:38'),
(19, 27, 'INSERT', NULL, 'Magayon Festival Opening', '2026-05-16 00:01:01'),
(20, 28, 'INSERT', NULL, 'BU Student Council General Assembly', '2026-05-16 00:01:01'),
(21, 29, 'INSERT', NULL, 'Palarong Bicol 2026 Regional', '2026-05-16 00:01:01'),
(22, 30, 'INSERT', NULL, 'Valentines Dinner Concert', '2026-05-16 00:01:01'),
(23, 31, 'INSERT', NULL, 'New Year Corporate Gala', '2026-05-16 00:01:01'),
(24, 32, 'INSERT', NULL, 'Artistryx Gallery Launch', '2026-05-16 00:01:29'),
(25, 33, 'INSERT', NULL, 'Youth Leadership Training', '2026-05-16 00:01:29'),
(26, 34, 'INSERT', NULL, 'Local Farmers Seminar', '2026-05-16 00:01:29'),
(27, 35, 'INSERT', NULL, 'Bacacay Wedding Reception', '2026-05-16 00:01:29'),
(28, 36, 'INSERT', NULL, 'Tabaco City Town Hall', '2026-05-16 00:01:29');

-- --------------------------------------------------------

--
-- Table structure for table `organizers`
--

CREATE TABLE `organizers` (
  `organizerID` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `contactNumber` varchar(20) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `organizers`
--

INSERT INTO `organizers` (`organizerID`, `name`, `contactNumber`) VALUES
(1, 'Kristine Bataller', '09123456789'),
(2, 'Summer Bandola', '09234567891'),
(3, 'Hwang Hyunjin', '09234567891'),
(4, 'Bang Chan', '09345678912'),
(5, 'Lee Know', '094567890123'),
(6, 'Han Jisung', '09567891234'),
(7, 'Kim Seungmin', '09678912345'),
(8, 'Seo Changbin', '0978123456'),
(9, 'Yang Jeongin', '09891234567'),
(10, 'Lee Felix', '09912345678');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `userID` int(11) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `email` varchar(100) NOT NULL,
  `firstName` varchar(50) DEFAULT NULL,
  `lastName` varchar(50) DEFAULT NULL,
  `role` varchar(20) NOT NULL DEFAULT 'user',
  `isActive` tinyint(1) NOT NULL DEFAULT 1,
  `createdAt` datetime DEFAULT current_timestamp(),
  `mustChangePassword` tinyint(1) DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`userID`, `username`, `password`, `email`, `firstName`, `lastName`, `role`, `isActive`, `createdAt`, `mustChangePassword`) VALUES
(1, 'admin', 'admin12345', 'admin@gmail.com', 'Kristine', 'Bataller', 'admin', 1, '2026-05-09 16:52:40', 0),
(2, 'summer', 'pass123', 'summer@gmail.com', 'Summer', 'Bandola', 'user', 0, '2026-05-09 16:52:40', 0),
(3, 'hyunjin', 'pass123', 'hyunjin@gmail.com', 'Hwang', 'Hyunjin', 'user', 0, '2026-05-09 16:52:40', 0),
(4, 'bangchan', 'pass123', 'bangchan@gmail.com', 'Bang', 'Chan', 'user', 1, '2026-05-09 16:52:40', 0),
(5, 'leeknow', 'pass123', 'leeknow@gmail.com', 'Lee', 'Know', 'user', 1, '2026-05-09 16:52:40', 0),
(6, 'jacknjill', 'jill123', 'jillian@gmail.com', 'Jillian Casey', 'Bandola', 'user', 1, '2026-05-09 18:06:41', 0),
(7, 'kervy', 'User@3854', 'kerby@gmail.com', 'Kerby', 'Bataller', 'user', 1, '2026-05-09 19:59:44', 1),
(8, 'hannagb', 'User@9154', 'hannagb@gmail.com', 'Hanna Grace', 'Balmedina', 'user', 1, '2026-05-09 20:54:45', 1),
(9, 'ashnicole', 'User@2185', 'quimnoashley@gmail.com', 'Ashley Nicole', 'Quimno', 'user', 1, '2026-05-09 21:05:40', 1),
(10, 'admin2', 'User@8985', 'zusmithafernandez@gmail.com', 'Zusmitha', 'Fernandez', 'admin', 1, '2026-05-09 21:07:02', 1);

-- --------------------------------------------------------

--
-- Table structure for table `venues`
--

CREATE TABLE `venues` (
  `venueID` int(11) NOT NULL,
  `venueName` varchar(125) NOT NULL,
  `location` varchar(255) DEFAULT NULL,
  `capacity` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `venues`
--

INSERT INTO `venues` (`venueID`, `venueName`, `location`, `capacity`) VALUES
(1, 'Misibis Bay Resort', 'Bacacay', 600),
(2, 'Patio de San Jose Resort and Convention Center', 'Malilipot', 350),
(3, 'Cagraray Amphitheatre', 'Bacacay', 450),
(4, 'Rosen Garten Sogod', 'Bacacay', 500),
(5, 'The Marison Hotel', 'Legazpi', 800),
(6, 'Ishiaya Garden Bistro', 'Tabaco', 200),
(7, 'Ninong\'s Hotel', 'Legazpi', 1000),
(8, 'FarmPlate', 'Daraga', 500),
(9, 'Bicol University Sports Complex', 'Legazpi', 350),
(10, 'Albay Astrodome', 'Legazpi', 5000),
(11, 'WA Venue', 'Daraga', 500);

-- --------------------------------------------------------

--
-- Stand-in structure for view `vieweventsched`
-- (See below for the actual view)
--
CREATE TABLE `vieweventsched` (
`Event Name` varchar(150)
,`Scheduled Date` date
,`Venue Name` varchar(125)
,`Location` varchar(255)
);

-- --------------------------------------------------------

--
-- Stand-in structure for view `viewlegvenue`
-- (See below for the actual view)
--
CREATE TABLE `viewlegvenue` (
`Venue Name` varchar(125)
,`Max Capacity` int(11)
,`Location` varchar(255)
);

-- --------------------------------------------------------

--
-- Stand-in structure for view `vieworg`
-- (See below for the actual view)
--
CREATE TABLE `vieworg` (
`Organizer Name` varchar(100)
,`Assigned Event` varchar(150)
,`Contact Details` varchar(20)
);

-- --------------------------------------------------------

--
-- Structure for view `vieweventsched`
--
DROP TABLE IF EXISTS `vieweventsched`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vieweventsched`  AS SELECT `e`.`eventName` AS `Event Name`, `e`.`eventDate` AS `Scheduled Date`, `v`.`venueName` AS `Venue Name`, `v`.`location` AS `Location` FROM (`eventdetails` `e` join `venues` `v` on(`e`.`venueID` = `v`.`venueID`)) ;

-- --------------------------------------------------------

--
-- Structure for view `viewlegvenue`
--
DROP TABLE IF EXISTS `viewlegvenue`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `viewlegvenue`  AS SELECT `venues`.`venueName` AS `Venue Name`, `venues`.`capacity` AS `Max Capacity`, `venues`.`location` AS `Location` FROM `venues` WHERE `venues`.`location` = 'Legazpi' ;

-- --------------------------------------------------------

--
-- Structure for view `vieworg`
--
DROP TABLE IF EXISTS `vieworg`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vieworg`  AS SELECT `o`.`name` AS `Organizer Name`, `e`.`eventName` AS `Assigned Event`, `o`.`contactNumber` AS `Contact Details` FROM (`organizers` `o` join `eventdetails` `e` on(`o`.`organizerID` = `e`.`organizerID`)) ;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `attendees`
--
ALTER TABLE `attendees`
  ADD PRIMARY KEY (`attendeeID`);

--
-- Indexes for table `bookings`
--
ALTER TABLE `bookings`
  ADD PRIMARY KEY (`bookingID`),
  ADD KEY `eventID` (`eventID`),
  ADD KEY `attendeeID` (`attendeeID`);

--
-- Indexes for table `eventdetails`
--
ALTER TABLE `eventdetails`
  ADD PRIMARY KEY (`eventID`),
  ADD KEY `venueID` (`venueID`),
  ADD KEY `organizerID` (`organizerID`);

--
-- Indexes for table `event_audit_log`
--
ALTER TABLE `event_audit_log`
  ADD PRIMARY KEY (`auditID`);

--
-- Indexes for table `organizers`
--
ALTER TABLE `organizers`
  ADD PRIMARY KEY (`organizerID`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`userID`),
  ADD UNIQUE KEY `username` (`username`),
  ADD UNIQUE KEY `email` (`email`);

--
-- Indexes for table `venues`
--
ALTER TABLE `venues`
  ADD PRIMARY KEY (`venueID`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `attendees`
--
ALTER TABLE `attendees`
  MODIFY `attendeeID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=16;

--
-- AUTO_INCREMENT for table `bookings`
--
ALTER TABLE `bookings`
  MODIFY `bookingID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `eventdetails`
--
ALTER TABLE `eventdetails`
  MODIFY `eventID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=37;

--
-- AUTO_INCREMENT for table `event_audit_log`
--
ALTER TABLE `event_audit_log`
  MODIFY `auditID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=29;

--
-- AUTO_INCREMENT for table `organizers`
--
ALTER TABLE `organizers`
  MODIFY `organizerID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `userID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `venues`
--
ALTER TABLE `venues`
  MODIFY `venueID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `bookings`
--
ALTER TABLE `bookings`
  ADD CONSTRAINT `bookings_ibfk_1` FOREIGN KEY (`eventID`) REFERENCES `eventdetails` (`eventID`),
  ADD CONSTRAINT `bookings_ibfk_2` FOREIGN KEY (`attendeeID`) REFERENCES `attendees` (`attendeeID`);

--
-- Constraints for table `eventdetails`
--
ALTER TABLE `eventdetails`
  ADD CONSTRAINT `eventdetails_ibfk_1` FOREIGN KEY (`venueID`) REFERENCES `venues` (`venueID`),
  ADD CONSTRAINT `eventdetails_ibfk_2` FOREIGN KEY (`organizerID`) REFERENCES `organizers` (`organizerID`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
