## ATM Cash Planner

-Forecasting ATM withdrawals and plan how much cash to load.

-Choose an ATM ,month , and day to view the expected withdrawal and a recommended load (+10% margin).

-Option to save forecasts to SQL Server and view saved results.


## Dataset

-85.429 rows long real dataset.

-The reason I used old dataset is I couldn't find newer ones, and did not want to use any generated one.

-Removed some of the values so I could use imputer.

-The money currency was not provided by the dataset, so its only units.

-Provided machine learning steps in ML folder, with code + both forecast and the base dataset file.

-Preprocessed data using imputer, columntransformer and onehotencoder, put in train tests and made predictions using Decision Tree & Random Forest.

-Compared D.T & R.F, chose R.F, compared using evaluation metrics (MAE,MSE,RMSE,R2), which had better results + better error scores.

-Saved forecasts as forecast.csv, loaded into C# application(39421 rows, 365 days for each machine).



-Dataset source : https://zenodo.org/records/4656117

-"This dataset was used in the NN5 forecasting competition. It contains 111 time series from the banking domain."

-ATM T47, T50 and T79 were manually removed due to duplicate data.(T47 = T1, T50 = T11, T79 = T111).

-The dataset contains data from 1996 to 1998, so the accuracy of the 1999 forecasts is unknown.


## Database

-I wanted to include some extra stuff, so provided a database option.

-To run save & view saved options, the query provided inside SQL folder (DBQuery.sql) must be executed in SSMS.

-Forecasts can still be displayed without D.B, however, will be unavailable to save.


## Technologies

-Python: pandas, NumPy, scikit-learn

-SQL Server

-C#, Windows Forms (.NET 11)


## U.I

<img width="440" height="679" alt="image" src="https://github.com/user-attachments/assets/8ba6460c-4ff3-468f-888d-2cf732b7491b" />


## D.B U.I

<img width="440" height="457" alt="image" src="https://github.com/user-attachments/assets/662c49b6-e43d-460f-8f80-f1049f24f71e" />

