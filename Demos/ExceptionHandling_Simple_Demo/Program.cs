namespace ExceptionHandling_Simple_Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ------------------------- TRY/CATCH Blocks -----------------------------
            // Use try/catch blocks only where necessary
            // Anytime you can error-check with conditionals, tryparse, etc. DO SO!!!
            // Exceptions are SLOW to create/throw/catch
            //   and should only be used in situations where you cannot predict/prevent
            //   an error by using conditionals, checking for null, etc.  
            // An exception means "I simply cannot go on!" (pause for dramatic effect)
            //   "and I must stop noooow"
            // Try/Catch blocks handle exceptions when they occur, allowing the program
            //   to run alternate code instead of crashing.
            // ------------------------------------------------------------------------
            
            try
            {
                // It would be optimal to check that the index is valid before
                //   automatically placing this code in a try/catch, but this code
                //   example is here to demonstrate how to catch exceptions!
                List<int> numbers = new List<int> { 1, 2, 3 };
                int index = -3;
                Console.WriteLine(numbers[index]);      // WILL THROW AN EXCEPTION

                // Since the line above causes a thrown exception, these next 3 lines will
                //    actually never run. 
                // As in the situation above, would be far better to check that the divisor is not 0
                //   rather than placing it in a try/catch... BUT we're learning the syntax for exceptions
                //   and how they work rather than being completely efficient at the moment...
                Console.WriteLine("HI");
                int zero = 0;
                int number = 5 / zero;
            }
            // Catch specific exceptions first.
            // error is now a reference to the Exception object that C# created 
            // We have access to all of its properties/methods
            catch (IndexOutOfRangeException error)
            {
                // These messages are helpful for the DEVELOPER and not the user
                // Error messages printed in a catch block are typically for debugging
                //   for a developer, and not for a user to do anything differently. 

                // Message is one useful property that describes what the error is
                Console.WriteLine("Out of range " + error.Message);

                // Can also use a stack trace to see the line of offending code
                Console.WriteLine("Stack trace " + error.StackTrace); 
            }
            catch (ArgumentOutOfRangeException error)
            {
                // Again, these messages are helpful for the DEVELOPER and not the user!

                Console.WriteLine("Out of range " + error.Message);
                Console.WriteLine("Stack trace " + error.StackTrace);
            }
            catch (DivideByZeroException error)
            {
                Console.WriteLine("Divide by zero " + error.Message);
            }
            // And catch generic exceptions last
            catch (Exception error)
            {
                Console.WriteLine("General " + error.Message);
            }

            // Code after all of the try/catches will execute.  
            Console.WriteLine("This will print if the program did not crash");


            #region Exception Handling Speed
            // --------------------- Exception Handling Speed -------------------------
            // Creating an exception, then catching it, then handling it is a slow process.  
            // Demo of how slow exceptions can be versus checking valid values
            //    with an if statement (a conditional is always the best option!)
            // ------------------------------------------------------------------------

            /*
            // Super quick!  Almost instantaneous!
            int totalValidDivisions = 0;
            int totalThrownExceptions = 0;
            int iterations = 10000;
            
            for (int i = 0; i < iterations; i++)
            {
                int divisor = 0;
            
                // Only divide if the divisor is not 0.
                // Preventing a crash! 
                if (divisor != 0)
                {
                    int number = 5 / divisor;
                    totalValidDivisions++;
                }
            }
            
            // Print out a total to see the elapsed time error handling with a conditional 
            Console.WriteLine("How many divisions were ok? " + totalValidDivisions);
            
            
            // SLOW!  
            // Took a while to create 10,000 exceptions, throw them, and handle them
            for (int i = 0; i < iterations; i++)
            {
                try
                {
                    // Always divides by 0
                    int divisor = 0;
                    // An exception is thrown 
                    int number = 5 / divisor;
                    totalValidDivisions++;
                }
                // And that exception is caught
                catch(Exception e)
                {
                    totalThrownExceptions++;
            
                    // DON'T print the error message!  
                    // This will clutter up the Console with 10,000 statements
                }
            }
            
            // ------------------------------------------------------------------------
            
            // Print out totals to see the elapsed time when creating exceptions 
            Console.WriteLine("How many divisions were ok? " + totalValidDivisions);
            Console.WriteLine("How many exceptions were thrown? " + totalThrownExceptions);
            */
            #endregion
        }
    }
}
