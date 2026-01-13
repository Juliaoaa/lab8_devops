CREATE TABLE IF NOT EXISTS products (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    price DECIMAL(18,2) NOT NULL,
    quantity INTEGER NOT NULL,
    category VARCHAR(50) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS processed_products (
    id SERIAL PRIMARY KEY,
    original_name VARCHAR(100) NOT NULL,
    processed_name VARCHAR(100) NOT NULL,
    original_price DECIMAL(18,2) NOT NULL,
    processed_price DECIMAL(18,2) NOT NULL,
    original_quantity INTEGER NOT NULL,
    processed_quantity INTEGER NOT NULL,
    category VARCHAR(50) NOT NULL,
    processed_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX IF NOT EXISTS idx_products_category ON products(category);
CREATE INDEX IF NOT EXISTS idx_products_created_at ON products(created_at);
CREATE INDEX IF NOT EXISTS idx_processed_products_category ON processed_products(category);
CREATE INDEX IF NOT EXISTS idx_processed_products_processed_at ON processed_products(processed_at);

DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'products') THEN
        RAISE NOTICE 'Таблица products успешно создана';
    END IF;
    
    IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'processed_products') THEN
        RAISE NOTICE 'Таблица processed_products успешно создана';
    END IF;
END $$;