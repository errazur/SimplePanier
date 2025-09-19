# SimplePanier

A simple console application for calculating shopping cart totals in C#.

## Description

SimplePanier is a basic calculator that computes the total price of items in a shopping cart based on unit price and quantity. The application prompts users to enter the unit price and quantity, then displays the calculated total.

## Requirements

- .NET 8.0 or later
- Windows, macOS, or Linux

## Installation

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd SimplePanier
   ```

2. Build the project:
   ```bash
   dotnet build
   ```

## Usage

Run the application:
```bash
dotnet run --project SimplePanier
```

The program will prompt you to enter:
1. Unit price of the product (in €)
2. Quantity

Example:
```
Prix unitaire du produit (€) : 15.50
Quantité : 3
Le prix total du panier est : 46.5 €
```

## Features

- Simple console interface
- Automatic total calculation
- Price rounding to 2 decimal places
- Euro currency formatting

## License

This project is licensed under the terms specified in the LICENSE file.