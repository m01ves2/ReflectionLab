namespace ReflectionLab
{
    public class Book
    {
        public string Title { get; private set; }
        public int TitleLength => Title.Length;

        public Book(string title)
        {
            Title = title;
        }

        public void Rename(string newTitle)
        {
            Title = newTitle;
        }

        public override string ToString()
        {
            return "Title: " + Title;
        }

        public string ToString(string prefix)
        {
            return $"Title: {prefix} " + Title;
        }
    }
}
