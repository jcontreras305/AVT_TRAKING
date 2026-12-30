Imports System.Data.SqlClient
Imports System.Net
Imports System.Runtime.InteropServices
Imports Microsoft.Office.Interop
Imports Microsoft.Office.Interop.Excel
Public Class EmployeePivotExcel
    Dim mtd As New mtdEmpPivotExcel
    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Me.Close()
    End Sub
    Private Sub btnMinimize_Click(sender As Object, e As EventArgs) Handles btnMinimize.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub
    Private Sub btnRestore_Click(sender As Object, e As EventArgs) Handles btnRestore.Click
        WindowState = FormWindowState.Normal
        btnRestore.Visible = False
        btnMaximize.Visible = True
    End Sub
    Private Sub btnMaximize_Click(sender As Object, e As EventArgs) Handles btnMaximize.Click
        MaximizedBounds = Screen.FromHandle(Me.Handle).WorkingArea
        WindowState = FormWindowState.Maximized
        btnMaximize.Visible = False
        btnRestore.Visible = True
    End Sub
    <DllImport("user32.DLL", EntryPoint:="ReleaseCapture")>
    Private Shared Sub ReleaseCapture()
    End Sub
    <DllImport("user32.DLL", EntryPoint:="SendMessage")>
    Private Shared Sub SendMessage(hWnd As IntPtr, wMsg As Integer, wParam As Integer, lParam As Integer)
    End Sub
    Private Sub TitleBar_MouseMove(sender As Object, e As MouseEventArgs) Handles TitleBar.MouseMove
        ReleaseCapture()
        SendMessage(Me.Handle, &H112&, &HF012&, 0)
    End Sub

    Private Sub ReportFieldForce_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'llenarComboClientsReports(cmbClients)
        llenarComboClientByUser(cmbClients)
        btnExcelReport.Enabled = True
    End Sub

    Private Sub cmbClients_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbClients.SelectedIndexChanged
        If cmbClients.SelectedIndex >= 0 Then
            Dim arrayCl() As String = cmbClients.Items(cmbClients.SelectedIndex).ToString.Split(" ")
            If arrayCl.Length > 1 Then
                llenarComboJobsReports(cmbJobs, arrayCl(0))
                cmbJobs.Text = ""
            End If
        End If
    End Sub

    Private Sub chbAllJobs_CheckedChanged(sender As Object, e As EventArgs) Handles chbAllJobs.CheckedChanged
        If chbAllJobs.Checked Then
            cmbJobs.Enabled = False
        Else
            cmbJobs.Enabled = True
        End If
    End Sub

    Private Sub btnReport_Click(sender As Object, e As EventArgs) Handles btnReport.Click
        Try
            If cmbClients.SelectedIndex >= 0 Then
                Dim arrayCl() As String = cmbClients.Items(cmbClients.SelectedIndex).ToString.Split(" ")
                If (chbAllJobs.Checked Or cmbJobs.Text <> "") And arrayCl.Length > 0 Then
                    lblMesage.Text = "Message: " + "Searching..."
                    mtd.selectInfo(tblEmpPivotTable, dtpStartDate.Value, dtpEndDate.Value, arrayCl(0), If(chbAllJobs.Checked, "", cmbJobs.Items(cmbJobs.SelectedIndex).ToString()))
                    If tblEmpPivotTable.Rows IsNot Nothing Then
                        If tblEmpPivotTable.Rows.Count > 0 Then
                            btnExcelReport.Enabled = True
                        End If
                    End If
                    lblMesage.Text = "Message: " + "End."
                Else
                    MessageBox.Show("Please select a Job Number or select All Jobs", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Else
                MessageBox.Show("Please select Client and Job Number or select the option 'All Jobs'", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnExcelReport_Click(sender As Object, e As EventArgs) Handles btnExcelReport.Click
        Dim xlApp As Excel.Application = Nothing
        Dim libro As Excel.Workbook = Nothing

        Dim hojaDatos As Excel.Worksheet = Nothing
        Dim hojaPivot As Excel.Worksheet = Nothing

        Dim rangoDatos As Excel.Range = Nothing
        Dim cache As Excel.PivotCache = Nothing
        Dim pivot As Excel.PivotTable = Nothing

        Dim guardado As Boolean = False
        If tblEmpPivotTable.Rows IsNot Nothing Then

            Try
                Dim columns As New List(Of String)
                Dim columnIndex As Integer
                For Each column As DataGridViewColumn In tblEmpPivotTable.Columns
                    columns.Add(column.Name)
                Next
                columnIndex = tblEmpPivotTable.ColumnCount - 1
                lblMesage.Text = "Message: " + "Meaking new file..."
                Dim totalRows As Integer = tblEmpPivotTable.RowCount

                xlApp = New Excel.Application

                xlApp.Visible = False
                xlApp.DisplayAlerts = False

                libro = xlApp.Workbooks.Add(
                    Excel.XlWBATemplate.xlWBATWorksheet)

                hojaDatos = CType(libro.Worksheets(1), Excel.Worksheet)
                hojaDatos.Name = "Data Of " + cmbClients.Items(cmbClients.SelectedIndex)
                Dim count As Integer = 1
                For Each clm As String In columns
                    hojaDatos.Cells(1, count).Value = clm
                    count += 1
                Next
                lblMesage.Text = "Message: " + "Looking for the Coloumns and Format..."
                Dim totalRow As Integer = 1
                Dim countRow As Integer = 2
                lblMesage.Text = "Message: " + "Paste the info Row " + CStr(totalRow)
                For Each row As DataGridViewRow In tblEmpPivotTable.Rows
                    Dim countcell As Integer = 1
                    totalRow += 1
                    For Each cell As DataGridViewCell In row.Cells
                        hojaDatos.Cells(countRow, countcell).Value = cell.Value
                        lblMesage.Text = "Message: " + "Paste the info Row (" + CStr(totalRow) + ")"
                        countcell += 1
                    Next
                    countRow += 1
                Next
                lblMesage.Text = "Message: " + ""
                hojaDatos.Range("o:o").NumberFormat = "mm/dd/yyyy"
                hojaDatos.Range("K2:N" & totalRow).NumberFormat = "0.0"
                hojaDatos.Range("P2:U" & totalRow).NumberFormat = "0.0"
                hojaDatos.Columns.AutoFit()

                rangoDatos = hojaDatos.Range("A1", "v" & totalRow)

                hojaPivot = CType(libro.Worksheets.Add(After:=hojaDatos), Excel.Worksheet)
                hojaPivot.Name = "Hours Table"
                cache = libro.PivotCaches().Create(Excel.XlPivotTableSourceType.xlDatabase, rangoDatos)


                pivot = cache.CreatePivotTable(TableDestination:=hojaPivot.Range("A3"), TableName:="Hours")
                lblMesage.Text = "Message: " + "Preparing to crete pivot table in a new Sheet..."

                With pivot
                    .ManualUpdate = True
                    Dim subs() As Boolean = {False, False, False, False, False, False, False, False, False, False, False, False}
                    subs(0) = True

                    With .PivotFields("Name")
                        .Orientation = XlPivotFieldOrientation.xlRowField
                        .Position = 1
                        .LayoutForm = XlLayoutFormType.xlTabular
                        .Subtotals = subs
                    End With

                    subs(0) = False

                    With .PivotFields("Date Worked")
                        .Orientation = XlPivotFieldOrientation.xlRowField
                        .Position = 2
                        .NumberFormat = "mm/dd/yyyy"
                        .AutoSort(XlSortOrder.xlAscending, "Date Worked")
                        .LayoutForm = XlLayoutFormType.xlTabular
                        .Subtotals = subs
                    End With

                    With .PivotFields("Class")
                        .Orientation = XlPivotFieldOrientation.xlRowField
                        .Position = 3
                        .LayoutForm = XlLayoutFormType.xlTabular
                        .Subtotals = subs
                    End With



                    .AddDataField(.PivotFields("ST"), "ST ", XlConsolidationFunction.xlSum)
                    .AddDataField(.PivotFields("OT"), "OT ", XlConsolidationFunction.xlSum)
                    .AddDataField(.PivotFields("Total Hours"), "Total Hours ", XlConsolidationFunction.xlSum)
                    .AddDataField(.PivotFields("PERDIEM"), "PERDIEM ", XlConsolidationFunction.xlSum)

                    '.DataFields(1).NumberFormat = "0.00"
                    '.DataFields(2).NumberFormat = "0.00"
                    '.DataFields(3).NumberFormat = "0.00"
                    '.DataFields(4).NumberFormat = """$""#,##0.00"

                    .RowAxisLayout(XlLayoutRowType.xlTabularRow)
                    .RepeatAllLabels(XlPivotFieldRepeatLabels.xlRepeatLabels)
                    .SubtotalLocation(XlSubtototalLocationType.xlAtTop)

                    '.RowGrand = True
                    '.ColumnGrand = False
                    '.TableStyle2 = "PivotStyleMedium13"
                    '.ManualUpdate = False

                    Try
                        .PivotFields("Class").PivotItems("(blank)").Caption = " "
                    Catch ex As Exception
                        Try
                            .PivotFields("Class").PivotItems("(blanco)").Caption = " "
                        Catch ex1 As Exception

                        End Try
                    End Try
                End With

                hojaPivot.Columns("A:F").AutoFit()

                Dim rowHeader As Long = pivot.TableRange1.Row
                Dim rowInitial As Long = rowHeader + 1
                Dim rowEnd As Long = rowHeader + pivot.TableRange1.Rows.Count - 1

                For row = rowInitial To rowEnd
                    'hojaPivot.Cells(row, 0).Formula = "=IF(AND (D" & row & "=0 ,E" & row & "=0,F" & row & ">0,B" & row & "<>"""",""FATIGUE"","""" ))"

                    If Val(hojaPivot.Cells(row, 4).Value) = 0 And Val(hojaPivot.Cells(row, 5).Value) = 0 And Val(hojaPivot.Cells(row, 7).Value) > 0 Then
                        If Not Val(hojaPivot.Cells(row, 2).Value) = Nothing Then
                            With hojaPivot.Cells(row, 8)
                                .value = "Fatigue"
                                .Font.Bold = True
                                .Font.Color = RGB(0, 0, 0)
                                .Interior.Color = RGB(255, 255, 0)
                            End With
                        End If
                    End If
                Next

                pivot.RowGrand = True
                pivot.ColumnGrand = True
                pivot.RefreshTable()



                With pivot
                    .TableStyle2 = "PivotStyleLigth8" '"PivotSytyleLigth16"
                    .DataPivotField.Orientation = Excel.XlPivotFieldOrientation.xlColumnField
                    .DataFields(1).NumberFormat = "0.00"
                    .DataFields(2).NumberFormat = "0.00"
                    .DataFields(3).NumberFormat = "0.00"
                    .DataFields(4).NumberFormat = "[$$-409]#,##0.00"
                End With



                lblMesage.Text = "Message: " + "Preparing to save File..."
                hojaPivot.Columns.AutoFit()
                Dim sfd As New SaveFileDialog
                sfd.Filter = "Excel (*.xlsx)|*.xlsx|Excel 97-2003 (*.xls)|*.xls"
                sfd.FilterIndex = 1
                sfd.DefaultExt = "xlsx"
                sfd.AddExtension = True
                sfd.FileName = "TimeAllJobs.xlsx"
                If DialogResult.OK = sfd.ShowDialog() Then
                    Dim rutaArchivo As String = sfd.FileName
                    libro.SaveAs(rutaArchivo, Excel.XlFileFormat.xlOpenXMLWorkbook)
                    guardado = True
                    lblMesage.Text = "Message: " + "Saving File..."
                    If DialogResult.Yes = MessageBox.Show("Would you like to Open the File?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) Then
                        Process.Start(New ProcessStartInfo With {.FileName = rutaArchivo, .UseShellExecute = True})
                    End If
                Else
                    'libro.Close()
                    guardado = False
                    lblMesage.Text = "Message: " + "Closing..."
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                lblMesage.Text = "Message: " + "End."
                If libro IsNot Nothing Then
                    libro.Close(False)
                End If

                If xlApp IsNot Nothing Then
                    xlApp.Quit()
                End If

                If pivot IsNot Nothing Then
                    Marshal.ReleaseComObject(pivot)
                End If

                If cache IsNot Nothing Then
                    Marshal.ReleaseComObject(cache)
                End If

                If rangoDatos IsNot Nothing Then
                    Marshal.ReleaseComObject(rangoDatos)
                End If

                If hojaPivot IsNot Nothing Then
                    Marshal.ReleaseComObject(hojaPivot)
                End If

                If hojaDatos IsNot Nothing Then
                    Marshal.ReleaseComObject(hojaDatos)
                End If

                If libro IsNot Nothing Then
                    Marshal.ReleaseComObject(libro)
                End If

                If xlApp IsNot Nothing Then
                    Marshal.ReleaseComObject(xlApp)
                End If

            End Try
        Else
            MessageBox.Show("Please select some information, the table is Empty is not information to Import to Excel")
        End If


    End Sub
End Class

Public Class mtdEmpPivotExcel
    Inherits ConnectioDB
    Public Function selectInfo(ByVal tbl As DataGridView, ByVal StartDate As Date, ByVal endDate As Date, ByVal clientNum As String, Optional jobNo As String = "") As Integer
        Try
            conectar()
            Dim cmd As New SqlCommand("declare @initialDate as date = '" + validaFechaParaSQl(StartDate) + "'
declare @endDate as date = '" + validaFechaParaSQl(endDate) + "'
declare @jobNo as bigint = " + If(jobNo = "", "0", jobNo) + "
declare @idClient as int = " + clientNum + "
SELECT
    JobNo AS [Client ID],
    MAX(CompanyName) AS [Company Name],
    DATENAME(DW, DateWorked) AS [D],
    MAX(EmployeeName) AS [Name],
    EmployeeNumber AS [Employee Number],
    MAX(SAPNumber) AS [SAP Number],
    CASE
        WHEN SUM(PERDIEM) > 0
        THEN 'TRUE'
        ELSE 'FALSE'
    END AS [Per-Diem],
    PONumber AS [PO Number],
    MAX(Class) AS [Class],
    SUM(ST) AS [ST],
    SUM(OT) AS [OT],
    SUM(PERDIEM) AS [PERDIEM],
    SUM(TRAVEL) AS [TRAVEL],
    CONVERT(varchar ,DateWorked,101) AS [Date Worked],
    SUM(STTotal) AS [ST Total],
    SUM(OTTotal) AS [OT Total],
    SUM(TotalHours) AS [Total Hours],
    SUM(Total) AS [Total],
    MAX(BillingRate) AS [BillingRate],
    MAX(BillingRateOT) AS [BillingRateOT],
    MAX(Tax) AS [Tax]
FROM (
    SELECT
        jb.jobNo AS JobNo,
        cl.companyName AS CompanyName,
        CAST(hw.dateWorked AS DATE) AS DateWorked,
        em.idEmployee AS EmployeeID,
        CONCAT(em.lastName, ', ', em.firstName ) AS EmployeeName,
        em.numberEmploye AS EmployeeNumber,
        em.SAPNumber AS SAPNumber,
        po.idPO AS PONumber,
        ISNULL(wc.EQExp1, '') AS Class,
        ISNULL(hw.hoursST, 0) AS ST,
        ISNULL(hw.hoursOT, 0) AS OT,
        0 AS PERDIEM,
        0 AS TRAVEL,
        ISNULL(hw.hoursST * wc.billingRate1, 0) AS STTotal,
        ISNULL(hw.hoursOT * wc.billingRateOT, 0) AS OTTotal,
        ISNULL(hw.hoursST, 0) +ISNULL(hw.hoursOT, 0) AS TotalHours,
        ISNULL(hw.hoursST * wc.billingRate1, 0) +ISNULL(hw.hoursOT * wc.billingRateOT, 0) AS Total,
        ISNULL(wc.billingRate1, 0) AS BillingRate,
        ISNULL(wc.billingRateOT, 0) AS BillingRateOT,
        jb.Taxes AS Tax
    FROM hoursWorked AS hw INNER JOIN task AS tk ON hw.idAux = tk.idAux
    INNER JOIN workOrder AS wo ON wo.idAuxWO = tk.idAuxWO
    INNER JOIN projectOrder AS po ON po.idPO = wo.idPO AND po.jobNo = wo.jobNo
    INNER JOIN job AS jb ON jb.jobNo = po.jobNo 
	INNER JOIN clients AS cl ON cl.idClient = jb.idClient
	LEFT JOIN employees AS em ON em.idEmployee = hw.idEmployee
    LEFT JOIN workcode AS wc ON wc.idWorkCode = hw.idWorkCode AND wc.jobNo = jb.jobNo
    WHERE  cl.numberClient = @idClient " + If(jobNo = "", "", " AND jb.jobNo = @jobNo") + " AND hw.dateWorked between @initialDate AND  @endDate

    UNION ALL

    SELECT
        jb.jobNo AS JobNo,
		cl.companyName AS CompanyName,
		CAST(exu.dateExpense AS DATE) AS DateWorked,
        em.idEmployee AS EmployeeID,
        CONCAT(em.lastName, ', ', em.firstName) AS EmployeeName,
		em.numberEmploye AS EmployeeNumber,
		em.SAPNumber AS SAPNumber,
		po.idPO AS PONumber,
		'' AS Class,
        0 AS ST,
        0 AS OT,
        CASE
            WHEN ex.[description] = 'Perdiem'
            THEN ISNULL(exu.amount, 0)
            ELSE 0
        END AS PERDIEM,
        CASE
            WHEN ex.[description] = 'Travel'
            THEN ISNULL(exu.amount, 0)
            ELSE 0
        END AS TRAVEL,
        0 AS STTotal,
        0 AS OTTotal,
        0 AS TotalHours,
        0 AS Total,
        0 AS BillingRate,
        0 AS BillingRateOT,
        jb.Taxes AS Tax
    FROM expensesUsed AS exu INNER JOIN expenses AS ex ON ex.idExpenses = exu.idExpense
    INNER JOIN task AS tk ON exu.idAux = tk.idAux 
	INNER JOIN workOrder AS wo ON wo.idAuxWO = tk.idAuxWO
    INNER JOIN projectOrder AS po ON po.idPO = wo.idPO AND po.jobNo = wo.jobNo
    INNER JOIN job AS jb ON jb.jobNo = po.jobNo
    INNER JOIN clients AS cl ON cl.idClient = jb.idClient
    LEFT JOIN employees AS em ON em.idEmployee = exu.idEmployee
    WHERE cl.numberClient = @idClient " + If(jobNo = "", "", " AND jb.jobNo = @jobNo") + "
      AND exu.dateExpense between @initialDate and @endDate
)T1
GROUP BY
    JobNo,
    EmployeeID,
    EmployeeNumber,
    PONumber,
    DateWorked
HAVING
    SUM(ST) <> 0
    OR SUM(OT) <> 0
    OR SUM(PERDIEM) <> 0
    OR SUM(TRAVEL) <> 0
ORDER BY
    DateWorked,
    EmployeeNumber,
    PONumber,
    JobNo;
", conn)
            cmd.CommandTimeout = 320
            If cmd.ExecuteNonQuery Then
                Dim da As New SqlDataAdapter(cmd)
                Dim dt As New Data.DataTable
                da.Fill(dt)
                tbl.DataSource = dt
            End If
            Return True
        Catch ex As Exception
            Return False
        Finally
            desconectar()
        End Try

    End Function

End Class