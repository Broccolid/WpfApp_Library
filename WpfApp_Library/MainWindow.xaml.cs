using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp_Library
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            List<Book> books = new List<Book>
            {
                new Book { Title="The Hobbit", Language="English", PageCount=328, ImagePath="C:\\Users\\aviel\\source\\repos\\WpfApp_Library\\WpfApp_Library\\Books\\The Hobbit", BorrowedDate=new DateTime(2025, 9, 10), ReturnDate=null },
                new Book { Title="The Little Prince", Language="French", PageCount=96, ImagePath="C:\\Users\\aviel\\source\\repos\\WpfApp_Library\\WpfApp_Library\\Books\\The Little Prince", BorrowedDate=new DateTime(2025, 8, 15), ReturnDate=new DateTime(2025, 8, 22) }, 
                new Book { Title="Harry Potter", Language="English", PageCount=309, ImagePath="C:\\Users\\aviel\\source\\repos\\WpfApp_Library\\WpfApp_Library\\Books\\Harry Potter", BorrowedDate=new DateTime(2025, 8, 25), ReturnDate=null }, 
                new Book { Title="Alice's Adventures in Wonderland", Language="Spanish", PageCount=863, ImagePath="C:\\Users\\aviel\\source\\repos\\WpfApp_Library\\WpfApp_Library\\Books\\Alice's Adventures in Wonderland.jpg", BorrowedDate=new DateTime(2025, 7, 20), ReturnDate=new DateTime(2025, 7, 30) }, 
                new Book { Title="Angels & Demons", Language="Russian", PageCount=671, ImagePath="C:\\Users\\aviel\\source\\repos\\WpfApp_Library\\WpfApp_Library\\Books\\Angels & Demons.jpg", BorrowedDate=null, ReturnDate=null } 
            };



            foreach (Book book in books)
            {
                UserControl1 usercontrol = new UserControl1(book);
                usercontrol.NameClickedEvent += Usercontrol1_NameClickedEvent;
                spBooks.Children.Add(usercontrol);
            }
        }

        private void Usercontrol1_NameClickedEvent(object? sender, EventArgs e)
        {
            if (sender is UserControl1 usercontrol)
            {
                if (usercontrol.BookData.BorrowedDate != null) 
                {
                    if (usercontrol.BookData.ReturnDate != null && usercontrol.BookData.ReturnDate < DateTime.Now)
                    {
                        MessageBox.Show("The book is available for loan.");
                    }
                    else
                    {
                        int days = (DateTime.Now - usercontrol.BookData.BorrowedDate.Value).Days;
                        MessageBox.Show($"The book is Borrowed {days} days");
                    }
                }
                else
                {
                    MessageBox.Show("The book is available for loan.");
                }
            }
        }
    }

    public class Book
    {
        public string Title { get; set; }
        public string Language { get; set; }
        public int PageCount { get; set; }
        public string ImagePath { get; set; }
        public DateTime? BorrowedDate { get; set; } 
        public DateTime? ReturnDate { get; set; } 
    }
}