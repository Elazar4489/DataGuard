# **DataGuard**

## **1\. Background & Problem Definition**

The workers in the backoffice work on their email every day. They receive a lot of spam messages they need to move to trash by hand, which takes time and focus away from important emails. The goal of this project is to take emails classified as Spam / Not Spam and create a system that can predict if a new email is spam or not, thereby filtering emails automatically and increasing productivity.

## **2\. How to Run**

The program operates in two modes, depending on the number of arguments provided:

> * **Interactive Mode:** Provide only the path to the training dataset. The program trains the model and prompts the user in the console to manually input values for each feature to get a prediction.  
> * **Batch Mode:** Provide both the training dataset and an input dataset for predictions. The program trains the model, predicts the labels for all records in the input file, and saves the results to predictions.csv.

Interactive: dotnet run \<path\_to\_training\_data.csv\>  
Batch:       dotnet run \<path\_to\_training\_data.csv\> \<path\_to\_input\_data.csv\>

## **3\. Architecture & Entities**

The system is built using a clean architecture approach, separating data processing, machine learning, and application flow into distinct modules.

### **3.1 Domain Models**

> * **IMLModel / NaiveBayesModel:** Contains the learned parameters (Labels, Priors, Cond, Unseen) to allow predictions.  
> * **Prediction:** Contains the result of a prediction (PredictionResult, EvaluationResult, HasPrediction, Error).  
> * **Record:** Represents a single row of data in a table, holding a dictionary of features and an optional label.  
> * **Dataset:** A collection of Record objects used for training or prediction.

### **3.2 Results Models**

> * **LoadResult / ParserResult / TrainingResult / SaveResult:** Wrapper classes that encapsulate the success state, any error messages, and the resulting data of operations.

### **3.3 Machine Learning Services**

> * **IModelTrainer:** Implemented by NaiveBayesTrainer. Responsible for taking a classified dataset and calculating the probabilities to build the model.  
> * **IModelPredicter:** Implemented by NaiveBayesPredicter. Responsible for taking a Record and an IMLModel to generate a Prediction.

### **3.4 Orchestrators**

> * **MLPipeLine:** Manages the specific process of tying together the IModelTrainer and IModelPredicter.  
> * **IAppController:** Manages the overall program execution flow.  
  * **InteractiveProgramRunner:** Executes the flow for reading training data, training the model, and entering an interactive loop with the user.  
  * **BatchProgramRunner:** Executes the flow for reading training data, reading test data, predicting all, and saving to output.

### **3.5 Data Components (I/O)**

> * **ILoader:** Implemented by CSVLoader. Reads raw text files into a list of strings.  
> * **IParser:** Implemented by Parser. Converts raw text lists into Dataset and Record objects (and vice versa).  
> * **ISaver:** Implemented by Saver. Writes prediction results back to a CSV file.

### **3.6 Output & UI Services**

> * **ILogger / ConsoleLogger:** Handles system logging.  
> * **IInteractive / ConsoleInteractive:** Handles fetching input from the user in the console.  
> * **ILoggingFormatter / IMenuFormatter:** Responsible for generating formatted UI strings (e.g., EnglishLoggingFormatter, EnglishMenuFormatter).