<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.radKilosToPounds = New System.Windows.Forms.RadioButton()
        Me.radPoundsToKilos = New System.Windows.Forms.RadioButton()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.lblWeightInput = New System.Windows.Forms.Label()
        Me.txtInputWeight = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtOutputWeight = New System.Windows.Forms.TextBox()
        Me.lblOutputWeight = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.radKilosToPounds)
        Me.GroupBox1.Controls.Add(Me.radPoundsToKilos)
        Me.GroupBox1.Location = New System.Drawing.Point(13, 98)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(200, 100)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Weight Conversion"
        '
        'radKilosToPounds
        '
        Me.radKilosToPounds.AutoSize = True
        Me.radKilosToPounds.Location = New System.Drawing.Point(17, 53)
        Me.radKilosToPounds.Name = "radKilosToPounds"
        Me.radKilosToPounds.Size = New System.Drawing.Size(121, 17)
        Me.radKilosToPounds.TabIndex = 1
        Me.radKilosToPounds.Text = "Kilograms to Pounds"
        Me.radKilosToPounds.UseVisualStyleBackColor = True
        '
        'radPoundsToKilos
        '
        Me.radPoundsToKilos.AutoSize = True
        Me.radPoundsToKilos.Checked = True
        Me.radPoundsToKilos.Location = New System.Drawing.Point(17, 29)
        Me.radPoundsToKilos.Name = "radPoundsToKilos"
        Me.radPoundsToKilos.Size = New System.Drawing.Size(121, 17)
        Me.radPoundsToKilos.TabIndex = 0
        Me.radPoundsToKilos.TabStop = True
        Me.radPoundsToKilos.Text = "Pounds to Kilograms"
        Me.radPoundsToKilos.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(236, 151)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(65, 23)
        Me.btnClear.TabIndex = 1
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnCalculate
        '
        Me.btnCalculate.Location = New System.Drawing.Point(236, 118)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(92, 23)
        Me.btnCalculate.TabIndex = 3
        Me.btnCalculate.Text = "Display Weight"
        Me.btnCalculate.UseVisualStyleBackColor = True
        '
        'lblWeightInput
        '
        Me.lblWeightInput.AutoSize = True
        Me.lblWeightInput.Location = New System.Drawing.Point(12, 41)
        Me.lblWeightInput.Name = "lblWeightInput"
        Me.lblWeightInput.Size = New System.Drawing.Size(68, 13)
        Me.lblWeightInput.TabIndex = 4
        Me.lblWeightInput.Text = "Input Weight"
        '
        'txtInputWeight
        '
        Me.txtInputWeight.Location = New System.Drawing.Point(12, 63)
        Me.txtInputWeight.Multiline = True
        Me.txtInputWeight.Name = "txtInputWeight"
        Me.txtInputWeight.Size = New System.Drawing.Size(68, 20)
        Me.txtInputWeight.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(8, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(332, 24)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Pounds and Kilograms Conversion"
        '
        'txtOutputWeight
        '
        Me.txtOutputWeight.Location = New System.Drawing.Point(111, 63)
        Me.txtOutputWeight.Multiline = True
        Me.txtOutputWeight.Name = "txtOutputWeight"
        Me.txtOutputWeight.ReadOnly = True
        Me.txtOutputWeight.Size = New System.Drawing.Size(227, 20)
        Me.txtOutputWeight.TabIndex = 8
        '
        'lblOutputWeight
        '
        Me.lblOutputWeight.AutoSize = True
        Me.lblOutputWeight.Location = New System.Drawing.Point(184, 41)
        Me.lblOutputWeight.Name = "lblOutputWeight"
        Me.lblOutputWeight.Size = New System.Drawing.Size(76, 13)
        Me.lblOutputWeight.TabIndex = 9
        Me.lblOutputWeight.Text = "Output Weight"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gray
        Me.ClientSize = New System.Drawing.Size(348, 221)
        Me.Controls.Add(Me.lblOutputWeight)
        Me.Controls.Add(Me.txtOutputWeight)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtInputWeight)
        Me.Controls.Add(Me.lblWeightInput)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Form1"
        Me.Text = "Weight Conversion"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents radKilosToPounds As RadioButton
    Friend WithEvents radPoundsToKilos As RadioButton
    Friend WithEvents btnClear As Button
    Friend WithEvents btnCalculate As Button
    Friend WithEvents lblWeightInput As Label
    Friend WithEvents txtInputWeight As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtOutputWeight As TextBox
    Friend WithEvents lblOutputWeight As Label
End Class
