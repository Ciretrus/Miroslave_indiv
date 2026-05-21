using System;
using System.Data;
using Npgsql;

namespace Miroslave_indiv
{
    public static class DBHelper
    {
        // Строка подключения к локальной базе данных
        public static string connString = "Host=localhost;Port=5432;Database=Miroslave;Username=postgres;Password=1234";

        // Метод для получения данных (SELECT)
        public static DataTable GetTable(string sql, params NpgsqlParameter[] parameters)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // Метод для выполнения INSERT, UPDATE, DELETE
        public static void ExecuteNonQuery(string sql, params NpgsqlParameter[] parameters)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Метод для автозаполнения базы данных демонстрационными данными, если справочники пусты
        public static void InitializeDatabase()
        {
            try
            {
                // Проверяем, есть ли данные в таблице групп товаров
                DataTable dt = GetTable("SELECT COUNT(*) FROM goods_groups");
                int count = Convert.ToInt32(dt.Rows[0][0]);
                if (count > 0)
                {
                    // База уже инициализирована
                    return;
                }

                // Сидинг данных (последовательно с учетом внешних ключей)
                // 1. Группы товаров
                ExecuteNonQuery("INSERT INTO goods_groups (id, name) VALUES (1, 'Бумажная продукция'), (2, 'Письменные принадлежности'), (3, 'Офисные инструменты'), (4, 'Папки и архивы') ON CONFLICT DO NOTHING;");
                ExecuteNonQuery("SELECT setval('goods_groups_id_seq', 4);");

                // 2. Товары
                ExecuteNonQuery(@"INSERT INTO goods (id, group_id, name) VALUES 
                    (1, 1, 'Тетрадь А4 96л'),
                    (2, 1, 'Блокнот А5 80л'),
                    (3, 2, 'Ручка шариковая синяя'),
                    (4, 2, 'Карандаш простой HB'),
                    (5, 3, 'Степлер 24/6'),
                    (6, 3, 'Ножницы'),
                    (7, 4, 'Папка-регистратор 75мм')
                    ON CONFLICT DO NOTHING;");
                ExecuteNonQuery("SELECT setval('goods_id_seq', 7);");

                // 3. Поставщики
                ExecuteNonQuery("INSERT INTO suppliers (id, name) VALUES (1, 'ООО КанцЛидер'), (2, 'АО БумагаПлюс'), (3, 'ИП Иванов К.М.') ON CONFLICT DO NOTHING;");
                ExecuteNonQuery("SELECT setval('suppliers_id_seq', 3);");

                // 4. Приходные накладные
                ExecuteNonQuery(@"INSERT INTO receipt_notes (id, supplier_id, note_date) VALUES 
                    (1, 1, '2026-05-01'),
                    (2, 2, '2026-05-05'),
                    (3, 1, '2026-05-10')
                    ON CONFLICT DO NOTHING;");
                ExecuteNonQuery("SELECT setval('receipt_notes_id_seq', 3);");

                // 5. Позиции приходных накладных
                ExecuteNonQuery(@"INSERT INTO receipt_items (id, note_id, good_id, quantity, price) VALUES 
                    (1, 1, 3, 100, 15.00),
                    (2, 1, 1, 50, 60.00),
                    (3, 2, 2, 120, 85.00),
                    (4, 3, 5, 30, 250.00)
                    ON CONFLICT DO NOTHING;");
                ExecuteNonQuery("SELECT setval('receipt_items_id_seq', 4);");

                // 6. Расходные накладные
                ExecuteNonQuery(@"INSERT INTO expense_notes (id, note_date) VALUES 
                    (1, '2026-05-02'),
                    (2, '2026-05-08'),
                    (3, '2026-05-15')
                    ON CONFLICT DO NOTHING;");
                ExecuteNonQuery("SELECT setval('expense_notes_id_seq', 3);");

                // 7. Позиции расходных накладных
                ExecuteNonQuery(@"INSERT INTO expense_items (id, note_id, good_id, quantity, price) VALUES 
                    (1, 1, 3, 20, 25.00),
                    (2, 1, 1, 5, 90.00),
                    (3, 2, 2, 10, 130.00),
                    (4, 3, 5, 2, 350.00)
                    ON CONFLICT DO NOTHING;");
                ExecuteNonQuery("SELECT setval('expense_items_id_seq', 4);");

                // 8. Платежи по приходным накладным
                ExecuteNonQuery(@"INSERT INTO payments (id, receipt_note_id, payment_date, amount) VALUES 
                    (1, 1, '2026-05-02', 2000.00),
                    (2, 1, '2026-05-06', 2500.00),
                    (3, 2, '2026-05-07', 5000.00)
                    ON CONFLICT DO NOTHING;");
                ExecuteNonQuery("SELECT setval('payments_id_seq', 3);");
            }
            catch (Exception ex)
            {
                // Игнорируем ошибку при первом запуске (например, если нет интернета или прав, 
                // но база доступна — выведется сообщение в MainForm при Load)
                Console.WriteLine("Ошибка сидинга базы данных: " + ex.Message);
            }
        }
    }
}