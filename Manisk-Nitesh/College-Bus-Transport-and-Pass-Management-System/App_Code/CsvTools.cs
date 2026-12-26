using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public static class CsvTools
{
    public static List<string[]> Read(string csv)
    {
        var result=new List<string[]>();var fields=new List<string>();var cell=new StringBuilder();bool quote=false;
        csv=csv.TrimStart('\ufeff');
        for(int i=0;i<csv.Length;i++)
        {
            char c=csv[i];
            if(quote)
            {
                if(c=='"' && i+1<csv.Length && csv[i+1]=='"'){cell.Append('"');i++;}
                else if(c=='"')quote=false;
                else cell.Append(c);
            }
            else if(c=='"')
            {
                if(cell.Length>0)throw new ArgumentException("Invalid CSV quoting.");
                quote=true;
            }
            else if(c==','){fields.Add(cell.ToString());cell.Clear();}
            else if(c=='\r'||c=='\n')
            {
                if(c=='\r' && i+1<csv.Length&&csv[i+1]=='\n')i++;
                fields.Add(cell.ToString());cell.Clear();
                if(!(fields.Count==1 && fields[0]==""))result.Add(fields.ToArray());
                fields.Clear();
            }
            else cell.Append(c);
        }
        if(quote)throw new ArgumentException("Incomplete quoted CSV field.");
        if(fields.Count>0||cell.Length>0){fields.Add(cell.ToString());result.Add(fields.ToArray());}
        if(result.Count>501)throw new ArgumentException("Import supports 500 data rows at a time.");
        return result;
    }
    public static string Cell(object value)
    {
        string s=Convert.ToString(value)??"";
        // Mitigate spreadsheet formula injection when opening exported CSV in Excel.
        if(s.Length>0 && (s[0]=='='||s[0]=='+'||s[0]=='-'||s[0]=='@'||s[0]=='\t'||s[0]=='\r'))s="'"+s;
        return "\""+s.Replace("\"","\"\"")+"\"";
    }
    public static string Write(System.Data.DataTable table,string[] fields)
    {
        var sb=new StringBuilder();sb.AppendLine(String.Join(",",fields));
        foreach(System.Data.DataRow row in table.Rows)
        {
            var c=new List<string>();foreach(string name in fields)c.Add(Cell(row[name]));
            sb.AppendLine(String.Join(",",c));
        }
        return sb.ToString();
    }
}
