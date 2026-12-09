using System;
using System.Collections.Generic;
using System.Linq;
using MySql.Data.MySqlClient;

namespace OnlinePizza.Data
{
    /// <summary>Pizzas, categories and toppings: menu, details (US-03..US-05) and admin CRUD (US-14, US-15).</summary>
    public class CatalogRepository
    {
        private const string PizzaSelect = @"SELECT p.*, c.name AS category_name
                                             FROM pizzas p JOIN categories c ON c.category_id = p.category_id ";

        public List<Category> GetCategories()
        {
            var list = new List<Category>();
            using (var c = Db.Open())
            using (var r = Db.Command(c, "SELECT category_id, name FROM categories ORDER BY category_id").ExecuteReader())
                while (r.Read()) list.Add(new Category { CategoryId = Db.Int(r, "category_id"), Name = Db.Str(r, "name") });
            return list;
        }

        /// <summary>Active pizzas for customers; categoryId = 0 means all categories.</summary>
        public List<Pizza> GetActivePizzas(int categoryId = 0)
        {
            var sql = PizzaSelect + "WHERE p.is_active = 1" + (categoryId > 0 ? " AND p.category_id = @cat" : "") + " ORDER BY c.category_id, p.name";
            using (var c = Db.Open())
                return ReadPizzas(Db.Command(c, sql, "@cat", categoryId));
        }

        public List<Pizza> GetAllPizzas()
        {
            using (var c = Db.Open())
                return ReadPizzas(Db.Command(c, PizzaSelect + "ORDER BY p.is_active DESC, c.category_id, p.name"));
        }

        public Pizza GetPizza(int pizzaId)
        {
            using (var c = Db.Open())
                return ReadPizzas(Db.Command(c, PizzaSelect + "WHERE p.pizza_id = @id", "@id", pizzaId)).FirstOrDefault();
        }

        public List<Topping> GetAllToppings(bool activeOnly = true)
        {
            var sql = "SELECT * FROM toppings" + (activeOnly ? " WHERE is_active = 1" : "") + " ORDER BY name";
            using (var c = Db.Open())
                return ReadToppings(Db.Command(c, sql));
        }

        /// <summary>Extra toppings that the customer may add to this pizza.</summary>
        public List<Topping> GetToppingsForPizza(int pizzaId)
        {
            const string sql = @"SELECT t.* FROM toppings t JOIN pizza_toppings pt ON pt.topping_id = t.topping_id
                                 WHERE pt.pizza_id = @id AND t.is_active = 1 ORDER BY t.name";
            using (var c = Db.Open())
                return ReadToppings(Db.Command(c, sql, "@id", pizzaId));
        }

        public List<int> GetToppingIds(int pizzaId)
        {
            var ids = new List<int>();
            using (var c = Db.Open())
            using (var r = Db.Command(c, "SELECT topping_id FROM pizza_toppings WHERE pizza_id=@id", "@id", pizzaId).ExecuteReader())
                while (r.Read()) ids.Add(Db.Int(r, "topping_id"));
            return ids;
        }

        public int InsertPizza(Pizza p, IEnumerable<int> toppingIds)
        {
            using (var c = Db.Open())
            using (var tx = c.BeginTransaction())
            {
                const string sql = @"INSERT INTO pizzas (category_id, name, description, ingredients, price, image_path, is_active)
                                     VALUES (@cat, @n, @d, @i, @p, @img, @act); SELECT LAST_INSERT_ID();";
                var id = Convert.ToInt32(Db.Command(c, tx, sql, "@cat", p.CategoryId, "@n", p.Name, "@d", p.Description,
                    "@i", p.Ingredients, "@p", p.Price, "@img", p.ImagePath, "@act", p.IsActive ? 1 : 0).ExecuteScalar());
                SaveToppings(c, tx, id, toppingIds);
                tx.Commit();
                return id;
            }
        }

        public void UpdatePizza(Pizza p, IEnumerable<int> toppingIds)
        {
            using (var c = Db.Open())
            using (var tx = c.BeginTransaction())
            {
                const string sql = @"UPDATE pizzas SET category_id=@cat, name=@n, description=@d, ingredients=@i, price=@p,
                                     image_path=@img, is_active=@act WHERE pizza_id=@id";
                Db.Command(c, tx, sql, "@cat", p.CategoryId, "@n", p.Name, "@d", p.Description, "@i", p.Ingredients,
                    "@p", p.Price, "@img", p.ImagePath, "@act", p.IsActive ? 1 : 0, "@id", p.PizzaId).ExecuteNonQuery();
                Db.Command(c, tx, "DELETE FROM pizza_toppings WHERE pizza_id=@id", "@id", p.PizzaId).ExecuteNonQuery();
                SaveToppings(c, tx, p.PizzaId, toppingIds);
                tx.Commit();
            }
        }

        /// <summary>Deletes a pizza; if it appears in past orders it is deactivated instead (keeps order history). Returns true if deleted.</summary>
        public bool DeleteOrDeactivatePizza(int pizzaId)
        {
            using (var c = Db.Open())
            {
                var used = Convert.ToInt32(Db.Command(c, "SELECT COUNT(*) FROM order_items WHERE pizza_id=@id", "@id", pizzaId).ExecuteScalar()) > 0;
                if (used)
                {
                    Db.Command(c, "UPDATE pizzas SET is_active=0 WHERE pizza_id=@id", "@id", pizzaId).ExecuteNonQuery();
                    return false;
                }
                Db.Command(c, "DELETE FROM pizzas WHERE pizza_id=@id", "@id", pizzaId).ExecuteNonQuery();
                return true;
            }
        }

        private static void SaveToppings(MySqlConnection c, MySqlTransaction tx, int pizzaId, IEnumerable<int> toppingIds)
        {
            foreach (var tid in (toppingIds ?? Enumerable.Empty<int>()).Distinct())
                Db.Command(c, tx, "INSERT INTO pizza_toppings (pizza_id, topping_id) VALUES (@p, @t)", "@p", pizzaId, "@t", tid).ExecuteNonQuery();
        }

        private static List<Pizza> ReadPizzas(MySqlCommand cmd)
        {
            var list = new List<Pizza>();
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    list.Add(new Pizza
                    {
                        PizzaId = Db.Int(r, "pizza_id"),
                        CategoryId = Db.Int(r, "category_id"),
                        CategoryName = Db.Str(r, "category_name"),
                        Name = Db.Str(r, "name"),
                        Description = Db.Str(r, "description"),
                        Ingredients = Db.Str(r, "ingredients"),
                        Price = Db.Dec(r, "price"),
                        ImagePath = Db.Str(r, "image_path"),
                        IsActive = Db.Bool(r, "is_active")
                    });
            return list;
        }

        private static List<Topping> ReadToppings(MySqlCommand cmd)
        {
            var list = new List<Topping>();
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    list.Add(new Topping { ToppingId = Db.Int(r, "topping_id"), Name = Db.Str(r, "name"), Price = Db.Dec(r, "price"), IsActive = Db.Bool(r, "is_active") });
            return list;
        }
    }
}
