public class StackNode<T>
{
    private T value;
    private StackNode<T> next;

    public StackNode(T value)
    {
        this.value = value;
        next = null;
    }

    public void SetNext(StackNode<T> next)
    {
        this.next = next;
    }

    public T Value => value;
    public StackNode<T> Next => next;
}