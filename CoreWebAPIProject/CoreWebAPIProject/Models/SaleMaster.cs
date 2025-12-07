namespace CoreWebAPIProject.Models
{
    public class SaleMaster
    {
        public int Id { get; set; }
        public string? CustomerName { get; set; }
        public DateTime SaleDate {  get; set; }
        public ICollection<SaleDetail> saleDetail {  get; set; }= new List<SaleDetail>();
    }
}
