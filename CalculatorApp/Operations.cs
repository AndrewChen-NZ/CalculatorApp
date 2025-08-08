namespace CalculatorApp
{
    public class Calculations
    {
        public static string[] plus = ["plus", "addition", "add"];
        public static string[] minus = ["minus", "subtraction", "subtract"];
        public static string[] multiply = ["times", "multiply", "multiplication"];
        public static string[] divide = ["divide", "division"];

        public static double Calculate(Operation calculation)
        {
            int[] numbers;
            string operation;
            if (calculation.ID is not null && calculation.Value is not null)
            {
                operation = calculation.ID;
                numbers = Array.ConvertAll(calculation.Value, int.Parse);
            }
            else
            {
                //calculation missing values
                throw new Exception("Missing values");
            }
            double result = 0;

            if (numbers.Length == 0)
            {
                //no values
                throw new Exception("No numbers found");
            }

            //check which operation
            if (plus.Contains(operation.ToLower()))
            {
                foreach (int number in numbers)
                {
                    result += number;
                }
            }
            else if (minus.Contains(operation.ToLower()))
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (i == 0)
                    {
                        result = numbers[i];
                    }
                    else
                    {
                        result -= numbers[i];
                    }
                }
            }
            else if (multiply.Contains(operation.ToLower()))
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (i == 0)
                    {
                        result = numbers[i];
                    }
                    else
                    {
                        result = result * numbers[i];
                    }
                }
            }
            else if (divide.Contains(operation.ToLower()))
            {
                try
                {
                    for (int i = 0; i < numbers.Length; i++)
                    {
                        if (i == 0)
                        {
                            result = numbers[i];
                        }
                        else
                        {
                            result = result / numbers[i];
                        }
                    }
                }
                catch (Exception ex) when (ex.InnerException is DivideByZeroException)
                {
                    //attempted to divide by 0
                    result = 0;
                    throw new DivideByZeroException("Attempted to Divide by 0");
                }
            }
            else
            {
                //operation not found or not recognised
                throw new Exception("Could not identify the operation");
            }

            //check if another operation needs to be performed
            if (calculation.Calculate is not null)
            {
                //perform another calculation
                result = Calculate(calculation.Calculate, result);
            }
            return result;
        }
        public static double Calculate(Operation calculation, double currentResult)
        {
            int[] numbers;
            string operation;
            if (calculation.ID is not null && calculation.Value is not null)
            {
                operation = calculation.ID;
                numbers = Array.ConvertAll(calculation.Value, int.Parse);
            }
            else
            {
                //calculation missing values
                throw new Exception("Missing values");
            }
            //use existing value to start
            double result = currentResult;

            if (numbers.Length == 0)
            {
                //no values
                throw new Exception("No numbers found");
            }

            //check which operation
            if (plus.Contains(operation.ToLower()))
            {
                foreach (int number in numbers)
                {
                    result += number;
                }
            }
            else if (minus.Contains(operation.ToLower()))
            {
                foreach (int number in numbers)
                {
                    result -= number;
                }
            }
            else if (multiply.Contains(operation.ToLower()))
            {
                foreach (int number in numbers)
                {
                    result = result * number;
                }
            }
            else if (divide.Contains(operation.ToLower()))
            {
                try
                {
                    foreach (int number in numbers)
                    {
                        result = result / number;
                    }
                }
                catch (Exception ex) when (ex.InnerException is DivideByZeroException)
                {
                    //attempted to divide by 0
                    throw new DivideByZeroException("Attempted to Divide by 0");
                }
            }
            else
            {
                //operation not found or not recognised
                throw new Exception("Could not identify the operation");
            }

            //check if another operation needs to be performed
            if (calculation.Calculate is not null)
            {
                //perform another calculation
                result = Calculate(calculation.Calculate, result);
            }
            return result;
        }
    }
}
