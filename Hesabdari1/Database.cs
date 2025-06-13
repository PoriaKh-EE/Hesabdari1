using Microsoft.Data.Sqlite;
using System.IO;
using Hesabdari1.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Data.SQLite;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using System.Security.Cryptography.Xml;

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
                    CREATE TABLE IF NOT EXISTS Profiles (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE,
                    Type TEXT DEFAULT 'Personal',
                    CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS Persons (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Phone TEXT,
                    Email TEXT,
                    Address TEXT,
                    Notes TEXT,
                    ProfileId INTEGER NOT NULL DEFAULT 1 REFERENCES Profiles(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS BankAccount (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Balance REAL NOT NULL DEFAULT 0,
                    Currency TEXT NOT NULL,
                    CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS BankTransaction (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    BankId INTEGER NOT NULL,
                    Amount REAL NOT NULL DEFAULT 0,
                    BalanceBefore REAL NOT NULL,
                    BalanceAfter REAL, -- optional but useful
                    Type TEXT CHECK(Type IN ('deposit', 'withdrawal')) NOT NULL,
                    TransactionDate TEXT DEFAULT CURRENT_TIMESTAMP,
                    Description TEXT,
                    FOREIGN KEY (BankId) REFERENCES BankAccount(Id) ON DELETE CASCADE
                );


                -- Create Transactions without SettleId to break circular dependency
                CREATE TABLE IF NOT EXISTS Transactions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PersonId INTEGER NOT NULL,
                    Date TEXT NOT NULL,
                    Type TEXT NOT NULL,
                    Amount REAL NOT NULL,
                    Currency TEXT NOT NULL,
                    Description TEXT,
                    Done INTEGER NOT NULL DEFAULT 0,
                    RecordedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY(PersonId) REFERENCES Persons(Id) ON DELETE CASCADE
                );

                -- Create TransactionSettlement AFTER Transactions
                CREATE TABLE IF NOT EXISTS TransactionSettlement (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TxId INTEGER NOT NULL UNIQUE,  -- Added UNIQUE to enforce 1:1 relationship
                    BankTransactionId INTEGER,
                    Date TEXT NOT NULL,
                    FOREIGN KEY(TxId) REFERENCES Transactions(Id) ON DELETE CASCADE,
                    FOREIGN KEY(BankTransactionId) REFERENCES BankTransaction(Id) ON DELETE SET NULL
                );

            ";
                cmd.ExecuteNonQuery();
            }

            

        }

        #region Profile Methods
        public static int CreateProfile(string name, string type = "Personal")
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Profiles (Name, Type) 
                    VALUES (@Name, @Type);
                    SELECT last_insert_rowid();";

                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Type", type);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static Profile GetProfileById(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, Name, Type FROM Profiles WHERE Id = @Id";
                cmd.Parameters.AddWithValue("@Id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Profile
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Type = reader.IsDBNull(2) ? "Personal" : reader.GetString(2)
                        };
                    }
                    return null;
                }
            }
        }

        public static Profile[] GetAllProfiles()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, Name, Type FROM Profiles ORDER BY Name";

                var profiles = new List<Profile>();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        profiles.Add(new Profile
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Type = reader.IsDBNull(2) ? "Personal" : reader.GetString(2)
                        });
                    }
                }
                return profiles.ToArray();
            }
        }

        public static bool DeleteProfile(int profileId)
        {
            if (profileId == 1) return false; // Prevent deleting default profile

            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // First move all persons to default profile
                        var updateCmd = conn.CreateCommand();
                        updateCmd.CommandText = "UPDATE Persons SET ProfileId = 1 WHERE ProfileId = @ProfileId";
                        updateCmd.Parameters.AddWithValue("@ProfileId", profileId);
                        updateCmd.Transaction = transaction;
                        updateCmd.ExecuteNonQuery();

                        // Then delete the profile
                        var deleteCmd = conn.CreateCommand();
                        deleteCmd.CommandText = "DELETE FROM Profiles WHERE Id = @ProfileId";
                        deleteCmd.Parameters.AddWithValue("@ProfileId", profileId);
                        deleteCmd.Transaction = transaction;
                        int affected = deleteCmd.ExecuteNonQuery();

                        transaction.Commit();
                        return affected > 0;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        #endregion

        #region Person Methods (Profile-Aware)
        public static void AddPerson(Person person, int profileId = 1)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Persons 
                    (Name, Phone, Address, Notes, ProfileId) 
                    VALUES (@Name, @Phone, @Address, @Notes, @ProfileId)";

                cmd.Parameters.AddWithValue("@Name", person.Name);
                cmd.Parameters.AddWithValue("@Phone", person.Phone);
                cmd.Parameters.AddWithValue("@Address", person.Address);
                cmd.Parameters.AddWithValue("@Notes", person.Notes);
                cmd.Parameters.AddWithValue("@ProfileId", profileId);

                cmd.ExecuteNonQuery();
            }
        }

        public static Person[] GetPersons(int? profileId = null)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();

                if (profileId.HasValue)
                {
                    cmd.CommandText = @"
                        SELECT Id, Name, Phone, Address, Notes, ProfileId 
                        FROM Persons 
                        WHERE ProfileId = @ProfileId";
                    cmd.Parameters.AddWithValue("@ProfileId", profileId.Value);
                }
                else
                {
                    cmd.CommandText = "SELECT Id, Name, Phone, Address, Notes, ProfileId FROM Persons";
                }

                using (var reader = cmd.ExecuteReader())
                {
                    var persons = new List<Person>();
                    while (reader.Read())
                    {
                        persons.Add(new Person
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Phone = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Address = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Notes = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            ProfileId = reader.GetInt32(5)
                        });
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
                cmd.CommandText = "SELECT Id, Name, Phone, Address, Notes, ProfileId FROM Persons WHERE Id = @Id";
                cmd.Parameters.AddWithValue("@Id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Person
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Phone = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Address = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Notes = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            ProfileId = reader.GetInt32(5)
                        };
                    }
                    return null;
                }
            }
        }

        public static bool EditPersonById(Person person, int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    var cmd = conn.CreateCommand();
                    cmd.CommandText = "UPDATE Persons SET Name = @Name, Phone = @Phone, Address = @Address, Notes = @Notes, ProfileId = @ProfileId WHERE Id = @Id";
                    cmd.Transaction = transaction;

                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Name", person.Name);
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(person.Phone) ? DBNull.Value : person.Phone);
                    cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(person.Address) ? DBNull.Value : person.Address);
                    cmd.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(person.Notes) ? DBNull.Value : person.Notes);
                    cmd.Parameters.AddWithValue("@ProfileId", person.ProfileId);

                    try
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();
                        transaction.Commit();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Error updating person: {ex.Message}");
                        return false;
                    }
                }
            }
        }

        public static bool WipePersons(int profileId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Delete Transactions for Persons in the specified profile
                        var deleteTransactionsCmd = conn.CreateCommand();
                        deleteTransactionsCmd.CommandText = @"
                    DELETE FROM Transactions
                    WHERE PersonId IN (SELECT Id FROM Persons WHERE ProfileId = $profileId)";
                        deleteTransactionsCmd.Parameters.AddWithValue("$profileId", profileId);
                        deleteTransactionsCmd.Transaction = transaction;
                        deleteTransactionsCmd.ExecuteNonQuery();

                        // Delete Persons in the specified profile
                        var deletePersonsCmd = conn.CreateCommand();
                        deletePersonsCmd.CommandText = "DELETE FROM Persons WHERE ProfileId = $profileId";
                        deletePersonsCmd.Parameters.AddWithValue("$profileId", profileId);
                        deletePersonsCmd.Transaction = transaction;
                        int personsDeleted = deletePersonsCmd.ExecuteNonQuery();

                        transaction.Commit();
                        return personsDeleted > 0;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Database wipe failed for profile {profileId}: {ex.Message}");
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
                        var deleteTransactionsCmd = conn.CreateCommand();
                        deleteTransactionsCmd.CommandText = "DELETE FROM Transactions WHERE PersonId = @PersonId";
                        deleteTransactionsCmd.Transaction = transaction;
                        deleteTransactionsCmd.Parameters.AddWithValue("@PersonId", id);
                        deleteTransactionsCmd.ExecuteNonQuery();

                        var deletePersonCmd = conn.CreateCommand();
                        deletePersonCmd.CommandText = "DELETE FROM Persons WHERE Id = @Id";
                        deletePersonCmd.Transaction = transaction;
                        deletePersonCmd.Parameters.AddWithValue("@Id", id);
                        int rowsAffected = deletePersonCmd.ExecuteNonQuery();

                        transaction.Commit();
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

        public static bool MovePersonToProfile(int personId, int newProfileId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE Persons SET ProfileId = @ProfileId WHERE Id = @PersonId";
                cmd.Parameters.AddWithValue("@ProfileId", newProfileId);
                cmd.Parameters.AddWithValue("@PersonId", personId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        #endregion

        #region Transaction Methods (Remain Unchanged)
        public static bool AddTransaction(Transaction transaction)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Transactions (PersonId, Date, Type, Amount, Currency, Description, Done) VALUES (@PersonId, @Date, @Type, @Amount, @Currency, @Description, @Done)";
                cmd.Parameters.AddWithValue("@PersonId", transaction.PersonId);
                cmd.Parameters.AddWithValue("@Date", transaction.Date);
                cmd.Parameters.AddWithValue("@Type", transaction.Type);
                cmd.Parameters.AddWithValue("@Amount", transaction.Amount);
                cmd.Parameters.AddWithValue("@Currency", transaction.Currency);
                cmd.Parameters.AddWithValue("@Description", transaction.Description);
                cmd.Parameters.AddWithValue("@Done", transaction.Done ? 1 : 0);

                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"AddTransaction Error: {ex.Message}");
                    return false;
                }
            }
        }

        public static Transaction[] GetTransactions()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, PersonId, Date, Type, Amount, Currency, Description, Done FROM Transactions";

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
                            Amount = reader.GetDecimal(4),
                            Currency = reader.GetString(5),
                            Description = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            Done = reader.GetInt32(7) == 1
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
                cmd.CommandText = "SELECT Id, PersonId, Date, Type, Amount, Currency, Description, Done FROM Transactions WHERE PersonId = @PersonId";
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
                            Amount = reader.GetDecimal(4),
                            Currency = reader.GetString(5),
                            Description = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            Done = reader.GetInt32(7) == 1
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
                SELECT Id, PersonId, Date, Type, Amount, Currency, Description, Done 
                FROM Transactions 
                WHERE Id = @TransactionId";
                    cmd.Parameters.AddWithValue("@TransactionId", transactionId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Transaction
                            {
                                Id = reader.GetInt32(0),
                                PersonId = reader.GetInt32(1),
                                Date = reader.GetString(2),
                                Type = reader.GetString(3),
                                Amount = reader.GetDecimal(4),
                                Currency = reader.GetString(5),
                                Description = reader.IsDBNull(6) ? null : reader.GetString(6),
                                Done = reader.GetInt32(7) == 1
                            };
                        }
                        return null;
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
                        Description = @Description,
                        Done = @Done
                    WHERE Id = @Id";
                        cmd.Parameters.AddWithValue("@Id", transactionId);
                        cmd.Parameters.AddWithValue("@Date", newTx.Date);
                        cmd.Parameters.AddWithValue("@Type", newTx.Type);
                        cmd.Parameters.AddWithValue("@Amount", newTx.Amount);
                        cmd.Parameters.AddWithValue("@Currency", newTx.Currency);
                        cmd.Parameters.AddWithValue("@Description",
                            string.IsNullOrEmpty(newTx.Description) ? (object)DBNull.Value : newTx.Description);
                        cmd.Parameters.AddWithValue("@Done", newTx.Done ? 1 : 0);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    throw;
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
                    throw;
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
                    throw;
                }
            }
        }
        #endregion

        #region TransactionSettlements Methods
        public static bool AddTransactionSettlement(TransactionSettlement transactionS)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO TransactionSettlement (BankTransactionId, TxId, Date) VALUES (@banktransactionid, @txid, @date)";
                cmd.Parameters.AddWithValue("@txid", transactionS.TxId);
                cmd.Parameters.AddWithValue("@banktransactionid", transactionS.BankTransactionId);
                cmd.Parameters.AddWithValue("@date", transactionS.Date);
                int rows = 0;

                try
                {
                    rows = cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"AddTransactionSettlement Error: {ex.Message}");
                    return false;
                }

                if (transactionS.BankTransactionId > 0)
                {
                    /*
                     CREATE TABLE IF NOT EXISTS BankTransaction (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    BankId INTEGER NOT NULL,
                    Amount REAL NOT NULL DEFAULT 0,
                    BalanceBefore REAL NOT NULL,
                    BalanceAfter REAL, --optional but useful
                    Type TEXT CHECK(Type IN('deposit', 'withdrawal')) NOT NULL,
                    TransactionDate TEXT DEFAULT CURRENT_TIMESTAMP,
                    Description TEXT,
                    FOREIGN KEY(BankId) REFERENCES BankAccount(Id) ON DELETE CASCADE
                    );
                    */
                    conn.Open();
                    cmd.CommandText = "INSERT INTO (BankTransactionId, TxId, Date) VALUES (@banktransactionid, @txid, @date)";
                    cmd.Parameters.AddWithValue("@txid", transactionS.TxId);
                    cmd.Parameters.AddWithValue("@banktransactionid", transactionS.BankTransactionId);
                    cmd.Parameters.AddWithValue("@date", transactionS.Date);

                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"AddTransactionSettlement Error: {ex.Message}");
                        return false;
                    }
                }

                return rows > 0;
            }
        }

        public static Transaction[] GetTransactions()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, PersonId, Date, Type, Amount, Currency, Description, Done FROM Transactions";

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
                            Amount = reader.GetDecimal(4),
                            Currency = reader.GetString(5),
                            Description = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            Done = reader.GetInt32(7) == 1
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
                cmd.CommandText = "SELECT Id, PersonId, Date, Type, Amount, Currency, Description, Done FROM Transactions WHERE PersonId = @PersonId";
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
                            Amount = reader.GetDecimal(4),
                            Currency = reader.GetString(5),
                            Description = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            Done = reader.GetInt32(7) == 1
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
                SELECT Id, PersonId, Date, Type, Amount, Currency, Description, Done 
                FROM Transactions 
                WHERE Id = @TransactionId";
                    cmd.Parameters.AddWithValue("@TransactionId", transactionId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Transaction
                            {
                                Id = reader.GetInt32(0),
                                PersonId = reader.GetInt32(1),
                                Date = reader.GetString(2),
                                Type = reader.GetString(3),
                                Amount = reader.GetDecimal(4),
                                Currency = reader.GetString(5),
                                Description = reader.IsDBNull(6) ? null : reader.GetString(6),
                                Done = reader.GetInt32(7) == 1
                            };
                        }
                        return null;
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
                        Description = @Description,
                        Done = @Done
                    WHERE Id = @Id";
                        cmd.Parameters.AddWithValue("@Id", transactionId);
                        cmd.Parameters.AddWithValue("@Date", newTx.Date);
                        cmd.Parameters.AddWithValue("@Type", newTx.Type);
                        cmd.Parameters.AddWithValue("@Amount", newTx.Amount);
                        cmd.Parameters.AddWithValue("@Currency", newTx.Currency);
                        cmd.Parameters.AddWithValue("@Description",
                            string.IsNullOrEmpty(newTx.Description) ? (object)DBNull.Value : newTx.Description);
                        cmd.Parameters.AddWithValue("@Done", newTx.Done ? 1 : 0);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    throw;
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
                    throw;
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
                    throw;
                }
            }
        }
        #endregion

        #region Helper Methods
        public static int GetPersonCount(int? profileId = null)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();

                if (profileId.HasValue)
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM Persons WHERE ProfileId = @ProfileId";
                    cmd.Parameters.AddWithValue("@ProfileId", profileId.Value);
                }
                else
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM Persons";
                }

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static int GetTransactionCount(int? profileId = null)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();

                if (profileId.HasValue)
                {
                    cmd.CommandText = @"
                        SELECT COUNT(*) 
                        FROM Transactions t
                        JOIN Persons p ON t.PersonId = p.Id
                        WHERE p.ProfileId = @ProfileId";
                    cmd.Parameters.AddWithValue("@ProfileId", profileId.Value);
                }
                else
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM Transactions";
                }

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        #endregion
    }
}