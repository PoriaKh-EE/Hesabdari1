using Microsoft.Data.Sqlite;
using System.IO;
using Hesabdari1.Models;
using System;
using System.ComponentModel;


namespace Hesabdari1
{
    public static class Database
    {
        private static string dbPath = "data.db";
        private static string connectionString = $"Data Source={dbPath};";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }

        public static void Initialize()
        {
            if (!File.Exists(dbPath))
            {
                File.Create(dbPath).Dispose();
            }

            using (var conn = GetConnection())
            {
                conn.Open();

                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Persons (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Phone TEXT,
                        Email TEXT,
                        Address TEXT,
                        Notes TEXT
                    );

                    CREATE TABLE IF NOT EXISTS Transactions (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        PersonId INTEGER NOT NULL,
                        Date TEXT NOT NULL,
                        Type TEXT NOT NULL,         -- بدهی / بستانکاری
                        Amount REAL NOT NULL,
                        Currency TEXT NOT NULL,     -- تومان / دلار / طلا
                        Description TEXT,
                        FOREIGN KEY(PersonId) REFERENCES Persons(Id) ON DELETE CASCADE
                    );
                ";
                var result = cmd.ExecuteNonQuery();

                

                // System.Diagnostics.Debug.WriteLine($"YAAA {result}");
            }


        }

        public static void AddPerson(Person person)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Persons (Name, Phone, Address, Notes) VALUES (@Name, @Phone, @Address, @Notes)";
                cmd.Parameters.AddWithValue("@Name", person.Name);
                cmd.Parameters.AddWithValue("@Phone", person.Phone);
                cmd.Parameters.AddWithValue("@Address", person.Address);
                cmd.Parameters.AddWithValue("@Notes", person.Notes);

                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        throw new Exception("افزودن انجام نشد.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"AddPerson Error: {ex.Message}");
                    throw;
                }
                

            }
        }

        public static Person[] GetPersons()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, Name, Phone, Address, Notes FROM Persons";

                using (var reader = cmd.ExecuteReader())
                {
                    var persons = new List<Person>();
                    while (reader.Read())
                    {
                        var person = new Person
                        {
                            Name = reader.GetString(1),
                            Phone = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Address = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Notes = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            Id = reader.GetInt32(0)
                        };
                        persons.Add(person);
                    }
                    return persons.ToArray();
                }
            }
        }

        public static Person GetPersonById(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, Name, Phone, Address, Notes FROM Persons WHERE Id = @Id";
                cmd.Parameters.AddWithValue("@Id", id); // Safely bind parameter

                using (var reader = cmd.ExecuteReader())
                {
                    var person = new Person();
                    if (reader.Read())
                    {
                        person = new Person
                        {
                            Name = reader.GetString(1),
                            Phone = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Address = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Notes = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            Id = reader.GetInt32(0)
                        };
                    }
                    return person;
                }
            }
        }

        public static bool EditPersonByID(Person person, int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    var cmd = conn.CreateCommand();
                    cmd.CommandText = "UPDATE Persons SET Name = @Name, Phone = @Phone, Address = @Address, Notes = @Notes WHERE Id = @Id";
                    cmd.Transaction = transaction;

                    // Safely bind parameters
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Name", person.Name);
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(person.Phone) ? DBNull.Value : person.Phone);
                    cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(person.Address) ? DBNull.Value : person.Address);
                    cmd.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(person.Notes) ? DBNull.Value : person.Notes);

                    try
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();
                        transaction.Commit(); // Commit if update is successful

                        return rowsAffected > 0; // Return true if a row was updated
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback(); // Undo changes on error
                        Console.WriteLine($"Error updating person: {ex.Message}");
                        return false;
                    }
                }
            }
        }


        public static bool WipePersons()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. First delete all transactions to avoid FK violations
                        var deleteTransactionsCmd = conn.CreateCommand();
                        deleteTransactionsCmd.CommandText = "DELETE FROM Transactions";
                        deleteTransactionsCmd.Transaction = transaction;
                        deleteTransactionsCmd.ExecuteNonQuery();

                        // 2. Then delete all persons
                        var deletePersonsCmd = conn.CreateCommand();
                        deletePersonsCmd.CommandText = "DELETE FROM Persons";
                        deletePersonsCmd.Transaction = transaction;
                        int personsDeleted = deletePersonsCmd.ExecuteNonQuery();

                        transaction.Commit();
                        return personsDeleted > 0; // Returns true if any persons were deleted
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        // Consider using proper logging instead of Console.WriteLine
                        Console.WriteLine($"Database wipe failed: {ex.Message}");
                        return false;
                    }
                }
            }
        }

        public static bool DropPersonById(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. First delete all transactions (FK constraint)
                        var deleteTransactionsCmd = conn.CreateCommand();
                        deleteTransactionsCmd.CommandText = "DELETE FROM Transactions WHERE PersonId = @PersonId";
                        deleteTransactionsCmd.Transaction = transaction;
                        deleteTransactionsCmd.Parameters.AddWithValue("@PersonId", id);
                        deleteTransactionsCmd.ExecuteNonQuery();

                        // 2. Then delete the person
                        var deletePersonCmd = conn.CreateCommand();
                        deletePersonCmd.CommandText = "DELETE FROM Persons WHERE Id = @Id";
                        deletePersonCmd.Transaction = transaction;
                        deletePersonCmd.Parameters.AddWithValue("@Id", id);
                        int rowsAffected = deletePersonCmd.ExecuteNonQuery();

                        transaction.Commit(); // All-or-nothing commit
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Error: {ex.Message}");
                        return false;
                    }
                }
            }
        }

        public static bool AddTransaction(Transaction transaction)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Transactions (PersonId, Date, Type, Amount, Currency, Description) VALUES (@PersonId, @Date, @Type, @Amount, @Currency, @Description)";
                cmd.Parameters.AddWithValue("@PersonId", transaction.PersonId);
                cmd.Parameters.AddWithValue("@Date", transaction.Date);
                cmd.Parameters.AddWithValue("@Type", transaction.Type);
                cmd.Parameters.AddWithValue("@Amount", transaction.Amount);
                cmd.Parameters.AddWithValue("@Currency", transaction.Currency);
                cmd.Parameters.AddWithValue("@Description", transaction.Description);

                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0; // Return true if insert was successful
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"AddTransaction Error: {ex.Message}");
                    return false; // Return false on error
                }
            }
        }

        public static Transaction[] GetTransactions()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, PersonId, Date, Type, Amount, Currency, Description FROM Transactions";

                using (var reader = cmd.ExecuteReader())
                {
                    var txs = new List<Transaction>();
                    while (reader.Read())
                    {
                        var tx = new Transaction
                        { 
                            Id = reader.GetInt32(0),
                            PersonId = reader.GetInt32(1),
                            Date = reader.GetString(2),
                            Type = reader.GetString(3),
                            Amount = reader.GetDouble(4),
                            Currency = reader.GetString(5),
                            Description = reader.IsDBNull(6) ? "" : reader.GetString(6)
                        };
                        txs.Add(tx);
                    }
                    return txs.ToArray();
                }
            }
        }

        public static Transaction[] GetTransactionsByPersonId(int personId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, PersonId, Date, Type, Amount, Currency, Description FROM Transactions WHERE PersonId = @PersonId";
                cmd.Parameters.AddWithValue("@PersonId", personId);

                using (var reader = cmd.ExecuteReader())
                {
                    var txs = new List<Transaction>();
                    while (reader.Read())
                    {
                        var tx = new Transaction
                        {
                            Id = reader.GetInt32(0),
                            PersonId = reader.GetInt32(1),
                            Date = reader.GetString(2),
                            Type = reader.GetString(3),
                            Amount = reader.GetDouble(4),
                            Currency = reader.GetString(5),
                            Description = reader.IsDBNull(6) ? "" : reader.GetString(6)
                        };
                        txs.Add(tx);
                    }
                    return txs.ToArray();
                }
            }
        }

        public static Transaction GetTransactionById(int transactionId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                SELECT Id, PersonId, Date, Type, Amount, Currency, Description 
                FROM Transactions 
                WHERE Id = @TransactionId";  // Fixed column name

                    cmd.Parameters.AddWithValue("@TransactionId", transactionId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())  // Check if any row exists
                        {
                            return new Transaction
                            {
                                Id = reader.GetInt32(0),
                                PersonId = reader.GetInt32(1),
                                Date = reader.GetString(2),
                                Type = reader.GetString(3),
                                Amount = reader.GetDouble(4),
                                Currency = reader.GetString(5),
                                Description = reader.IsDBNull(6) ? null : reader.GetString(6)
                            };
                        }
                        else
                        {
                            return null;  // Or throw an exception
                        }
                    }
                }
            }
        }

        public static bool EditTransactionById(int transactionId, Transaction newTx)
        {
            if (newTx == null)
            {
                throw new ArgumentNullException(nameof(newTx));
            }

            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                    UPDATE Transactions 
                    SET Date = @Date, 
                        Type = @Type, 
                        Amount = @Amount, 
                        Currency = @Currency, 
                        Description = @Description 
                    WHERE Id = @Id";

                        cmd.Parameters.AddWithValue("@Id", transactionId);
                        cmd.Parameters.AddWithValue("@Date", newTx.Date);
                        cmd.Parameters.AddWithValue("@Type", newTx.Type);
                        cmd.Parameters.AddWithValue("@Amount", newTx.Amount);
                        cmd.Parameters.AddWithValue("@Currency", newTx.Currency);
                        cmd.Parameters.AddWithValue("@Description",
                            string.IsNullOrEmpty(newTx.Description) ? (object)DBNull.Value : newTx.Description);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception here if needed
                    throw; // Re-throw the exception to let the caller handle it
                }
            }
        }
        public static bool DeleteTransactionById(int transactionId)
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM Transactions WHERE Id = @Id";
                        cmd.Parameters.AddWithValue("@Id", transactionId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception here (consider using a logging framework)
                    // Example: logger.LogError(ex, "Error deleting transaction with ID {TransactionId}", transactionId);
                    throw; // Re-throw to let caller handle
                }
            }
        }

        public static bool DeleteTransactions()
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM Transactions";

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception here (consider using a logging framework)
                    // Example: logger.LogError(ex, "Error deleting transaction with ID {TransactionId}", transactionId);
                    throw; // Re-throw to let caller handle
                }
            }
        }
    }
}
