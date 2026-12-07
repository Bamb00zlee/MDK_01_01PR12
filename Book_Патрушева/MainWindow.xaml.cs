using Book_Патрушева.Classes;
using Microsoft.Win32;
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

        private void Get_Load(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (dialog.ShowDialog() != true)
                return;

            string[] lines = System.IO.File.ReadAllLines(dialog.FileName);

            List<Classes.Author> loadedAuthors = new List<Classes.Author>();
            List<Classes.Genre> loadedGenres = new List<Classes.Genre>();
            List<Classes.Book> loadedBooks = new List<Classes.Book>();

            string section = "";

            foreach (string line in lines)
            {
                if (line == "АВТОРЫ") { section = "authors"; continue; }
                if (line == "ЖАНРЫ") { section = "genres"; continue; }
                if (line == "КНИГИ") { section = "books"; continue; }
                if (line == "") continue;

                string[] parts = line.Split('|');

                if (section == "authors")
                {
                    loadedAuthors.Add(new Classes.Author(Convert.ToInt32(parts[0]), parts[1]));
                }
                else if (section == "genres")
                {
                    loadedGenres.Add(new Classes.Genre(Convert.ToInt32(parts[0]), parts[1]));
                }
                else if (section == "books")
                {
                    // жанры книги — parts[2] разбить по запятой, найти в loadedGenres
                    List<Classes.Genre> bookGenres = new List<Classes.Genre>();
                    if (parts[2] != "")
                    {
                        foreach (string gId in parts[2].Split(','))
                        {
                            Classes.Genre found = loadedGenres.Find(x => x.Id == Convert.ToInt32(gId));
                            if (found != null)
                                bookGenres.Add(found);
                        }
                    }

                    // авторы книги — parts[3] разбить по запятой, найти в loadedAuthors
                    List<Classes.Author> bookAuthors = new List<Classes.Author>();
                    if (parts[3] != "")
                    {
                        foreach (string aId in parts[3].Split(','))
                        {
                            Classes.Author found = loadedAuthors.Find(x => x.Id == Convert.ToInt32(aId));
                            if (found != null)
                                bookAuthors.Add(found);
                        }
                    }

                    loadedBooks.Add(new Classes.Book(
                        Convert.ToInt32(parts[0]),
                        parts[1],
                        bookGenres,
                        bookAuthors,
                        Convert.ToInt32(parts[4])   // ← год из parts[4]
                    ));
                }

                AllAuther = loadedAuthors;
                AllGenre = loadedGenres;
                AllBook = loadedBooks;

                cbAuthors.Items.Clear();
                AddAuthors();

                cbGenres.Items.Clear();
                AddGenres();

                cbYear.Items.Clear();
                AddYears();

                CreateUI(AllBook);

                MessageBox.Show("Загружено");
            }
        }

        private void Get_Save(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (dialog.ShowDialog() != true)
                return;

            List<string> lines = new List<string>();

            lines.Add("АВТОРЫ");
            foreach (Classes.Author a in AllAuther)
                lines.Add(a.Id + "|" + a.FIO);

            lines.Add("ЖАНРЫ");
            foreach (Classes.Genre g in AllGenre)
                lines.Add(g.Id + "|" + g.Name);

            lines.Add("КНИГИ");
            foreach (Classes.Book b in AllBook)
                lines.Add(b.Id + "|" + b.Name + "|" + b.Year);

            System.IO.File.WriteAllLines(dialog.FileName, lines);

            MessageBox.Show("Сохранено");
        }
    }
}
