using System;
using System.Collections.Generic;

// Marker interface
public interface IInventoryItem
{
    int Id { get; }
    string Name { get; }
    int Quantity { get; set; }
}

// Product types
public class ElectronicItem : IInventoryItem
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public int Quantity { get; set; }
    public string Brand { get; private set; }
    public int WarrantyMonths { get; private set; }

    public ElectronicItem(int id, string name, int qty, string brand, int warranty)
    {
        Id = id; Name = name; Quantity = qty;
        Brand = brand; WarrantyMonths = warranty;
    }
}

public class GroceryItem : IInventoryItem
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public int Quantity { get; set; }
    public DateTime ExpiryDate { get; private set; }

    public GroceryItem(int id, string name, int qty, DateTime expiry)
    {
        Id = id; Name = name; Quantity = qty;
        ExpiryDate = expiry;
    }
}

// Custom exceptions
public class DuplicateItemException : Exception
{
    public DuplicateItemException(string msg) : base(msg) { }
}
public class ItemNotFoundException : Exception
{
    public ItemNotFoundException(string msg) : base(msg) { }
}
public class InvalidQuantityException : Exception
{
    public InvalidQuantityException(string msg) : base(msg) { }
}

// Inventory repository
public class InventoryRepository<T> where T : IInventoryItem
{
    private Dictionary<int, T> _items = new Dictionary<int, T>();

    public void AddItem(T item)
    {
        if (_items.ContainsKey(item.Id))
            throw new DuplicateItemException("Item already exists.");
        _items[item.Id] = item;
    }

    public T GetItemById(int id)
    {
        if (!_items.ContainsKey(id))
            throw new ItemNotFoundException("Item not found.");
        return _items[id];
    }

    public void RemoveItem(int id)
    {
        if (!_items.Remove(id))
            throw new ItemNotFoundException("Item not found for removal.");
    }

    public List<T> GetAllItems()
    {
        return new List<T>(_items.Values);
    }

    public void UpdateQuantity(int id, int newQty)
    {
        if (newQty < 0)
            throw new InvalidQuantityException("Quantity cannot be negative.");
        if (!_items.ContainsKey(id))
            throw new ItemNotFoundException("Item not found for update.");

        _items[id].Quantity = newQty;
    }
}

// Manager class
public class WareHouseManager
{
    private InventoryRepository<ElectronicItem> _electronics = new InventoryRepository<ElectronicItem>();
    private InventoryRepository<GroceryItem> _groceries = new InventoryRepository<GroceryItem>();

    public void SeedData()
    {
        _electronics.AddItem(new ElectronicItem(1, "Laptop", 5, "Dell", 24));
        _electronics.AddItem(new ElectronicItem(2, "Smartphone", 10, "Samsung", 12));

        _groceries.AddItem(new GroceryItem(1, "Rice Bag", 20, DateTime.Now.AddMonths(6)));
        _groceries.AddItem(new GroceryItem(2, "Milk", 15, DateTime.Now.AddDays(10)));
    }

    public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
    {
        foreach (var i in repo.GetAllItems())
            Console.WriteLine($"{i.Id} - {i.Name}, Qty: {i.Quantity}");
    }

    public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int qty) where T : IInventoryItem
    {
        try
        {
            var item = repo.GetItemById(id);
            repo.UpdateQuantity(id, item.Quantity + qty);
            Console.WriteLine($"Stock updated for {item.Name}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
    {
        try
        {
            repo.RemoveItem(id);
            Console.WriteLine("Item removed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public InventoryRepository<ElectronicItem> Electronics => _electronics;
    public InventoryRepository<GroceryItem> Groceries => _groceries;
}

class Program
{
    static void Main()
    {
        var wh = new WareHouseManager();
        wh.SeedData();

        Console.WriteLine("Grocery Items:");
        wh.PrintAllItems(wh.Groceries);

        Console.WriteLine("\nElectronic Items:");
        wh.PrintAllItems(wh.Electronics);

        Console.WriteLine("\nTesting exceptions:");
        try { wh.Electronics.AddItem(new ElectronicItem(1, "Tablet", 3, "Apple", 12)); }
        catch (Exception ex) { Console.WriteLine(ex.Message); }

        try { wh.Groceries.RemoveItem(99); }
        catch (Exception ex) { Console.WriteLine(ex.Message); }

        try { wh.Electronics.UpdateQuantity(2, -5); }
        catch (Exception ex) { Console.WriteLine(ex.Message); }
    }
}
