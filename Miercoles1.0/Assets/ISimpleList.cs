public interface ISimpleList<T>
{
    T this[int index] { get; set; }
    int Count { get; }
    void Add(T item);
    void AddRange(T[] collection);
    bool Remove(T item);
    void Clear();
    T[] ToArray();
}
