namespace FE55332Api.DTOs
{
    public class LeaseDTO
    {
        public int Number { get; set; }

        public DateTime CommencementDate { get; set; }

        public double MonthlyRentAmount { get; set; }

        public string CurrentContractStatus { get; set; } 
    }
}
