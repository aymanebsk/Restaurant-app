namespace RestaurantApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateSchema : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Dishes", "Restaurant", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Dishes", "Restaurant");
        }
    }
}
