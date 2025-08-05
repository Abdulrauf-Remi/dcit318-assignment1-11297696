# DCIT 318 Assignment 1 - C# Console Applications

This repository contains three C# console applications as part of the DCIT 318 Programming assignment.

## Applications

### 1. Grade Calculator
**Location:** `GradeCalculator/`

A program that prompts the user to enter a numerical grade between 0 and 100 and displays the corresponding letter grade using the following scale:
- 90 and above: A
- 80-89: B
- 70-79: C
- 60-69: D
- Below 60: F

**Features:**
- Input validation to ensure grades are between 0 and 100
- Clear output showing the letter grade

### 2. Ticket Price Calculator
**Location:** `TicketPriceCalculator/`

A movie theater ticket pricing system that calculates ticket prices based on age:
- Regular price: GHC 10
- Discounted price (GHC 7) for:
  - Senior citizens (age 65 and above)
  - Children (age 12 and below)

**Features:**
- Age input validation
- Automatic discount calculation
- Clear price display

### 3. Triangle Type Identifier
**Location:** `TriangleTypeIdentifier/`

A program that determines the type of triangle based on three side lengths:
- **Equilateral**: All three sides are equal
- **Isosceles**: Two sides are equal
- **Scalene**: No sides are equal

**Features:**
- Input validation for positive side lengths
- Triangle validity check (Triangle Inequality Theorem)
- Clear classification output

## How to Run

Each application can be run independently. Navigate to the respective directory and use:

```bash
dotnet run
```

Or if you have the .NET SDK installed, you can build and run from the project directory:

```bash
dotnet build
dotnet run
```

## Requirements

- .NET 9.0 SDK or later
- Windows, macOS, or Linux operating system



