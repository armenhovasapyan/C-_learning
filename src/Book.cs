using System;

namespace src {
    class Book {
        private string title, author, intro;

        private short pages;

        public void setValues(string title, string author) {
            this.title = title;
            this.author = author;
        }

        public void printValues() {
            Console.WriteLine(this.author + " wrote book: <" + this.title + ">");
        }
    }
}