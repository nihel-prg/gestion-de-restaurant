<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        GroupBox1 = New GroupBox()
        rdpizza = New RadioButton()
        rdburger = New RadioButton()
        rdpates = New RadioButton()
        Grpsupplement = New GroupBox()
        chkdessert = New CheckBox()
        chkfrites = New CheckBox()
        chkformage = New CheckBox()
        lbboisson = New Label()
        Listboisson = New ListBox()
        lblafficher = New Label()
        btbcommander = New Button()
        btbannuler = New Button()
        GroupBox1.SuspendLayout()
        Grpsupplement.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        GroupBox1.Controls.Add(rdpizza)
        GroupBox1.Controls.Add(rdburger)
        GroupBox1.Controls.Add(rdpates)
        GroupBox1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.Black
        GroupBox1.Location = New Point(24, 22)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(218, 219)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "choix du plat"
        ' 
        ' rdpizza
        ' 
        rdpizza.AutoSize = True
        rdpizza.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rdpizza.Location = New Point(25, 39)
        rdpizza.Name = "rdpizza"
        rdpizza.Size = New Size(82, 32)
        rdpizza.TabIndex = 0
        rdpizza.TabStop = True
        rdpizza.Text = "Pizza"
        rdpizza.UseVisualStyleBackColor = True
        ' 
        ' rdburger
        ' 
        rdburger.AutoSize = True
        rdburger.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rdburger.Location = New Point(25, 90)
        rdburger.Name = "rdburger"
        rdburger.Size = New Size(98, 32)
        rdburger.TabIndex = 1
        rdburger.TabStop = True
        rdburger.Text = "Burger"
        rdburger.UseVisualStyleBackColor = True
        ' 
        ' rdpates
        ' 
        rdpates.AutoSize = True
        rdpates.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rdpates.Location = New Point(25, 144)
        rdpates.Name = "rdpates"
        rdpates.Size = New Size(85, 32)
        rdpates.TabIndex = 2
        rdpates.TabStop = True
        rdpates.Text = "Pates"
        rdpates.UseVisualStyleBackColor = True
        ' 
        ' Grpsupplement
        ' 
        Grpsupplement.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Grpsupplement.Controls.Add(chkdessert)
        Grpsupplement.Controls.Add(chkfrites)
        Grpsupplement.Controls.Add(chkformage)
        Grpsupplement.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Grpsupplement.Location = New Point(24, 257)
        Grpsupplement.Name = "Grpsupplement"
        Grpsupplement.Size = New Size(218, 227)
        Grpsupplement.TabIndex = 3
        Grpsupplement.TabStop = False
        Grpsupplement.Text = "Supplement"
        ' 
        ' chkdessert
        ' 
        chkdessert.AutoSize = True
        chkdessert.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkdessert.Location = New Point(6, 152)
        chkdessert.Name = "chkdessert"
        chkdessert.Size = New Size(105, 32)
        chkdessert.TabIndex = 2
        chkdessert.Text = "dessert"
        chkdessert.UseVisualStyleBackColor = True
        ' 
        ' chkfrites
        ' 
        chkfrites.AutoSize = True
        chkfrites.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkfrites.Location = New Point(9, 103)
        chkfrites.Name = "chkfrites"
        chkfrites.Size = New Size(84, 32)
        chkfrites.TabIndex = 1
        chkfrites.Text = "frites"
        chkfrites.UseVisualStyleBackColor = True
        ' 
        ' chkformage
        ' 
        chkformage.AutoSize = True
        chkformage.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkformage.Location = New Point(6, 56)
        chkformage.Name = "chkformage"
        chkformage.Size = New Size(115, 32)
        chkformage.TabIndex = 0
        chkformage.Text = "formage"
        chkformage.UseVisualStyleBackColor = True
        ' 
        ' lbboisson
        ' 
        lbboisson.AutoSize = True
        lbboisson.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbboisson.Location = New Point(382, 71)
        lbboisson.Name = "lbboisson"
        lbboisson.Size = New Size(103, 32)
        lbboisson.TabIndex = 4
        lbboisson.Text = "Boisson"
        ' 
        ' Listboisson
        ' 
        Listboisson.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Listboisson.FormattingEnabled = True
        Listboisson.ItemHeight = 25
        Listboisson.Location = New Point(479, 71)
        Listboisson.Name = "Listboisson"
        Listboisson.Size = New Size(180, 29)
        Listboisson.TabIndex = 5
        ' 
        ' lblafficher
        ' 
        lblafficher.AutoSize = True
        lblafficher.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblafficher.Location = New Point(382, 136)
        lblafficher.Name = "lblafficher"
        lblafficher.Size = New Size(80, 28)
        lblafficher.TabIndex = 6
        lblafficher.Text = "facteur"
        ' 
        ' btbcommander
        ' 
        btbcommander.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        btbcommander.Font = New Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btbcommander.Location = New Point(336, 313)
        btbcommander.Name = "btbcommander"
        btbcommander.Size = New Size(140, 52)
        btbcommander.TabIndex = 7
        btbcommander.Text = "commander"
        btbcommander.UseVisualStyleBackColor = False
        ' 
        ' btbannuler
        ' 
        btbannuler.BackColor = Color.Red
        btbannuler.Font = New Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btbannuler.Location = New Point(525, 313)
        btbannuler.Name = "btbannuler"
        btbannuler.Size = New Size(142, 52)
        btbannuler.TabIndex = 8
        btbannuler.Text = "annuler"
        btbannuler.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 531)
        Controls.Add(btbannuler)
        Controls.Add(btbcommander)
        Controls.Add(lblafficher)
        Controls.Add(Listboisson)
        Controls.Add(lbboisson)
        Controls.Add(Grpsupplement)
        Controls.Add(GroupBox1)
        Name = "Form1"
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        Grpsupplement.ResumeLayout(False)
        Grpsupplement.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rdpizza As RadioButton
    Friend WithEvents rdburger As RadioButton
    Friend WithEvents rdpates As RadioButton
    Friend WithEvents Grpsupplement As GroupBox
    Friend WithEvents chkdessert As CheckBox
    Friend WithEvents chkfrites As CheckBox
    Friend WithEvents chkformage As CheckBox
    Friend WithEvents lbboisson As Label
    Friend WithEvents Listboisson As ListBox
    Friend WithEvents lblafficher As Label
    Friend WithEvents btbcommander As Button
    Friend WithEvents btbannuler As Button

End Class
