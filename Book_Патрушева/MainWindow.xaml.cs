using Book_Патрушева.Classes;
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

namespace Book_Патрушева
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Classes.Author> AllAuther = Classes.Author.AllAuthors();
        public List<Classes.Book> AllBook = Classes.Book.AllBook();
        public List<Classes.Genre> AllGenre = Classes.Genre.AllGenres();
        public MainWindow()
        {
            InitializeComponent();
            AddAuthors();   
            AddGenres();
            AddYears();

            CreateUI(AllBook);
        }

        public void CreateUI(List<Classes.Book> AllBooks)
        {
            parent.Children.Clear();
            foreach (Classes.Book book in AllBooks)
            {
                parent.Children.Add(new Elements.Element(book));
            }
        }

        // метод добавления авторов в выподающий список
        public void AddAuthors()
        {
            // пункт выберите
            cbAuthors.Items.Add("Выберите ...");
            foreach (Classes.Author author in AllAuther)
                cbAuthors.Items.Add(author.FIO);

        }

        // жанр в выпод. список
        public void AddGenres()
        {
            cbGenres.Items.Add("Выберите ...");
            foreach (Classes.Genre genre in AllGenre)
                cbGenres.Items.Add(genre.Name);
        }

        public void AddYears()
        {
            cbYear.Items.Add("Выберите ...");
            // коллекция из годов
            List<int> AllYears = new List<int>();
            foreach (Classes.Book book in AllBook)
                // елси в коллекции нет нужного года
                if (AllYears.Find(x => x == book.Year) == 0)
                {
                    AllYears.Add(book.Year);
                    cbYear.Items.Add(book.Year);
                }
        }

        private void Search_Book(object sender, KeyEventArgs e)
        {
            Search();
        }

        private void SelectAuthor(object sender, SelectionChangedEventArgs e)
        {
            Search();
        }

        public void Search()
        {
            List<Classes.Book> FindBook = AllBook.FindAll(x => x.Name.ToLower().Contains(tbSearch.Text.ToLower()));

            // если выбран автор
            if (cbAuthors.SelectedIndex > 0)
            {
                Classes.Author SelectAuthor =AllAuther.Find(x => x.FIO == cbAuthors.SelectedItem.ToString());
                FindBook = FindBook.FindAll(x => x.Authors.Find(y => y.Id == SelectAuthor.Id) != null);
            }

            // елси выбран жанр
            if (cbGenres.SelectedIndex > 0)
            {
                Classes.Genre SelectGender = AllGenre.Find(x => x.Name == cbGenres.SelectedItem.ToString());
                FindBook = FindBook.FindAll(x => x.Genres.Find(y => y.Id == SelectGender.Id) != null);
            }

            // елси выбран год
            if (cbYear.SelectedIndex > 0)
            {
                FindBook = FindBook.FindAll(x => x.Year == Convert.ToInt32(cbYear.SelectedItem.ToString()));
               
            }
            CreateUI(FindBook);
        }
    }
}
