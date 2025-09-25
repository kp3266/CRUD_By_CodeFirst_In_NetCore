using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace CodeFirst.Models
{
    public class Products
    {
        /// <summary>
        /// Gets or sets the unique identifier for the product.
        /// </summary>
        [Key]
        public int ProductId { get; set; }

        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        [Required(ErrorMessage = "Product name is required")]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        /// <summary>
        /// Gets or sets the price of the product.
        /// </summary>
        [Required(ErrorMessage = "Product Price is required")]
        [Display(Name = "Product Price")]
        public decimal ProductPrice { get; set; }

        /// <summary>
        /// Gets or sets the quantity of the product available.
        /// </summary>
        [Required(ErrorMessage = "Product Quantity is required")]
        [Display(Name = "Product Quantity")]
        public int ProductQuantity { get; set; }

        /// <summary>
        /// Gets or sets any additional remarks about the product.
        /// </summary>
        [Display(Name = "Product Remarks")]
        public string ProductRemarks { get; set; }
    }

    public class EFCodeFirstEntities : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the EFCodeFirstEntities class.
        /// </summary>
        public DbSet<Products> products { get; set; }
    }
}