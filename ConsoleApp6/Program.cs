#region Q1
// Generic class: class that works with any data type using type parameter
// Why: reuse code, type safety, no casting
class Box<T>
    {
    public T Value;
    }
#endregion


#region Q2
class Container<T>
    {
    private List<T> items = new List<T>();

    public void Add( T item )
        {
        items.Add(item);
        }

    public T Get( int index )
        {
        return items[index];
        }
    }
#endregion


#region Q3
// Multiple type parameters
class Pair<TKey, TValue>
    {
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public Pair( TKey key, TValue value )
        {
        Key = key;
        Value = value;
        }
    }
#endregion


#region Q4
// Generic method
static class SwapHelper
    {
    public static void Swap<T>( ref T a, ref T b )
        {
        T temp = a;
        a = b;
        b = temp;
        }
    }
#endregion


#region Q5
static class MaxHelper
    {
    public static T FindMax<T>( T a, T b ) where T : IComparable<T>
        {
        return a.CompareTo(b) > 0 ? a : b;
        }
    }
#endregion


#region Q6
// Generic interface
interface IRepository<T>
    {
    void Add( T item );
    T Get( int id );
    void Delete( int id );
    }
#endregion


#region Q7
// struct constraint (value types only)
class ValueHolder<T> where T : struct
    {
    public T Data;
    }
#endregion


#region Q8
// class constraint (reference types only)
class RefHolder<T> where T : class
    {
    public T Data;
    }
#endregion


#region Q9
// new() constraint (must have parameterless constructor)
class Factory<T> where T : new()
    {
    public T Create()
        {
        return new T();
        }
    }
#endregion


#region Q10
// Interface constraint
class Service<T> where T : IDisposable
    {
    public void Close( T item )
        {
        item.Dispose();
        }
    }
#endregion


#region Q11
class Animal { }

class Dog : Animal { }

class AnimalService<T> where T : Animal
    {
    public T Create( T animal )
        {
        return animal;
        }
    }
#endregion


#region Q12
// Multiple constraints
class MultiConstraint<T>
    where T : class, IDisposable, new()
    {
    public T Create()
        {
        return new T();
        }
    }
#endregion


#region Q13
// default keyword returns default value of type
// int -> 0 , bool -> false , class -> null
#endregion


#region Q14
class SafeList<T>
    {
    private List<T> items = new List<T>();

    public void Add( T item ) => items.Add(item);

    public T Get( int index )
        {
        if ( index < 0 || index >= items.Count )
            return default;

        return items[index];
        }
    }
#endregion


#region Q15
// Covariance: allows returning more derived types
interface IProducer<out T>
    {
    T Produce();
    }
#endregion


#region Q16
// Contravariance: allows accepting base types
interface IConsumer<in T>
    {
    void Consume( T item );
    }
#endregion


#region Q17
// Covariance (out) -> used for return values
// Contravariance (in) -> used for input parameters
#endregion


#region Q18
// Static members are separate for each generic type
class Counter<T>
    {
    public static int Count;

    public Counter()
        {
        Count++;
        }
    }
#endregion


#region Q19
class BaseRepository<T>
    {
    public void Add( T item ) { }
    }

class UserRepository : BaseRepository<string>
    {
    }
#endregion


#region Q20
class Cache<TKey, TValue>
    {
    class CacheItem
        {
        public TValue Value;
        public DateTime Expiration;
        }

    private Dictionary<TKey, CacheItem> data = new();

    public void Add( TKey key, TValue value, int seconds )
        {
        data[key] = new CacheItem
            {
            Value = value,
            Expiration = DateTime.Now.AddSeconds(seconds)
            };
        }

    public TValue Get( TKey key )
        {
        if ( !data.ContainsKey(key) ) return default;

        var item = data[key];

        if ( DateTime.Now > item.Expiration )
            {
            data.Remove(key);
            return default;
            }

        return item.Value;
        }

    public bool Contains( TKey key )
        {
        return data.ContainsKey(key);
        }

    public void Remove( TKey key )
        {
        data.Remove(key);
        }
    }
#endregion