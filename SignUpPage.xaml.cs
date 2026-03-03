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

namespace trial_A
{
    /// <summary>
    /// Interaction logic for SignUpPage.xaml
    /// </summary>
    public partial class SignUpPage : Page
    {
        User user = new User();
        public SignUpPage()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new LoginPage());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            using(ECommerceDBEntities t = new ECommerceDBEntities())
            {
              
             string pass=pas.Password;
                string con=confpas.Password;
                var v=t.Users.Where(x=>x.Password==pas.Password && x.Password==confpas.Password).ToString();
                if (v != null)
                { 
                    if(pass!=con)
                    {
                        MessageBox.Show("password doesn't match confirm password");
                    }
                    
                    if (fullname == null)
                    {
                        MessageBox.Show("please write your full name");
                    }
                    else if (email == null)
                    {
                        MessageBox.Show("please write your email");
                    }
                    else if (pas.Password == null)
                    {
                        MessageBox.Show("please write your password");
                    }
                    else if (confpas.Password == null)
                    {
                        MessageBox.Show("confirm your password please");
                    }

                    
                    {
                        user.FullName = fullname.Text;
                        user.Password = confpas.Password;
                        user.Email = email.Text;
                        t.Users.Add(user);
                        t.SaveChanges();
                    }
                    this.NavigationService.Navigate(new LoginPage());
                }
               
              
            }
        }
    }
}
