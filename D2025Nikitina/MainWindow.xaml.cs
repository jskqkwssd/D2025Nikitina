using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace D2025Nikitina
{
   
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoadGuests_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new D2025Nikitina())
            {
                var guests = context.Guests.ToList();
                dataGridGuests.ItemsSource = guests;
                


            }
        }

        private void LoadRooms_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new D2025NikitinaContext())
            {
                var rooms = context.Rooms.ToList();
                dataGridRooms.ItemsSource = rooms;
            }
        }

        private void LoadBookings_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new D2025NikitinaContext())
            {
                var bookings = context.Bookings.ToList();
                dataGridBookings.ItemsSource = bookings;
            }
        }
    }
}

