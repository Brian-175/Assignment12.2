public class Program
{
    static void Main(string[] args)
    {
        var list = new LinkedList<int>();

        list.Add(1);
        list.Add(2);
        list.Add(6);
        list.Add(3);
        list.Add(4);
        list.Add(5);
        list.Add(6);

        Console.WriteLine(list);

        var newList = list.RemoveElements(list.Head, 6);

        Console.WriteLine(list);
    }


}

public class ListNode<T>
{
    public T Data { get; set; }
    public ListNode<T>? Next { get; set; }

    public ListNode(T data)
    {
        Data = data;
        Next = null;
    }
   
}

public class LinkedList<T>
{
    public ListNode<T>? Head { get; set; }

    public void Add(T data)
    {
        var newNode = new ListNode<T>(data);

        if (Head == null)
        {
            Head = newNode;
            return;
        }

        var current = Head;
        while (current.Next != null)
        {
            current = current.Next;
        }

        current.Next = newNode;
    }

    public ListNode<T>? RemoveElements(ListNode<T>? head, T val)
    {
        var comparer = EqualityComparer<T>.Default;

        // Dummy node to simplify deletions
        var dummy = new ListNode<T>(default!);
        dummy.Next = head;

        var current = dummy;

        while (current.Next != null)
        {
            if (comparer.Equals(current.Next.Data, val))
            {
                // Skip matching node
                current.Next = current.Next.Next;
            }
            else
            {
                current = current.Next;
            }
        }

        return dummy.Next;
    }

    public void RemoveElements(T val)
    {
        Head = RemoveElements(Head, val);
    }

    public override string ToString()
    {
        var values = new List<string>();
        var current = Head;

        while (current != null)
        {
            values.Add(current.Data!.ToString()!);
            current = current.Next;
        }

        return string.Join(" -> ", values);
    }


}