using System;
public static class NotificationsService
{
    public static void Add(int userId,string title,string body)
    {
        Db.Run("INSERT dbo.Notifications(UserId,Title,Body) VALUES(@id,@title,@body)",
            Db.P("@id",userId),Db.P("@title",Input.Required(title,"Title",120)),Db.P("@body",Input.Required(body,"Message",400)));
    }
    public static void Admins(string title,string body)
    {
        var t=Db.Table("SELECT UserId FROM dbo.Users WHERE UserRole='Admin' AND IsActive=1");
        foreach(System.Data.DataRow row in t.Rows)Add(Convert.ToInt32(row["UserId"]),title,body);
    }
}
