using System;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;

public static class Input
{
    public static string Required(string value, string label, int maxLength)
    {
        string result = (value ?? "").Trim();
        if (result.Length == 0 || result.Length > maxLength)
            throw new ArgumentException(label + " is required (maximum " + maxLength + " characters).");
        return result;
    }

    // Allow an optional country code and common separators, but validate the digits.
    public static string Phone(string value, string label)
    {
        string result = Required(value, label, 20);
        int digits = 0;
        for (int i = 0; i < result.Length; i++)
        {
            char ch = result[i];
            if (ch >= '0' && ch <= '9') digits++;
            else if (ch != '+' || i != 0)
            {
                if (ch != ' ' && ch != '-' && ch != '(' && ch != ')')
                    throw new ArgumentException(label + " contains an invalid character.");
            }
        }
        if (digits < 10 || digits > 15)
            throw new ArgumentException(label + " must contain 10 to 15 digits.");
        return result;
    }

    public static int PositiveInt(string value, string label, int max)
    {
        int result;
        if (!int.TryParse(value, out result) || result < 1 || result > max)
            throw new ArgumentException(label + " must be between 1 and " + max + ".");
        return result;
    }

    public static int SelectId(DropDownList list, string label)
    {
        int id;
        if (!int.TryParse(list.SelectedValue, out id) || id <= 0)
            throw new ArgumentException("Please choose a valid " + label + ".");
        return id;
    }

    public static DateTime Date(string value, string label)
    {
        DateTime result;
        if (!DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out result))
            throw new ArgumentException(label + " must be a valid date.");
        return result.Date;
    }

    public static TimeSpan Time(string value, string label)
    {
        TimeSpan result;
        if (!TimeSpan.TryParseExact(value, @"hh\:mm", CultureInfo.InvariantCulture, out result)
            || result < TimeSpan.Zero || result >= TimeSpan.FromDays(1))
            throw new ArgumentException(label + " must use HH:mm (24-hour format).");
        return result;
    }

    public static void Message(Label label, string message, bool error)
    {
        label.Text = HttpUtility.HtmlEncode(message);
        label.CssClass = error ? "feedback feedback-error" : "feedback feedback-success";
    }
}
