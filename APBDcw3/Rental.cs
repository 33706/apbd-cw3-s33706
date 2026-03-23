namespace APBDcw3;

public class Rental
{
    public Person Who { get; set; }
    public Equipment What { get; set; }
    public string RentalDate { get; set; }
    public string DueDate { get; set; }
    public string ReturnDate { get; set; }
    public bool OnTime { get; set; }

    public Rental(Person Who, Equipment What, string RentalDate, string DueDate,  string ReturnDate, bool OnTime)
    {
        this.Who = Who;
        this.What = What;
        this.RentalDate = RentalDate;
        this.DueDate = DueDate;
        this.ReturnDate = ReturnDate;
        {
            string[] splitDueDate = DueDate.Split('.');
            string[] splitReturnDate = ReturnDate.Split('.');
            if (int.Parse(splitDueDate[0]) < int.Parse(splitReturnDate[0]))
            {
                this.OnTime = false;
                
            } else if (int.Parse(splitDueDate[1]) < int.Parse(splitReturnDate[1]))
            {
                this.OnTime = false;
                
            } else if (int.Parse(splitDueDate[2]) < int.Parse(splitReturnDate[2]))
            {
                this.OnTime = false;
            } else this.OnTime = true;
        }
    }
}