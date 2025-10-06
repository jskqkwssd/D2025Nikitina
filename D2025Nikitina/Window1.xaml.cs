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
using System.Windows.Shapes;

namespace D2025Nikitina
{
    public partial class GuestForm : Window
    {
        private Guest _guest;

        public GuestForm(Guest guest = null)
        {
            InitializeComponent();
            _guest = guest;

            if (_guest != null)
            {
                txtFirstName.Text = _guest.FirstName;
                txtLastName.Text = _guest.LastName;
                txtPhoneNumber.Text = _guest.PhoneNumber;
                txtEmail.Text = _guest.Email;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new HotelContext())
            {
                if (_guest == null)
                {
                    // Добавление нового гостя
                    _guest = new Guest
                    {
                        FirstName = txtFirstName.Text,
                        LastName = txtLastName.Text,
                        PhoneNumber = txtPhoneNumber.Text,
                        Email = txtEmail.Text
                    };
                    context.Guests.Add(_guest);
                }
                else
                {
                    // Обновление существующего гостя
                    _guest.FirstName = txtFirstName.Text;
                    _guest.LastName = txtLastName.Text;
                    _guest.PhoneNumber = txtPhoneNumber.Text;
                    _guest.Email = txtEmail.Text;
                    context.Guests.Update(_guest);
                }
                context.SaveChanges();
            }
            DialogResult = true; 
            Close();
        }
    }
}
