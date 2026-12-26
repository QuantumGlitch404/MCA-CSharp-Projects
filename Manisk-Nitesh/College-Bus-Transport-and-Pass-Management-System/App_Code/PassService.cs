using System;
using System.Data;
using System.Data.SqlClient;

public static class PassService
{
    public static string Issue(int requestId, DateTime start, DateTime end, decimal amount, string paymentStatus)
    {
        if(end < start) throw new ArgumentException("Validity end date must be on or after start date.");
        if((end-start).TotalDays > 366) throw new ArgumentException("Pass validity cannot exceed one year.");
        if(amount<0 || amount>100000)throw new ArgumentException("Fare must be between 0 and 100000 INR.");
        if(paymentStatus!="Paid" && paymentStatus!="Pending")throw new ArgumentException("Invalid payment status.");

        using(var connection=Db.Open())
        using(var transaction=connection.BeginTransaction(IsolationLevel.Serializable))
        {
            try
            {
                int routeId,studentId,capacity;
                using(var cmd=new SqlCommand(@"SELECT tr.RouteId,tr.StudentId,b.Capacity FROM dbo.TransportRequests tr WITH (UPDLOCK,HOLDLOCK)
                    JOIN dbo.Routes r ON r.RouteId=tr.RouteId JOIN dbo.Buses b ON b.BusId=r.BusId
                    JOIN dbo.Students s ON s.StudentId=tr.StudentId
                    WHERE tr.RequestId=@request AND tr.Status='Approved' AND r.IsActive=1 AND b.IsActive=1 AND s.IsActive=1",connection,transaction))
                {
                    cmd.Parameters.AddWithValue("@request",requestId);
                    using(var rd=cmd.ExecuteReader())
                    {
                        if(!rd.Read())throw new ArgumentException("Request is not approved or the route, bus, or student is inactive.");
                        routeId=rd.GetInt32(0);studentId=rd.GetInt32(1);capacity=rd.GetInt32(2);
                    }
                }
                using(var lockRoute=new SqlCommand("SELECT RouteId FROM dbo.Routes WITH (UPDLOCK,HOLDLOCK) WHERE RouteId=@route",connection,transaction))
                {
                    lockRoute.Parameters.AddWithValue("@route",routeId);lockRoute.ExecuteScalar();
                }
                using(var checkOwn=new SqlCommand(@"SELECT COUNT(*) FROM dbo.BusPasses bp WITH (UPDLOCK,HOLDLOCK)
                    JOIN dbo.TransportRequests tr ON tr.RequestId=bp.RequestId
                    WHERE tr.StudentId=@student AND bp.ValidFrom<=@end AND bp.ValidTo>=@start",connection,transaction))
                {
                    checkOwn.Parameters.AddWithValue("@student",studentId);checkOwn.Parameters.AddWithValue("@start",start);checkOwn.Parameters.AddWithValue("@end",end);
                    if(Convert.ToInt32(checkOwn.ExecuteScalar())>0)throw new ArgumentException("Student already has an overlapping bus pass.");
                }
                using(var checkSeats=new SqlCommand(@"SELECT COUNT(DISTINCT tr.StudentId) FROM dbo.BusPasses bp WITH (UPDLOCK,HOLDLOCK)
                    JOIN dbo.TransportRequests tr ON tr.RequestId=bp.RequestId
                    WHERE tr.RouteId=@route AND tr.Status='Approved'
                    AND bp.ValidFrom<=@end AND bp.ValidTo>=@start",connection,transaction))
                {
                    checkSeats.Parameters.AddWithValue("@route",routeId);checkSeats.Parameters.AddWithValue("@start",start);checkSeats.Parameters.AddWithValue("@end",end);
                    int occupancy=Convert.ToInt32(checkSeats.ExecuteScalar());
                    if(occupancy>=capacity)throw new ArgumentException("Bus is full for the selected dates. No pass was issued.");
                }
                string passNo="CT-"+DateTime.UtcNow.ToString("yyyyMMdd")+"-"+Guid.NewGuid().ToString("N").Substring(0,8).ToUpperInvariant();
                using(var insert=new SqlCommand(@"INSERT INTO dbo.BusPasses(PassNumber,RequestId,ValidFrom,ValidTo,PaymentStatus,Amount)
                    VALUES(@number,@request,@start,@end,@payment,@amount)",connection,transaction))
                {
                    insert.Parameters.AddWithValue("@number",passNo);insert.Parameters.AddWithValue("@request",requestId);
                    insert.Parameters.AddWithValue("@start",start);insert.Parameters.AddWithValue("@end",end);
                    insert.Parameters.AddWithValue("@payment",paymentStatus);insert.Parameters.AddWithValue("@amount",amount);
                    insert.ExecuteNonQuery();
                }
                transaction.Commit();return passNo;
            }
            catch {transaction.Rollback();throw;}
        }
    }

    // Editing an issued pass keeps the original approved transport request.
    // Serializable isolation prevents concurrent updates from violating capacity
    // or giving one student two overlapping valid passes.
    public static void Update(int passId, DateTime start, DateTime end,
                              decimal amount, string paymentStatus)
    {
        if (passId <= 0) throw new ArgumentException("Select a valid pass.");
        if (end < start) throw new ArgumentException("Validity end must not precede the start date.");
        if ((end-start).TotalDays > 366) throw new ArgumentException("Pass validity cannot exceed one year.");
        if (amount < 0 || amount > 100000) throw new ArgumentException("Fare must be between 0 and 100000 INR.");
        if (paymentStatus != "Paid" && paymentStatus != "Pending")
            throw new ArgumentException("Invalid payment status.");

        using (var connection = Db.Open())
        using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
        {
            try
            {
                int studentId, routeId, capacity;
                using (var cmd = new SqlCommand(@"
                    SELECT tr.StudentId, tr.RouteId, b.Capacity
                    FROM dbo.BusPasses bp WITH (UPDLOCK,HOLDLOCK)
                    JOIN dbo.TransportRequests tr ON tr.RequestId=bp.RequestId
                    JOIN dbo.Routes r ON r.RouteId=tr.RouteId
                    JOIN dbo.Buses b ON b.BusId=r.BusId
                    JOIN dbo.Students s ON s.StudentId=tr.StudentId
                    WHERE bp.PassId=@id AND tr.Status='Approved'
                      AND r.IsActive=1 AND b.IsActive=1 AND s.IsActive=1",
                    connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@id", passId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) throw new ArgumentException(
                            "Pass not found or its student, route or bus is inactive.");
                        studentId = reader.GetInt32(0);
                        routeId = reader.GetInt32(1);
                        capacity = reader.GetInt32(2);
                    }
                }
                using (var cmd = new SqlCommand(@"
                    SELECT RouteId FROM dbo.Routes WITH (UPDLOCK,HOLDLOCK)
                    WHERE RouteId=@route", connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@route", routeId);
                    cmd.ExecuteScalar();
                }
                using (var cmd = new SqlCommand(@"
                    SELECT COUNT(*) FROM dbo.BusPasses bp WITH (UPDLOCK,HOLDLOCK)
                    JOIN dbo.TransportRequests tr ON tr.RequestId=bp.RequestId
                    WHERE tr.StudentId=@student AND bp.PassId<>@id
                      AND bp.ValidFrom<=@end AND bp.ValidTo>=@start",
                    connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@student", studentId);
                    cmd.Parameters.AddWithValue("@id", passId);
                    cmd.Parameters.AddWithValue("@start", start);
                    cmd.Parameters.AddWithValue("@end", end);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) != 0)
                        throw new ArgumentException("Student already has an overlapping pass.");
                }
                using (var cmd = new SqlCommand(@"
                    SELECT COUNT(DISTINCT tr.StudentId) FROM dbo.BusPasses bp WITH (UPDLOCK,HOLDLOCK)
                    JOIN dbo.TransportRequests tr ON tr.RequestId=bp.RequestId
                    WHERE tr.RouteId=@route AND bp.PassId<>@id AND tr.Status='Approved'
                      AND bp.ValidFrom<=@end AND bp.ValidTo>=@start",
                    connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@route", routeId);
                    cmd.Parameters.AddWithValue("@id", passId);
                    cmd.Parameters.AddWithValue("@start", start);
                    cmd.Parameters.AddWithValue("@end", end);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) >= capacity)
                        throw new ArgumentException("Bus is full for the updated validity dates.");
                }
                using (var cmd = new SqlCommand(@"
                    UPDATE dbo.BusPasses
                    SET ValidFrom=@start,ValidTo=@end,Amount=@amount,PaymentStatus=@payment
                    WHERE PassId=@id", connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@start", start);
                    cmd.Parameters.AddWithValue("@end", end);
                    cmd.Parameters.AddWithValue("@amount", amount);
                    cmd.Parameters.AddWithValue("@payment", paymentStatus);
                    cmd.Parameters.AddWithValue("@id", passId);
                    if (cmd.ExecuteNonQuery() != 1)
                        throw new ArgumentException("Pass was not found. Reload the page.");
                }
                transaction.Commit();
            }
            catch { transaction.Rollback(); throw; }
        }
    }
}
