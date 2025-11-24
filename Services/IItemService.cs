public interface IItemService
{
    List<Item> GetAll();
    Item GetById(int id);
    Item Add(Item item);
    Item Update(Item item);
}
