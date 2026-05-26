using MVVMBase.Abstractions;
using MVVMBase.Model;
using SQLite;
using System.ComponentModel;

namespace LibraryTen.Samples.Model
{
    public class Product : TableData, IModel
    {
        public Product()
        {
            // this.Id = string.Empty;
            this.Id = Guid.NewGuid().ToString("N");
        }

        // [PrimaryKey/*, AutoIncrement*/]
        [SQLite.PrimaryKey]
        [Bindable(false)]
        public string Id
        {
            get; set;
        }

        public string? Name
        {
            get; set;
        }
        public decimal Price
        {
            get; set;
        }

        public Product? Clone() => this.MemberwiseClone() as Product;

        public (bool IsValid, string? ErrorMessage) Validate()
        {
            //if (string.IsNullOrWhiteSpace(this.Id))
            //{
            //    return (false, $"{nameof(this.Id)} is required.");
            //}
            if (string.IsNullOrWhiteSpace(this.Name))
            {
                return (false, $"{nameof(this.Name)} is required.");
            }
            else if (this.Price <= 0)
            {
                return (false, $"{nameof(this.Price)} should be greater than 0.");
            }
            return (true, null);
        }
    }
}
