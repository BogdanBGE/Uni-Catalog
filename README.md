# University Catalog Management System

## Overview
The "Catalog" application is a desktop application developed in C# using Windows Forms. Its purpose is to allow complete management of students, disciplines, and grades in a university catalog, through an intuitive graphical interface and a MySQL database.

## Architecture
The application is built as a single WinForms project without strict layer separation. All operations, from the interface to the database connection, are implemented directly in the application forms. 

## Features
* **Student Management**: Includes a form for adding, modifying, deleting, and displaying students. When adding students, the application verifies if the e-mail address contains `@student.unitbv.ro`.
* **Discipline Management**: Includes a form for adding, modifying, deleting, and displaying disciplines.
* **Grade Management**: Includes a form for adding, modifying, deleting, and displaying grades. Numeric fields for grades are controlled so that only values between 1 and 10 can be entered.
* **Academic Standing (Situație școlară)**: A dedicated form displays the general average, averages per discipline, and promotion status for students. It calculates the average of all grades and displays the status: Promoted / Not Promoted.
* **CSV Export**: Any of the displayed tables (students, grades, disciplines) can be exported to a `.csv` file via the `ExportToCSV` method.
* **Error Handling**: The application checks if all mandatory fields are filled and informs the user with an error message if a field is empty, preventing them from continuing.

## Technologies Used
* **Language & Framework**: C# and Windows Forms.
* **Database**: MySQL.
* **Database Components**: Uses `MySqlConnection` for opening connections, `MySqlCommand` for SQL queries, and `MySqlDataAdapter` with `DataTable` for displaying data in the interface.

## Data Models
* **Student**: Manages data such as ID, Name, Surname, Group. Also includes the email address with mandatory suffix validation.
* **Disciplina**: Contains attributes like ID, Name, Acronym, and Evaluation Type.
* **Nota**: Represents a student's grade for a discipline, containing a numeric value. It associates a student with a discipline.
