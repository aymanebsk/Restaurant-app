using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;


namespace RestaurantApp
{
    public partial class FormComposeDish : Form
    {
        private AppDbContext context;
        private List<Ingredient> selectedIngredients = new List<Ingredient>();
        public FormComposeDish()
        {
            InitializeComponent();
            context = new AppDbContext();
        }

        private void FormComposeDish_Load(object sender, EventArgs e)
        {
            if (!context.Ingredients.Any())
            {
                context.Ingredients.AddRange(new List<Ingredient>
    {
        new Ingredient { Name = "Tomate" },
        new Ingredient { Name = "Fromage" },
        new Ingredient { Name = "Poulet" }
    });

                context.SaveChanges();
            }

            LoadDishes();
            LoadIngredients();


        }
        private void LoadDishes()
        {
            cbDishes.DataSource = context.Dishes.ToList();
            cbDishes.DisplayMember = "Name";
            cbDishes.ValueMember = "DishId";
        }
        private void LoadIngredients()
        {
            clbIngredients.Items.Clear();

            var ingredients = context.Ingredients.ToList();

            foreach (var ing in ingredients)
            {
                clbIngredients.Items.Add(ing);
            }

            clbIngredients.DisplayMember = "Name";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cbDishes.SelectedItem == null)
            {
                MessageBox.Show("Sélectionnez un plat.");
                return;
            }

            var dish = (Dish)cbDishes.SelectedItem;

            // vider les ingrédients actuels
            dish.Ingredients.Clear();

            foreach (var item in clbIngredients.CheckedItems)
            {
                var ingredient = (Ingredient)item;
                dish.Ingredients.Add(ingredient);
            }

            context.SaveChanges();

            MessageBox.Show("Plat composé avec succès !");
        }

        private void clbIngredients_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        
            
        }

        private void cbDishes_SelectedIndexChanged(object sender, EventArgs e)
        {
            clbIngredients.Items.Clear();

            if (cbDishes.SelectedItem == null)
                return;

            var dish = (Dish)cbDishes.SelectedItem;
            int dishId = dish.DishId;

            var dishLoaded = context.Dishes
                                    .Include(d => d.Ingredients)
                                    .FirstOrDefault(d => d.DishId == dishId);

            var allIngredients = context.Ingredients.ToList();

            foreach (var ing in allIngredients)
            {
                int index = clbIngredients.Items.Add(ing);

                if (dishLoaded != null &&
                    dishLoaded.Ingredients.Any(i => i.IngredientId == ing.IngredientId))
                {
                    clbIngredients.SetItemChecked(index, true);
                }
            }

            clbIngredients.DisplayMember = "Name";
        }


        private void btnAddIngredient_Click(object sender, EventArgs e)
        {
            var f = new FormIngredient();
            f.ShowDialog();

            LoadIngredients();

        }
    }
}
