using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
public partial class Students : SecurePage
{
    protected void Page_Load(object sender,EventArgs e){if(!IsPostBack)BindGrid();}
    private void BindGrid()
    {
        gvStudents.DataSource=Db.Table(@"SELECT StudentId,EnrollmentNo,FullName,Course,Semester,Phone,
         CASE WHEN IsActive=1 THEN 'Active' ELSE 'Inactive' END Status FROM dbo.Students
         WHERE @search='' OR EnrollmentNo LIKE @like OR FullName LIKE @like ORDER BY FullName",
         Db.P("@search",txtSearch.Text.Trim()),Db.P("@like","%"+txtSearch.Text.Trim()+"%"));gvStudents.DataBind();
    }
    protected void btnSearch_Click(object sender,EventArgs e){BindGrid();}
    private void Clear(){hidId.Value="";txtEnrollment.Text="";txtName.Text="";txtCourse.Text="";txtSemester.Text="";txtPhone.Text="";ddlActive.SelectedValue="1";}
    protected void btnClear_Click(object sender,EventArgs e){Clear();}
    protected void btnSave_Click(object sender,EventArgs e) { Save(false); }
    protected void btnUpdate_Click(object sender,EventArgs e) { Save(true); }
    private void Save(bool editing)
    {
        try
        {
            string roll=Input.Required(txtEnrollment.Text,"Enrollment number",30);
            string name=Input.Required(txtName.Text,"Full name",100);
            string course=Input.Required(txtCourse.Text,"Course",80);
            int sem=Input.PositiveInt(txtSemester.Text,"Semester",12);
            string phone=Input.Phone(txtPhone.Text,"Phone number");
            int id;
            if (!Int32.TryParse(hidId.Value,out id) || id <= 0) id = 0;
            if (editing && id == 0) throw new ArgumentException("Select a student using Edit before clicking Update.");
            if(editing)
            {
                int changed=Db.Run(@"UPDATE dbo.Students SET EnrollmentNo=@roll,FullName=@name,Course=@course,Semester=@sem,
                  Phone=@phone,IsActive=@active WHERE StudentId=@id",Db.P("@roll",roll),Db.P("@name",name),Db.P("@course",course),
                  Db.P("@sem",sem),Db.P("@phone",phone),Db.P("@active",ddlActive.SelectedValue=="1"),Db.P("@id",id));
                if (changed != 1) throw new ArgumentException("Student not found. Reload and try again.");
            }
            else Db.Run(@"INSERT INTO dbo.Students(EnrollmentNo,FullName,Course,Semester,Phone,IsActive)
                  VALUES(@roll,@name,@course,@sem,@phone,@active)",Db.P("@roll",roll),Db.P("@name",name),Db.P("@course",course),
                  Db.P("@sem",sem),Db.P("@phone",phone),Db.P("@active",ddlActive.SelectedValue=="1"));
            Clear();BindGrid();Input.Message(lblMessage,editing ? "Student updated." : "Student added.",false);
        }
        catch(SqlException){Input.Message(lblMessage,"Unable to save student. Enrollment number must be unique.",true);}
        catch(ArgumentException ex){Input.Message(lblMessage,ex.Message,true);}
    }
    protected void gvStudents_SelectedIndexChanged(object sender,EventArgs e)
    {
        int id=Convert.ToInt32(gvStudents.SelectedDataKey.Value);var t=Db.Table("SELECT * FROM dbo.Students WHERE StudentId=@id",Db.P("@id",id));if(t.Rows.Count==0)return;
        DataRow r=t.Rows[0];hidId.Value=id.ToString();txtEnrollment.Text=r["EnrollmentNo"].ToString();txtName.Text=r["FullName"].ToString();
        txtCourse.Text=r["Course"].ToString();txtSemester.Text=r["Semester"].ToString();txtPhone.Text=r["Phone"].ToString();
        ddlActive.SelectedValue=Convert.ToBoolean(r["IsActive"])?"1":"0";
    }

    // Delete the dependent pass records first, followed by transport requests
    // and finally the student. All three operations commit atomically.
    // The user must accept the explicit browser confirmation before postback.
    protected void gvStudents_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "DeleteStudent") return;

        int studentId;
        if (!Int32.TryParse(Convert.ToString(e.CommandArgument), out studentId) || studentId <= 0)
        {
            Input.Message(lblMessage, "Invalid student selection.", true);
            return;
        }

        try
        {
            using (var connection = Db.Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted))
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = @"DELETE FROM dbo.BusPasses
                      WHERE RequestId IN (SELECT RequestId FROM dbo.TransportRequests WHERE StudentId = @studentId);
                    DELETE FROM dbo.TransportRequests WHERE StudentId = @studentId;
                    DELETE FROM dbo.Students WHERE StudentId = @studentId;
                    SELECT @@ROWCOUNT;";
                command.Parameters.Add("@studentId", SqlDbType.Int).Value = studentId;
                int deleted = Convert.ToInt32(command.ExecuteScalar());
                if (deleted != 1)
                {
                    transaction.Rollback();
                    Input.Message(lblMessage, "Student was not found. Nothing was deleted.", true);
                    BindGrid();
                    return;
                }
                transaction.Commit();
            }
            gvStudents.SelectedIndex = -1;
            Clear();
            BindGrid();
            Input.Message(lblMessage, "Student and related transport records permanently deleted.", false);
        }
        catch (SqlException)
        {
            Input.Message(lblMessage, "Unable to delete student. No records were changed.", true);
        }
    }

}
