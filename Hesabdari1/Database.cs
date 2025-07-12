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
    public static partial class Database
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

        #region BankAccount Methods
        public static bool AddBankAccount(BankAccount acc)
        {
            /*
             * Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Balance REAL NOT NULL DEFAULT 0,
                    Currency TEXT NOT NULL,
             */
            using (var conn = GetConnection())
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO BankAccount (Name, Balance, Currency) 
                    VALUES (@name, @balance, @cur)";
                cmd.Parameters.AddWithValue("@name", acc.Name);
                cmd.Parameters.AddWithValue("@balance", acc.Balance);
                cmd.Parameters.AddWithValue("@cur", acc.Currency);

                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"AddBankAccount Error: {ex.Message}");
                    return false;
                }
            }
        }

        public static BankAccount GetBankAccountById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid bank account ID", nameof(id));

            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT Id, Name, Balance, Currency 
                        FROM BankAccount 
                        WHERE Id = @Id";
                    cmd.Parameters.AddWithValue("@Id", id);

                    try
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new BankAccount
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Balance = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2),
                                    Currency = reader.GetString(3)
                                };
                            }
                            return null;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"GetBankAccountById Error: {ex.Message}");
                        Console.WriteLine($"Error in GetBankAccountById: {ex}");
                        return null;
                    }
                }
            }
        }

        public static List<BankAccount> GetBankAccounts()
        {
            List<BankAccount> accounts = new List<BankAccount>();

            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                SELECT Id, Name, Balance, Currency 
                FROM BankAccount";

                    try
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                accounts.Add(new BankAccount
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Balance = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2),
                                    Currency = reader.GetString(3)
                                });
                            }
                            return accounts;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"GetAllBankAccounts Error: {ex.Message}");
                        Console.WriteLine($"Error in GetAllBankAccounts: {ex}");
                        return accounts; // Return empty list or partial results on error
                    }
                }
            }
        }

        private static bool ExecuteInsert<T>(string tablename, T obj)
        {
            var props = typeof(T).GetProperties();
            var keys = string.Join(", ", props.Select(x => $"{x.Name}"));
            MessageBox.Show(keys);
            return false;
        }

        public static bool EditBankAccountById(int id, BankAccount acc)
        {
            if (acc == null)
                throw new ArgumentNullException(nameof(acc));
            if (id <= 0)
                throw new ArgumentException("Invalid bank account ID", nameof(id));
            if (string.IsNullOrWhiteSpace(acc.Name))
                throw new ArgumentException("Name cannot be empty", nameof(acc.Name));
            if (string.IsNullOrWhiteSpace(acc.Currency))
                throw new ArgumentException("Currency cannot be empty", nameof(acc.Currency));

            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        using var cmd = conn.CreateCommand();
                        cmd.CommandText = @"
                    UPDATE BankAccount 
                    SET Name = @Name, Balance = @Balance, Currency = @Currency 
                    WHERE Id = @Id";
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@Name", acc.Name);
                        cmd.Parameters.AddWithValue("@Balance", acc.Balance);
                        cmd.Parameters.AddWithValue("@Currency", acc.Currency);
                        cmd.Transaction = transaction;

                        int rowsAffected = cmd.ExecuteNonQuery();
                        transaction.Commit();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"EditBankAccount Error: {ex.Message}");
                        Console.WriteLine($"Error in EditBankAccountById: {ex}");
                        return false;
                    }
                }
            }
        }

        public static bool DeleteBankAccountById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid bank account ID", nameof(id));

            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        using var cmd = conn.CreateCommand();
                        cmd.CommandText = "DELETE FROM BankAccount WHERE Id = @Id";
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Transaction = transaction;

                        int rowsAffected = cmd.ExecuteNonQuery();
                        transaction.Commit();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"DeleteBankAccount Error: {ex.Message}");
                        Console.WriteLine($"Error in DeleteBankAccountById: {ex}");
                        return false;
                    }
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
                cmd.CommandText = @"
                    INSERT INTO TransactionSettlement (TxId, BankTransactionId, Date) 
                    VALUES (@TxId, @BankTransactionId, @Date)";
                cmd.Parameters.AddWithValue("@TxId", transactionS.TxId);
                cmd.Parameters.AddWithValue("@BankTransactionId", transactionS.BankTransactionId);
                cmd.Parameters.AddWithValue("@Date", transactionS.Date);

                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"AddTransactionSettlement Error: {ex.Message}");
                    return false;
                }
            }
        }

        public static TransactionSettlement GetTransactionSettlementByTxId(int txId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    SELECT Id, TxId, BankTransactionId, Date 
                    FROM TransactionSettlement 
                    WHERE TxId = @TxId";
                cmd.Parameters.AddWithValue("@TxId", txId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new TransactionSettlement
                        {
                            Id = reader.GetInt32(0),
                            TxId = reader.GetInt32(1),
                            BankTransactionId = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                            Date = reader.GetString(3)
                        };
                    }
                    return null;
                }
            }
        }

        public static TransactionSettlement GetTransactionSettlementById(int tsId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                    SELECT Id, TxId, BankTransactionId, Date 
                    FROM TransactionSettlement 
                    WHERE Id = @TsId";
                    cmd.Parameters.AddWithValue("@TsId", tsId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new TransactionSettlement
                            {
                                Id = reader.GetInt32(0),
                                TxId = reader.GetInt32(1),
                                BankTransactionId = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                                Date = reader.GetString(3)
                            };
                        }
                        return null;
                    }
                }
            }
        }

        public static bool EditTransactionSettlementById(int tsId, TransactionSettlement newTs)
        {
            if (newTs == null)
            {
                throw new ArgumentNullException(nameof(newTs));
            }

            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            UPDATE TransactionSettlement 
                            SET TxId = @TxId, 
                                BankTransactionId = @BankTransactionId, 
                                Date = @Date
                            WHERE Id = @Id";
                        cmd.Parameters.AddWithValue("@Id", tsId);
                        cmd.Parameters.AddWithValue("@TxId", newTs.TxId);
                        cmd.Parameters.AddWithValue("@BankTransactionId", newTs.BankTransactionId);
                        cmd.Parameters.AddWithValue("@Date", newTs.Date);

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

        public static bool DeleteTransactionSettlementById(int tsId)
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM TransactionSettlement WHERE Id = @Id";
                        cmd.Parameters.AddWithValue("@Id", tsId);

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

        public static bool DeleteTransactionSettlements()
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM TransactionSettlement";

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

        #region BankTransaction Methods
        public static bool AddBankTransaction(BankTransaction bankTransaction)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Get current balance for the bank account
                        var balanceCmd = conn.CreateCommand();
                        balanceCmd.CommandText = "SELECT Balance FROM BankAccount WHERE Id = @BankId";
                        balanceCmd.Parameters.AddWithValue("@BankId", bankTransaction.BankId);
                        balanceCmd.Transaction = transaction;
                        var currentBalance = Convert.ToDecimal(balanceCmd.ExecuteScalar());

                        // Calculate new balance
                        bankTransaction.BalanceBefore = currentBalance;
                        bankTransaction.BalanceAfter = bankTransaction.Type == "deposit"
                            ? currentBalance + bankTransaction.Amount
                            : currentBalance - bankTransaction.Amount;

                        // Insert bank transaction
                        var cmd = conn.CreateCommand();
                        cmd.CommandText = @"
                            INSERT INTO BankTransaction (BankId, Amount, BalanceBefore, BalanceAfter, Type, TransactionDate, Description)
                            VALUES (@BankId, @Amount, @BalanceBefore, @BalanceAfter, @Type, @TransactionDate, @Description)";
                        cmd.Parameters.AddWithValue("@BankId", bankTransaction.BankId);
                        cmd.Parameters.AddWithValue("@Amount", bankTransaction.Amount);
                        cmd.Parameters.AddWithValue("@BalanceBefore", bankTransaction.BalanceBefore);
                        cmd.Parameters.AddWithValue("@BalanceAfter", bankTransaction.BalanceAfter);
                        cmd.Parameters.AddWithValue("@Type", bankTransaction.Type);
                        cmd.Parameters.AddWithValue("@TransactionDate", bankTransaction.Date);
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(bankTransaction.Description) ? DBNull.Value : bankTransaction.Description);
                        cmd.Transaction = transaction;

                        int rows = cmd.ExecuteNonQuery();

                        // Update bank account balance
                        var updateCmd = conn.CreateCommand();
                        updateCmd.CommandText = "UPDATE BankAccount SET Balance = @Balance WHERE Id = @BankId";
                        updateCmd.Parameters.AddWithValue("@Balance", bankTransaction.BalanceAfter);
                        updateCmd.Parameters.AddWithValue("@BankId", bankTransaction.BankId);
                        updateCmd.Transaction = transaction;
                        updateCmd.ExecuteNonQuery();

                        transaction.Commit();
                        return rows > 0;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"AddBankTransaction Error: {ex.Message}");
                        return false;
                    }
                }
            }
        }

        public static BankTransaction[] GetBankTransactionsByBankId(int bankId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    SELECT Id, BankId, Amount, BalanceBefore, BalanceAfter, Type, TransactionDate, Description
                    FROM BankTransaction
                    WHERE BankId = @BankId";
                cmd.Parameters.AddWithValue("@BankId", bankId);

                using (var reader = cmd.ExecuteReader())
                {
                    var transactions = new List<BankTransaction>();
                    while (reader.Read())
                    {
                        transactions.Add(new BankTransaction
                        {
                            Id = reader.GetInt32(0),
                            BankId = reader.GetInt32(1),
                            Amount = reader.GetDecimal(2),
                            BalanceBefore = reader.GetDecimal(3),
                            BalanceAfter = reader.GetDecimal(4),
                            Type = reader.GetString(5),
                            Date = reader.GetString(6),
                            Description = reader.IsDBNull(7) ? "" : reader.GetString(7)
                        });
                    }
                    return transactions.ToArray();
                }
            }
        }

        public static BankTransaction GetBankTransactionById(int transactionId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    SELECT Id, BankId, Amount, BalanceBefore, BalanceAfter, Type, TransactionDate, Description
                    FROM BankTransaction
                    WHERE Id = @TransactionId";
                cmd.Parameters.AddWithValue("@TransactionId", transactionId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new BankTransaction
                        {
                            Id = reader.GetInt32(0),
                            BankId = reader.GetInt32(1),
                            Amount = reader.GetDecimal(2),
                            BalanceBefore = reader.GetDecimal(3),
                            BalanceAfter = reader.GetDecimal(4),
                            Type = reader.GetString(5),
                            Date = reader.GetString(6),
                            Description = reader.IsDBNull(7) ? "" : reader.GetString(7)
                        };
                    }
                    return null;
                }
            }
        }

        public static bool EditBankTransactionById(int transactionId, BankTransaction newTransaction)
        {
            if (newTransaction == null)
            {
                throw new ArgumentNullException(nameof(newTransaction));
            }

            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Get current transaction details
                        var oldTransaction = GetBankTransactionById(transactionId);
                        if (oldTransaction == null)
                        {
                            return false;
                        }

                        // Get current bank account balance
                        var balanceCmd = conn.CreateCommand();
                        balanceCmd.CommandText = "SELECT Balance FROM BankAccount WHERE Id = @BankId";
                        balanceCmd.Parameters.AddWithValue("@BankId", newTransaction.BankId);
                        balanceCmd.Transaction = transaction;
                        var currentBalance = Convert.ToDecimal(balanceCmd.ExecuteScalar());

                        // Revert previous transaction effect
                        var revertedBalance = oldTransaction.Type == "deposit"
                            ? currentBalance - oldTransaction.Amount
                            : currentBalance + oldTransaction.Amount;

                        // Apply new transaction effect
                        newTransaction.BalanceBefore = revertedBalance;
                        newTransaction.BalanceAfter = newTransaction.Type == "deposit"
                            ? revertedBalance + newTransaction.Amount
                            : revertedBalance - newTransaction.Amount;

                        // Update bank transaction
                        var cmd = conn.CreateCommand();
                        cmd.CommandText = @"
                            UPDATE BankTransaction
                            SET BankId = @BankId,
                                Amount = @Amount,
                                BalanceBefore = @BalanceBefore,
                                BalanceAfter = @BalanceAfter,
                                Type = @Type,
                                TransactionDate = @TransactionDate,
                                Description = @Description
                            WHERE Id = @Id";
                        cmd.Parameters.AddWithValue("@Id", transactionId);
                        cmd.Parameters.AddWithValue("@BankId", newTransaction.BankId);
                        cmd.Parameters.AddWithValue("@Amount", newTransaction.Amount);
                        cmd.Parameters.AddWithValue("@BalanceBefore", newTransaction.BalanceBefore);
                        cmd.Parameters.AddWithValue("@BalanceAfter", newTransaction.BalanceAfter);
                        cmd.Parameters.AddWithValue("@Type", newTransaction.Type);
                        cmd.Parameters.AddWithValue("@TransactionDate", newTransaction.Date);
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(newTransaction.Description) ? DBNull.Value : newTransaction.Description);
                        cmd.Transaction = transaction;

                        int rowsAffected = cmd.ExecuteNonQuery();

                        // Update bank account balance
                        var updateCmd = conn.CreateCommand();
                        updateCmd.CommandText = "UPDATE BankAccount SET Balance = @Balance WHERE Id = @BankId";
                        updateCmd.Parameters.AddWithValue("@Balance", newTransaction.BalanceAfter);
                        updateCmd.Parameters.AddWithValue("@BankId", newTransaction.BankId);
                        updateCmd.Transaction = transaction;
                        updateCmd.ExecuteNonQuery();

                        transaction.Commit();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public static bool DeleteBankTransactionById(int transactionId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Get transaction details
                        var oldTransaction = GetBankTransactionById(transactionId);
                        if (oldTransaction == null)
                        {
                            return false;
                        }

                        // Revert balance
                        var balanceCmd = conn.CreateCommand();
                        balanceCmd.CommandText = "SELECT Balance FROM BankAccount WHERE Id = @BankId";
                        balanceCmd.Parameters.AddWithValue("@BankId", oldTransaction.BankId);
                        balanceCmd.Transaction = transaction;
                        var currentBalance = Convert.ToDecimal(balanceCmd.ExecuteScalar());

                        var newBalance = oldTransaction.Type == "deposit"
                            ? currentBalance - oldTransaction.Amount
                            : currentBalance + oldTransaction.Amount;

                        // Update bank account balance
                        var updateCmd = conn.CreateCommand();
                        updateCmd.CommandText = "UPDATE BankAccount SET Balance = @Balance WHERE Id = @BankId";
                        updateCmd.Parameters.AddWithValue("@Balance", newBalance);
                        updateCmd.Parameters.AddWithValue("@BankId", oldTransaction.BankId);
                        updateCmd.Transaction = transaction;
                        updateCmd.ExecuteNonQuery();

                        // Delete transaction
                        var deleteCmd = conn.CreateCommand();
                        deleteCmd.CommandText = "DELETE FROM BankTransaction WHERE Id = @Id";
                        deleteCmd.Parameters.AddWithValue("@Id", transactionId);
                        deleteCmd.Transaction = transaction;
                        int rowsAffected = deleteCmd.ExecuteNonQuery();

                        transaction.Commit();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public static bool DeleteBankTransactionsByBankId(int bankId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Reset bank account balance to 0
                        var updateCmd = conn.CreateCommand();
                        updateCmd.CommandText = "UPDATE BankAccount SET Balance = 0 WHERE Id = @BankId";
                        updateCmd.Parameters.AddWithValue("@BankId", bankId);
                        updateCmd.Transaction = transaction;
                        updateCmd.ExecuteNonQuery();

                        // Delete all transactions for the bank account
                        var deleteCmd = conn.CreateCommand();
                        deleteCmd.CommandText = "DELETE FROM BankTransaction WHERE BankId = @BankId";
                        deleteCmd.Parameters.AddWithValue("@BankId", bankId);
                        deleteCmd.Transaction = transaction;
                        int rowsAffected = deleteCmd.ExecuteNonQuery();

                        transaction.Commit();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw;
                    }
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