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
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        User User=new User();
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            using (ECommerceDBEntities ec = new ECommerceDBEntities())
            {
                var f=ec.Users.FirstOrDefault(x=>x.Email==em.Text && x.Password==pas.Password).ToString();
                if (f!=null)
                {
                    //User.Email=em.Text;
                    //User.Password=pas.Password;
                    //ec.Users.Add(User);
                    //ec.SaveChanges();
                }
                else
                {
                    MessageBox.Show("you dont have account");
                }
                if (em.Text == "")
                {
                    MessageBox.Show("please write your email");
                }
                else if (pas.Password == "")
                {
                    MessageBox.Show("please write your password");
                }
            }
        }
    }
}
