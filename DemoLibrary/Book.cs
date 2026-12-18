using System;
using System.Collections.Generic;
using System.Text;

namespace DemoLibrary
{
    [Obsolete("Demo attribute on Book")]
    public class Book
    {
        public string Title { get; private set; }
        public int TitleLength => Title.Length;

        public Book(string title)
        {
            Title = "[stringTitle]: " + title;
        }

        public Book(object titleObject)
        {
            Title = "[objectTitle]: " + (string)titleObject;
        }

        public void Rename(string newTitle)
        {
            Title = newTitle;
        }

        public override string ToString()
        {
            return "Title: " + Title;
        }

        [Obsolete("Use the new overload.")]
        public string ToString(string prefix)
        {
            return $"Title: {prefix} " + Title;
        }
    }
}
