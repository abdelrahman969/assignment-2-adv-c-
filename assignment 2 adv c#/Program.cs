


//---------------------------------------------------------------- Question 1-------------------------------------------------------------

//using System;
//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("Enter size of array and number of queries (N Q):");
//        string[] input = Console.ReadLine().Split();
//        int N = int.Parse(input[0]);
//        int Q = int.Parse(input[1]);

//        Console.WriteLine("Enter the array elements:");
//        int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

//        for (int i = 0; i < Q; i++)
//        {
//            Console.WriteLine($"Enter query {i + 1} (X):");
//            int X = int.Parse(Console.ReadLine());
//            int count = 0;
//            foreach (int num in arr)
//            {
//                if (num > X) count++;
//            }
//            Console.WriteLine(count);
//        }
//    }
//}



//---------------------------------------------------------------- Question 2-------------------------------------------------------------


//using System;
//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("Enter size of array (N):");
//        int N = int.Parse(Console.ReadLine());

//        Console.WriteLine("Enter the array elements:");
//        int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

//        bool isPalindrome = true;
//        for (int i = 0; i < N / 2; i++)
//        {
//            if (arr[i] != arr[N - 1 - i])
//            {
//                isPalindrome = false;
//                break;
//            }
//        }

//        Console.WriteLine(isPalindrome ? "YES" : "NO");
//    }
//}



//---------------------------------------------------------------- Question 3-------------------------------------------------------------


//using System;
//using System.Collections.Generic;
//class Program
//{
//    static void ReverseQueue(Queue<int> queue)
//    {
//        Stack<int> stack = new Stack<int>();
//        while (queue.Count > 0)
//        {
//            stack.Push(queue.Dequeue());
//        }
//        while (stack.Count > 0)
//        {
//            queue.Enqueue(stack.Pop());
//        }
//    }

//    static void Main()
//    {
//        Console.WriteLine("Enter the queue elements (space-separated integers):");
//        int[] input = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
//        Queue<int> queue = new Queue<int>();
//        foreach (int num in input)
//        {
//            queue.Enqueue(num);
//        }

//        ReverseQueue(queue);
//        Console.WriteLine("Reversed queue:");
//        Console.WriteLine(string.Join(" ", queue));
//    }
//}





//---------------------------------------------------------------- Question 4-------------------------------------------------------------

//using System;
//using System.Collections.Generic;

//class Program
//{
//    static bool IsBalanced(string s)
//    {
//        Stack<char> stack = new Stack<char>();
//        foreach (char c in s)
//        {
//            if (c == '(' || c == '{' || c == '[')
//            {
//                stack.Push(c);
//            }
//            else if (c == ')' || c == '}' || c == ']')
//            {
//                if (stack.Count == 0) return false;
//                char top = stack.Pop();
//                if ((c == ')' && top != '(') ||
//                    (c == '}' && top != '{') ||
//                    (c == ']' && top != '['))
//                {
//                    return false;
//                }
//            }
//        }
//        return stack.Count == 0;
//    }

//    static void Main()
//    {
//        Console.WriteLine("Enter the parentheses string:");
//        string input = Console.ReadLine();
//        Console.WriteLine(IsBalanced(input) ? "Balanced" : "Not Balanced");
//    }
//}



//---------------------------------------------------------------- Question 5-------------------------------------------------------------

//using System;
//using System.Linq;

//class Program
//{
//    static int[] RemoveDuplicates(int[] arr)
//    {
//        return arr.Distinct().ToArray();
//    }

//    static void Main()
//    {
//        Console.WriteLine("Enter the array elements (space-separated integers):");
//        int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
//        int[] result = RemoveDuplicates(arr);
//        Console.WriteLine("Array after removing duplicates:");
//        Console.WriteLine(string.Join(" ", result));
//    }
//}



//---------------------------------------------------------------- Question 6-------------------------------------------------------------
//using System;
//using System.Collections;

//class Program
//{
//    static ArrayList RemoveOddNumbers(ArrayList list)
//    {
//        ArrayList result = new ArrayList();
//        foreach (int num in list)
//        {
//            if (num % 2 == 0)
//            {
//                result.Add(num);
//            }
//        }
//        return result;
//    }

//    static void Main()
//    {
//        Console.WriteLine("Enter the array elements (space-separated integers):");
//        int[] input = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
//        ArrayList list = new ArrayList();
//        foreach (int num in input)
//        {
//            list.Add(num);
//        }

//        ArrayList result = RemoveOddNumbers(list);
//        Console.WriteLine("Array after removing odd numbers:");
//        Console.WriteLine(string.Join(" ", result.ToArray()));
//    }
//}





//---------------------------------------------------------------- Question 7-------------------------------------------------------------

//using System;
//using System.Collections;

//class Program
//{
//    static void Main()
//    {
//        Queue queue = new Queue();
//        Console.WriteLine("Enter an integer:");
//        int intInput = int.Parse(Console.ReadLine());
//        queue.Enqueue(intInput);

//        Console.WriteLine("Enter a string:");
//        string strInput = Console.ReadLine();
//        queue.Enqueue(strInput);

//        Console.WriteLine("Enter a double:");
//        double doubleInput = double.Parse(Console.ReadLine());
//        queue.Enqueue(doubleInput);

//        Console.WriteLine("Queue contents:");
//        foreach (var item in queue)
//        {
//            Console.WriteLine(item);
//        }
//    }
//}


//---------------------------------------------------------------- Question 8-------------------------------------------------------------

//using System;
//using System.Collections.Generic;

//class Program
//{
//    static List<int> FindIntersection(int[] arr1, int[] arr2)
//    {
//        Dictionary<int, int> freq1 = new Dictionary<int, int>();
//        List<int> result = new List<int>();

//        foreach (int num in arr1)
//        {
//            freq1[num] = freq1.ContainsKey(num) ? freq1[num] + 1 : 1;
//        }

//        foreach (int num in arr2)
//        {
//            if (freq1.ContainsKey(num) && freq1[num] > 0)
//            {
//                result.Add(num);
//                freq1[num]--;
//            }
//        }

//        return result;
//    }

//    static void Main()
//    {
//        Console.WriteLine("Enter sizes of two arrays (N M):");
//        string[] input = Console.ReadLine().Split();
//        int N = int.Parse(input[0]);
//        int M = int.Parse(input[1]);

//        Console.WriteLine("Enter first array elements:");
//        int[] arr1 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

//        Console.WriteLine("Enter second array elements:");
//        int[] arr2 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

//        List<int> result = FindIntersection(arr1, arr2);
//        Console.WriteLine("Intersection:");
//        Console.WriteLine($"[{string.Join(",", result)}]");
//    }
//}

//---------------------------------------------------------------- Question 9-------------------------------------------------------------
//using System;
//using System.Collections.Generic;

//class Program
//{
//    static List<int> FindIntersection(int[] arr1, int[] arr2)
//    {
//        Dictionary<int, int> freq1 = new Dictionary<int, int>();
//        List<int> result = new List<int>();

//        foreach (int num in arr1)
//        {
//            freq1[num] = freq1.ContainsKey(num) ? freq1[num] + 1 : 1;
//        }

//        foreach (int num in arr2)
//        {
//            if (freq1.ContainsKey(num) && freq1[num] > 0)
//            {
//                result.Add(num);
//                freq1[num]--;
//            }
//        }

//        return result;
//    }

//    static void Main()
//    {
//        Console.WriteLine("Enter sizes of two arrays (N M):");
//        string[] input = Console.ReadLine().Split();
//        int N = int.Parse(input[0]);
//        int M = int.Parse(input[1]);

//        Console.WriteLine("Enter first array elements:");
//        int[] arr1 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

//        Console.WriteLine("Enter second array elements:");
//        int[] arr2 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

//        List<int> result = FindIntersection(arr1, arr2);
//        Console.WriteLine("Intersection:");
//        Console.WriteLine($"[{string.Join(",", result)}]");
//    }
//}


//---------------------------------------------------------------- Question 10-------------------------------------------------------------

//using System;
//using System.Collections.Generic;

//class Program
//{
//    static List<int> FindSubarrayWithSum(int[] arr, int target)
//    {
//        int currSum = 0, start = 0;
//        for (int end = 0; end < arr.Length; end++)
//        {
//            currSum += arr[end];

//            while (currSum > target && start <= end)
//            {
//                currSum -= arr[start];
//                start++;
//            }

//            if (currSum == target)
//            {
//                List<int> result = new List<int>();
//                for (int i = start; i <= end; i++)
//                {
//                    result.Add(arr[i]);
//                }
//                return result;
//            }
//        }
//        return new List<int>();
//    }

//    static void Main()
//    {
//        Console.WriteLine("Enter the array elements (space-separated integers):");
//        int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

//        Console.WriteLine("Enter the target sum:");
//        int target = int.Parse(Console.ReadLine());

//        List<int> result = FindSubarrayWithSum(arr, target);
//        Console.WriteLine("Contiguous sublist with target sum:");
//        Console.WriteLine($"[{string.Join(", ", result)}]");
//    }
//}

//---------------------------------------------------------------- Question 11-------------------------------------------------------------
//using System;
//using System.Collections.Generic;

//class Program
//{
//    static Queue<int> ReverseFirstK(Queue<int> queue, int K)
//    {
//        Stack<int> stack = new Stack<int>();
//        Queue<int> tempQueue = new Queue<int>();

//        for (int i = 0; i < K && queue.Count > 0; i++)
//        {
//            stack.Push(queue.Dequeue());
//        }

//        while (queue.Count > 0)
//        {
//            tempQueue.Enqueue(queue.Dequeue());
//        }

//        while (stack.Count > 0)
//        {
//            queue.Enqueue(stack.Pop());
//        }

//        while (tempQueue.Count > 0)
//        {
//            queue.Enqueue(tempQueue.Dequeue());
//        }

//        return queue;
//    }

//    static void Main()
//    {
//        Console.WriteLine("Enter the queue elements (space-separated integers):");
//        int[] input = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

//        Console.WriteLine("Enter the value of K:");
//        int K = int.Parse(Console.ReadLine());

//        Queue<int> queue = new Queue<int>();
//        foreach (int num in input)
//        {
//            queue.Enqueue(num);
//        }

//        queue = ReverseFirstK(queue, K);
//        Console.WriteLine("Queue after reversing first K elements:");
//        Console.WriteLine($"[{string.Join(" , ", queue)}]");
//    }
//}