import pandas as pd
import streamlit as st
import matplotlib.pyplot as plt

# Page title
st.title("Restaurant Analysis Dashboard")

# Load dataset
df = pd.read_csv("cleandata_zomato.csv", encoding="latin-1")

# Dataset preview
st.subheader("Dataset Preview")
st.dataframe(df.head())

# Total restaurants KPI
st.subheader("Total Restaurants")
st.write(len(df))

# -----------------------------
# Top Cities
# -----------------------------
st.subheader("Top Cities with Most Restaurants")

city_counts = df["City"].value_counts().head(10)

st.bar_chart(city_counts)

# -----------------------------
# Top Cuisines
# -----------------------------
st.subheader("Most Popular Cuisines")

cuisine_counts = (
    df["Cuisines"]
    .str.split(',')
    .explode()
    .str.strip()
    .value_counts()
)

st.bar_chart(cuisine_counts.head(10))

# -----------------------------
# Rating Distribution
# -----------------------------
st.subheader("Rating Distribution")

fig, ax = plt.subplots()

df["Aggregate rating"].hist(bins=20, ax=ax)

st.pyplot(fig)

# -----------------------------
# Online Delivery Analysis
# -----------------------------
st.subheader("Online Delivery Availability")

delivery_counts = df["Has Online delivery"].value_counts()

st.bar_chart(delivery_counts)

# -----------------------------
# City Filter
# -----------------------------
st.subheader("Filter Restaurants by City")

city = st.selectbox("Select City", df["City"].unique())

filtered = df[df["City"] == city]

st.write("Restaurants in selected city:", len(filtered))

st.dataframe(filtered.head(20))