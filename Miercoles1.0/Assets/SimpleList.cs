using System;

public class SimpleList<T> : ISimpleList<T>
{
    private T[] items;
    private int count;

    public SimpleList()
    {
        items = new T[4];
        count = 0;
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= count) throw new IndexOutOfRangeException();
            return items[index];
        }
        set
        {
            if (index < 0 || index >= count) throw new IndexOutOfRangeException();
            items[index] = value;
        }
    }

    public int Count => count;

    public void Add(T item)
    {
        EnsureCapacity();
        items[count++] = item;
    }

    public void AddRange(T[] collection)
    {
        foreach (T item in collection)
        {
            Add(item);
        }
    }

    // Ahora Remove ignora 'item' y elimina el último elemento
    public bool Remove(T item)
    {
        if (count == 0)
            return false;

        items[count - 1] = default;
        count--;
        return true;
    }

    public void Clear()
    {
        for (int i = 0; i < count; i++)
            items[i] = default;
        count = 0;
    }

    private void EnsureCapacity()
    {
        if (count >= items.Length)
        {
            T[] newItems = new T[items.Length * 2];
            for (int i = 0; i < items.Length; i++)
                newItems[i] = items[i];
            items = newItems;
        }
    }

    public T[] ToArray()
    {
        T[] result = new T[count];
        for (int i = 0; i < count; i++)
            result[i] = items[i];
        return result;
    }

    public override string ToString()
    {
        if (count == 0) return "[]";
        string result = "[" + items[0]?.ToString();
        for (int i = 1; i < count; i++)
            result += ", " + items[i]?.ToString();
        return result + "]";
    }
}
