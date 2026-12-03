---
title: 'Tutorial: Detect anomalies in phone calls'
description: Learn how to build an anomaly detection application for time series data. This tutorial creates a .NET console application using C# in Visual Studio 2019.
ms.date: 07/28/2021
ms.topic: tutorial
ms.custom: mvc
#Customer intent: As a developer, I want to use ML.NET in a time-series anomaly detection for number of phone calls so that I can analyze the data for anomaly points to take the appropriate action.
---
# Tutorial: Detect anomalies in time series with ML.NET

Learn how to build an anomaly detection application for time series data. This tutorial creates a .NET console application using C# in Visual Studio 2019.

In this tutorial, you learn how to:
> [!div class="checklist"]
>
> * Load the data
> * Detect period for a time series
> * Detect anomaly for a periodical time series

To run the [completed sample project](https://github.com/dotnet/docs/tree/main/docs/machine-learning/tutorials/snippets/phone-calls-anomaly-detection/csharp) as-is, use the .NET 11 SDK.

## Prerequisites

* [Visual Studio 2022 or later](https://visualstudio.microsoft.com/downloads/) with the **.NET Desktop Development** workload installed.

* [The phone-calls.csv dataset](https://github.com/dotnet/machinelearning-samples/blob/main/samples/csharp/getting-started/AnomalyDetection_PhoneCalls/SrEntireDetection/Data/phone-calls.csv).

## Create a console application

1. Create a C# **Console Application** called "PhoneCallsAnomalyDetection". Select **Next**.

1. Choose .NET 8 as the target framework. Select **Create**.

1. Create a directory named *Data* in your project to save your data set files.

1. Install version **6.0.0** of the **Microsoft.ML** NuGet package:

    1. In Solution Explorer, right-click on your project and select **Manage NuGet Packages**.
    1. Choose "nuget.org" as the Package source.
    1. Select the **Browse** tab.
    1. Search for **Microsoft.ML**.
    1. Select **Microsoft.ML** from the list of packages and choose version **6.0.0** from the **Version** dropdown.
    1. Select the **Install** button.
    1. Select the **OK** button on the **Preview Changes** dialog and then select the **I Accept** button on the **License Acceptance** dialog if you agree with the license terms for the packages listed.

    Repeat these steps for **Microsoft.ML.TimeSeries** version **6.0.0**.

1. Add the following `using` directives at the top of your *Program.cs* file:

    [!code-csharp[AddUsings](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#AddUsings "Add necessary usings")]

### Download your data

1. Download the dataset and save it to the *Data* folder you previously created:

    Right click on [*phone-calls.csv*](https://raw.githubusercontent.com/dotnet/machinelearning-samples/main/samples/csharp/getting-started/AnomalyDetection_PhoneCalls/SrEntireDetection/Data/phone-calls.csv) and select "Save Link (or Target) As..."

     Make sure you either save the \*.csv file to the *Data* folder, or after you save it elsewhere, move the \*.csv file to the *Data* folder.

2. In Solution Explorer, right-click the \*.csv file and select **Properties**. Under **Advanced**, change the value of **Copy to Output Directory** to **Copy if newer**.

The following table is a data preview from your \*.csv file:

| timestamp  | value |
|--------|--------------|
| 2018/9/3  | 36.69670857  |
| 2018/9/4  | 35.74160571  |
| .....  | .....  |
| 2018/10/3  | 34.49893429  |
| ...    | ....   |

This file represents a time-series. Each row in the file is a data point. Each data point has two attributes, namely, `timestamp` and `value`, to represent the number of phone calls at each day. The number of phone calls is transformed to de-sensitivity.

### Create classes and define paths

Next, define your input and prediction class data structures.

Add a new class to your project:

1. In **Solution Explorer**, right-click the project, and then select **Add > New Item**.

2. In the **Add New Item dialog box**, select **Class** and change the **Name** field to *PhoneCallsData.cs*. Then, select **Add**.

   The *PhoneCallsData.cs* file opens in the code editor.

3. Add the following `using` directive to the top of *PhoneCallsData.cs*:

   ```csharp
   using Microsoft.ML.Data;
   ```

4. Remove the existing class definition and add the following code, which has two classes `PhoneCallsData` and `PhoneCallsPrediction`, to the *PhoneCallsData.cs* file:

    [!code-csharp[DeclareTypes](./snippets/phone-calls-anomaly-detection/csharp/PhoneCallsData.cs#DeclareTypes "Declare data record types")]

    `PhoneCallsData` specifies an input data class. The [LoadColumn](xref:Microsoft.ML.Data.LoadColumnAttribute.%23ctor%28System.Int32%29) attribute specifies which columns (by column index) in the dataset should be loaded. It has two attributes `timestamp` and `value` that correspond to the same attributes in the data file.

    `PhoneCallsPrediction` specifies the prediction data class. For SR-CNN detector, the prediction depends on the [detect mode](xref:Microsoft.ML.TimeSeries.SrCnnDetectMode) specified. In this sample, you select the `AnomalyAndMargin` mode. The output contains seven columns. In most cases, `IsAnomaly`, `ExpectedValue`, `UpperBoundary`, and `LowerBoundary` are informative enough. They tell you if a point is an anomaly, the expected value of the point, and the lower and upper boundary region of the point.

5. Add the following code to the line right below the `using` directives to specify the path to your data file:

    [!code-csharp[Declare global variables](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#DeclareGlobalVariables "Declare global variables")]

### Initialize variables

1. Replace the `Console.WriteLine("Hello World!")` line with the following code to declare and initialize the `mlContext` variable:

    [!code-csharp[CreateMLContext](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#CreateMLContext "Create the ML Context")]

    The [MLContext class](xref:Microsoft.ML.MLContext) is a starting point for all ML.NET operations, and initializing `mlContext` creates a new ML.NET environment that can be shared across the model creation workflow objects. It's similar, conceptually, to `DBContext` in Entity Framework.

### Load the data

Data in ML.NET is represented as an [IDataView interface](xref:Microsoft.ML.IDataView). `IDataView` is a flexible, efficient way of describing tabular data (numeric and text). Data can be loaded from a text file or from other sources (for example, SQL database or log files) to an `IDataView` object.

1. Add the following code below the creation of the `mlContext` variable:

    [!code-csharp[LoadData](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#LoadData "loading dataset")]

    The [LoadFromTextFile()](xref:Microsoft.ML.TextLoaderSaverCatalog.LoadFromTextFile``1%28Microsoft.ML.DataOperationsCatalog,System.String,System.Char,System.Boolean,System.Boolean,System.Boolean,System.Boolean%29) defines the data schema and reads in the file. It takes in the data path variables and returns an `IDataView`.

## Time series anomaly detection

Time series anomaly detection is the process of detecting time-series data outliers; points on a given input time-series where the behavior isn't what was expected, or "weird". These anomalies are typically indicative of some events of interest in the problem domain: a cyber-attack on user accounts, power outage, bursting RPS on a server, memory leak, etc.

To find anomaly on time series, you should first determine the period of the series. Then, the time series can be decomposed into several components as `Y = T + S + R`, where `Y` is the original series, `T` is the trend component, `S` is the seasonal component, and `R` is the residual component of the series. This step is called [decomposition](https://en.wikipedia.org/wiki/Decomposition_of_time_series). Finally, detection is performed on the residual component to find the anomalies. In ML.NET, The SR-CNN algorithm is an advanced and novel algorithm that is based on Spectral Residual (SR) and Convolutional Neural Network(CNN) to detect anomaly on time-series. For more information on this algorithm, see [Time-Series Anomaly Detection Service at Microsoft](https://arxiv.org/pdf/1906.03821.pdf).

In this tutorial, you will see that these procedures can be completed using two functions.

## Detect Period

In the first step, you invoke the `DetectSeasonality` function to determine the period of the series.

### Create the DetectPeriod method

1. Create the `DetectPeriod` method at the bottom of the **Program.cs** file using the following code:

    ```csharp
    int DetectPeriod(MLContext mlContext, IDataView phoneCalls)
    {

    }
    ```

2. Use the <xref:Microsoft.ML.TimeSeriesCatalog.DetectSeasonality*> function to detect period. Add it to the `DetectPeriod` method with the following code:

    [!code-csharp[DetectSeasonality](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#DetectSeasonality)]

3. Display the period value by adding the following as the next line of code in the `DetectPeriod` method:

    [!code-csharp[DisplayPeriod](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#DisplayPeriod)]

4. Return the period value.

    :::code language="csharp" source="./snippets/phone-calls-anomaly-detection/csharp/Program.cs" id="SnippetReturnPeriod":::

5. Add the following call to the `DetectPeriod` method below the call to the `LoadFromTextFile()` method:

    [!code-csharp[CallDetectPeriod](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#CallDetectPeriod)]

### Period detection results

Run the application. Your results should be similar to the following.

```console
Period of the series is: 7.
```

## Detect Anomaly

In this step, you use the <xref:Microsoft.ML.TimeSeriesCatalog.DetectEntireAnomalyBySrCnn*> method to find anomalies.

### Create the DetectAnomaly method

1. Create the `DetectAnomaly` method, just below the `DetectPeriod` method, using the following code:

    ```csharp
    void DetectAnomaly(MLContext mlContext, IDataView phoneCalls, int period)
    {

    }
    ```

2. Set up <xref:Microsoft.ML.TimeSeries.SrCnnEntireAnomalyDetectorOptions> in the `DetectAnomaly` method with the following code:

    [!code-csharp[SetupSrCnnParameters](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#SetupSrCnnParameters)]

3. Detect anomaly by SR-CNN algorithm by adding the following line of code in the `DetectAnomaly` method:

    [!code-csharp[DetectAnomaly](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#DetectAnomaly)]

4. Convert the output data view into a strongly typed `IEnumerable` for easier display using the [`CreateEnumerable`](xref:Microsoft.ML.DataOperationsCatalog.CreateEnumerable%2A) method with the following code:

    [!code-csharp[CreateEnumerableForResult](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#CreateEnumerableForResult)]

5. Create a display header with the following code as the next line in the `DetectAnomaly` method:

    [!code-csharp[DisplayHeader](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#DisplayHeader)]

    The anomaly detection results contain these columns:

    * `Index` is the index of each point.
    * `Anomaly` is the indicator of whether each point is detected as anomaly.
    * `ExpectedValue` is the estimated value of each point.
    * `UpperBoundary` is the highest value each point can be to not be an anomaly.
    * `LowerBoundary` is the lowest value each point can be to not be an anomaly.

6. Iterate through the `predictions` `IEnumerable` and display the results with the following code:

    [!code-csharp[DisplayAnomalyDetectionResults](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#DisplayAnomalyDetectionResults)]

7. Add the following call to the `DetectAnomaly` method below the `DetectPeriod()` method call:

    [!code-csharp[CallDetectAnomaly](./snippets/phone-calls-anomaly-detection/csharp/Program.cs#CallDetectAnomaly)]

## Anomaly detection results

Run the application. It detects a period of 7 and flags points at indices 28, 44, 56, and 70. The following excerpt shows the first three rows and all four anomalies. Your boundary values might differ slightly.

```console
Detect period of the series
Period of the series is: 7.
Detect anomaly points in the series
Index,Anomaly,ExpectedValue,UpperBoundary,LowerBoundary
0,0,36.841787256739266,41.00205318674157,32.68152132673696
1,0,35.67303618137362,39.83330211137592,31.512770251371315
2,0,34.710132999891826,38.88885357195777,30.531412427825884
...
28,1,36.504694001629254,40.66495993163156,32.34442807162695,  <-- alert is on! detected anomaly
...
44,1,33.06370143379212,37.07343550868988,29.053967358894358,  <-- alert is on! detected anomaly
...
56,1,34.35814874418968,38.299823545241985,30.41647394313737,  <-- alert is on! detected anomaly
...
70,1,35.22957940044675,39.369768224785425,31.089390576108084,  <-- alert is on! detected anomaly
...
```

Congratulations! You've now successfully built machine learning models for detecting period and anomaly on a periodical series.

In this tutorial, you learned how to:
> [!div class="checklist"]
>
> * Load the data
> * Detect period on the time series data
> * Detect anomaly on the time series data

## Next steps

Check out the Machine Learning samples GitHub repository to explore a Power Consumption Anomaly Detection sample.
> [!div class="nextstepaction"]
> [dotnet/machinelearning-samples GitHub repository](https://github.com/dotnet/machinelearning-samples/tree/main/samples/csharp/getting-started/AnomalyDetection_PowerMeterReadings)
