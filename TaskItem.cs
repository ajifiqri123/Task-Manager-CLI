public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;  // FIX: no null
    public bool IsCompleted { get; set; }

    public void MarkComplete()
    {
        IsCompleted = true;
    }

    public override string ToString()
    {
        return $"{Id}. {Title} - {(IsCompleted ? "Done" : "Pending")}";
    }
}