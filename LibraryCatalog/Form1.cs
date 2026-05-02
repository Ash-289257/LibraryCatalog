using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryCatalog.Models;

namespace LibraryCatalog
{
    public partial class Form1 : Form
    {
        private List<Book> books = new List<Book>();
        private void RefreshList()
        {
            lstBooks.Items.Clear();

            foreach (Book b in books)
            {
                lstBooks.Items.Add(b.Title + " - " + b.ISBN);
            }
        }
        public Form1()
        {
            InitializeComponent();
            books = new List<Book>();   // creates empty list

            books.Add(new Book());       // adds default book

            RefreshList();               // updates ListBox
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtISBN.Text == "" || txtTitle.Text == "" || txtAuthor.Text == "")
            {
                MessageBox.Show("Fill ISBN, Title, Author first!");
                return;
            }

            Book newBook;

            // if Year and Copies are empty → partial constructor
            if (txtYear.Text == "" && txtCopies.Text == "")
            {
                newBook = new Book(txtISBN.Text, txtTitle.Text, txtAuthor.Text);
            }
            else
            {
                int year;
                int copies;

                if (!int.TryParse(txtYear.Text, out year))
                {
                    MessageBox.Show("Invalid Year!");
                    return;
                }

                if (!int.TryParse(txtCopies.Text, out copies))
                {
                    MessageBox.Show("Invalid Copies!");
                    return;
                }

                newBook = new Book(txtISBN.Text, txtTitle.Text, txtAuthor.Text, year, copies);
            }

            books.Add(newBook);
            RefreshList();
        }

        private void lstBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lstBooks.SelectedIndex;

            if (index >= 0)
            {
                txtDetails.Text = books[index].GetDetails();
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            int index = lstBooks.SelectedIndex;

            if (index >= 0)
            {
                bool success = books[index].BorrowCopy();

                if (!success)
                {
                    MessageBox.Show("No copies available!");
                }

                txtDetails.Text = books[index].GetDetails();
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            int index = lstBooks.SelectedIndex;

            if (index >= 0)
            {
                books[index].ReturnCopy();
                txtDetails.Text = books[index].GetDetails();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int index = lstBooks.SelectedIndex;

            if (index >= 0)
            {
                books.RemoveAt(index);
                RefreshList();
                txtDetails.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtISBN.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            txtCopies.Clear();

            txtISBN.Focus();
        }
    }
}
