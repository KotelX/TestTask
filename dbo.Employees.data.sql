SET IDENTITY_INSERT [dbo].[Employees] ON
INSERT INTO [dbo].[Employees] ([EmployeeID], [FirstName], [LastName], [Email], [DateOfBirth], [Salary]) VALUES (1, N't', NULL, NULL, NULL, NULL)
INSERT INTO [dbo].[Employees] ([EmployeeID], [FirstName], [LastName], [Email], [DateOfBirth], [Salary]) VALUES (2, N'g', NULL, NULL, NULL, NULL)
INSERT INTO [dbo].[Employees] ([EmployeeID], [FirstName], [LastName], [Email], [DateOfBirth], [Salary]) VALUES (3, N't', NULL, NULL, NULL, NULL)
INSERT INTO [dbo].[Employees] ([EmployeeID], [FirstName], [LastName], [Email], [DateOfBirth], [Salary]) VALUES (4, N'Ivan', N'Petrov', N'123@test.com', N'2025-10-22', CAST(20 AS Decimal(18, 0)))
SET IDENTITY_INSERT [dbo].[Employees] OFF
