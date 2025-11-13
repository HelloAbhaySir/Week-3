//using System;

//class NullOperations
//{
//    public void PerformNullChecks()
//    {
//        // Step 1: Declare a string variable and assign null
//        string username = null;

//        // Step 2: Check using Ternary Operator (? :)
//        string result = (username == null) ? "Username is not available" : username;
//        Console.WriteLine(result);

//        // Step 3: Check using Null-Coalescing Operator (??)
//        Console.WriteLine(username ?? "Username is not available (using ??)");

//        // Step 4: Use Null-Coalescing Assignment Operator (??=)
//        username ??= "DefaultUser";

//        // Step 5: Print the updated value of username
//        Console.WriteLine("Updated username: " + username);
//    }
//}

//class Program2
//{
//    static void Main(string[] args)
//    {
//        NullOperations nullOps = new NullOperations();
//        nullOps.PerformNullChecks();
//    }
//}
