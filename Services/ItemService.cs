public class ItemService : IItemService
{
    private List<Item> items = new List<Item>()
    {
        new Item { Id = 1, Title = "Book", Description = "Reading Book" },
        new Item { Id = 2, Title = "Pen", Description = "Blue Pen" }
    };

    public List<Item> GetAll() => items;

    public Item GetById(int id)
    {
        return items.FirstOrDefault(x => x.Id == id);
    }

    public Item Add(Item item)
    {
        item.Id = items.Max(x => x.Id) + 1;
        items.Add(item);
        return item;
    }

    public Item Update(Item item)
    {
        var existing = items.FirstOrDefault(x => x.Id == item.Id);
        if (existing == null) return null;

        existing.Title = item.Title;
        existing.Description = item.Description;
        return existing;
    }
}
