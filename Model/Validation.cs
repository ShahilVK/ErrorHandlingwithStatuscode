using System.ComponentModel.DataAnnotations;

public class Item
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title cannot be empty")]
    public string Title { get; set; }

    public string Description { get; set; }
}
