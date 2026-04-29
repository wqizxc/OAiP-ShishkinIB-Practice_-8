using System;
using System.Collections;
using System.Collections.Generic;
using EnergyCompany.Models;

namespace EnergyCompany.Collections
{

    public class MyList<T> : IEnumerable<T> where T : IComparable<T>
    {
        private T[] items;       
        private int count;       
        private int capacity;    

        public MyList(int initialCapacity = 4)
        {
            if (initialCapacity <= 0)
                throw new ArgumentException("Ёмкость должна быть положительным числом");

            capacity = initialCapacity;
            count = 0;
            items = new T[capacity];
        }

        public int Count => count;

        public T this[int index]
        {
            get
            {
                ValidateIndex(index);
                return items[index];
            }
            set
            {
                ValidateIndex(index);
                items[index] = value;
            }
        }

        public void Add(T item)
        {
            EnsureCapacity();
            items[count] = item;
            count++;
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > count)
                throw new ArgumentOutOfRangeException(nameof(index),
                    $"Индекс {index} вне диапазона [0, {count}]");

            EnsureCapacity();

            for (int i = count; i > index; i--)
            {
                items[i] = items[i - 1];
            }

            items[index] = item;
            count++;
        }

        public void AddRange(MyList<T> otherList)
        {
            if (otherList == null)
                throw new ArgumentNullException(nameof(otherList));

            for (int i = 0; i < otherList.count; i++)
            {
                Add(otherList.items[i]);
            }
        }

        public void InsertRange(int index, MyList<T> otherList)
        {
            if (otherList == null)
                throw new ArgumentNullException(nameof(otherList));

            if (index < 0 || index > count)
                throw new ArgumentOutOfRangeException(nameof(index));

            for (int i = 0; i < otherList.count; i++)
            {
                Insert(index + i, otherList.items[i]);
            }
        }

        public void RemoveAt(int index)
        {
            ValidateIndex(index);

            for (int i = index; i < count - 1; i++)
            {
                items[i] = items[i + 1];
            }

            count--;
            items[count] = default(T);
        }
        public void RemoveLast()
        {
            if (count == 0)
                throw new InvalidOperationException("Список пуст");

            count--;
            items[count] = default(T);
        }

        public void RemoveRange(int startIndex, int endIndex)
        {
            if (startIndex < 0 || endIndex >= count || startIndex > endIndex)
                throw new ArgumentOutOfRangeException("Некорректный диапазон");

            int rangeLength = endIndex - startIndex + 1;

            for (int i = startIndex; i < count - rangeLength; i++)
            {
                items[i] = items[i + rangeLength];
            }

            for (int i = count - rangeLength; i < count; i++)
            {
                items[i] = default(T);
            }

            count -= rangeLength;
        }

        public void Clear()
        {
            items = new T[capacity];
            count = 0;
        }

        public T Get(int index)
        {
            ValidateIndex(index);
            return items[index];
        }

        public void Print()
        {
            if (count == 0)
            {
                Console.WriteLine("Список пуст");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"[{i}] {items[i]}");
            }
        }

        public T Find(Predicate<T> match)
        {
            if (match == null)
                throw new ArgumentNullException(nameof(match));

            for (int i = 0; i < count; i++)
            {
                if (match(items[i]))
                    return items[i];
            }

            return default(T);
        }

        public void EnsureCapacity()
        {
            if (count >= capacity)
            {
                capacity *= 2;
                T[] newItems = new T[capacity];
                Array.Copy(items, newItems, count);
                items = newItems;
            }
        }

        public void Sort(int index)
        {
            if (count <= 1) return;

            bool ascending = (index == 1);

            for (int i = 0; i < count - 1; i++)
            {
                for (int j = 0; j < count - i - 1; j++)
                {
                    int comparison = items[j].CompareTo(items[j + 1]);

                    bool shouldSwap = ascending ? (comparison > 0) : (comparison < 0);

                    if (shouldSwap)
                    {
                        T temp = items[j];
                        items[j] = items[j + 1];
                        items[j + 1] = temp;
                    }
                }
            }
        }

        public void Reverse()
        {
            for (int i = 0; i < count / 2; i++)
            {
                T temp = items[i];
                items[i] = items[count - i - 1];
                items[count - i - 1] = temp;
            }
        }

        public void Distinct()
        {
            if (count <= 1) return;

            MyList<T> uniqueItems = new MyList<T>(count);

            for (int i = 0; i < count; i++)
            {
                bool isDuplicate = false;

                for (int j = 0; j < uniqueItems.count; j++)
                {
                    if (items[i].Equals(uniqueItems.items[j]))
                    {
                        isDuplicate = true;
                        break;
                    }
                }

                if (!isDuplicate)
                {
                    uniqueItems.Add(items[i]);
                }
            }

            items = uniqueItems.items;
            count = uniqueItems.count;
            capacity = uniqueItems.capacity;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < count; i++)
            {
                yield return items[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #region Private Methods

        private void ValidateIndex(int index)
        {
            if (index < 0 || index >= count)
                throw new ArgumentOutOfRangeException(nameof(index),
                    $"Индекс {index} вне диапазона [0, {count - 1}]");
        }

        #endregion
    }
}