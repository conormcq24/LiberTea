using Microsoft.Data.Sqlite;
using Liber_Tea_Customer_Directory.Models;
using System.Data;
using System.IO;

namespace Liber_Tea_Customer_Directory.Services
{
    public class CustomerService
    {
        private readonly string connectionString = @"Data Source=data.db";

        /* Any method that needs to perform a select statement will require converting the dataset into a customer object for the datagrid to use */
        private Customer MapReaderToCustomer(SqliteDataReader reader)
        {
            return new Customer
            {
                id = reader.IsDBNull("Id") ? 0 : reader.GetInt32("Id"),
                firstName = reader.IsDBNull("FirstName") ? "N/A" : reader.GetString("FirstName"),
                lastName = reader.IsDBNull("LastName") ? "N/A" : reader.GetString("LastName"),
                street = reader.IsDBNull("Street") ? "N/A" : reader.GetString("Street"),
                city = reader.IsDBNull("City") ? "N/A" : reader.GetString("City"),
                zip = reader.IsDBNull("Zip") ? "N/A" : reader.GetString("Zip"),
                phone = reader.IsDBNull("Phone") ? "N/A" : reader.GetString("Phone"),
                dob = reader.IsDBNull("DateOfBirth") ? DateOnly.MinValue : DateOnly.FromDateTime(DateTime.Parse(reader.GetString("DateOfBirth")))
            };
        }

        /* default query loads entire customer table */
        public List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            try
            {
                using SqliteConnection connection = new SqliteConnection(connectionString);
                connection.Open();

                SqliteCommand command = connection.CreateCommand();
                command.CommandText = "SELECT * FROM Customer";

                using SqliteDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    customers.Add(MapReaderToCustomer(reader));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading customers: {ex.Message}", ex);
            }

            return customers;
        }

        /* a dynamic query that builds based upon the parameters you've chosen to enter and returns a narrowed result set */
        public List<Customer> SearchCustomers(string firstName, string lastName, string phone, string zip)
        {
            List<Customer> customers = new List<Customer>();
            List<string> conditions = new List<string>();
            List<SqliteParameter> parameters = new List<SqliteParameter>();

            if (!string.IsNullOrWhiteSpace(firstName))
            {
                conditions.Add("FirstName LIKE @firstName");
                parameters.Add(new SqliteParameter("@firstName", $"%{firstName}%"));
            }

            if (!string.IsNullOrWhiteSpace(lastName))
            {
                conditions.Add("LastName LIKE @lastName");
                parameters.Add(new SqliteParameter("@lastName", $"%{lastName}%"));
            }

            if (!string.IsNullOrWhiteSpace(phone))
            {
                conditions.Add("Phone = @phone");
                parameters.Add(new SqliteParameter("@phone", phone)); 
            }

            if (!string.IsNullOrWhiteSpace(zip))
            {
                conditions.Add("Zip = @zip");
                parameters.Add(new SqliteParameter("@zip", zip));
            }

            if (!conditions.Any())
            {
                return GetAllCustomers();
            }

            try
            {
                using SqliteConnection connection = new SqliteConnection(connectionString);
                connection.Open();

                SqliteCommand command = connection.CreateCommand();
                command.CommandText = $"SELECT * FROM Customer WHERE {string.Join(" AND ", conditions)}";

                foreach (SqliteParameter param in parameters)
                {
                    command.Parameters.Add(param);
                }

                using SqliteDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    customers.Add(MapReaderToCustomer(reader));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error searching customers: {ex.Message}", ex);
            }

            return customers;
        }

        /* a query which edits a specific customer in the based upon their matching id */
        public bool UpdateCustomer(Customer customer)
        {
            try
            {
                using SqliteConnection connection = new SqliteConnection(connectionString);
                connection.Open();

                SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"
                    UPDATE Customer 
                        SET FirstName = @firstName, LastName = @lastName, Street = @street, 
                            City = @city, Zip = @zip, Phone = @phone, DateOfBirth = @dob
                        WHERE Id = @id";

                command.Parameters.AddWithValue("@id", customer.id);
                command.Parameters.AddWithValue("@firstName", customer.firstName);
                command.Parameters.AddWithValue("@lastName", customer.lastName);
                command.Parameters.AddWithValue("@street", customer.street);
                command.Parameters.AddWithValue("@city", customer.city);
                command.Parameters.AddWithValue("@zip", customer.zip);
                command.Parameters.AddWithValue("@phone", customer.phone);
                command.Parameters.AddWithValue("@dob", customer.dob.ToString("yyyy-MM-dd"));

                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating customer: {ex.Message}", ex);
            }
        }

        /* a query for inserting a new customer into the db */
        public bool AddCustomer(Customer customer)
        {
            try
            {
                using SqliteConnection connection = new SqliteConnection(connectionString);
                connection.Open();

                // Get the next available ID
                SqliteCommand getMaxIdCommand = connection.CreateCommand();
                getMaxIdCommand.CommandText = "SELECT COALESCE(MAX(Id), 0) + 1 FROM Customer";
                int nextId = Convert.ToInt32(getMaxIdCommand.ExecuteScalar());

                // Insert the new customer with the calculated ID
                SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO Customer (Id, FirstName, LastName, Street, City, Zip, Phone, DateOfBirth)
                        VALUES (@id, @firstName, @lastName, @street, @city, @zip, @phone, @dob)";

                command.Parameters.AddWithValue("@id", nextId);
                command.Parameters.AddWithValue("@firstName", customer.firstName);
                command.Parameters.AddWithValue("@lastName", customer.lastName);
                command.Parameters.AddWithValue("@street", customer.street);
                command.Parameters.AddWithValue("@city", customer.city);
                command.Parameters.AddWithValue("@zip", customer.zip);
                command.Parameters.AddWithValue("@phone", customer.phone);
                command.Parameters.AddWithValue("@dob", customer.dob.ToString("yyyy-MM-dd"));

                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding customer: {ex.Message}", ex);
            }
        }
    }
}