using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

// Erin Cascioli
// 11/18/2020
// Demo: File IO (Text only)

namespace TextFileIO_Demo
{
	class Program
	{
		static void Main(string[] args)
		{
			// FIRST ADD SYSTEM.IO USING STATEMENT!

			// Declare Streams for later use inside try/catch blocks
			// Streams interact with the file we read from or write to
			StreamReader reader = null;
			StreamWriter writer = null;
			
			// File locations and paths:
			//  - We can save the filenames as a string if we want (or they
			//    can be hard-coded into the StreamReader and StreamWriter
			//    initializations)
			//  - Files should be in the C# project folder
			//  - Use a relative filepath
			//  - "../../" means "back up" 2 directories
			string readFilename = "../../enemyData.txt";
			string writeFilename = "../../myFile.txt";


			// WRITING ---------------------------------------------------------------
			// This has the potential for exceptions, though you won't receive an error
			//   if the file doesn't exist, because it will create the file for you!
			try
			{
				// Step 1: Open the StreamReader/Writer
				writer = new StreamWriter(writeFilename); 

				// Step 2: Write to the file
				writer.WriteLine("first");
				writer.WriteLine("second");
				writer.WriteLine("third");

				// FYI: Commented out because health doesn't exist, just showing an example
				//writer.Write("Gollum");
				//writer.Write("|" + health);

				// Step 3: Must Close the stream!
				// Contents are not written to the file until the stream is closed.
				writer.Close();
			}
			catch (Exception e)
			{
				Console.WriteLine("There was an error writing to the file: " 
					+ e.Message);
			}



			// READING ----------------------------------------------------------------
			// Opening the stream, passing in filename:
			//  - Exception could be thrown if filename is incorrect, 
			//    should initialize this in a try/catch.
			//  - When the file is done reading and each line of text is 
			//    done being read, null will be returned.

			try
			{
				// Step 1: Open the stream
				reader = new StreamReader(readFilename);   

				// Step 2: Reading from the file

				// Declare string to use inside the while loop
				string lineOfText = null;

				// Keeps reading until there is no more data to read
				// We know that because ReadLine() will return null when
				//   there are no more lines of text in the file
				while ((lineOfText = reader.ReadLine()) != null)
				{
					// You may want to print to the console to test that the file
					//   reading was successful
					//Console.WriteLine("This came from the file: " + lineOfText);

					// BUT, more often ee want to do something meaningful with 
					//   the data we are reading in.  
					//In the file, the line is structured like: 
					//   "Enemy name"|health|"weapon"
					// All are strings, if another data type is necessary must parse
					string[] enemyData = lineOfText.Split('|');

					// Now I have all the data of an enemy!
					// Can instantiate objects with it, store data in a list, etc.
					//Enemy myEnemy = new Enemy(enemyData[0], int.parse(enemyData[1]), ...);
				}
			}
			catch (Exception e)
			{
				Console.WriteLine("There was an error reading the file: " + e.Message);
			}
			// A finally block will run NO MATTER if there is a crash
			//   in the try or not.  It's another block of code for your 
			//   coding toolbox to run code that should happen if there's a crash
			//   because when a crash occurs, none of the code in the rest of the
			//   try will run. 
			// You do not have to close the stream in a finally - I'm showing
			//   2 different ways of doing it, one with a finally and one without.
			finally
			{
				// Step 3: Close the stream
				// But only if it was properly instantiated to begin with
				//   or we'd get a null reference exception
				if (reader != null)
				{
					reader.Close();
				}
			}


			











			/*
			// FIRST ADD SYSTEM.IO USING STATEMENT!


			// Stream Setup ------------------------------------------------------------
			// Declare Streams for later use inside try/catch blocks
			StreamReader reader = null;
			StreamWriter writer = null;

			// Filenames could be stored as strings
			string filenameToRead = ".. / .. / data.txt";
			string filenameToWrite = ".. / .. / someFile.txt";


			// File Reading ------------------------------------------------------------
			// Step 1: Open the stream, pass in filename
			//  - Exception could be thrown if filename is incorrect, 
			//    should initialize this in a try/catch.
			//  - When the file is done reading and each line of text is 
			//    done being read, null will be returned.
			try
			{
				reader = new StreamReader(filenameToRead);

				string lineOfText = null;
				while ((lineOfText = reader.ReadLine()) != null)
				{
					// Print to the console for testing that we read the
					//   file properly.
					Console.WriteLine("The entire line is " + lineOfText);

					// After being read in, the line of text can be split into
					//   a string array with the Split method.
					// Pass the delimiter (a single character) into the Split method
					string[] enemyData = lineOfText.Split('|');

					// Now that the enemy's data has been read and stored in a 
					//   string array, you can use the array's indices to do whatever
					//   you need with the data.
					// For example, index 0 (the enemy's name) can be passed into a
					//   constructor to initialize the name field. And index 1 would
					//   be passed into the constructor to initialize the health field, 
					//   etc.
				}
			}
			catch (Exception e)
			{
				// if an error occurs, let the user know.
				Console.WriteLine(
					"There was an error reading from the file; it does not exist. " + e.Message);
			}
			finally
			{
				// Step 3: Close the stream - check for null if the stream was not 
				//   initialized properly.
				if (reader != null)
				{
					reader.Close();
				}				
			}


			// File Writing ------------------------------------------------------------
			// This has the potential for exceptions, though you won't receive an error
			//   if the file doesn't exist, because it will create the file for you!

			try
			{
				// Step 1: Open the stream, pass in filename
				// If file does not exist, will be made
				// Overwrites the data by default (only with this constructor)
				writer = new StreamWriter(filenameToWrite);

				// Step 2: Write to the file!
				writer.WriteLine("First line");
				writer.WriteLine("Second line");
				writer.WriteLine("Third line");
				writer.WriteLine("Fourth line");

				// If writing delimited data, must add the delimeter in the string.
				// For example:
				writer.WriteLine("Enemy name|health|weapon");

				// Can combine variables with strings when writing
				// *commented out because these variables/enum don't exist, just an example*
				//writer.WriteLine("Enemy name|" + health + "|" + WeaponType.SomeMember);
			}
			finally
			{
				if (writer != null)
				{
					// Step 3: Close the stream.  
					// Contents are not written to the file until the stream is closed.
					writer.Close();
				}
			}
			*/
		}
	}
}
