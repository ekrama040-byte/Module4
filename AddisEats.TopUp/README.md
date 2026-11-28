# AddisEats.TopUp

A C# console application that processes five TeleBirr top-ups in a single run, validates user input, applies network and tier bonuses, and outputs an aligned summary table.

## Features
- **Input Validation:** Rejects non-numeric amounts, values `<= 0`, and values `> 5,000` ETB using `decimal.TryParse`.
- **Bonus Calculation:** Applies a `5%` bonus for Ethio Telecom, `3%` for Safaricom, and `0%` otherwise via a C# `switch` expression, plus a flat `20 ETB` bonus on top-ups of `1,000 ETB` or more.
- **Formatted Output:** Displays each customer's breakdown and the grand total in aligned columns using `decimal` currency precision (`N2`).

## How to Run
```bash
dotnet run
```
