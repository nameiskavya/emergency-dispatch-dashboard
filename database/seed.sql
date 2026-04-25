USE DispatchDashboardDb;
GO

INSERT INTO Units (UnitCode, UnitType, Status, Latitude, Longitude)
VALUES
('EMS-101', 'ALS', 'Available', 53.5461, -113.4938),
('EMS-102', 'BLS', 'Available', 53.5200, -113.4500),
('EMS-201', 'ALS', 'Available', 53.5550, -113.6000),
('EMS-202', 'BLS', 'Available', 53.4800, -113.5100),
('EMS-301', 'ALS', 'En Route', 53.5700, -113.5200);

INSERT INTO Incidents (Address, Latitude, Longitude, Priority, Description, Status)
VALUES
('University of Alberta Hospital, Edmonton', 53.5206, -113.5253, 'High', 'Patient experiencing chest pain', 'Open'),
('Downtown Edmonton', 53.5444, -113.4909, 'Medium', 'Fall injury reported', 'Open'),
('Southgate Centre, Edmonton', 53.4852, -113.5146, 'Low', 'Minor injury call', 'Open');
GO
