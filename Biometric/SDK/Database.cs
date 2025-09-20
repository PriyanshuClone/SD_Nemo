using System;
using System.Data;
using System.Configuration;

using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

using System.Collections;
using System.Data.SqlClient;
using System.Collections.Specialized;
using System.IO;
using System.Data;
using System.Globalization;
using System.Net;
using System.Text;
using System.Collections.Generic;
 
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
/// <summary>
/// Summary description for Database main
/// </summary>
public class Database
{
    private static string _connectionString =
            "Server=localhost\\SQLEXPRESS;Database=AttDB;User Id=sdnemo;Password=Sprint@97202070;TrustServerCertificate=True;Encrypt=False";

    public static SqlConnection GetConnection()
    {
        var conn = new SqlConnection(_connectionString);
        conn.Open();
        return conn;
    }


    public static DataTable dtattendance;
    public static byte[] Picdata;
    public static string menutype="";
    public static string colorcss = "";
    public static string _WF_APPLICATION;
    public static string tempconstr;
    public static int result1 = 0;
    public static string _WF_APPLICATION1;
    public static string SmsConnectionstring = "";
    public static int result2 = 0;
    public static DataTable dtpublic = null;
    public static DateTime fromdate, todate;
    public static string FingerDevicePort;
    public static string FaceDevicePort;
    public static string domain="";
   
    public static string absentsms = "";
    public static decimal  tax;
    public static TimeSpan tcp;
    public static int  freesub_month = 0;
    public static int freesub_employee = 0;
    public static int discount = 0;
    public static string ServerIP = "";
    public static int ServerPort;
    public static string color_tpe = "card card-stats";
    public static string color_te = "card card-stats";
    public static string color_tae = "card card-stats";
    public static string color_tle = "card card-stats";

    public static string color_icon_tpe = "card-icon";
    public static string color_icon_te = "card-icon";
    public static string color_icon_tae = "card-icon";
    public static string color_icon_tle = "card-icon";

    //public static  string _WF_APPLICATION = "Data Source=rattend.db.9446827.hostedresource.com; Initial Catalog=rattend;persist security info=false; User ID=rattend; Password=Delhi@12345; Integrated Security=False;";
    public static Dictionary<string, string> Connectionstrings = new Dictionary<string, string>();

    private static Hashtable parameterCacheTable = Hashtable.Synchronized(new Hashtable());
    public Database()
    {
         
    }

    public   static  byte[]   resizeimage_withsize(byte[] bytes, int width, int height )
    {
        byte[] imageBytes = null;
        try
        {
        

            System.Drawing.Image image;

            //Convert byte[] into image
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                image = System.Drawing.Image.FromStream(ms);
            }

            // Resize the image
            Bitmap b = new Bitmap(width, height);
            Graphics g = Graphics.FromImage((System.Drawing.Image)b);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            g.DrawImage(image, 0, 0, width , height);
            g.Dispose();
            image = (System.Drawing.Image)b;

            using (MemoryStream ms = new MemoryStream())
            {
                // Convert Image to byte[]
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                imageBytes = ms.ToArray();

                // Convert byte[] to Base64 String
                string base64String = Convert.ToBase64String(imageBytes);
                  
            }
        }

        catch (Exception)
        { }

        return imageBytes;
    }


    public static string resizeimage(string baseimage)
    {
        string retu = "";
        try
        {
            byte[] bytes = Convert.FromBase64String(baseimage);

            System.Drawing.Image image;

            //Convert byte[] into image
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                image = System.Drawing.Image.FromStream(ms);
            }

            // Resize the image
            Bitmap b = new Bitmap(40, 40);
            Graphics g = Graphics.FromImage((System.Drawing.Image)b);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            g.DrawImage(image, 0, 0, 40, 40);
            g.Dispose();
            image = (System.Drawing.Image)b;

            using (MemoryStream ms = new MemoryStream())
            {
                // Convert Image to byte[]
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] imageBytes = ms.ToArray();

                // Convert byte[] to Base64 String
                string base64String = Convert.ToBase64String(imageBytes);
                retu = base64String;
            }
        }

        catch (Exception)
        { }

        return retu;
    }
    
  
  
   

 

  
    public  static string  SendPostRequest(string data, string url)
    {
        string result = "";
        try
        {

           

            var httpRequest = (HttpWebRequest)WebRequest.Create(url);
            httpRequest.Method = "POST";

            httpRequest.ContentType = "application/json";



            using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
            {
                streamWriter.Write(data);
            }

            var httpResponse = (HttpWebResponse)httpRequest.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                 result = streamReader.ReadToEnd().ToString();
            }
        }
        catch (Exception ff)
        { }

        return result;
    }
    public static int Insert_Tran_ManualPunch(string constr, string Cardno, string PunchDatetime, string machineno, string ISManual, string P_Day, string temp, string inOut, string DeviceIp_SRNo)
    {
        SqlParameter[] parameter = Database.GetCacheParameter("Insert_Tran_ManualPunch");
        if (parameter == null)
        {
            parameter = new SqlParameter[]
                {


                        Database.MakeInParameter("@Cardno", SqlDbType.NVarChar,15),
                        Database.MakeInParameter("@PunchDatetime", SqlDbType.NVarChar,25),
                        Database.MakeInParameter("@machineno", SqlDbType.NVarChar,8),
                        Database.MakeInParameter("@ISManual", SqlDbType.NVarChar,5),
                        Database.MakeInParameter("@P_Day", SqlDbType.NVarChar,5),
                        Database.MakeInParameter("@temp", SqlDbType.NVarChar,5),
                        Database.MakeInParameter("@inOut", SqlDbType.NVarChar,5),
                        Database.MakeInParameter("@DeviceIp_SRNo", SqlDbType.NVarChar,50),
                        Database.MakeOutParameter("@STATUS", SqlDbType.BigInt  ,20 )
                };
            Database.CacheParameters("Insert_Tran_ManualPunch", parameter);
        }

        parameter[0].Value = Cardno;
        parameter[1].Value = PunchDatetime;
        parameter[2].Value = machineno;
        parameter[3].Value = ISManual;
        parameter[4].Value = P_Day;
        parameter[5].Value = temp;
        parameter[6].Value = inOut;
        parameter[7].Value = DeviceIp_SRNo;
        try
        {
            Database.ExecuteNonQuery(constr, "Insert_Tran_ManualPunch", parameter);
            return Int32.Parse(parameter[8].Value.ToString());
        }
        catch (SqlException e)
        {
            throw new DatabaseException("Error in Insert_Tran_ManualPunch ", e);
        }
    }// end

    public static int Insert_Tran_ManualPunch_temp(string constr, string Cardno, string PunchDatetime, string machineno, string ISManual, string P_Day, string temp, string inOut, string DeviceIp_SRNo,int id, string temp1 ,string temp2)
    {

        
        SqlParameter[] parameter = Database.GetCacheParameter("Insert_Tran_ManualPunch_temp");
        if (parameter == null)
        {
            parameter = new SqlParameter[]
                {


                        Database.MakeInParameter("@Cardno", SqlDbType.NVarChar,15),
                        Database.MakeInParameter("@PunchDatetime", SqlDbType.NVarChar,25),
                        Database.MakeInParameter("@machineno", SqlDbType.NVarChar,8),
                        Database.MakeInParameter("@ISManual", SqlDbType.NVarChar,5),
                        Database.MakeInParameter("@P_Day", SqlDbType.NVarChar,5),
                        Database.MakeInParameter("@temp", SqlDbType.NVarChar,5),
                        Database.MakeInParameter("@inOut", SqlDbType.NVarChar,5),
                        Database.MakeInParameter("@DeviceIp_SRNo", SqlDbType.NVarChar,50),
                        Database.MakeInParameter("@id", SqlDbType.BigInt  ,20 ),
                        Database.MakeInParameter("@temp1", SqlDbType.NVarChar,10),
                        Database.MakeInParameter("@temp2", SqlDbType.NVarChar,10),
                        Database.MakeOutParameter("@STATUS", SqlDbType.BigInt  ,20 )
                };
            Database.CacheParameters("Insert_Tran_ManualPunch_temp", parameter);
        }

        parameter[0].Value = Cardno;
        parameter[1].Value = PunchDatetime;
        parameter[2].Value = machineno;
        parameter[3].Value = ISManual;
        parameter[4].Value = P_Day;
        parameter[5].Value = temp;
        parameter[6].Value = inOut;
        parameter[7].Value = DeviceIp_SRNo;
        parameter[8].Value = id;
        parameter[9].Value = temp1;
        parameter[10].Value = temp2;
        try
        {
            Database.ExecuteNonQuery(constr, "Insert_Tran_ManualPunch_temp", parameter);
            return Int32.Parse(parameter[11].Value.ToString());
        }
        catch (SqlException e)
        {

            try
            {
                Database.ExecuteText(constr, " Create PROCEDURE [dbo].[Insert_Tran_ManualPunch_temp] @Cardno Nvarchar(15), @PunchDatetime Nvarchar(25), @machineno Nvarchar(8), @ISManual Nvarchar(5), @P_Day Nvarchar(2), @temp Nvarchar(5), @inOut Nvarchar(5), @DeviceIp_SRNo Nvarchar(50), @id int, @temp1 Nvarchar(10), @temp2 Nvarchar(10), @STATUS Bigint OUTPUT AS SET NOCOUNT ON DECLARE @ErrorNo  INT Begin try SELECT @STATUS = 0 BEGIN TRAN btrninsert select @STATUS = count(cardno)  from tran_machinerawpunch  where cardno = @Cardno and PunchDatetime = @PunchDatetime and DeviceIp_SRNo = @DeviceIp_SRNo  select @machineno = Machineno from Mst_MachineType1 where MAchineip = @DeviceIp_SRNo select @inOut = in_Out from Mst_MachineType1 where MAchineip = @DeviceIp_SRNo IF @STATUS = 0 BEGIN select @STATUS = isnull(max(Tran_MachineRawPunchId), 0) + 1   from tran_machinerawpunch insert  into tran_machinerawpunch(cardno, PunchDateTime, machineno, ISManual, P_Day, temp, inOut, DeviceIp_SRNo, id) Values(@Cardno, @PunchDatetime, @machineno, @ISManual, @P_Day, @temp, @inOut, @DeviceIp_SRNo, @id) END COMMIT TRAN btrninsert   SET NOCOUNT OFF RETURN End try BEGIN CATCH ErrorHandler: SET NOCOUNT OFF SELECT @STATUS = -1  ROLLBACK TRAN btrninsert RETURN  END CATCH");

            }
            catch(Exception )
            {

            }
            throw new DatabaseException("Error in Insert_Tran_ManualPunch_temp ", e);
        }
    }// end
    public static string sReplicate1(string sVal, int maxlength)
    {
        int loopvar = 0;
        string strval = "";
        string retval = "";
        loopvar = maxlength - sVal.ToString().Length;
        for (int i = 0; i < loopvar; i++)
        {
            strval = strval + "0";
        }
        retval = strval + sVal.ToString().Trim();
        return retval;

    }
    public static string  insert_employee(string cardno, string constr, string user_name, string Device_Srno)
    {


        cardno = sReplicate1(cardno, 8);
        string strs = "";
        string companyID = "";
        string BranchID = "";


        DataTable dt1s = Database.ExecuteTextDataTable(constr, "   select BranchId,CompanyId  from  Mst_Branch where BranchId =(select  Branchid from mst_machineType1 where MachineIp='" + Device_Srno + "')");
        if (dt1s.Rows.Count > 0)
        {
            companyID = dt1s.Rows[0]["CompanyId"].ToString();
            BranchID = dt1s.Rows[0]["BranchId"].ToString();
        }
        if (user_name.Trim() == "")
        {
            user_name = cardno;
        }
        try
        {
            DataTable dts = Database.ExecuteTextDataTable(constr, "select empid from mst_employee where  cardno='" + sReplicate1(cardno, 8) + "' ");
            if (dts.Rows.Count > 0)
            {

            }
            else
            {
                if (BranchID.Length > 0)
                {
                    Database.ExecuteText(constr, " Insert  into  [Mst_Employee]([EmpName],FatherName  ,[EmpCode],[pwd] ,[CardNo] ,[CompanyId],[DeptId] ,[DesigId] ,[BranchId] ,[OTimePoliceId] ,[DateofJoin],[ReginDate] ,[SuperiourName] ,[ShiftId] ,[ShiftType] ,[ShiftPatternId] ,[IsAutoShift] ,[Auto_Shifts],[FirstOffDay] ,[SecondOffDayType] ,[SecondOffDay],[HalfDayShiftId] ,[SecondWeekOffDays] ,[ShiftRemaindays] ,[CDays],[ShiftStartDate] ,[ShiftCode] ,[HalfDayShiftCode] ,[ImagePath] ,[active] ,[On_Date] ,[By_User] ,[BSalary],[LeaveActive] ,[LaveBalance]  ,[CorpPolicyid],[DateofBirth],[GPSActive] ,[cardno1] ,[Validitystart] ,[Validityend] ,[WeekTimeZone] ,[WeekTimeZone2] ,[WeekTimeZone3] ,[WeekTimeZone4] ,[Branch_Names] ,[CompanyNames] ,[Dept_Names] ,[Desig_Names]) select   '" + user_name.Trim() + "' ,'' ,'" + cardno.Trim() + "','" + cardno.Trim() + "' ,'" + sReplicate1(cardno.Trim(), 8) + "' ," + companyID + ",[DeptId] ,[DesigId] ," + BranchID + " ,[OTimePoliceId] ,[DateofJoin],[ReginDate] ,[SuperiourName] ,[ShiftId] ,[ShiftType] ,[ShiftPatternId] ,[IsAutoShift] ,[Auto_Shifts],[FirstOffDay] ,[SecondOffDayType] ,[SecondOffDay],[HalfDayShiftId] ,[SecondWeekOffDays] ,[ShiftRemaindays] ,[CDays],[ShiftStartDate] ,[ShiftCode] ,[HalfDayShiftCode] ,[ImagePath] ,[active] ,[On_Date] ,[By_User] ,[BSalary],[LeaveActive] ,[LaveBalance]  ,[CorpPolicyid],[DateofBirth],[GPSActive] ,[cardno1] ,[Validitystart] ,[Validityend] ,[WeekTimeZone] ,[WeekTimeZone2] ,[WeekTimeZone3] ,[WeekTimeZone4] ,[Branch_Names] ,[CompanyNames] ,[Dept_Names] ,[Desig_Names] from mst_employee  where empid =(select min(empid) from mst_employee where active=1)");
                }
                else
                {
                    Database.ExecuteText(constr, " Insert  into  [Mst_Employee]([EmpName],FatherName  ,[EmpCode],[pwd] ,[CardNo] ,[CompanyId],[DeptId] ,[DesigId] ,[BranchId] ,[OTimePoliceId] ,[DateofJoin],[ReginDate] ,[SuperiourName] ,[ShiftId] ,[ShiftType] ,[ShiftPatternId] ,[IsAutoShift] ,[Auto_Shifts],[FirstOffDay] ,[SecondOffDayType] ,[SecondOffDay],[HalfDayShiftId] ,[SecondWeekOffDays] ,[ShiftRemaindays] ,[CDays],[ShiftStartDate] ,[ShiftCode] ,[HalfDayShiftCode] ,[ImagePath] ,[active] ,[On_Date] ,[By_User] ,[BSalary],[LeaveActive] ,[LaveBalance]  ,[CorpPolicyid],[DateofBirth],[GPSActive] ,[cardno1] ,[Validitystart] ,[Validityend] ,[WeekTimeZone] ,[WeekTimeZone2] ,[WeekTimeZone3] ,[WeekTimeZone4] ,[Branch_Names] ,[CompanyNames] ,[Dept_Names] ,[Desig_Names]) select   '" + user_name.Trim() + "' ,'' ,'" + cardno.Trim() + "','" + cardno.Trim() + "' ,'" + sReplicate1(cardno.Trim(), 8) + "' ,[CompanyId],[DeptId] ,[DesigId] ,[BranchId] ,[OTimePoliceId] ,[DateofJoin],[ReginDate] ,[SuperiourName] ,[ShiftId] ,[ShiftType] ,[ShiftPatternId] ,[IsAutoShift] ,[Auto_Shifts],[FirstOffDay] ,[SecondOffDayType] ,[SecondOffDay],[HalfDayShiftId] ,[SecondWeekOffDays] ,[ShiftRemaindays] ,[CDays],[ShiftStartDate] ,[ShiftCode] ,[HalfDayShiftCode] ,[ImagePath] ,[active] ,[On_Date] ,[By_User] ,[BSalary],[LeaveActive] ,[LaveBalance]  ,[CorpPolicyid],[DateofBirth],[GPSActive] ,[cardno1] ,[Validitystart] ,[Validityend] ,[WeekTimeZone] ,[WeekTimeZone2] ,[WeekTimeZone3] ,[WeekTimeZone4] ,[Branch_Names] ,[CompanyNames] ,[Dept_Names] ,[Desig_Names] from mst_employee  where empid =(select min(empid) from mst_employee where active=1)");
                }




            }
        }

        catch (Exception dd)
        {
            Database.ExecuteText(constr, " Insert  into  [Mst_Employee]([EmpName],FatherName  ,[EmpCode],[pwd] ,[CardNo] ,[CompanyId],[DeptId] ,[DesigId] ,[BranchId] ,[OTimePoliceId] ,[DateofJoin],[ReginDate] ,[SuperiourName] ,[ShiftId] ,[ShiftType] ,[ShiftPatternId] ,[IsAutoShift] ,[Auto_Shifts],[FirstOffDay] ,[SecondOffDayType] ,[SecondOffDay],[HalfDayShiftId] ,[SecondWeekOffDays] ,[ShiftRemaindays] ,[CDays],[ShiftStartDate] ,[ShiftCode] ,[HalfDayShiftCode] ,[ImagePath] ,[active] ,[On_Date] ,[By_User] ,[BSalary],[LeaveActive] ,[LaveBalance]  ,[CorpPolicyid],[DateofBirth],[GPSActive] ,[cardno1] ,[Validitystart] ,[Validityend] ,[WeekTimeZone] ,[WeekTimeZone2] ,[WeekTimeZone3] ,[WeekTimeZone4] ,[Branch_Names] ,[CompanyNames] ,[Dept_Names] ,[Desig_Names]) select   '" + user_name.Trim() + "' ,'' ,'" + cardno.Trim() + "','" + cardno.Trim() + "' ,'" + sReplicate1(cardno.Trim(), 8) + "' ,[CompanyId],[DeptId] ,[DesigId] ,[BranchId] ,[OTimePoliceId] ,[DateofJoin],[ReginDate] ,[SuperiourName] ,[ShiftId] ,[ShiftType] ,[ShiftPatternId] ,[IsAutoShift] ,[Auto_Shifts],[FirstOffDay] ,[SecondOffDayType] ,[SecondOffDay],[HalfDayShiftId] ,[SecondWeekOffDays] ,[ShiftRemaindays] ,[CDays],[ShiftStartDate] ,[ShiftCode] ,[HalfDayShiftCode] ,[ImagePath] ,[active] ,[On_Date] ,[By_User] ,[BSalary],[LeaveActive] ,[LaveBalance]  ,[CorpPolicyid],[DateofBirth],[GPSActive] ,[cardno1] ,[Validitystart] ,[Validityend] ,[WeekTimeZone] ,[WeekTimeZone2] ,[WeekTimeZone3] ,[WeekTimeZone4] ,[Branch_Names] ,[CompanyNames] ,[Dept_Names] ,[Desig_Names] from mst_employee  where empid =(select min(empid) from mst_employee where active=1)");

           // strs = dd.ToString();
        }
        return strs;
    }

    public static int getprice(int count)
    { 
        int res = 0;
          
        DataTable dtss = Database.ExecuteTextDataTable(Database._WF_APPLICATION, "  select top 1 total_user,amount from Mst_CloudPrice  where total_user >= " + count  + "");
        int amount = 0;
        if (dtss.Rows.Count>0)
        {
              amount = int.Parse(dtss.Rows[0]["amount"].ToString());

        }
        else
        {
            amount = 250000;
        }
         
         
        int disamt = (res * discount) / 100;

        return amount-(res - disamt);

    }
    public static int getprice1(int count)
    {
        int res = 0;
       
        if (count <= 15)
        {
            res = 2000;

        }

        if (count > 15)
        {
            res = 2700;
        }

        if (count > 25)
        {
            res = 4500;
        }
        if (count > 50)
        {
            res = 5500;
        }

        if (count > 75)
        {
            res = 6500;
        }

        if (count > 100)
        {
            res = 7000;
        }

        if (count > 125)
        {
            res = 8000;
        }

        if (count > 150)
        {
            res = 9000;
        }

        if (count > 175)
        {
            res = 10000;
        }

        if (count > 200)
        {
            res = 11000;
        }

        if (count > 225)
        {
            res = 12000;
        }


        if (count > 250)
        {
            res = 13000;
        }

        if (count > 275)
        {
            res = 14000;
        }

        if (count > 300)
        {
            res = 14000;
        }
        if (count > 325)
        {
            res = 15000;
        }

        if (count > 350)
        {
            res = 16000;
        }

        if (count > 375)
        {
            res = 17000;
        }

        if (count > 400)
        {
            res = 18000;
        }
        if (count > 425)
        {
            res = 19000;
        }

        if ( count > 450)
        {
            res = 20000;
        }

        if (count > 475)
        {
            res = 21000;
        }

        if (count <= 500 && count > 475) 
        {
            res = 22000;
            
          
        }
        if (count > 500 )
        {
            res = 100000;

           
        }

        int disamt = (res * discount) / 100;

        return res- disamt;

    }
    public static string getconstr(string ss, string dbname)
    {



        System.Data.SqlClient.SqlConnectionStringBuilder builder = new System.Data.SqlClient.SqlConnectionStringBuilder(ss);

        string database = builder.InitialCatalog;
        database = database.ToLower();
        database = ss.Replace("StaffKhata", "sk" + dbname.ToLower());
        return database;
    }

    public static int ExecuteNonQuery(string conectionString, string commandText, SqlParameter[] commandParms)
    {
        SqlCommand command = new SqlCommand();
        using (SqlConnection con = new SqlConnection(conectionString))
        {
            PrepareCommand(command, con, null, commandText, commandParms);
            command.CommandTimeout = 300; // required for large mail like 2Mb
            int val = command.ExecuteNonQuery();
            command.Parameters.Clear();
            return val;
        }
    }
    public static int ExecuteText(string conectionString, string commandText)
    {
        SqlCommand command = new SqlCommand();
        using (SqlConnection con = new SqlConnection(conectionString))
        {
            PrepareCommandText(command, con, null, commandText);
            command.CommandTimeout = 180;
            int val = command.ExecuteNonQuery();
            command.Parameters.Clear();
            return val;
        }
    }

    public static string getPersianDateTime(DateTime date1)
    {
        string results = "";
        PersianCalendar pCalender = new PersianCalendar();
        string pcal = pCalender.GetYear(date1).ToString("0000") + "-" + pCalender.GetMonth(date1).ToString("00") + "-" + pCalender.GetDayOfMonth(date1).ToString("00") + "  " + pCalender.GetHour(date1).ToString("00") + ":" + pCalender.GetMinute(date1).ToString("00") + ":" + pCalender.GetSecond(date1).ToString("00");
        return pcal;
    }
    public static string  getPersianDate(DateTime date1)
    {
        string results="";

        PersianCalendar pCalender = new PersianCalendar();
       
        string pcal = pCalender.GetYear(date1).ToString("0000") + "/" + pCalender.GetMonth(date1).ToString("00") + "/" + pCalender.GetDayOfMonth(date1).ToString("00");
        
        return pcal;
    }

    public static string getEnglishDate(string year, string month, string days, string format)
    {
        string results = "";

        PersianCalendar pCalendar = new PersianCalendar();
      
     
        DateTime gDate = pCalendar.ToDateTime(int.Parse(year), int.Parse(month), int.Parse(days), 0, 0, 0, 0);
        results = gDate.ToString(format); // 24 October 2013


        return results;
    }


    public static int ExecuteNonQuery(SqlTransaction trans, string commandText, SqlParameter[] commandParms)
    {
        SqlCommand command = new SqlCommand();
        PrepareCommand(command, trans.Connection, trans, commandText, commandParms);
        int val = command.ExecuteNonQuery();
        command.Parameters.Clear();
        return val;
    }
    public static int ExecuteNonQuery(SqlConnection SqlCon, string commandText, SqlParameter[] commandParms)
    {
        SqlCommand command = new SqlCommand();
        PrepareCommand(command, SqlCon, null, commandText, commandParms);
        int val = command.ExecuteNonQuery();
        command.Parameters.Clear();
        return val;
    }

    public static SqlDataReader ExecuteReader(string conectionString, string commandText, SqlParameter[] commandParms)
    {
        SqlCommand command = new SqlCommand();
        SqlConnection con = new SqlConnection(conectionString);

        try
        {
            PrepareCommand(command, con, null, commandText, commandParms);
            SqlDataReader rdr = command.ExecuteReader(CommandBehavior.CloseConnection);
            command.Parameters.Clear();
            return rdr;
        }

        catch (Exception e)
        {
            con.Close();
            throw e;
        }
    }
    public static SqlDataReader ExecuteReader(string conectionString, string commandText)
    {
        SqlCommand command = new SqlCommand();
        SqlConnection con = new SqlConnection(conectionString);

        try
        {
            // PrepareCommand(command, con, null, commandText, commandParms);+
            con.Open();
            command = new SqlCommand(commandText, con);
            SqlDataReader rdr = command.ExecuteReader(CommandBehavior.CloseConnection);
            // command.Parameters.Clear();

            return rdr;


        }

        catch (Exception e)
        {
            con.Close();
            throw e;
        }
    }

    public static SqlDataReader ExecuteBLOBReader(string conectionString, string commandText, SqlParameter[] commandParms)
    {
        SqlCommand command = new SqlCommand();
        SqlConnection con = new SqlConnection(conectionString);

        try
        {
            PrepareCommand(command, con, null, commandText, commandParms);
            SqlDataReader rdr = command.ExecuteReader(CommandBehavior.SequentialAccess);
            command.Parameters.Clear();
            return rdr;
        }
        catch (Exception e)
        {
            con.Close();
            throw e;
        }
    }

    public static object ExecuteScalar(string conectionString, string commandText, SqlParameter[] commandParameter)
    {
        SqlCommand command = new SqlCommand();

        using (SqlConnection con = new SqlConnection(conectionString))
        {
            PrepareCommand(command, con, null, commandText, commandParameter);
            object val = command.ExecuteScalar();
            command.Parameters.Clear();
            return val;
        }
    }
    public static object ExecuteTextScalar(string conectionString, string commandText)
    {
        SqlCommand command = new SqlCommand();

        using (SqlConnection con = new SqlConnection(conectionString))
        {
            PrepareCommandText(command, con, null, commandText);
            object val = command.ExecuteScalar();
            command.Parameters.Clear();

            return val;
        }
    }

    public static DataTable ExecuteDataTable(string connectionString, string commandtext, SqlParameter[] commandParmeter)
    {
        SqlCommand command = new SqlCommand();
        DataTable dataTable = new DataTable();

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            PrepareCommand(command, con, null, commandtext, commandParmeter);
            command.CommandTimeout = 400000;
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            adapter.Fill(dataTable);
            command.Parameters.Clear();
            return dataTable;
        }
    }
    

    public static DataTable ExecuteTextDataTable(string connectionString, string commandtext)
    {
        SqlCommand command = new SqlCommand();
        DataTable dataTable = new DataTable();

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            command.CommandTimeout = 5000000;
            command.CommandType = CommandType.Text;
            PrepareCommandText(command, con, null, commandtext);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            adapter.Fill(dataTable);
            command.Parameters.Clear();
            return dataTable;
        }
    }

    public static DataSet ExecuteDataSet(string connectionString, string commandText, SqlParameter[] commandparameter)
    {
        SqlCommand command = new SqlCommand();
        DataSet dataSet = new DataSet();

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            PrepareCommand(command, con, null, commandText, commandparameter);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            adapter.Fill(dataSet);
            command.Parameters.Clear();
            return dataSet;
        }
    }
    public static void CacheParameters(string spName, SqlParameter[] parameter)
    {
        parameterCacheTable[spName] = parameter;
    }

    public static SqlParameter[] GetCacheParameter(string spName)
    {
        SqlParameter[] cacheParameter = (SqlParameter[])parameterCacheTable[spName];
        if (cacheParameter == null)
            return null;

        SqlParameter[] clonedParameter = new SqlParameter[cacheParameter.Length];
        for (int i = 0; i < cacheParameter.Length; i++)
            clonedParameter[i] = (SqlParameter)((ICloneable)cacheParameter[i]).Clone();

        return clonedParameter;
    }

    public static SqlParameter MakeInParameter(string parametername, SqlDbType dbType, int size)
    {
        return MakeParam(parametername, dbType, size, ParameterDirection.Input);
    }

    public static SqlParameter MakeOutParameter(string parametername, SqlDbType dbType, int size)
    {
        return MakeParam(parametername, dbType, size, ParameterDirection.Output);
    }

    private static SqlParameter MakeParam(string parametername, SqlDbType dbType, int size, ParameterDirection direction)
    {
        SqlParameter parameter;

        if (size > 0)
            parameter = new SqlParameter(parametername, dbType, size);
        else
            parameter = new SqlParameter(parametername, dbType);

        parameter.Direction = direction;
        return parameter;
    }

    private static void PrepareCommand(SqlCommand command, SqlConnection con, SqlTransaction trans, string commandText, SqlParameter[] commandParameter)
    {
        if (con.State != ConnectionState.Open)
            con.Open();

        command.Connection = con;
        command.CommandText = commandText;

        if (trans != null)
            command.Transaction = trans;

        command.CommandType = CommandType.StoredProcedure;

        if (commandParameter != null)
        {
            foreach (SqlParameter parm in commandParameter)
                command.Parameters.Add(parm);
        }
    }
    private static void PrepareCommandText(SqlCommand command, SqlConnection con, SqlTransaction trans, string commandText)
    {
        if (con.State != ConnectionState.Open)
            con.Open();

        command.Connection = con;
        command.CommandText = commandText;

        if (trans != null)
            command.Transaction = trans;

        command.CommandType = CommandType.Text;

        //if (commandParameter != null)
        //{
        //    foreach (SqlParameter parm in commandParameter)
        //        command.Parameters.Add(parm);
        //}
    }
}
[Serializable]
public class DatabaseException : ApplicationException
{
    public DatabaseException()
    {
    }

    public DatabaseException(string message)
        : base(message)
    {
    }
    public DatabaseException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

}
