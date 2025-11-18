-- Insert sample system account
INSERT INTO accounts (id, user_id, account_type, currency, current_balance, available_balance, hold_amount, balance_currency, is_active, created_at)
VALUES 
    ('00000000-0000-0000-0000-000000000001', '00000000-0000-0000-0000-000000000001', 'SYSTEM', 'USD', 0, 0, 0, 'USD', TRUE, NOW());

-- Insert sample user accounts
INSERT INTO accounts (id, user_id, account_type, currency, current_balance, available_balance, hold_amount, balance_currency, is_active, created_at)
VALUES 
    ('11111111-1111-1111-1111-111111111111', '22222222-2222-2222-2222-222222222222', 'USER', 'USD', 1000.00, 1000.00, 0, 'USD', TRUE, NOW()),
    ('33333333-3333-3333-3333-333333333333', '44444444-4444-4444-4444-444444444444', 'USER', 'USD', 500.00, 500.00, 0, 'USD', TRUE, NOW());

-- Insert corresponding account balances
INSERT INTO account_balances (id, account_id, current_balance, available_balance, hold_amount, currency, created_at)
VALUES 
    ('55555555-5555-5555-5555-555555555555', '11111111-1111-1111-1111-111111111111', 1000.00, 1000.00, 0, 'USD', NOW()),
    ('66666666-6666-6666-6666-666666666666', '33333333-3333-3333-3333-333333333333', 500.00, 500.00, 0, 'USD', NOW());
