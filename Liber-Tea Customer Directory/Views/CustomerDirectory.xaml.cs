using System.Text;
using System.Windows;
using Liber_Tea_Customer_Directory.Models;
using System.Windows.Controls;
using Liber_Tea_Customer_Directory.ViewModels;
using System.Windows.Media;

namespace Liber_Tea_Customer_Directory;

public partial class CustomerDirectory : Window
{
    private CustomerViewModel viewModel;

    /* constructor */
    public CustomerDirectory()
    {
        InitializeComponent();
        viewModel = new CustomerViewModel();
        DataContext = viewModel;
    }

    /* Function that runs at the beginning of an edit in order to disable editing primary id */
    private void CustomerDataGrid_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
    {
        // Prevent editing id column
        if (e.Column.Header.ToString() == "ID")
        {
            e.Cancel = true;
            return;
        }
    }

    private Button FindCancelButtonInSameRow(Button sourceButton)
    {
        StackPanel parent = sourceButton.Parent as StackPanel;
        if (parent != null)
        {
            foreach (var child in parent.Children)
            {
                if (child is Button btn && btn.Content?.ToString() == "Cancel")
                {
                    return btn;
                }
            }
        }
        return null;
    }

    /* handle save button click */
    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        // Force data grid to commit pending edits (once for cell once for row)
        CustomerDataGrid.CommitEdit();
        CustomerDataGrid.CommitEdit();

        Button button = sender as Button;
        Customer customer = button?.Tag as Customer;
        if (customer != null)
        {
            viewModel.UpdateCustomer(customer);

            CustomerDataGrid.IsReadOnly = true;
            button.Content = "Edit";
            button.Background = Brushes.RoyalBlue;
            button.Click -= SaveButton_Click;
            button.Click += EditButton_Click;

            Button cancelButton = FindCancelButtonInSameRow(button);
            if (cancelButton != null)
            {
                cancelButton.Visibility = Visibility.Collapsed;
            }
        }
    }

    /* handle edit button click */
    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        Button button = sender as Button;
        Customer customer = button?.Tag as Customer;

        if (customer != null)
        {
            CustomerDataGrid.IsReadOnly = false;
            button.Content = "Save";
            button.Background = Brushes.Blue;
            button.Click -= EditButton_Click;
            button.Click += SaveButton_Click;

            Button cancelButton = FindCancelButtonInSameRow(button);
            if (cancelButton != null)
            {
                cancelButton.Visibility = Visibility.Visible;
            }
        }
    }

    /* handle search button click */
    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        viewModel.FirstNameSearch = FirstNameTextBox.Text;
        viewModel.LastNameSearch = LastNameTextBox.Text;
        viewModel.PhoneSearch = PhoneTextBox.Text;
        viewModel.ZipSearch = ZipTextBox.Text;

        viewModel.PerformSearch();
    }

    /* handle clear button click */
    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        FirstNameTextBox.Text = "";
        LastNameTextBox.Text = "";
        PhoneTextBox.Text = "";
        ZipTextBox.Text = "";

        viewModel.ClearSearch();
    }
    /* handle cancel button click */
    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        viewModel.LoadCustomers();
        FirstNameTextBox.Text = "";
        LastNameTextBox.Text = "";
        PhoneTextBox.Text = "";
        ZipTextBox.Text = "";
        viewModel.ClearSearch();
        // Set UI back to non edit mode
        CustomerDataGrid.IsReadOnly = true;
        
    }
    /* handle add customer button click */
    private void AddCustomerButton_Click(object sender, RoutedEventArgs e)
    {
        AddCustomerOverlay.Visibility = Visibility.Visible;
    }

    /* handle cancel add customer */
    private void CancelAddCustomer_Click(object sender, RoutedEventArgs e)
    {
        AddCustomerOverlay.Visibility = Visibility.Collapsed;
    }
    /* handle confirm add customer */
    private void ConfirmAddCustomer_Click(object sender, RoutedEventArgs e)
    {
        // Simple validation (didn't have time to go more complex)
        if (string.IsNullOrWhiteSpace(NewFirstNameTextBox.Text) ||
            string.IsNullOrWhiteSpace(NewLastNameTextBox.Text))
        {
            MessageBox.Show("First Name and Last Name are required.", "Validation Error");
            return;
        }

        if (NewDobDatePicker.SelectedDate == null)
        {
            MessageBox.Show("Date of Birth is required.", "Validation Error");
            return;
        }

        // Create a customer class using data provided in form
        Customer newCustomer = new Customer
        {
            firstName = NewFirstNameTextBox.Text.Trim(),
            lastName = NewLastNameTextBox.Text.Trim(),
            street = NewStreetTextBox.Text.Trim(),
            city = NewCityTextBox.Text.Trim(),
            zip = NewZipTextBox.Text.Trim(),
            phone = NewPhoneTextBox.Text.Trim(),
            dob = DateOnly.FromDateTime(NewDobDatePicker.SelectedDate.Value)
        };

        // Use viewmodel function to insert the customer to db
        viewModel.AddCustomer(newCustomer);

        // Clear fields so its empty on next entry
        NewFirstNameTextBox.Text = "";
        NewLastNameTextBox.Text = "";
        NewStreetTextBox.Text = "";
        NewCityTextBox.Text = "";
        NewZipTextBox.Text = "";
        NewPhoneTextBox.Text = "";
        NewDobDatePicker.SelectedDate = null;

        // Hide Add Customer Pop Up
        AddCustomerOverlay.Visibility = Visibility.Collapsed;
    }
}