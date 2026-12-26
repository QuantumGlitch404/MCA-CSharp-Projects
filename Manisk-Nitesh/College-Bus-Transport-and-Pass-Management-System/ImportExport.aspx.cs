using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
public partial class ImportExport:SecurePage
{
    private static readonly string[] StudentHeaders={"EnrollmentNo","FullName","Course","Semester","Phone","IsActive"};
    private static readonly string[] BusHeaders={"BusNumber","Capacity","DriverName","ContactPhone","IsActive"};
    private string[] Headers(){return ddlType.SelectedValue=="Students"?StudentHeaders:BusHeaders;}
    private static bool Active(string v)
    {if(v!="1"&&v!="0")throw new ArgumentException("IsActive must be 0 or 1.");return v=="1";}
    protected void btnImport_Click(object sender,EventArgs e)
    {
        try
        {
            if(!fileCsv.HasFile || fileCsv.PostedFile.ContentLength<=0 || fileCsv.PostedFile.ContentLength>1024*1024)
                throw new ArgumentException("Choose a CSV file smaller than 1 MB.");
            string text;using(var read=new StreamReader(fileCsv.FileContent,Encoding.UTF8,true))text=read.ReadToEnd();
            var rows=CsvTools.Read(text);var cols=Headers();
            if(rows.Count==0 || rows[0].Length!=cols.Length)throw new ArgumentException("CSV columns do not match the selected format.");
            for(int i=0;i<cols.Length;i++)if(rows[0][i].Trim()!=cols[i])throw new ArgumentException("CSV header mismatch: expected "+String.Join(",",cols));
            // Prevalidate every record, then import all within one transaction.
            var cleaned=new List<object[]>();
            for(int i=1;i<rows.Count;i++)
            {
                var r=rows[i];if(r.Length!=cols.Length)throw new ArgumentException("Incorrect number of fields on CSV line "+(i+1));
                if(ddlType.SelectedValue=="Students")cleaned.Add(new object[]{Input.Required(r[0],"Enrollment",30),Input.Required(r[1],"Name",100),
                  Input.Required(r[2],"Course",80),Input.PositiveInt(r[3],"Semester",12),Input.Phone(r[4],"Phone"),Active(r[5])});
                else cleaned.Add(new object[]{Input.Required(r[0],"Bus",20),Input.PositiveInt(r[1],"Capacity",100),
                  Input.Required(r[2],"Driver",100),Input.Phone(r[3],"Phone"),Active(r[4])});
            }
            int added=0;
            using(var con=Db.Open())using(var tx=con.BeginTransaction(IsolationLevel.Serializable))
            {
                foreach(var r in cleaned)
                using(var cmd=new SqlCommand(ddlType.SelectedValue=="Students"?
                 @"IF NOT EXISTS(SELECT 1 FROM dbo.Students WITH(UPDLOCK,HOLDLOCK) WHERE EnrollmentNo=@a)
                   BEGIN INSERT dbo.Students(EnrollmentNo,FullName,Course,Semester,Phone,IsActive) VALUES(@a,@b,@c,@d,@e,@f); SELECT 1; END ELSE SELECT 0;":
                 @"IF NOT EXISTS(SELECT 1 FROM dbo.Buses WITH(UPDLOCK,HOLDLOCK) WHERE BusNumber=@a)
                   BEGIN INSERT dbo.Buses(BusNumber,Capacity,DriverName,ContactPhone,IsActive) VALUES(@a,@b,@c,@d,@e); SELECT 1; END ELSE SELECT 0;",con,tx))
                {
                    for(int j=0;j<r.Length;j++)cmd.Parameters.AddWithValue("@"+(char)('a'+j),r[j]);
                    added+=Convert.ToInt32(cmd.ExecuteScalar());
                }
                tx.Commit();
            }
            Input.Message(lblMessage,added+" records imported; "+(cleaned.Count-added)+" duplicates skipped.",false);
        }
        catch(ArgumentException ex){Input.Message(lblMessage,ex.Message,true);}
        catch(SqlException){Input.Message(lblMessage,"CSV import failed; no data was committed.",true);}
    }
    protected void btnExport_Click(object sender,EventArgs e)
    {
        string which=ddlType.SelectedValue;
        var rows=Db.Table(which=="Students"?
           "SELECT EnrollmentNo,FullName,Course,Semester,Phone,CONVERT(int,IsActive) AS IsActive FROM dbo.Students ORDER BY EnrollmentNo":
           "SELECT BusNumber,Capacity,DriverName,ContactPhone,CONVERT(int,IsActive) AS IsActive FROM dbo.Buses ORDER BY BusNumber");
        byte[] data=new UTF8Encoding(true).GetPreamble();
        string csv=CsvTools.Write(rows,Headers());byte[] contents=Encoding.UTF8.GetBytes(csv);
        Response.Clear();Response.ContentType="text/csv; charset=utf-8";
        Response.AddHeader("Content-Disposition","attachment; filename=CampusTransit_"+which+".csv");
        Response.BinaryWrite(data);Response.BinaryWrite(contents);
        Response.Flush();Context.ApplicationInstance.CompleteRequest();
        Response.SuppressContent=true;
    }
}
