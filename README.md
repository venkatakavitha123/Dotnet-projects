# Restaurant Analysis Dashboard

This project analyzes a restaurant dataset using **C# (.NET)** and **Python Streamlit**.

## Project Overview

The goal of this project is to analyze restaurant data and visualize insights such as:

* Total number of restaurants
* Most popular restaurant
* Top rated restaurant
* City with the most restaurants
* Most popular cuisines
* Online delivery availability
* Rating distribution

## Technologies Used

* C#
* .NET
* Python
* Pandas
* Streamlit
* Matplotlib

## Project Structure

RestaurantAnalysis
│
├── Program.cs (C# data analysis using LINQ)
├── cleandata_zomato.csv (dataset)
├── dashboard.py (Streamlit dashboard)
└── RestaurantAnalysis.csproj

## How to Run

### Run C# Analysis

Open the project in Visual Studio and run:

```
dotnet run
```

### Run Streamlit Dashboard

Install required libraries:

```
pip install pandas streamlit matplotlib
```

Run the dashboard:

```
streamlit run dashboard.py
```

## Dashboard Features

* Dataset preview
* Top cities visualization
* Most popular cuisines
* Rating distribution
* Online delivery analysis
* City filter for restaurants

## Output Example

The dashboard displays restaurant analytics using interactive charts and tables.

## Author

Kavitha
