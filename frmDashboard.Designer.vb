<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Button7 = New Button()
        pnlHeader = New Panel()
        Label1 = New Label()
        lblName = New Label()
        Me.btnCompanies = New Button()
        btnVehicles = New Button()
        btnDrivers = New Button()
        btnTrips = New Button()
        Me.btnFuelUsage = New Button()
        Me.btnServicing = New Button()
        Me.btnInsurance = New Button()
        pnlHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' Button7
        ' 
        Button7.Location = New Point(681, 358)
        Button7.Margin = New Padding(3, 4, 3, 4)
        Button7.Name = "Button7"
        Button7.Size = New Size(75, 26)
        Button7.TabIndex = 6
        Button7.Text = "Logout"
        Button7.UseVisualStyleBackColor = True
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.DarkBlue
        pnlHeader.Controls.Add(Me.btnInsurance)
        pnlHeader.Controls.Add(Me.btnServicing)
        pnlHeader.Controls.Add(Me.btnFuelUsage)
        pnlHeader.Controls.Add(btnTrips)
        pnlHeader.Controls.Add(btnDrivers)
        pnlHeader.Controls.Add(btnVehicles)
        pnlHeader.Controls.Add(Me.btnCompanies)
        pnlHeader.Controls.Add(lblName)
        pnlHeader.Controls.Add(Label1)
        pnlHeader.Location = New Point(-4, 12)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(480, 323)
        pnlHeader.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 16F)
        Label1.Location = New Point(54, 13)
        Label1.Name = "Label1"
        Label1.Size = New Size(362, 30)
        Label1.TabIndex = 0
        Label1.Text = "FLEET AND VEHICLE MANAGEMENT"
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.ForeColor = Color.White
        lblName.Location = New Point(16, 55)
        lblName.Name = "lblName"
        lblName.Size = New Size(49, 19)
        lblName.TabIndex = 8
        lblName.Text = "MENU"
        ' 
        ' btnCompanies
        ' 
        Me.btnCompanies.Font = New Font("Segoe UI", 8F)
        Me.btnCompanies.Location = New Point(16, 77)
        Me.btnCompanies.Name = "btnCompanies"
        Me.btnCompanies.Size = New Size(75, 23)
        Me.btnCompanies.TabIndex = 9
        Me.btnCompanies.Text = "Companies"
        Me.btnCompanies.UseVisualStyleBackColor = True
        ' 
        ' btnVehicles
        ' 
        btnVehicles.Font = New Font("Segoe UI", 8F)
        btnVehicles.Location = New Point(16, 106)
        btnVehicles.Name = "btnVehicles"
        btnVehicles.Size = New Size(75, 23)
        btnVehicles.TabIndex = 10
        btnVehicles.Text = "Vehicles"
        btnVehicles.UseVisualStyleBackColor = True
        ' 
        ' btnDrivers
        ' 
        btnDrivers.Font = New Font("Segoe UI", 8F)
        btnDrivers.Location = New Point(16, 135)
        btnDrivers.Name = "btnDrivers"
        btnDrivers.Size = New Size(75, 23)
        btnDrivers.TabIndex = 11
        btnDrivers.Text = "Drivers"
        btnDrivers.UseVisualStyleBackColor = True
        ' 
        ' btnTrips
        ' 
        btnTrips.Font = New Font("Segoe UI", 8F)
        btnTrips.Location = New Point(16, 164)
        btnTrips.Name = "btnTrips"
        btnTrips.Size = New Size(75, 25)
        btnTrips.TabIndex = 12
        btnTrips.Text = "Trips"
        btnTrips.UseVisualStyleBackColor = True
        ' 
        ' btnFuelUsage
        ' 
        Me.btnFuelUsage.Font = New Font("Segoe UI", 8F)
        Me.btnFuelUsage.Location = New Point(16, 195)
        Me.btnFuelUsage.Name = "btnFuelUsage"
        Me.btnFuelUsage.Size = New Size(75, 23)
        Me.btnFuelUsage.TabIndex = 13
        Me.btnFuelUsage.Text = "Fuel Usage"
        Me.btnFuelUsage.UseVisualStyleBackColor = True
        ' 
        ' btnServicing
        ' 
        Me.btnServicing.Font = New Font("Segoe UI", 8F)
        Me.btnServicing.Location = New Point(16, 224)
        Me.btnServicing.Name = "btnServicing"
        Me.btnServicing.Size = New Size(75, 23)
        Me.btnServicing.TabIndex = 14
        Me.btnServicing.Text = "Servicing"
        Me.btnServicing.UseVisualStyleBackColor = True
        ' 
        ' btnInsurance
        ' 
        Me.btnInsurance.Font = New Font("Segoe UI", 8F)
        Me.btnInsurance.Location = New Point(16, 253)
        Me.btnInsurance.Name = "btnInsurance"
        Me.btnInsurance.Size = New Size(75, 23)
        Me.btnInsurance.TabIndex = 15
        Me.btnInsurance.Text = "Insurance"
        Me.btnInsurance.UseVisualStyleBackColor = True
        ' 
        ' frmDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(799, 424)
        Controls.Add(pnlHeader)
        Controls.Add(Button7)
        Font = New Font("Segoe UI", 10F)
        Margin = New Padding(3, 4, 3, 4)
        Name = "frmDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Fleet&Vehicle Management"
        WindowState = FormWindowState.Maximized
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Button7 As Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblName As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnVehicles As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button8 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents btnTrips As Button
    Friend WithEvents btnDrivers As Button
End Class
