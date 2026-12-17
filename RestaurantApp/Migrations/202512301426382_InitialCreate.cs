namespace RestaurantApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Dishes",
                c => new
                    {
                        DishId = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        MenuId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.DishId)
                .ForeignKey("dbo.Menus", t => t.MenuId, cascadeDelete: true)
                .Index(t => t.MenuId);
            
            CreateTable(
                "dbo.Ingredients",
                c => new
                    {
                        IngredientId = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.IngredientId);
            
            CreateTable(
                "dbo.Menus",
                c => new
                    {
                        MenuId = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        RestaurantId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.MenuId)
                .ForeignKey("dbo.Restaurants", t => t.RestaurantId, cascadeDelete: true)
                .Index(t => t.RestaurantId);
            
            CreateTable(
                "dbo.Restaurants",
                c => new
                    {
                        RestaurantId = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.RestaurantId);
            
            CreateTable(
                "dbo.IngredientDishes",
                c => new
                    {
                        Ingredient_IngredientId = c.Int(nullable: false),
                        Dish_DishId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Ingredient_IngredientId, t.Dish_DishId })
                .ForeignKey("dbo.Ingredients", t => t.Ingredient_IngredientId, cascadeDelete: true)
                .ForeignKey("dbo.Dishes", t => t.Dish_DishId, cascadeDelete: true)
                .Index(t => t.Ingredient_IngredientId)
                .Index(t => t.Dish_DishId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Menus", "RestaurantId", "dbo.Restaurants");
            DropForeignKey("dbo.Dishes", "MenuId", "dbo.Menus");
            DropForeignKey("dbo.IngredientDishes", "Dish_DishId", "dbo.Dishes");
            DropForeignKey("dbo.IngredientDishes", "Ingredient_IngredientId", "dbo.Ingredients");
            DropIndex("dbo.IngredientDishes", new[] { "Dish_DishId" });
            DropIndex("dbo.IngredientDishes", new[] { "Ingredient_IngredientId" });
            DropIndex("dbo.Menus", new[] { "RestaurantId" });
            DropIndex("dbo.Dishes", new[] { "MenuId" });
            DropTable("dbo.IngredientDishes");
            DropTable("dbo.Restaurants");
            DropTable("dbo.Menus");
            DropTable("dbo.Ingredients");
            DropTable("dbo.Dishes");
        }
    }
}
