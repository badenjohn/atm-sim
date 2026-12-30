# ATM Sim

![ATM Sim — a C# console banking simulator](assets/banner.png)

A small console application that simulates ATM transactions. Built to practise C# fundamentals, methods, input validation and collections.

## Features

- Check an account balance.
- Deposit and withdraw simulated funds.
- Reject invalid amounts and withdrawals that exceed the balance.
- View colour-coded transaction history.
- Navigate an interactive console menu.

The account starts with £100. Deposits must be between £1 and £1,000, and withdrawals must be at least £1 and cannot exceed the available balance.

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

Clone the repository and run it from a terminal:

```bash
git clone https://github.com/badenjohn/atm-sim.git
cd atm-sim
```

Then start the application:

```bash
dotnet run --project AtmSim.csproj
```

## About the project

I built ATM Sim while learning C#. It helped me practise:

- Control flow and switch statements
- Methods, parameters and return values
- Input parsing and guard clauses
- Lists and iteration
- Console formatting

ATM Sim uses simulated money. All balances and transaction history are stored in memory and reset when the application closes. It does not connect to any banking service.

Run in an interactive terminal. Screen clearing and scrollback clearing depend on terminal support.
