using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.X86;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;
using static System.Reflection.Metadata.BlobBuilder;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CSharpAssignment
{
    class Program
    {
        // Class-level field for scope demonstrations
        static int classField = 100;

        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           C# FUNDAMENTALS - ASSIGNMENT WITH ANSWERS                ║");
            Console.WriteLine("║                      20 Questions                                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝\n");



            #region Question 1: Regions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 2: REGIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the purpose of #region and #endregion directives in C#? 
            //    How do they help in code organization?
            //
            // ══════════════════════════════════════════════════════════════════════

            //Nested Region Example
            #region NEstedExample

            #endregion

            Console.WriteLine("\n" + new string('-', 70) + "\n");
            #endregion

            #region Question 2: Variable Declaration - Explicit vs Implicit
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 3: VARIABLE DECLARATION - EXPLICIT VS IMPLICIT
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the difference between explicit and implicit variable 
            //    declaration in C#? Provide examples of both.
            //
            // ══════════════════════════════════════════════════════════════════════



            // EXPLICIT DECLARATION 

            int userAge = 25;
            // IMPLICIT DECLARATION 
            var userAge2 = 25;

            #endregion

            #region Question 3: Constants
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 4: CONSTANTS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write the syntax for declaring a constant in C#. Why would you use 
            //    a constant instead of a regular variable?
            //
            // ══════════════════════════════════════════════════════════════════════



            // Constant examples
            const double Pi = 3.14159;
            #endregion

            #region Question 4: Class-level vs Method-level Scope
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 4: CLASS-LEVEL VS METHOD-LEVEL SCOPE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Explain the difference between class-level scope and method-level 
            //    scope with examples.
            //
            // ══════════════════════════════════════════════════════════════════════
            //CLASS-LEVEL
            //Visibility: They can be accessed by any method within that class.

            //Lifetime: They live as long as the object (the class instance) exists in memory.

            //METHOD - LEVEL
            //Visibility: They are only visible within that specific method. Other methods in the same class have no idea they exist.

            //Lifetime: They are created when the method starts and are destroyed as soon as the method finishes execution.
            #endregion

            #region Question 5: Block-level Scope
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 5: BLOCK-LEVEL SCOPE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is block-level scope? Give an example showing a variable that 
            //    is only accessible within a specific block.
            //
            // ══════════════════════════════════════════════════════════════════════
            //Block-level scope refers to variables declared inside a pair of curly braces { }
            #endregion

            #region Question 6: Variable Lifetime - Local vs Static
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 6: VARIABLE LIFETIME - LOCAL VS STATIC
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is variable lifetime? Explain the lifetime of local variables 
            //    vs static variables.
            //
            // ══════════════════════════════════════════════════════════════════════
            //LOCAL
            //Creation: When the method / block starts.

            //STATIC
            //Creation: When the class is first loaded(usually when the program starts or the class is first referenced).

            #endregion

            #region Question 7: Garbage Collector
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 7: GARBAGE COLLECTOR
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the Garbage Collector in C#? How does it affect the 
            //    lifetime of objects?
            //
            // ══════════════════════════════════════════════════════════════════════
            //GC
            //tracks objects in memory and destroys those that are no longer being used, freeing up resources for the rest of your application

            //Once an object is no longer reachable. it is marked for deletion. The GC will eventually reclaim that memory

            #endregion

            #region Question 8: Variable Shadowing
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 8: VARIABLE SHADOWING
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is variable shadowing in C#? Does C# allow shadowing in 
            //    nested blocks within the same method?
            //
            // ══════════════════════════════════════════════════════════════════════
            //Variable shadowing occurs when a variable declared in an inner scope (like a method) has the same name as a variable declared in an outer scope (like a class)

            //No. C# strictly forbids shadowing a local variable within nested blocks of the same method.
            #endregion

            #region Question 9: C# Naming Rules
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 9: C# NAMING RULES
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: List five rules that must be followed when naming variables in C#.
            //
            // ══════════════════════════════════════════════════════════════════════
            //1. Must Start with a Letter or Underscore
            //2. No Spaces or Special Characters
            //3. Case Sensitivity
            //4. Cannot Use Reserved Keywords
            //5. Must Be Unique Within Its Scope
            #endregion

            #region Question 10: Naming Conventions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 10: NAMING CONVENTIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What naming conventions are recommended for: (a) local variables, 
            //    (b) class names, (c) constants?
            //
            // ══════════════════════════════════════════════════════════════════════
            //camelCase -> Local
            //PascalCase -> Class,Constants
            #endregion


            #region Question 11: Error Types
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 11: ERROR TYPES
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Compare and contrast syntax errors, runtime errors, and logical 
            //    errors. Provide an example of each.
            //
            // ══════════════════════════════════════════════════════════════════════
            /*
             * 1. Syntax Errors
                  It happens when you make a mistake in coding (syntax) like you miss a semicolon, forget to close a bracket, or misspell a keyword
                    the compiler or interpreter simply won't understand your instructions.
                # Missing a closing parenthesis print("Hello, World!"

            *Runtime
                These occur when your syntax is perfectly fine, but the computer encounters a situation it cannot handle while it's following your instructions

            *logical
               These are the most "dangerous" and hardest to find because the computer doesn't give you any error message. The code is technically perfect, but your logic is flawed.



             */

            #endregion

            #region Question 12: Exception Handling Importance
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 12: EXCEPTION HANDLING IMPORTANCE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Why is exception handling important in C#? What would happen if 
            //    you don't handle exceptions?
            //
            // ══════════════════════════════════════════════════════════════════════

            //Exception handling is absolutely crucial in C# because it allows your application to anticipate, manage, and recover from unexpected errors rather than simply crashing.

            /*
                User Experience: Instead of a sudden crash, you can display a polite message (e.g., "File not found, please try again") and let the user continue using the app.

                Resource Cleanup: You can ensure that files are closed, network connections are severed, and memory is freed up, even if an error occurs.

                Security: Unhandled exceptions can expose sensitive internal details (stack traces, file paths, database structure) to users, which malicious actors can exploit.

                Graceful Degradation: The application can switch to a backup plan if a primary function fails, rather than shutting down completely. 
             
            */

            #endregion

            #region Question 13: try-catch-finally
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 13: TRY-CATCH-FINALLY
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write a code example demonstrating try-catch-finally. Explain when 
            //    the finally block executes.
            //
            // ══════════════════════════════════════════════════════════════════════

            try
            {
                int result = 10 / 0;
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: You cannot divide by zero!");
            }
            finally
            {
                Console.WriteLine("Cleaning up resources...");
            }
            Console.WriteLine("Program finished successfully.");

            #endregion

            #region Question 14: Common Built-in Exceptions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 14: COMMON BUILT-IN EXCEPTIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: List and explain five common built-in exceptions in C# with 
            //    scenarios when each would occur.
            //
            // ══════════════════════════════════════════════════════════════════════
            /*
             *NullReferenceException: Occurs when you try to access a member (property or method) on a variable that is currently null
             
             *IndexOutOfRangeException: Occurs when you attempt to access an index of an array or collection that is outside its valid range
             
             *FileNotFoundException: Occurs when an attempt to access a file on disk fails because the file does not exist at the specified path.
             
             *DivideByZeroException: Occurs when you attempt to divide an integer value by zero. Note: In floating-point math (double/float), this does not throw an exception; it results in infinity.
             
             *FormatException: Occurs when you try to convert a string into a specific data type (like an integer or date), but the string is not in the correct format.
             
             */


            #endregion

            #region Question 15: Multiple catch Blocks
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 15: MULTIPLE CATCH BLOCKS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Why is the order of catch blocks important when handling multiple 
            //    exceptions? Write code showing correct ordering.
            //
            // ══════════════════════════════════════════════════════════════════════
            //The order of catch blocks is crucial because C# executes only the first catch block that matches the thrown exception.

            //If you put a general exception handler(catch (Exception)) before a specific one(catch (FileNotFoundException)), the general handler will catch the specific error first, and the specific handler will never run.

            #endregion

            #region Question 16: throw Keyword
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 16: THROW KEYWORD
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the difference between 'throw' and 'throw ex' when 
            //    re-throwing an exception? Which one preserves the stack trace?
            //
            // ══════════════════════════════════════════════════════════════════════
            //1. throw; (Preserves Stack Trace)
            //When you use throw; inside a catch block, you are telling the runtime to take the current exception object and continue passing it up the call stack. The original location of the error is maintained.

            //2. throw ex; (Resets Stack Trace)
            //When you use throw ex;, you are treating the exception(ex) as a brand - new error occurring right at that line of code.The original stack trace is discarded and replaced with a new one starting from the throw ex line.

            #endregion

            #region Question 17: Stack and Heap Memory
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 17: STACK AND HEAP MEMORY
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Explain the differences between Stack and Heap memory in C#. 
            //    What types of data are stored in each?
            //
            // ══════════════════════════════════════════════════════════════════════
            //1.The Stack
            //The stack is a small, fast memory area used for static memory allocation. It works like a stack of plates—you add to the top, and you take from the top.
            //2.The Heap
            //The heap is a large memory area used for dynamic memory allocation.It is unorganized, meaning the CLR must find a free spot to store the data and keep track of where it is.

            #endregion

            #region Question 18: Value Types vs Reference Types
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 18: VALUE TYPES VS REFERENCE TYPES
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write a code example showing how value types and reference types 
            //    behave differently when assigned to another variable.
            //
            // ══════════════════════════════════════════════════════════════════════
            //Reference Types(Class): Assignment copies the pointer to the data on the heap. Both variables reference the same memory location.

            //Value Types(Struct): Assignment copies the actual data to a new location on the stack.The variables are independent.
            #endregion

            #region Question 19: Object in C#
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 19: OBJECT IN C#
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Why is 'object' considered the base type of all types in C#? 
            //    What methods does every type inherit from System.Object?
            //
            // ══════════════════════════════════════════════════════════════════════

            //Unified Type System: C# has a unified type system, meaning both reference types (like classes) and value types (like int, struct, bool) must share a common functional foundation.

            //Universal Storage: It allows you to store any type of data in a variable of type object, which is useful for creating generic containers or handling data of unknown types.

            //Inheritance Hierarchy: Every class in C# automatically inherits from System.Object if it does not explicitly inherit from another class. For value types, they are boxed into an object on the heap when treated as an object.

            #endregion

        }



    }


}