using CsvProductImport5.Models;

namespace CsvProductImport5.Services
{
    public class ImportService
    {
        public async Task<ImportResult> ImportAsync(Stream stream, CancellationToken token)
        {
            var result = new ImportResult();

            using var reader = new StreamReader(stream);

            // Skip header
            await reader.ReadLineAsync(token);

            string? line;

            while ((line = await reader.ReadLineAsync(token)) != null)
            {
                token.ThrowIfCancellationRequested();

                result.RowsRead++;

                var values = line.Split(',');

                if (values.Length != 3)
                {
                    result.RejectedRows.Add($"Invalid row: {line}");
                    continue;
                }

                string name = values[0];
                string price = values[1];
                string quantity = values[2];

                if (string.IsNullOrWhiteSpace(name))
                {
                    result.RejectedRows.Add($"Invalid row: {line} - Product name is empty");
                    continue;
                }

                if (!decimal.TryParse(price, out decimal productPrice) || productPrice < 0)
                {
                    result.RejectedRows.Add($"Invalid row: {line} - Invalid price");
                    continue;
                }

                if (!int.TryParse(quantity, out int productQuantity) || productQuantity < 0)
                {
                    result.RejectedRows.Add($"Invalid row: {line} - Invalid quantity");
                    continue;
                }

                var product = new Product
                {
                    Name = name,
                    Price = productPrice,
                    Quantity = productQuantity
                };

                result.ImportedProducts.Add(product);

            }

            return result;
        }
    }
}
