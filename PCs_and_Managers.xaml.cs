using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CMCS_Prototype
{
    /// <summary>
    /// Interaction logic for PCs_and_Managers.xaml
    /// </summary>
    public partial class PCs_and_Managers : Window
    {
        public PCs_and_Managers()
        {
            InitializeComponent();
            Loaded += PCs_and_Managers_Loaded;
        }

        private void PCs_and_Managers_Loaded(object sender, RoutedEventArgs e)
        {
            loadPendingClaims();

        }

        private void loadPendingClaims()
        {
            // Code to load pending claims goes here
            try
            {
                List<PendingClaim> claims = new List<PendingClaim>
                {
                    new PendingClaim { Id = 1001, LecturerName = "Dr. Smith", Month = "January", Hours = 45, Date = "2025-01-15" },
                    new PendingClaim { Id = 1002, LecturerName = "Prof. Johnson", Month = "October", Hours = 38, Date = "2025-10-10" },
                    new PendingClaim { Id = 1003, LecturerName = "Dr. Van Wyk", Month = "March", Hours = 42, Date = "2025-03-12" },
                    new PendingClaim { Id = 1004, LecturerName = "Ms. Qwaqwa", Month = "November", Hours = 40, Date = "2025-11-05" },
                    new PendingClaim { Id = 1005, LecturerName = "Mr. James", Month = "July", Hours = 36, Date = "2025-07-20" }
                };
                PendingClaimsDataGrid.ItemsSource = claims;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading pending claims: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApproveButton_Click(object sender, RoutedEventArgs e)
        {
            // Code to approve selected claim goes here
            if (sender is Button button && button.DataContext is PendingClaim claim )
            {
                MessageBox.Show($"Claim ID {claim.Id} from {claim.LecturerName} has been approved.", 
                    "Approval Successful",
                    MessageBoxButton.OK, 
                    MessageBoxImage.Information);
               
            }
            else
            {
                MessageBox.Show("Please select a claim to approve.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RejectButton_Click(object sender, RoutedEventArgs e)
        {
            // Code to reject selected claim goes here
            if (sender is Button button && button.DataContext is PendingClaim claim)
            {
                MessageBox.Show($"Claim ID {claim.Id} from {claim.LecturerName} has been rejected.",
                    "Rejection Successful",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Please select a claim to reject.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ViewDetailsButton_ClickObject(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is PendingClaim claim)
            {
                MessageBox.Show($"Claim Details:\n\n" +
                    $"ID: {claim.Id}\n" +
                    $"Lecturer Name: {claim.LecturerName}\n" +
                    $"Month: {claim.Month}\n" +
                    $"Hours: {claim.Hours}\n" +
                    $"Date Submitted: {claim.Date}",
                    "Claim Details",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private class PendingClaim
        {
            public int Id { get; set; }
            public string LecturerName { get; set; }
            public string Month { get; set; }
            public int Hours { get; set; }
            public string Date { get; set; }
        }
    }
}
