Imports System.Data.SqlClient
Imports System.Text
Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.IO
Imports System.Net
Imports System.Threading.Timer

Imports APIEvent = Bloomberglp.Blpapi.Event
Imports Message = Bloomberglp.Blpapi.Message
Imports Name = Bloomberglp.Blpapi.Name
Imports Request = Bloomberglp.Blpapi.Request
Imports Service = Bloomberglp.Blpapi.Service
Imports Session = Bloomberglp.Blpapi.Session
Imports Element = Bloomberglp.Blpapi.Element
Public Class frmContract
    '    Public secTimer As Integer = 20000
    '    Public ApplicationPath As String = ""
    '    Public oTimer As System.Threading.Timer
    '    Public conStr As String = "data source=officesqlprod.praedictadata.local;Integrated Security=True;initial catalog=dbTASE"
    '    Public dt As DataTable = New DataTable
    '    Public Code() As String
    '    Public IndexID() As Integer
    '    Public MagnaID() As Integer
    '    Public ContractID() As Integer
    '    Public TickerSecond() As String
    '    Public strMessage As String = ""
    '    Public workGo As Boolean = True
    '    Private Sub ContractLastDate()
    '        Dim dtc As DataTable = GetDataTable("SELECT IndexID, ContractFirst FROM BloombergAPIContract ", conStr)
    '        Dim rows As Integer = dtc.Rows.Count
    '        Dim i As Integer
    '        Dim serverHost As String = "127.0.0.1"
    '        Dim serverPort As Integer = 8194
    '        Dim sessionOptions As Bloomberglp.Blpapi.SessionOptions = New Bloomberglp.Blpapi.SessionOptions
    '        sessionOptions.ServerHost = serverHost
    '        sessionOptions.ServerPort = serverPort

    '        strMessage = "Contract Connecting. Time: " + Format(Now, "HH:mm:ss")
    '        Me.Invoke(New Action(AddressOf SetText))
    '        Dim session As Session = New Session(sessionOptions)
    '        Dim sessionStarted As Boolean = session.Start()
    '        Application.DoEvents()
    '        If (Not sessionStarted) Then
    '            strMessage = "Failed to start session"
    '            Me.Invoke(New Action(AddressOf SetText))
    '            session.Stop()
    '            session = Nothing
    '            GoTo subend
    '        End If
    '        If (Not session.OpenService("//blp/refdata")) Then
    '            strMessage = "Failed to open //blp/refdata"
    '            Me.Invoke(New Action(AddressOf SetText))
    '            GoTo subend
    '        End If
    '        Dim refDataService As Service = session.GetService("//blp/refdata")
    '        Dim request As Request = refDataService.CreateRequest("ReferenceDataRequest")

    '        Dim securities As Element = request.GetElement("securities")
    '        For i = 0 To rows - 1
    '            securities.AppendValue(CStr(dtc.Rows(i).Item("ContractFirst")) + " Index")
    '        Next i
    '        Dim fields As Element = request.GetElement("fields")
    '        fields.AppendValue("LAST_TRADEABLE_DT")
    '        session.SendRequest(request, Nothing)
    '        While (True)
    '            Dim msg As Message
    '            Dim eventObj As APIEvent = session.NextEvent()
    '            Dim NowDate As DateTime = Now
    '            For Each msg In eventObj.GetMessages()
    '                Dim asElem As Element = msg.AsElement
    '                If (asElem.HasElement("securityData")) Then
    '                    Dim element As Element = msg.AsElement.GetElement("securityData")
    '                    Me.Invoke(New Action(AddressOf SetText))
    '                    For i = 0 To element.NumValues - 1
    '                        Dim security As Element = element.GetValueAsElement(i)
    '                        Dim ticker As String = security.GetElementAsString("security")
    '                        ticker = ticker.Replace("Index", "").Trim
    '                        Dim cmdStr As String = ""
    '                        Try
    '                            Dim fieldData As Element = security.GetElement("fieldData")
    '                            Dim ContractDate As DateTime = fieldData.GetElementAsDatetime("LAST_TRADEABLE_DT").ToSystemDateTime()
    '                            cmdStr = "UPDATE BloombergAPIContract " & _
    '                                     "SET ControlDate = '" + Format(ContractDate, "yyyy-MM-dd") + "' " & _
    '                                     "WHERE ContractFirst = '" + ticker + "' "
    '                            ExecuteQuery(cmdStr, conStr)
    '                            Application.DoEvents()
    '                        Catch ex As Exception
    '                            txtMessage.Text = txtMessage.Text + "Error " + ticker + vbCrLf
    '                            strMessage = ""
    '                            Me.Invoke(New Action(AddressOf SetText))
    '                        End Try
    '                    Next i
    '                End If
    '            Next
    '            If eventObj.Type = APIEvent.EventType.RESPONSE Then Exit While
    '        End While
    '        session.Stop()
    '        session = Nothing
    '        strMessage = " "
    '        Me.Invoke(New Action(AddressOf SetText))
    '        Application.DoEvents()
    'subend:
    '        GC.Collect()
    '        GC.WaitForPendingFinalizers()
    '        Application.DoEvents()
    '        Application.DoEvents()
    '    End Sub
    '    Public Sub ReleaseObj(ByVal Obj As Object)
    '        Try
    '            System.Runtime.InteropServices.Marshal.ReleaseComObject(Obj)
    '        Catch
    '        End Try
    '    End Sub
    '    Public Function IsWorkDate(ByVal CheckDate As Date) As Boolean
    '        'checks if CheckDate is a holiday
    '        If Weekday(CheckDate) = 7 Then Return False
    '        Dim Passover As Date = PassoverDate(Year(CheckDate))
    '        Dim Purim As Date = Passover.AddDays(-30)
    '        Dim PassoverClose As Date = Passover.AddDays(6)
    '        Dim Shavuot As Date = Passover.AddDays(50)
    '        Dim RoshShana As Date = Passover.AddDays(163)
    '        Dim RoshShanaClose As Date = Passover.AddDays(164)
    '        Dim KipurEvening As Date = Passover.AddDays(171)
    '        Dim Kipur As Date = Passover.AddDays(172)
    '        Dim Sukot As Date = Passover.AddDays(177)
    '        Dim Tora As Date = Passover.AddDays(184)
    '        If CheckDate = Passover Or CheckDate = Purim Or CheckDate = PassoverClose Or _
    '           CheckDate = Shavuot Or CheckDate = RoshShana Or CheckDate = RoshShanaClose Or _
    '           CheckDate = KipurEvening Or CheckDate = Kipur Or CheckDate = Sukot Or _
    '           CheckDate = Tora Then
    '            Return False
    '        End If
    '        Dim TmpDate As Date
    '        TmpDate = Passover.AddDays(20)
    '        If TmpDate.DayOfWeek() = 6 Then
    '            TmpDate.AddDays(-1)
    '        Else
    '            If TmpDate.DayOfWeek() = 7 Then
    '                TmpDate.AddDays(-2)
    '            End If
    '        End If
    '        If TmpDate = CheckDate Then Return False

    '        TmpDate = Passover.AddDays(112)
    '        If TmpDate.DayOfWeek() = 7 Then
    '            TmpDate.AddDays(1)
    '        End If
    '        If TmpDate = CheckDate Then Return False
    '        Return True
    '    End Function
    '    Public Function PassoverDate(ByVal CheckYear As Integer) As Date
    '        Dim HebYear As Integer
    '        Dim A As Long
    '        Dim B As Double
    '        Dim T As Double
    '        Dim M As Double
    '        Dim MM As Double
    '        Dim C As Double
    '        HebYear = CheckYear + 3760
    '        A = (12 * HebYear + 17) Mod 19
    '        B = HebYear Mod 4
    '        T = 32.0441 + 1.55424 * A + 0.25 * B - 0.00317779 * HebYear
    '        MM = T - Int(T)
    '        M = T - MM
    '        C = (M + 3 * HebYear + 5 * B + 5) Mod 7
    '        If C = 2 Or C = 4 Or C = 6 Then
    '            C = C + 1
    '            M = M + 1
    '        End If
    '        If C = 1 And 6 < A And 0.6329 <= MM Then
    '            C = C + 2
    '            M = M + 2
    '        End If
    '        If C = 0 And 11 < A And 0.8977 <= MM Then
    '            C = 1
    '            M = M + 1
    '        End If
    '        Select Case CheckYear
    '            Case 1700 To 1799
    '                M = M + 11
    '            Case 1800 To 1899
    '                M = M + 12
    '            Case 1900 To 2099
    '                M = M + 13
    '            Case 2100 To 2199
    '                M = M + 14
    '            Case 2200 To 2299
    '                M = M + 15
    '            Case 2300 To 2499
    '                M = M + 16
    '            Case 2500 To 2599
    '                M = M + 17
    '            Case 2600 To 2699
    '                M = M + 18
    '            Case 2700 To 2899
    '                M = M + 19
    '            Case 2900 To 2999
    '                M = M + 20
    '        End Select
    '        Dim TmpMnth As Integer
    '        Dim TmpDay As Integer
    '        If M > 31 Then
    '            M = M - 31
    '            TmpMnth = 4
    '        Else
    '            TmpMnth = 3
    '        End If
    '        TmpDay = CInt(M)
    '        PassoverDate = DateSerial(CheckYear, TmpMnth, TmpDay)
    '    End Function
    '    Public Sub ExecuteQuery(ByVal cmdStr As String, ByVal conStr As String)
    '        Dim conn As New SqlConnection(conStr)
    '        Dim SQLCmd As SqlCommand
    '        conn.Open()
    '        SQLCmd = New SqlCommand(cmdStr, conn)
    '        SQLCmd.CommandText = cmdStr
    '        SQLCmd.CommandTimeout = 36000
    '        SQLCmd.ExecuteNonQuery()
    '        conn.Close()
    '    End Sub
    '    Private Function GetDataTable(ByVal cmdStr As String, ByVal conStr As String) As DataTable
    '        Dim da As SqlDataAdapter = New SqlDataAdapter
    '        Dim conn As SqlConnection = New SqlConnection(conStr)
    '        Dim SQLCmd As SqlCommand = New SqlCommand(cmdStr, conn)
    '        SQLCmd.CommandTimeout = 36000
    '        SQLCmd.Connection = conn
    '        da.SelectCommand = SQLCmd
    '        conn.Open()
    '        Dim dt As DataTable = New DataTable()
    '        da.Fill(dt)
    '        conn.Close()
    '        Return dt
    '    End Function
    '    Private Sub SaveFairPriceOnline(ByVal NowDate As DateTime, ByVal TypeID As Integer)
    '        Dim conn As SqlConnection = New SqlConnection(conStr)
    '        Dim SQLCmd As SqlCommand = New SqlCommand()
    '        SQLCmd.CommandType = CommandType.StoredProcedure
    '        If TypeID = 0 Then SQLCmd.CommandText = "dbo.ETFIsraelOnlineCalculate"
    '        If TypeID = 1 Then SQLCmd.CommandText = "dbo.ETFForeignOnlineCalculate"
    '        If TypeID = 2 Then SQLCmd.CommandText = "dbo.ETFComplexOnlineCalculate"
    '        SQLCmd.Connection = conn
    '        SQLCmd.Parameters.Add(New SqlParameter("@DT", NowDate))
    '        conn.Open()
    '        SQLCmd.ExecuteNonQuery()
    '        conn.Close()
    '    End Sub
    '    Private Sub SaveBloombergAPIOnlineData(ByVal NowDate As DateTime, ByVal IndexID As Integer, _
    '                                           ByVal Ticker As String, ByVal IndexValue As Double, _
    '                                           ByVal MagnaID As Integer)
    '        If IndexID = 9001 Then
    '            Ticker = "USD"
    '            MagnaID = 116
    '        End If
    '        'If IndexID = 9005 Then 'yena
    '        '    IndexValue = IndexValue / 100.0
    '        'End If

    '        Dim conn As SqlConnection = New SqlConnection(conStr)
    '        Dim SQLCmd As SqlCommand = New SqlCommand()
    '        SQLCmd.CommandType = CommandType.StoredProcedure
    '        SQLCmd.CommandText = "SaveBloombergAPIOnlineData"
    '        SQLCmd.Connection = conn
    '        SQLCmd.Parameters.Add(New SqlParameter("@DT", NowDate))
    '        SQLCmd.Parameters.Add(New SqlParameter("@IndexID", IndexID))
    '        SQLCmd.Parameters.Add(New SqlParameter("@Ticker", Ticker))
    '        SQLCmd.Parameters.Add(New SqlParameter("@IndexValue", IndexValue))
    '        SQLCmd.Parameters.Add(New SqlParameter("@MagnaID", MagnaID))
    '        conn.Open()
    '        SQLCmd.ExecuteNonQuery()
    '        conn.Close()
    '    End Sub
    '    Private Sub StartTimer()
    '        Dim oCallback As New System.Threading.TimerCallback(AddressOf OnTimedEvent)
    '        oTimer = New System.Threading.Timer(oCallback, Nothing, 0, secTimer)
    '    End Sub

    '    Private Sub frmfrmContract_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

    '        If IsWorkDate(Today) = False Then
    '            Me.Close()
    '            Exit Sub
    '        End If
    '        Application.DoEvents()
    '        ContractLastDate()

    '        ApplicationPath = UCase(Directory.GetCurrentDirectory) + "\"
    '        If Now.DayOfWeek = DayOfWeek.Friday Then Me.Close()
    '        If Now.DayOfWeek = DayOfWeek.Saturday Then Me.Close()
    '        dt = GetDataTable("EXEC dbo.GetBloombergAPIOnLineContract", conStr)
    '        Dim rows As Integer = dt.Rows.Count
    '        ReDim IndexID(rows)
    '        ReDim Code(rows)
    '        ReDim MagnaID(rows)
    '        ReDim ContractID(rows)
    '        ReDim TickerSecond(rows)
    '        For i = 0 To rows - 1
    '            IndexID(i) = CInt(dt.Rows(i)("IndexID"))
    '            Code(i) = CStr(dt.Rows(i)("TickerFirst"))
    '            MagnaID(i) = CInt(dt.Rows(i)("MagnaID"))
    '            ContractID(i) = CInt(dt.Rows(i)("ContractID"))
    '            TickerSecond(i) = CStr(dt.Rows(i)("TickerSecond"))
    '        Next i
    '        txtMessage.Text = ""
    '        StartTimer()
    '    End Sub

    '    Private Sub OnTimedEvent(ByVal state As Object)
    '        If Now.DayOfWeek = DayOfWeek.Sunday Then
    '            If Format(Now, "yyyyMMddHHmm") >= Format(Now, "yyyyMMdd1635") Then
    '                Me.Close()
    '                Exit Sub
    '            End If
    '        Else
    '            If Format(Now, "yyyyMMddHHmm") >= Format(Now, "yyyyMMdd1735") Then
    '                Me.Close()
    '                Exit Sub
    '            End If
    '        End If

    '        If workGo = True Then
    '            workGo = False
    '            Dim rows As Integer = dt.Rows.Count
    '            Dim i, r, counter As Integer
    '            Dim serverHost As String = "127.0.0.1"
    '            Dim serverPort As Integer = 8194
    '            Dim sessionOptions As Bloomberglp.Blpapi.SessionOptions = New Bloomberglp.Blpapi.SessionOptions
    '            sessionOptions.ServerHost = serverHost
    '            sessionOptions.ServerPort = serverPort

    '            strMessage = "Connecting. Time: " + Format(Now, "HH:mm:ss")
    '            Me.Invoke(New Action(AddressOf SetText))

    '            Dim session As Session = New Session(sessionOptions)
    '            Dim sessionStarted As Boolean = session.Start()
    '            Application.DoEvents()
    '            If (Not sessionStarted) Then
    '                strMessage = "Failed to start session"
    '                Me.Invoke(New Action(AddressOf SetText))
    '                session.Stop()
    '                session = Nothing
    '                GoTo subend
    '            End If
    '            If (Not session.OpenService("//blp/refdata")) Then
    '                strMessage = "Failed to open //blp/refdata"
    '                Me.Invoke(New Action(AddressOf SetText))
    '                GoTo subend
    '            End If
    '            Dim refDataService As Service = session.GetService("//blp/refdata")
    '            Dim request As Request = refDataService.CreateRequest("ReferenceDataRequest")

    '            Dim currenctIndex, magnaIndex, ControlDays As Integer
    '            Dim ticker As String
    '            Dim price, contract As Double
    '            Dim NowDate, ControlDate As DateTime
    '            Dim msg As Message
    '            Dim eventObj, CeventObj As APIEvent
    '            Dim asElem, element, security, fieldData, fields, securities As Element
    '            Dim CasElem, Celement, Csecurity, CfieldData, Cfields, Csecurities As Element
    '            ControlDays = 7

    '            '-------without contracts-------------------------

    '            securities = request.GetElement("securities")
    '            For i = 0 To rows - 1
    '                If ContractID(i) = 0 Then
    '                    securities.AppendValue(Code(i))
    '                End If
    '            Next i
    '            fields = request.GetElement("fields")
    '            fields.AppendValue("LAST_PRICE")
    '            session.SendRequest(request, Nothing)
    '            counter = 0
    '            While (True)
    '                eventObj = session.NextEvent()
    '                NowDate = Now
    '                For Each msg In eventObj.GetMessages()
    '                    asElem = msg.AsElement
    '                    If (asElem.HasElement("securityData")) Then
    '                        element = msg.AsElement.GetElement("securityData")
    '                        For i = 0 To element.NumValues - 1
    '                            security = element.GetValueAsElement(i)
    '                            ticker = security.GetElementAsString("security")
    '                            Try
    '                                fieldData = security.GetElement("fieldData")
    '                                price = CDbl(fieldData.GetElementAsFloat64("LAST_PRICE"))
    '                                currenctIndex = 0
    '                                magnaIndex = 0
    '                                currenctIndex = 0
    '                                magnaIndex = 0
    '                                For r = 0 To rows - 1
    '                                    If Code(r) = ticker Then
    '                                        currenctIndex = IndexID(r)
    '                                        magnaIndex = MagnaID(r)
    '                                        Exit For
    '                                    End If
    '                                Next r
    '                                ticker = ticker.Replace("Index", "")
    '                                ticker = ticker.Replace("Curncy", "")
    '                                ticker = ticker.Trim().ToUpper()
    '                                SaveBloombergAPIOnlineData(NowDate, currenctIndex, ticker, price, magnaIndex)
    '                                counter = counter + 1
    '                            Catch ex As Exception
    '                                txtMessage.Text = txtMessage.Text + "Error " + ticker + vbCrLf
    '                                strMessage = ""
    '                                Me.Invoke(New Action(AddressOf SetText))
    '                            End Try
    '                        Next i
    '                    End If
    '                Next
    '                If eventObj.Type = APIEvent.EventType.RESPONSE Then Exit While
    '            End While

    '            '------contract--------------
    '            session = New Session(sessionOptions)
    '            sessionStarted = session.Start()
    '            Application.DoEvents()
    '            If (Not sessionStarted) Then
    '                strMessage = "Failed contract session"
    '                Me.Invoke(New Action(AddressOf SetText))
    '                session.Stop()
    '                session = Nothing
    '                GoTo subend
    '            End If
    '            If (Not session.OpenService("//blp/refdata")) Then
    '                strMessage = "Failed contract open //blp/refdata"
    '                Me.Invoke(New Action(AddressOf SetText))
    '                GoTo subend
    '            End If
    '            Dim CrefDataService As Service = session.GetService("//blp/refdata")
    '            Dim Crequest As Request = refDataService.CreateRequest("ReferenceDataRequest")

    '            Csecurities = request.GetElement("securities")

    '            For i = 0 To rows - 1
    '                If ContractID(i) <> 0 Then
    '                    securities.AppendValue(Code(i))
    '                End If
    '            Next i

    '            Cfields = request.GetElement("fields")
    '            Cfields.AppendValue("LAST_PRICE")
    '            Cfields.AppendValue("FUT_FAIR_VAL")
    '            fields.AppendValue("LAST_TRADEABLE_DT")

    '            session.SendRequest(request, Nothing)
    '            counter = 0
    '            While (True)
    '                CeventObj = session.NextEvent()
    '                NowDate = Now
    '                For Each msg In CeventObj.GetMessages()
    '                    CasElem = msg.AsElement
    '                    If (CasElem.HasElement("securityData")) Then
    '                        Celement = msg.AsElement.GetElement("securityData")
    '                        For i = 0 To Celement.NumValues - 1
    '                            Csecurity = Celement.GetValueAsElement(i)
    '                            ticker = Csecurity.GetElementAsString("security")
    '                            Try
    '                                CfieldData = Csecurity.GetElement("fieldData")
    '                                price = CDbl(CfieldData.GetElementAsFloat64("LAST_PRICE"))
    '                                ControlDate = CfieldData.GetElementAsDatetime("LAST_TRADEABLE_DT").ToSystemDateTime()
    '                                currenctIndex = 0
    '                                magnaIndex = 0
    '                                For r = 0 To rows - 1
    '                                    If Code(r) = ticker Then
    '                                        currenctIndex = IndexID(r)
    '                                        magnaIndex = MagnaID(r)
    '                                        contract = CDbl(CfieldData.GetElementAsFloat64("FUT_FAIR_VAL"))

    '                                            price = price - contract
    '                                        Exit For
    '                                    End If
    '                                Next r
    '                                ticker = ticker.Replace("Index", "")
    '                                ticker = ticker.Replace("Curncy", "")
    '                                ticker = ticker.Trim().ToUpper()
    '                                SaveBloombergAPIOnlineData(NowDate, currenctIndex, ticker, price, magnaIndex)
    '                                counter = counter + 1
    '                            Catch ex As Exception
    '                                txtMessage.Text = txtMessage.Text + "Error " + ticker + vbCrLf
    '                                strMessage = ""
    '                                Me.Invoke(New Action(AddressOf SetText))
    '                            End Try
    '                        Next i
    '                    End If
    '                Next
    '                If CeventObj.Type = APIEvent.EventType.RESPONSE Then Exit While
    '            End While

    '            strMessage = "Tickers Saved: " + " " + CStr(counter) + " Time: " + Format(Now, "HH:mm")
    '            Me.Invoke(New Action(AddressOf SetText))
    '            If counter > 0 Then
    '                Dim currenctDate As DateTime = Now
    '                ExecuteQuery("DELETE FROM dbo.BloombergAPIOnLineLastDate; " & _
    '                             "INSERT INTO dbo.BloombergAPIOnLineLastDate (LastDate)" & _
    '                             "VALUES ('" + Format(currenctDate, "yyyy-MM-dd HH:mm:ss") + "') ", conStr)
    '                SaveFairPriceOnline(currenctDate, 1) 'foreign
    '                SaveFairPriceOnline(currenctDate, 0) 'israel
    '                SaveFairPriceOnline(currenctDate, 2) 'complex
    '                counter = 0
    '                strMessage = "FairPrice Calculate. Time: " + Format(Now, "HH:mm")
    '                Me.Invoke(New Action(AddressOf SetText))
    '            End If
    '            session.Stop()
    '            session = Nothing
    '        End If
    '        strMessage = " "
    '        Me.Invoke(New Action(AddressOf SetText))
    '        Application.DoEvents()
    'subend:
    '        workGo = True
    '        GC.Collect()
    '        GC.WaitForPendingFinalizers()
    '        Application.DoEvents()
    '        Application.DoEvents()
    '    End Sub
    '    Private Sub SetText()
    '        If txtMessage.Text.Length > 1000 Then txtMessage.Text = ""
    '        If strMessage <> "" Then txtMessage.Text = txtMessage.Text + strMessage + vbCrLf
    '        Application.DoEvents()
    '    End Sub
    '    Private Sub btnClose_Click(sender As System.Object, e As System.EventArgs) Handles btnClose.Click
    '        Me.Close()
    '    End Sub

    Private Sub frmContract_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class