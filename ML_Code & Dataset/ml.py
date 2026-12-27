import numpy as np
import pandas as pd

dataset = pd.read_csv("atm_withdrawals.csv")

date = pd.to_datetime(dataset.iloc[:, 1])
dataset.insert(3, "month", date.dt.month)
dataset.insert(4, "day", date.dt.day)
dataset = dataset.drop(columns=dataset.columns[1])

x = dataset.iloc[:,:-1].to_numpy()
y = dataset.iloc[:,-1].to_numpy()

from sklearn.impute import SimpleImputer
si = SimpleImputer(missing_values = np.nan, strategy = "mean")
y = y.reshape(-1 , 1)
y = si.fit_transform(y)
y = si.fit_transform(y.reshape(-1, 1)).ravel()

from sklearn.compose import ColumnTransformer
from sklearn.preprocessing import OneHotEncoder
ct = ColumnTransformer(transformers = [("xTransformer", OneHotEncoder(sparse_output=False),[0 , 1])], remainder = "passthrough")
x = np.array(ct.fit_transform(x))

from sklearn.model_selection import train_test_split
x_train,x_test,y_train,y_test = train_test_split(x, y, test_size = 0.2, random_state = 42)

from sklearn.tree import DecisionTreeRegressor
dt = DecisionTreeRegressor(min_samples_leaf=10, random_state=42)
dt.fit(x_train,y_train)
y_predict_dt = dt.predict(x_test)

from sklearn.ensemble import RandomForestRegressor #superior
rf = RandomForestRegressor(n_estimators=100, min_samples_leaf=5, random_state=42)
rf.fit(x_train, y_train)
y_predict_rf = rf.predict(x_test)

from sklearn.metrics import mean_absolute_error,mean_squared_error,r2_score
mae_dt = mean_absolute_error(y_test, y_predict_dt)
mae_rf = mean_absolute_error(y_test, y_predict_rf)

mse_dt = mean_squared_error(y_test, y_predict_dt)
mse_rf = mean_squared_error(y_test, y_predict_rf)

rmse_dt = np.sqrt(mse_dt)
rmse_rf = np.sqrt(mse_rf)

r2_dt = r2_score(y_test, y_predict_dt)
r2_rf = r2_score(y_test, y_predict_rf)

error_dt = np.abs(y_test - y_predict_dt).sum() / y_test.sum() * 100
error_rf = np.abs(y_test - y_predict_rf).sum() / y_test.sum() * 100

print("Results of Decision Tree")
print(f"MSE is {mse_dt:.4f}")
print(f"MAE is {mae_dt:.4f}")
print(f"R2 is {r2_dt:.4f}")
print(f"RMSE is {rmse_dt:.4f}\n\n")
print(f"Decision Tree error: {error_dt:.2f}%")

print("Results of Random Forest Regression")
print(f"MSE is {mse_rf:.4f}")
print(f"MAE is {mae_rf:.4f}")
print(f"R2 is {r2_rf:.4f}")
print(f"RMSE is {rmse_rf:.4f}")
print(f"Random Forest error: {error_rf:.2f}%")

future = pd.MultiIndex.from_product(
    [dataset["atm_id"].unique(), pd.date_range("1999-01-01", "1999-12-31")],
    names=["atm_id", "date"]).to_frame(index=False)

inputs = pd.DataFrame({
    "atm_id": future["atm_id"],
    "day_of_week": future["date"].dt.day_name(),
    "month": future["date"].dt.month,
    "day": future["date"].dt.day
})

future["predicted"] = rf.predict(ct.transform(inputs.to_numpy())).round(2)
future.to_csv("forecasts.csv", index=False, date_format="%d-%m-%Y")
print(f"Saved {len(future)} forecasts")