namespace apbd_s33636_tut09.Models;

public partial class Assignment
{
    public bool IsOverdue(DateTime now)
    {
        return DateTime.Compare(DueDate, now)<0;
    }
}