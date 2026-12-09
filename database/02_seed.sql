-- =============================================================
-- OnlinePizza – demo seed data (run after 01_schema.sql)
-- Demo accounts:  admin / Admin@123      customer1 / Customer@123
-- Demo orders below are SAMPLE DATA for testing the sales report.
-- =============================================================
USE onlinepizza;

INSERT INTO categories (category_id, name) VALUES (1,'Veg'), (2,'Non-Veg');

INSERT INTO admins (username, full_name, password_hash) VALUES
 ('admin','Store Administrator','PBKDF2-SHA256$50000$M6Dt8PUqe5OHpP161oV68A==$+yKcr3V0VW40FUTJTiyt3+kp6RkBJzTSCJ0c0ykdNMI=');

INSERT INTO customers (full_name, username, email, phone, address, password_hash) VALUES
 ('Nguyen Van A','customer1','customer1@example.com','0905123456','12 Bach Dang, Hai Chau, Da Nang','PBKDF2-SHA256$50000$FEV/mOZseknIVr9ASusIyQ==$bFaD7gBTDTEpGmlDhZ1P4DMN7ifyxHcVeWym6VlhKXg=');

INSERT INTO pizzas (pizza_id, category_id, name, description, ingredients, price, image_path) VALUES
 (1,1,'Margherita','The classic Italian pizza.','Tomato sauce, mozzarella, fresh basil, olive oil',129000,'~/Images/pizzas/margherita.png'),
 (2,1,'Garden Veggie','Loaded with fresh garden vegetables.','Tomato sauce, mozzarella, bell pepper, mushroom, onion, black olive, sweet corn',139000,'~/Images/pizzas/garden-veggie.png'),
 (3,1,'Four Cheese','Rich blend of four cheeses.','Cream sauce, mozzarella, cheddar, parmesan, blue cheese',159000,'~/Images/pizzas/four-cheese.png'),
 (4,1,'Mushroom Truffle','Earthy mushrooms with truffle oil.','Cream sauce, mozzarella, button and shiitake mushroom, truffle oil',169000,'~/Images/pizzas/mushroom-truffle.png'),
 (5,2,'Pepperoni','Spicy pepperoni and melted cheese.','Tomato sauce, mozzarella, pepperoni',149000,'~/Images/pizzas/pepperoni.png'),
 (6,2,'Seafood Deluxe','Shrimp, squid and crab stick.','Tomato sauce, mozzarella, shrimp, squid, crab stick, bell pepper',189000,'~/Images/pizzas/seafood-deluxe.png'),
 (7,2,'BBQ Chicken','Grilled chicken with smoky BBQ sauce.','BBQ sauce, mozzarella, grilled chicken, red onion, coriander',169000,'~/Images/pizzas/bbq-chicken.png'),
 (8,2,'Hawaiian','Ham and sweet pineapple.','Tomato sauce, mozzarella, ham, pineapple',149000,'~/Images/pizzas/hawaiian.png');

INSERT INTO toppings (topping_id, name, price) VALUES
 (1,'Extra cheese',20000),(2,'Mushroom',15000),(3,'Bell pepper',10000),(4,'Black olive',15000),(5,'Sweet corn',10000),
 (6,'Jalapeno',10000),(7,'Pineapple',10000),(8,'Pepperoni',25000),(9,'Bacon',25000),(10,'Shrimp',30000);

-- Veg pizzas: vegetarian toppings only; Non-Veg pizzas: all toppings
INSERT INTO pizza_toppings (pizza_id, topping_id)
 SELECT p.pizza_id, t.topping_id FROM pizzas p CROSS JOIN toppings t
 WHERE p.category_id = 2 OR t.topping_id BETWEEN 1 AND 7;

-- ---------- Sample orders (demo data for the sales report) ----------
INSERT INTO orders (order_id, customer_id, recipient_name, phone, address, note, subtotal, delivery_fee, total, status, created_at, updated_at) VALUES
 (1,1,'Nguyen Van A','0905123456','12 Bach Dang, Hai Chau, Da Nang',NULL,149000,15000,164000,'Delivered','2026-11-03 18:20:00','2026-11-03 19:05:00'),
 (2,1,'Nguyen Van A','0905123456','12 Bach Dang, Hai Chau, Da Nang','Ring the bell twice',298000,15000,313000,'Delivered','2026-11-10 12:05:00','2026-11-10 12:50:00'),
 (3,1,'Nguyen Van A','0905123456','12 Bach Dang, Hai Chau, Da Nang',NULL,219000,15000,234000,'Cancelled','2026-11-18 19:40:00','2026-11-18 19:45:00'),
 (4,1,'Nguyen Van A','0905123456','12 Bach Dang, Hai Chau, Da Nang',NULL,169000,15000,184000,'Pending','2026-11-28 20:10:00','2026-11-28 20:10:00');

INSERT INTO order_items (order_item_id, order_id, pizza_id, pizza_name, base_price, toppings_price, quantity, line_total) VALUES
 (1,1,5,'Pepperoni',149000,0,1,149000),
 (2,2,1,'Margherita',129000,20000,2,298000),
 (3,3,6,'Seafood Deluxe',189000,30000,1,219000),
 (4,4,7,'BBQ Chicken',169000,0,1,169000);

INSERT INTO order_item_toppings (order_item_id, topping_id, topping_name, price) VALUES
 (2,1,'Extra cheese',20000),
 (3,10,'Shrimp',30000);

INSERT INTO payments (order_id, method, status, amount, created_at) VALUES
 (1,'COD','Paid (COD collected)',164000,'2026-11-03 18:20:00'),
 (2,'EWALLET','Paid (simulated)',313000,'2026-11-10 12:05:00'),
 (3,'COD','Cancelled',234000,'2026-11-18 19:40:00'),
 (4,'COD','Unpaid (COD)',184000,'2026-11-28 20:10:00');

INSERT INTO feedback (customer_id, subject, message, created_at) VALUES
 (1,'Great pizza','The Margherita was hot and on time. Please add a spicy option!','2026-11-10 13:30:00');

-- Keep AUTO_INCREMENT after the explicit ids
ALTER TABLE orders AUTO_INCREMENT = 5;
ALTER TABLE order_items AUTO_INCREMENT = 5;
ALTER TABLE pizzas AUTO_INCREMENT = 9;
ALTER TABLE toppings AUTO_INCREMENT = 11;
