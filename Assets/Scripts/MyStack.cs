public class MyStack<T>
{
    private StackNode<T> top;
    private int count;

    public void Push(T value)
    {
        StackNode<T> newNode = new(value);

        if (top == null)
        {
            top = newNode;
            count++;
            return;
        }

        newNode.SetNext(top);
        top = newNode;

        count++;
    }

    public T Pop()
    {
        if (top == null)
            throw new System.Exception("Stack vacio");

        T value = top.Value;

        top = top.Next;

        count--;

        return value;
    }

    public T Peek()
    {
        if (top == null)
            throw new System.Exception("Stack vacio");

        return top.Value;
    }

    public void Clear()
    {
        top = null;
        count = 0;
    }

    public int Count => count;
}