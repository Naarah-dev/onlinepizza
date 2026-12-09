-- =============================================================
-- OnlinePizza – database schema (MySQL 8 / MariaDB 10.4+, XAMPP)
-- Run first. Creates database `onlinepizza` and all tables.
-- =============================================================
DROP DATABASE IF EXISTS onlinepizza;
CREATE DATABASE onlinepizza CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE onlinepizza;

CREATE TABLE customers (
  customer_id    INT AUTO_INCREMENT PRIMARY KEY,
  full_name      VARCHAR(100) NOT NULL,
  username       VARCHAR(30)  NOT NULL,
  email          VARCHAR(100) NOT NULL,
  phone          VARCHAR(15)  NOT NULL,
  address        VARCHAR(255) NOT NULL,
  password_hash  VARCHAR(255) NOT NULL,
  created_at     DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_customers_username (username),
  UNIQUE KEY uq_customers_email (email)
) ENGINE=InnoDB;

CREATE TABLE admins (
  admin_id       INT AUTO_INCREMENT PRIMARY KEY,
  username       VARCHAR(30)  NOT NULL,
  full_name      VARCHAR(100) NOT NULL,
  password_hash  VARCHAR(255) NOT NULL,
  created_at     DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_admins_username (username)
) ENGINE=InnoDB;

CREATE TABLE categories (
  category_id    INT AUTO_INCREMENT PRIMARY KEY,
  name           VARCHAR(50) NOT NULL,
  UNIQUE KEY uq_categories_name (name)
) ENGINE=InnoDB;

CREATE TABLE pizzas (
  pizza_id       INT AUTO_INCREMENT PRIMARY KEY,
  category_id    INT           NOT NULL,
  name           VARCHAR(100)  NOT NULL,
  description    VARCHAR(500)  NULL,
  ingredients    VARCHAR(500)  NOT NULL,
  price          DECIMAL(12,0) NOT NULL,
  image_path     VARCHAR(255)  NULL,
  is_active      TINYINT(1)    NOT NULL DEFAULT 1,
  created_at     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT fk_pizzas_category FOREIGN KEY (category_id) REFERENCES categories(category_id),
  CONSTRAINT ck_pizzas_price CHECK (price > 0)
) ENGINE=InnoDB;

CREATE TABLE toppings (
  topping_id     INT AUTO_INCREMENT PRIMARY KEY,
  name           VARCHAR(60)   NOT NULL,
  price          DECIMAL(12,0) NOT NULL,
  is_active      TINYINT(1)    NOT NULL DEFAULT 1,
  UNIQUE KEY uq_toppings_name (name),
  CONSTRAINT ck_toppings_price CHECK (price >= 0)
) ENGINE=InnoDB;

-- Extra toppings that may be added to each pizza
CREATE TABLE pizza_toppings (
  pizza_id       INT NOT NULL,
  topping_id     INT NOT NULL,
  PRIMARY KEY (pizza_id, topping_id),
  CONSTRAINT fk_pt_pizza   FOREIGN KEY (pizza_id)   REFERENCES pizzas(pizza_id)   ON DELETE CASCADE,
  CONSTRAINT fk_pt_topping FOREIGN KEY (topping_id) REFERENCES toppings(topping_id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE orders (
  order_id       INT AUTO_INCREMENT PRIMARY KEY,
  customer_id    INT           NOT NULL,
  recipient_name VARCHAR(100)  NOT NULL,
  phone          VARCHAR(15)   NOT NULL,
  address        VARCHAR(255)  NOT NULL,
  note           VARCHAR(500)  NULL,
  subtotal       DECIMAL(12,0) NOT NULL,
  delivery_fee   DECIMAL(12,0) NOT NULL DEFAULT 0,
  total          DECIMAL(12,0) NOT NULL,
  status         VARCHAR(20)   NOT NULL DEFAULT 'Pending',
  created_at     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT fk_orders_customer FOREIGN KEY (customer_id) REFERENCES customers(customer_id),
  KEY ix_orders_created (created_at),
  KEY ix_orders_status (status)
) ENGINE=InnoDB;

CREATE TABLE order_items (
  order_item_id  INT AUTO_INCREMENT PRIMARY KEY,
  order_id       INT           NOT NULL,
  pizza_id       INT           NOT NULL,
  pizza_name     VARCHAR(100)  NOT NULL,
  base_price     DECIMAL(12,0) NOT NULL,
  toppings_price DECIMAL(12,0) NOT NULL DEFAULT 0,
  quantity       INT           NOT NULL,
  line_total     DECIMAL(12,0) NOT NULL,
  CONSTRAINT fk_items_order FOREIGN KEY (order_id) REFERENCES orders(order_id) ON DELETE CASCADE,
  CONSTRAINT fk_items_pizza FOREIGN KEY (pizza_id) REFERENCES pizzas(pizza_id),
  CONSTRAINT ck_items_qty CHECK (quantity BETWEEN 1 AND 20)
) ENGINE=InnoDB;

CREATE TABLE order_item_toppings (
  order_item_id  INT           NOT NULL,
  topping_id     INT           NOT NULL,
  topping_name   VARCHAR(60)   NOT NULL,
  price          DECIMAL(12,0) NOT NULL,
  PRIMARY KEY (order_item_id, topping_id),
  CONSTRAINT fk_oit_item    FOREIGN KEY (order_item_id) REFERENCES order_items(order_item_id) ON DELETE CASCADE,
  CONSTRAINT fk_oit_topping FOREIGN KEY (topping_id)    REFERENCES toppings(topping_id)
) ENGINE=InnoDB;

CREATE TABLE payments (
  payment_id     INT AUTO_INCREMENT PRIMARY KEY,
  order_id       INT           NOT NULL,
  method         VARCHAR(20)   NOT NULL,   -- COD, EWALLET, CARD, BANK
  status         VARCHAR(30)   NOT NULL,   -- Unpaid (COD), Paid (simulated)
  amount         DECIMAL(12,0) NOT NULL,
  created_at     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_payments_order (order_id),
  CONSTRAINT fk_payments_order FOREIGN KEY (order_id) REFERENCES orders(order_id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE feedback (
  feedback_id    INT AUTO_INCREMENT PRIMARY KEY,
  customer_id    INT           NOT NULL,
  subject        VARCHAR(150)  NULL,
  message        VARCHAR(1000) NOT NULL,
  created_at     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT fk_feedback_customer FOREIGN KEY (customer_id) REFERENCES customers(customer_id)
) ENGINE=InnoDB;
