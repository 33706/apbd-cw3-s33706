namespace APBDcw3;

public class Rental
{
    public Person Who { get; set; }
    public Equipment What { get; set; }
    public string RentalDate { get; set; }
    public string DueDate { get; set; }
    public bool OnTime { get; set; }
}