

public class Post
{
    public string text;
    public int Likes;
    public string comment;

    public void SetPost(string text)
    {
        Console.WriteLine(text);
    }
    public void AddLike(int Likes)
    {
       Console.WriteLine(Likes + 1);
    }
    public void AddComment(string comment)
    {
        Console.WriteLine(comment);
    }
    public void GetInfo()
    {
        Console.WriteLine(text);
        Console.WriteLine(Likes);
        Console.WriteLine(comment);
    }
}