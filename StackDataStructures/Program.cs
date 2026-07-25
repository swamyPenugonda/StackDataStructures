int[] arr = { 1, 3, 2, 4, 5 };
int[] result = new int[arr.Length];
Stack<int> stack = new Stack<int>();

for (int i = arr.Length - 1; i >= 0; i--)
{
    // Remove smaller or equal elements
    while (stack.Count > 0 && stack.Peek() <= arr[i])
    {
        stack.Pop();
    }

    // Assign Next Greater Element
    if (stack.Count == 0)
        result[i] = -1;
    else
        result[i] = stack.Peek();

    // Push current element
    stack.Push(arr[i]);
}

Console.WriteLine(string.Join(',', result));

Queue<int> queue = new Queue<int>();
queue.Enqueue(1);
queue.Enqueue(2);
queue.Enqueue(3);
queue.Enqueue(4);
queue.Enqueue(5);

queue.Dequeue();
Console.WriteLine(string.Join(',', queue));

Console.WriteLine(string.Join(',', queue));