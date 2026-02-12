<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmEmprunteurs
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        txtMatricule = New TextBox()
        txtnom = New TextBox()
        txtPrenom = New TextBox()
        txtSexe = New TextBox()
        txtAddresse = New TextBox()
        txtTelephone = New TextBox()
        btnAjouter = New Button()
        btnModifier = New Button()
        btnSupprimer = New Button()
        btnQuitter = New Button()
        dgvEmprunteurs = New DataGridView()
        RadioButton1 = New RadioButton()
        lblFact = New Label()
        txtDateNaiss1 = New DateTimePicker()
        CType(dgvEmprunteurs, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(19, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(71, 20)
        Label1.TabIndex = 0
        Label1.Text = "Matricule"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(19, 43)
        Label2.Name = "Label2"
        Label2.Size = New Size(42, 20)
        Label2.TabIndex = 1
        Label2.Text = "Nom"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(19, 77)
        Label3.Name = "Label3"
        Label3.Size = New Size(60, 20)
        Label3.TabIndex = 2
        Label3.Text = "Prénom"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(19, 113)
        Label4.Name = "Label4"
        Label4.Size = New Size(40, 20)
        Label4.TabIndex = 3
        Label4.Text = "Sexe"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(19, 151)
        Label5.Name = "Label5"
        Label5.Size = New Size(108, 20)
        Label5.TabIndex = 4
        Label5.Text = "Date naissance"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(19, 187)
        Label6.Name = "Label6"
        Label6.Size = New Size(70, 20)
        Label6.TabIndex = 5
        Label6.Text = "Addresse"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(19, 223)
        Label7.Name = "Label7"
        Label7.Size = New Size(78, 20)
        Label7.TabIndex = 6
        Label7.Text = "Téléphone"
        ' 
        ' txtMatricule
        ' 
        txtMatricule.Location = New Point(138, 12)
        txtMatricule.Name = "txtMatricule"
        txtMatricule.Size = New Size(345, 27)
        txtMatricule.TabIndex = 7
        ' 
        ' txtnom
        ' 
        txtnom.Location = New Point(138, 45)
        txtnom.Name = "txtnom"
        txtnom.Size = New Size(345, 27)
        txtnom.TabIndex = 8
        ' 
        ' txtPrenom
        ' 
        txtPrenom.Location = New Point(138, 78)
        txtPrenom.Name = "txtPrenom"
        txtPrenom.Size = New Size(345, 27)
        txtPrenom.TabIndex = 9
        ' 
        ' txtSexe
        ' 
        txtSexe.Location = New Point(138, 113)
        txtSexe.Name = "txtSexe"
        txtSexe.Size = New Size(345, 27)
        txtSexe.TabIndex = 10
        ' 
        ' txtAddresse
        ' 
        txtAddresse.Location = New Point(138, 187)
        txtAddresse.Name = "txtAddresse"
        txtAddresse.Size = New Size(345, 27)
        txtAddresse.TabIndex = 12
        ' 
        ' txtTelephone
        ' 
        txtTelephone.Location = New Point(138, 223)
        txtTelephone.Name = "txtTelephone"
        txtTelephone.Size = New Size(345, 27)
        txtTelephone.TabIndex = 13
        ' 
        ' btnAjouter
        ' 
        btnAjouter.Location = New Point(540, 20)
        btnAjouter.Name = "btnAjouter"
        btnAjouter.Size = New Size(94, 29)
        btnAjouter.TabIndex = 14
        btnAjouter.Text = "Ajouter"
        btnAjouter.UseVisualStyleBackColor = True
        ' 
        ' btnModifier
        ' 
        btnModifier.Location = New Point(540, 68)
        btnModifier.Name = "btnModifier"
        btnModifier.Size = New Size(94, 29)
        btnModifier.TabIndex = 15
        btnModifier.Text = "Modifier"
        btnModifier.UseVisualStyleBackColor = True
        ' 
        ' btnSupprimer
        ' 
        btnSupprimer.Location = New Point(540, 109)
        btnSupprimer.Name = "btnSupprimer"
        btnSupprimer.Size = New Size(94, 29)
        btnSupprimer.TabIndex = 16
        btnSupprimer.Text = "Supprimer"
        btnSupprimer.UseVisualStyleBackColor = True
        ' 
        ' btnQuitter
        ' 
        btnQuitter.Location = New Point(540, 151)
        btnQuitter.Name = "btnQuitter"
        btnQuitter.Size = New Size(94, 29)
        btnQuitter.TabIndex = 17
        btnQuitter.Text = "Factorielle"
        btnQuitter.UseVisualStyleBackColor = True
        ' 
        ' dgvEmprunteurs
        ' 
        dgvEmprunteurs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvEmprunteurs.Location = New Point(12, 316)
        dgvEmprunteurs.Name = "dgvEmprunteurs"
        dgvEmprunteurs.RowHeadersWidth = 51
        dgvEmprunteurs.Size = New Size(983, 158)
        dgvEmprunteurs.TabIndex = 18
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(809, 86)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(121, 24)
        RadioButton1.TabIndex = 20
        RadioButton1.TabStop = True
        RadioButton1.Text = "RadioButton1"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' lblFact
        ' 
        lblFact.AutoSize = True
        lblFact.Location = New Point(776, 204)
        lblFact.Name = "lblFact"
        lblFact.Size = New Size(53, 20)
        lblFact.TabIndex = 21
        lblFact.Text = "Label8"
        ' 
        ' txtDateNaiss1
        ' 
        txtDateNaiss1.CustomFormat = ""
        txtDateNaiss1.Location = New Point(138, 150)
        txtDateNaiss1.Name = "txtDateNaiss1"
        txtDateNaiss1.Size = New Size(345, 27)
        txtDateNaiss1.TabIndex = 22
        txtDateNaiss1.Visible = False
        ' 
        ' frmEmprunteurs
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1007, 477)
        Controls.Add(txtDateNaiss1)
        Controls.Add(lblFact)
        Controls.Add(RadioButton1)
        Controls.Add(dgvEmprunteurs)
        Controls.Add(btnQuitter)
        Controls.Add(btnSupprimer)
        Controls.Add(btnModifier)
        Controls.Add(btnAjouter)
        Controls.Add(txtTelephone)
        Controls.Add(txtAddresse)
        Controls.Add(txtSexe)
        Controls.Add(txtPrenom)
        Controls.Add(txtnom)
        Controls.Add(txtMatricule)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmEmprunteurs"
        Text = "Emprunteurs"
        CType(dgvEmprunteurs, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtMatricule As TextBox
    Friend WithEvents txtnom As TextBox
    Friend WithEvents txtPrenom As TextBox
    Friend WithEvents txtSexe As TextBox
    Friend WithEvents txtAddresse As TextBox
    Friend WithEvents txtTelephone As TextBox
    Friend WithEvents btnAjouter As Button
    Friend WithEvents btnModifier As Button
    Friend WithEvents btnSupprimer As Button
    Friend WithEvents btnQuitter As Button
    Friend WithEvents dgvEmprunteurs As DataGridView
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents lblFact As Label
    Friend WithEvents txtDateNaiss1 As DateTimePicker

End Class
