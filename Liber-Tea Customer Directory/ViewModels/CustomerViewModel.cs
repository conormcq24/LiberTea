using System;
using System.Collections.ObjectModel;
using Liber_Tea_Customer_Directory.Models;
using Liber_Tea_Customer_Directory.Services;

namespace Liber_Tea_Customer_Directory.ViewModels
{
    public class CustomerViewModel
    {
        private readonly CustomerService customerService;

        public ObservableCollection<Customer> Customers { get; set; }
        public string FirstNameSearch { get; set; }
        public string LastNameSearch { get; set; }
        public string PhoneSearch { get; set; }
        public string ZipSearch { get; set; }

        /* constructor */
        public CustomerViewModel()
        {
            customerService = new CustomerService();
            Customers = new ObservableCollection<Customer>();
            LoadCustomers();
        }

        /* loads the entire customer database table into a list to be viewed */
        public void LoadCustomers()
        {
            try
            {
                List<Customer> customers = customerService.GetAllCustomers();
                Customers.Clear();
                foreach (var customer in customers)
                {
                    Customers.Add(customer);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Could not load from database: {ex.Message}");
            }
        }
        
        /* uses parameters entered into search form to generate a query returning a specific data set */
        public void PerformSearch()
        {
            try
            {
                List<Customer> customers = customerService.SearchCustomers(
                    FirstNameSearch,
                    LastNameSearch,
                    PhoneSearch,
                    ZipSearch);

                Customers.Clear();
                foreach (Customer customer in customers)
                {
                    Customers.Add(customer);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Search failed: {ex.Message}");
            }
        }

        /* for performing edits on a specific customer and updating the db */
        public void UpdateCustomer(Customer customer)
        {
            try
            {
                bool success = customerService.UpdateCustomer(customer);
                if (success)
                {
                    System.Windows.MessageBox.Show("Customer updated successfully!");
                }
                else
                {
                    System.Windows.MessageBox.Show("Failed to update customer.");
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Update failed: {ex.Message}");
            }
        }


        /* for creating a new customer and inserting them into the db */
        public void AddCustomer(Customer customer)
        {
            try
            {
                bool success = customerService.AddCustomer(customer);
                if (success)
                {
                    LoadCustomers(); // We have to refresh in order to see the newly added customer
                    System.Windows.MessageBox.Show("Customer added successfully!");
                }
                else
                {
                    System.Windows.MessageBox.Show("Failed to add customer.");
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Add failed: {ex.Message}");
            }
        }


        /* clear search and run default list */
        public void ClearSearch()
        {
            FirstNameSearch = string.Empty;
            LastNameSearch = string.Empty;
            PhoneSearch = string.Empty;
            ZipSearch = string.Empty;
            LoadCustomers();
        }
    }
}