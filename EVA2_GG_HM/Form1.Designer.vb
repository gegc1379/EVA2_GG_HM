<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtRUT = New TextBox()
        txtNombre = New TextBox()
        txtApellido = New TextBox()
        cboComuna = New ComboBox()
        rbtnMasculino = New RadioButton()
        rbtnFemenino = New RadioButton()
        rbtnNoEspecifica = New RadioButton()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        txtCiudad = New TextBox()
        txtObservacion = New TextBox()
        Button1 = New Button()
        Button2 = New Button()
        Label7 = New Label()
        Button3 = New Button()
        Button4 = New Button()
        Button5 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(40, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(28, 15)
        Label1.TabIndex = 0
        Label1.Text = "Rut:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(40, 67)
        Label2.Name = "Label2"
        Label2.Size = New Size(59, 15)
        Label2.TabIndex = 1
        Label2.Text = "Nombres:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(40, 107)
        Label3.Name = "Label3"
        Label3.Size = New Size(59, 15)
        Label3.TabIndex = 2
        Label3.Text = "Apellidos:"
        ' 
        ' txtRUT
        ' 
        txtRUT.Location = New Point(147, 22)
        txtRUT.Name = "txtRUT"
        txtRUT.Size = New Size(140, 23)
        txtRUT.TabIndex = 3
        ' 
        ' txtNombre
        ' 
        txtNombre.Location = New Point(147, 64)
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(209, 23)
        txtNombre.TabIndex = 4
        ' 
        ' txtApellido
        ' 
        txtApellido.Location = New Point(147, 99)
        txtApellido.Name = "txtApellido"
        txtApellido.Size = New Size(209, 23)
        txtApellido.TabIndex = 5
        ' 
        ' cboComuna
        ' 
        cboComuna.FormattingEnabled = True
        cboComuna.Location = New Point(147, 181)
        cboComuna.Name = "cboComuna"
        cboComuna.Size = New Size(209, 23)
        cboComuna.TabIndex = 6
        ' 
        ' rbtnMasculino
        ' 
        rbtnMasculino.AutoSize = True
        rbtnMasculino.Location = New Point(98, 151)
        rbtnMasculino.Name = "rbtnMasculino"
        rbtnMasculino.Size = New Size(80, 19)
        rbtnMasculino.TabIndex = 7
        rbtnMasculino.TabStop = True
        rbtnMasculino.Text = "Masculino"
        rbtnMasculino.UseVisualStyleBackColor = True
        ' 
        ' rbtnFemenino
        ' 
        rbtnFemenino.AutoSize = True
        rbtnFemenino.Location = New Point(201, 151)
        rbtnFemenino.Name = "rbtnFemenino"
        rbtnFemenino.Size = New Size(78, 19)
        rbtnFemenino.TabIndex = 8
        rbtnFemenino.TabStop = True
        rbtnFemenino.Text = "Femenino"
        rbtnFemenino.UseVisualStyleBackColor = True
        ' 
        ' rbtnNoEspecifica
        ' 
        rbtnNoEspecifica.AutoSize = True
        rbtnNoEspecifica.Location = New Point(304, 151)
        rbtnNoEspecifica.Name = "rbtnNoEspecifica"
        rbtnNoEspecifica.Size = New Size(96, 19)
        rbtnNoEspecifica.TabIndex = 9
        rbtnNoEspecifica.TabStop = True
        rbtnNoEspecifica.Text = "No especifica"
        rbtnNoEspecifica.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(40, 229)
        Label4.Name = "Label4"
        Label4.Size = New Size(48, 15)
        Label4.TabIndex = 10
        Label4.Text = "Ciudad:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(40, 269)
        Label5.Name = "Label5"
        Label5.Size = New Size(76, 15)
        Label5.TabIndex = 11
        Label5.Text = "Observación:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(40, 189)
        Label6.Name = "Label6"
        Label6.Size = New Size(56, 15)
        Label6.TabIndex = 12
        Label6.Text = "Comuna:"
        ' 
        ' txtCiudad
        ' 
        txtCiudad.Location = New Point(147, 221)
        txtCiudad.Name = "txtCiudad"
        txtCiudad.Size = New Size(209, 23)
        txtCiudad.TabIndex = 13
        ' 
        ' txtObservacion
        ' 
        txtObservacion.Location = New Point(147, 266)
        txtObservacion.Name = "txtObservacion"
        txtObservacion.Size = New Size(209, 23)
        txtObservacion.TabIndex = 14
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(98, 365)
        Button1.Name = "Button1"
        Button1.Size = New Size(98, 22)
        Button1.TabIndex = 15
        Button1.Text = "Guardar MySql"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(293, 22)
        Button2.Name = "Button2"
        Button2.Size = New Size(63, 23)
        Button2.TabIndex = 16
        Button2.Text = "Buscar"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(147, 4)
        Label7.Name = "Label7"
        Label7.Size = New Size(113, 15)
        Label7.TabIndex = 17
        Label7.Text = "Ejemplo: 123456789 "
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(98, 320)
        Button3.Name = "Button3"
        Button3.Size = New Size(98, 23)
        Button3.TabIndex = 18
        Button3.Text = "Actualizar"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(293, 320)
        Button4.Name = "Button4"
        Button4.Size = New Size(86, 23)
        Button4.TabIndex = 19
        Button4.Text = "Eliminar"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.Location = New Point(293, 365)
        Button5.Name = "Button5"
        Button5.Size = New Size(86, 23)
        Button5.TabIndex = 20
        Button5.Text = "Ver Datos BD"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(439, 421)
        Controls.Add(Button5)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Label7)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(txtObservacion)
        Controls.Add(txtCiudad)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(rbtnNoEspecifica)
        Controls.Add(rbtnFemenino)
        Controls.Add(rbtnMasculino)
        Controls.Add(cboComuna)
        Controls.Add(txtApellido)
        Controls.Add(txtNombre)
        Controls.Add(txtRUT)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtRUT As TextBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtApellido As TextBox
    Friend WithEvents cboComuna As ComboBox
    Friend WithEvents rbtnMasculino As RadioButton
    Friend WithEvents rbtnFemenino As RadioButton
    Friend WithEvents rbtnNoEspecifica As RadioButton
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtCiudad As TextBox
    Friend WithEvents txtObservacion As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button

End Class
