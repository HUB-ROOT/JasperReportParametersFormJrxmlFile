# Jasper JRXML Parameter Extractor

A simple **C# Windows Forms desktop application** that allows users to select a **JasperReports JRXML file** and extract all report parameters. The parameters are displayed in a **DataGridView** for easy viewing.

---

## Features

- Select a `.jrxml` report file via a file dialog.
- Display all report parameters including:
  - Name
  - Class (data type)
  - Default value expression (if any)
- Handles JRXML files with XML namespaces.
- Simple and intuitive Windows Forms UI.

---

## Screenshots

![Screenshot](screenshot.png)  
*Example: Parameters displayed after selecting a JRXML report.*

---

## Requirements

- **.NET Framework 4.7.2** (or higher) or **.NET 6/7 Windows Forms**  
- Windows OS
- Visual Studio (recommended)

---

## Installation

1. Clone or download this repository.  
2. Open the solution file `ParamFormJrxml.sln` in **Visual Studio**.  
3. Build the project.  
4. Run the application.

---

## Usage

1. Launch the application.  
2. Click the **"Select JRXML Report"** button.  
3. Browse and select a JRXML file.  
4. The selected file path will be displayed.  
5. All parameters from the report will be shown in the DataGridView.

---

## Cod
