namespace CsvProductImport5.Models
{
    public class ImportResult
    {
        public int RowsRead {  get; set; }

        public List<Product> ImportedProducts { get; set; } = new List<Product>();

        public List<String> RejectedRows { get; set; } = new List<string>();
    }
}
