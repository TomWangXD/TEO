
BEGIN TRANSACTION
    USE TEO
    GO
    IF OBJECT_ID(N'dbo.TEOApproversImport', N'U') IS NOT NULL  
    DROP TABLE [dbo].[TEOApproversImport];  
    GO
    CREATE TABLE [dbo].[TEOApproversImport](
        [Name] [nvarchar](100) NOT NULL,
        [Site] [nvarchar](50) NOT NULL,
        [Role] [nvarchar](50) NOT NULL
    ) ON [PRIMARY]
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Steven Muller', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Stephen Pavlik', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mark Reece', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Jeff Sadlon', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Larry Schram', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Raymond Seymour', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Jason Stallone', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Michael Bush', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'David Cadunzi', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'David Everson', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Hayden Lee', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Emily Lombardi', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Craig Merritt', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Joe Parsons', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Shane Toussaint', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mike Wood', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Quinn Worden', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Siraj Zaman', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Geoff Beckwith', N'RMD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Steven Muller', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Stephen Pavlik', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mark Reece', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Jeff Sadlon', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Larry Schram', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Raymond Seymour', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Jason Stallone', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Michael Bush', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'David Cadunzi', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'David Everson', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Hayden Lee', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Emily Lombardi', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Craig Merritt', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Joe Parsons', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Shane Toussaint', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mike Wood', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Quinn Worden', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Siraj Zaman', N'BPD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Nikita Karpunin', N'ICD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Geoff Beckwith', N'ICD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mark Olearczyk', N'ECD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'John Hoyt', N'ECD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Kyle Frank', N'ECD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Josh Tanner', N'ECD', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Khor Chee Wooi', N'MYP', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Loh Woei Fang', N'MYP', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mohd Rizal Zakaria', N'MYP', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Jayakumaresh A/L Jayabalan', N'MYP', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Nur-Adli bin Razali', N'MYP', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Nurul Aina binti Mohamad Yusof', N'MYP', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Yeoh Kok Wee', N'MYP', N'Engineering')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Robert Alberico', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Missy Barnhart', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Rollin Bateman', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Ryan Corn', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Phil Diperna', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Tammy Fargo', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Alex Gonzalez', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Kayla Hawkins', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mark Henderson', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Dzevad Husic', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Justina Kowalczik', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'George Marquez', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Kevin McDonald', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Rhonda Olejarnik', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Ryan Reynolds', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'John Tirado', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mike Tudi', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Sher Wah', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Kevin Ward', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Steven Chapman', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Brendan Collver', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Randy Crouse', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mike Gaylord', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Kyle Kozenewski', N'RMD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Robert Alberico', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Missy Barnhart', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Rollin Bateman', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Ryan Corn', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Phil Diperna', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Tammy Fargo', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Alex Gonzalez', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Kayla Hawkins', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mark Henderson', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Dzevad Husic', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Justina Kowalczik', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'George Marquez', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Kevin McDonald', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Rhonda Olejarnik', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Ryan Reynolds', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'John Tirado', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mike Tudi', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Sher Wah', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Kevin Ward', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Steven Chapman', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Brendan Collver', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Randy Crouse', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mike Gaylord', N'BPD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Jesse Kimball', N'ICD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Kyle Kozenewski', N'ICD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'AJ Rienzo', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Justin Seifried', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mike Campbell', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Sean Luley', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Anthony Piccione', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mike Schmitt', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Chris Testa', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Jim MacPherson', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Dan Briggs', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Gary Williams', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Julianne Burchill', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Jeremy Montague', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Ilya Boyko', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Karen Bamberger', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Gary Williams', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Kevin Fell', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Chelsea Natale', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Steve Foster', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Dan Wisner', N'ECD', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Khor Chee Wooi', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Loh Woei Fang', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Mohd Rizal Zakaria', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Jayakumaresh A/L Jayabalan', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Nur-Adli bin Razali', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Nurul Aina binti Mohamad Yusof', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Ng Hooi Ming', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Weng Lye Tang', N'MYP', N'Production')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Siddhesh Bari', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Kevin Blatt', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Danny Colwell', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Linda Gioppo', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Debbie Grant', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Svetlana Ivanova', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Milos Kolarevic', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Margorie Lopez', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Gail Pelky', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Nathan Riley', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Conner Rundle', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Alexander Russell', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Maggie Zemanek', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Chris Nimon', N'RMD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Siddhesh Bari', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Kevin Blatt', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Danny Colwell', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Linda Gioppo', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Debbie Grant', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Svetlana Ivanova', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Milos Kolarevic', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Margorie Lopez', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Gail Pelky', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Nathan Riley', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Conner Rundle', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Alexander Russell', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Maggie Zemanek', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Chris Nimon', N'BPD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Chris Nimon', N'ICD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Marcin Zemanek ', N'ICD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'David Sgroi', N'ECD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Adam Lallier', N'ECD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Marianne Brown', N'ECD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Jacob Johnson', N'ECD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Chelsea Natale', N'ECD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Dan Wisner', N'ECD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Marlene Natale ', N'ECD', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Yeoh Kok Wee', N'MYP', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Nur Afini Md Saad', N'MYP', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Tharmananta A/L Kalimuthu', N'MYP', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Rahila Farhana Nor Bahtier', N'MYP', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Weng Lye Tang', N'MYP', N'Quality')
    GO
    INSERT [dbo].[TEOApproversImport] ([Name], [Site], [Role]) VALUES (N'Marny Kinne', N'ICD', N'R&D')
    GO

    IF OBJECT_ID(N'tempdb..#JoinedApprovers') IS NOT NULL
        BEGIN   
            DROP TABLE #JoinedApprovers
        END
    GO
    CREATE TABLE #JoinedApprovers (
        [EmployeeId] int null
        ,[SiteId] int NUll
        ,[ApprovalStep] nvarchar(50) NOT Null
        ,[IsDeleted] bit NOT NULL DEFAULT 0
    )
    INSERT INTO #JoinedApprovers (EmployeeId, SiteId, ApprovalStep, IsDeleted) 
        SELECT
            Emp.[Id]
            ,sit.[Id] 
            ,Imp.Role
            ,0 
        FROM [TEO].[dbo].[TEOApproversImport] as Imp
        LEFT join [Common].[dbo].[cmEmployeeMaster] as Emp
            on Imp.Name = Emp.FullName
        LEFT Join [Common].[dbo].[cmSiteMaster] as sit
            on Imp.Site = sit.SiteCode
        -- Remove Any Null values (Some new employees may be null in envs)
        DELETE FROM #JoinedApprovers
            WHERE EmployeeId is null or SiteId is NULL

        INSERT INTO [TEO].[dbo].[Approvers]
        SELECT EmployeeId, SiteId, ApprovalStep, IsDeleted
        FROM #JoinedApprovers

        GO
        
        IF OBJECT_ID(N'dbo.TEOApproversImport', N'U') IS NOT NULL  
        DROP TABLE [dbo].[TEOApproversImport];  
        GO

        IF OBJECT_ID(N'tempdb..#JoinedApprovers') IS NOT NULL
            BEGIN   
                DROP TABLE #JoinedApprovers
            END
        GO


    Commit;
        
