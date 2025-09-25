namespace CodeFirst.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProductRemarksColumnAdded : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Products", "ProductRemarks", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Products", "ProductRemarks");
        }
    }
}
