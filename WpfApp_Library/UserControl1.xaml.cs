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

namespace WpfApp_Library
{
    /// <summary>
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class UserControl1 : UserControl
    {
        public Book BookData { get; private set; }
        public event EventHandler? NameClickedEvent;

        public UserControl1(Book book)
        {
            InitializeComponent();
            this.BookData = book;

            this.txtTitle.Text = book.Title;
            this.txtLanguage.Text = book.Language;
            this.numOfPages.Text = book.PageCount.ToString();
            this.imgBook.Source = new BitmapImage(new Uri(book.ImagePath, UriKind.RelativeOrAbsolute));



            txtTitle.MouseLeftButtonDown += TxtTitle_MouseLeftButtonDown;
        }

        private void TxtTitle_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            NameClickedEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
