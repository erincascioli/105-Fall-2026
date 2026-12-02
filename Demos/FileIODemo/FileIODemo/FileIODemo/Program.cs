using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace FileIODemo
{
	class Program
	{
		static void Main(string[] args)
		{
			// The file we want to interact with
			string filename = "file.txt";

			// FILE WRITING ==========================
			StreamWriter output = null;
			try
			{
				output = new StreamWriter(filename);

				output.Write("Hello ");
				output.WriteLine("there!");
				output.WriteLine("This works");
			}
			catch (Exception e)
			{
				Console.WriteLine("Error writing: " + e.Message);
			}
			finally
			{
				// We MUST close the file to ensure
				// the data gets written
				if (output != null)
					output.Close();
			}

			// FILE READING ===================================

			// Create the variable before the try
			StreamReader input = null;
			try
			{
				// Create the reader here incase there's a problem
				input = new StreamReader(filename);

				// Read from the file and print to the console
				String line = null;
				while ((line = input.ReadLine()) != null)
				{
					Console.WriteLine(line);
				}
			}
			catch (Exception e)
			{
				Console.WriteLine("Error reading file: " + e.Message);
			}
			finally
			{
				// Make sure input actually exists!
				if (input != null)
					input.Close();
			}
		}
	}
}
