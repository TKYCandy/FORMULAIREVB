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
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.dgvEtudiants = New System.Windows.Forms.DataGridView()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnSupprimer = New System.Windows.Forms.Button()
        Me.btnModifier = New System.Windows.Forms.Button()
        Me.btnEnregistrer = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.SEXE = New System.Windows.Forms.Label()
        Me.cbSexe = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.txtAge = New System.Windows.Forms.TextBox()
        Me.AGE = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.txtClasse = New System.Windows.Forms.TextBox()
        Me.CLASSE = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtFiliere = New System.Windows.Forms.TextBox()
        Me.FILIERE = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtNom = New System.Windows.Forms.TextBox()
        Me.NOM = New System.Windows.Forms.Label()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.Label2 = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvEtudiants, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.ENG2.My.Resources.Resources._5eaa7585c549f3e5b2c2de3c3601ea59
        Me.PictureBox1.Location = New System.Drawing.Point(-19, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1569, 622)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'dgvEtudiants
        '
        Me.dgvEtudiants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvEtudiants.Location = New System.Drawing.Point(702, 140)
        Me.dgvEtudiants.Name = "dgvEtudiants"
        Me.dgvEtudiants.RowTemplate.Height = 28
        Me.dgvEtudiants.Size = New System.Drawing.Size(806, 384)
        Me.dgvEtudiants.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.dgvEtudiants)
        Me.Panel1.Controls.Add(Me.btnSupprimer)
        Me.Panel1.Controls.Add(Me.btnModifier)
        Me.Panel1.Controls.Add(Me.btnEnregistrer)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Panel6)
        Me.Panel1.Controls.Add(Me.Panel5)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.FlowLayoutPanel1)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(-5, -2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1551, 625)
        Me.Panel1.TabIndex = 1
        '
        'btnSupprimer
        '
        Me.btnSupprimer.BackColor = System.Drawing.Color.Red
        Me.btnSupprimer.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSupprimer.Location = New System.Drawing.Point(357, 495)
        Me.btnSupprimer.Name = "btnSupprimer"
        Me.btnSupprimer.Size = New System.Drawing.Size(102, 37)
        Me.btnSupprimer.TabIndex = 12
        Me.btnSupprimer.Text = "🗑DELETE"
        Me.btnSupprimer.UseVisualStyleBackColor = False
        '
        'btnModifier
        '
        Me.btnModifier.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnModifier.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnModifier.Location = New System.Drawing.Point(199, 495)
        Me.btnModifier.Name = "btnModifier"
        Me.btnModifier.Size = New System.Drawing.Size(102, 37)
        Me.btnModifier.TabIndex = 11
        Me.btnModifier.Text = "✏EDIT"
        Me.btnModifier.UseVisualStyleBackColor = False
        '
        'btnEnregistrer
        '
        Me.btnEnregistrer.BackColor = System.Drawing.Color.LimeGreen
        Me.btnEnregistrer.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEnregistrer.Location = New System.Drawing.Point(21, 495)
        Me.btnEnregistrer.Name = "btnEnregistrer"
        Me.btnEnregistrer.Size = New System.Drawing.Size(102, 37)
        Me.btnEnregistrer.TabIndex = 10
        Me.btnEnregistrer.Text = "💾SAVE"
        Me.btnEnregistrer.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.Label1.Location = New System.Drawing.Point(119, 48)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(256, 28)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "STUDENT REGISTRATION:"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.SEXE)
        Me.Panel6.Controls.Add(Me.cbSexe)
        Me.Panel6.Controls.Add(Me.Label6)
        Me.Panel6.Location = New System.Drawing.Point(21, 391)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(438, 62)
        Me.Panel6.TabIndex = 3
        '
        'SEXE
        '
        Me.SEXE.AutoSize = True
        Me.SEXE.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SEXE.Location = New System.Drawing.Point(18, 14)
        Me.SEXE.Name = "SEXE"
        Me.SEXE.Size = New System.Drawing.Size(73, 21)
        Me.SEXE.TabIndex = 8
        Me.SEXE.Text = "GENDER:"
        '
        'cbSexe
        '
        Me.cbSexe.FormattingEnabled = True
        Me.cbSexe.Location = New System.Drawing.Point(103, 14)
        Me.cbSexe.Name = "cbSexe"
        Me.cbSexe.Size = New System.Drawing.Size(318, 28)
        Me.cbSexe.TabIndex = 13
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(18, 22)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(0, 20)
        Me.Label6.TabIndex = 8
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.txtAge)
        Me.Panel5.Controls.Add(Me.AGE)
        Me.Panel5.Location = New System.Drawing.Point(21, 323)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(438, 62)
        Me.Panel5.TabIndex = 3
        '
        'txtAge
        '
        Me.txtAge.Location = New System.Drawing.Point(81, 17)
        Me.txtAge.Name = "txtAge"
        Me.txtAge.Size = New System.Drawing.Size(340, 26)
        Me.txtAge.TabIndex = 7
        '
        'AGE
        '
        Me.AGE.AutoSize = True
        Me.AGE.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AGE.Location = New System.Drawing.Point(18, 19)
        Me.AGE.Name = "AGE"
        Me.AGE.Size = New System.Drawing.Size(42, 21)
        Me.AGE.TabIndex = 7
        Me.AGE.Text = "AGE:"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.txtClasse)
        Me.Panel3.Controls.Add(Me.CLASSE)
        Me.Panel3.Location = New System.Drawing.Point(21, 187)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(438, 62)
        Me.Panel3.TabIndex = 3
        '
        'txtClasse
        '
        Me.txtClasse.Location = New System.Drawing.Point(81, 23)
        Me.txtClasse.Name = "txtClasse"
        Me.txtClasse.Size = New System.Drawing.Size(340, 26)
        Me.txtClasse.TabIndex = 5
        '
        'CLASSE
        '
        Me.CLASSE.AutoSize = True
        Me.CLASSE.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CLASSE.Location = New System.Drawing.Point(18, 23)
        Me.CLASSE.Name = "CLASSE"
        Me.CLASSE.Size = New System.Drawing.Size(59, 21)
        Me.CLASSE.TabIndex = 5
        Me.CLASSE.Text = "CLASS:"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.txtFiliere)
        Me.Panel4.Controls.Add(Me.FILIERE)
        Me.Panel4.Location = New System.Drawing.Point(21, 255)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(438, 62)
        Me.Panel4.TabIndex = 3
        '
        'txtFiliere
        '
        Me.txtFiliere.Location = New System.Drawing.Point(103, 21)
        Me.txtFiliere.Name = "txtFiliere"
        Me.txtFiliere.Size = New System.Drawing.Size(318, 26)
        Me.txtFiliere.TabIndex = 6
        '
        'FILIERE
        '
        Me.FILIERE.AutoSize = True
        Me.FILIERE.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FILIERE.Location = New System.Drawing.Point(18, 26)
        Me.FILIERE.Name = "FILIERE"
        Me.FILIERE.Size = New System.Drawing.Size(69, 21)
        Me.FILIERE.TabIndex = 6
        Me.FILIERE.Text = "SECTOR:"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.txtNom)
        Me.Panel2.Controls.Add(Me.NOM)
        Me.Panel2.Location = New System.Drawing.Point(21, 119)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(438, 62)
        Me.Panel2.TabIndex = 2
        '
        'txtNom
        '
        Me.txtNom.Location = New System.Drawing.Point(81, 21)
        Me.txtNom.Name = "txtNom"
        Me.txtNom.Size = New System.Drawing.Size(340, 26)
        Me.txtNom.TabIndex = 2
        '
        'NOM
        '
        Me.NOM.AutoSize = True
        Me.NOM.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NOM.Location = New System.Drawing.Point(18, 21)
        Me.NOM.Name = "NOM"
        Me.NOM.Size = New System.Drawing.Size(57, 21)
        Me.NOM.TabIndex = 4
        Me.NOM.Text = "NAME:"
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(-19, 14)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(521, 562)
        Me.FlowLayoutPanel1.TabIndex = 5
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.Label2.Location = New System.Drawing.Point(956, 78)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(256, 28)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "STUDENT REGISTRATION:"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1546, 618)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvEtudiants, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents dgvEtudiants As DataGridView
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSupprimer As Button
    Friend WithEvents btnModifier As Button
    Friend WithEvents btnEnregistrer As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel6 As Panel
    Friend WithEvents SEXE As Label
    Friend WithEvents cbSexe As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents txtAge As TextBox
    Friend WithEvents AGE As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents txtClasse As TextBox
    Friend WithEvents CLASSE As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents txtFiliere As TextBox
    Friend WithEvents FILIERE As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents txtNom As TextBox
    Friend WithEvents NOM As Label
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents Label2 As Label
End Class
