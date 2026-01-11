Public Class Form1
    <System.Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function GetAsyncKeyState(vKey As Keys) As Short
    End Function
    ' Car physics
    Dim carX As Integer = 300
    Dim carY As Integer = 300
    Dim carAngle As Double = 0  ' Car direction in degrees (0 = up)
    Dim carSpeed As Double = 0
    Dim maxSpeed As Double = 8
    Dim acceleration As Double = 0.5
    Dim friction As Double = 0.95
    Dim turnSpeed As Double = 5
    Dim obstacles As New List(Of Rectangle)
    Dim obstacleColors As New List(Of Color)

    ' Car size
    Dim carWidth As Integer = 30
    Dim carHeight As Integer = 20

    ' World scrolling
    Dim worldX As Double = 0
    Dim worldY As Double = 0
    Dim isAlive As Boolean = True
    Dim score As Integer = 0

    Dim random As New Random()
    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Up, Keys.W
                carSpeed = Math.Min(carSpeed + acceleration, maxSpeed)
            Case Keys.Down, Keys.S
                carSpeed = Math.Max(carSpeed - acceleration, -maxSpeed / 2)
            Case Keys.Left, Keys.A
                If carSpeed <> 0 Then carAngle -= turnSpeed
            Case Keys.Right, Keys.D
                If carSpeed <> 0 Then carAngle += turnSpeed
        End Select



    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        carX = Game_Canvas.Width \ 2
        carY = Game_Canvas.Height \ 2
        Gametimer.Enabled = True
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Gametimer.Tick

        ' Smoother turning - can turn at any speed, faster turning
        If GetAsyncKeyState(Keys.Left) Or GetAsyncKeyState(Keys.A) Then
            carAngle -= turnSpeed * Math.Max(0.3, Math.Abs(carSpeed) / maxSpeed) ' Turn faster at higher speeds
        End If
        If GetAsyncKeyState(Keys.Right) Or GetAsyncKeyState(Keys.D) Then
            carAngle += turnSpeed * Math.Max(0.3, Math.Abs(carSpeed) / maxSpeed)
        End If

        ' Better acceleration/deceleration
        If GetAsyncKeyState(Keys.Up) Or GetAsyncKeyState(Keys.W) Then
            carSpeed = Math.Min(carSpeed + acceleration, maxSpeed)
        ElseIf GetAsyncKeyState(Keys.Down) Or GetAsyncKeyState(Keys.S) Then
            carSpeed = Math.Max(carSpeed - acceleration * 1.5, -maxSpeed / 2)
        Else
            ' Less friction when coasting - maintain momentum
            carSpeed *= 0.98
        End If

        ' Move the world
        Dim radians As Double = carAngle * Math.PI / 180
        worldX -= Math.Sin(radians) * carSpeed
        worldY += Math.Cos(radians) * carSpeed
        ' Spawn obstacles randomly around the world
        If random.Next(100) < 3 Then ' 3% chance each frame
            Dim obsX As Integer = CInt(worldX + random.Next(-500, 500))
            Dim obsY As Integer = CInt(worldY + random.Next(-500, 500))
            obstacles.Add(New Rectangle(obsX, obsY, 40, 40))
            If isAlive Then
                Dim carRect As New Rectangle(CInt(worldX - carWidth \ 2), CInt(worldY - carHeight \ 2), carWidth, carHeight)

                For i = 0 To obstacles.Count - 1
                    If carRect.IntersectsWith(obstacles(i)) Then
                        ' Collision! Stop the car
                        isAlive = False
                        carSpeed = 0
                        Exit For
                    End If
                Next

                ' Increase score over time
                score += 1
            End If

            ' Only move if alive
            If isAlive Then

                worldX -= Math.Sin(radians) * carSpeed
                worldY += Math.Cos(radians) * carSpeed
            End If
            ' Random obstacle colors
            Dim colors() As Color = {Color.Brown, Color.Green, Color.Gray, Color.Orange}
            obstacleColors.Add(colors(random.Next(colors.Length)))
        End If

        ' Remove far away obstacles (performance)
        For i = obstacles.Count - 1 To 0 Step -1
            Dim obs = obstacles(i)
            Dim distX = Math.Abs(obs.X - worldX)
            Dim distY = Math.Abs(obs.Y - worldY)
            If distX > 1000 Or distY > 1000 Then
                obstacles.RemoveAt(i)
                obstacleColors.RemoveAt(i)
            End If
        Next
        Game_Canvas.Invalidate()
    End Sub

    Private Sub Game_Canvas_Paint(sender As Object, e As PaintEventArgs) Handles Game_Canvas.Paint
        Dim g As Graphics = e.Graphics

        ' Draw road background
        g.FillRectangle(Brushes.DarkGray, 0, 0, Game_Canvas.Width, Game_Canvas.Height)

        ' Draw scrolling road lines
        Dim linePen As New Pen(Color.White, 3)
        For x = -100 To Game_Canvas.Width + 100 Step 100
            For y = -100 To Game_Canvas.Height + 100 Step 50
                Dim lineX As Integer = CInt(x + (worldX Mod 100))
                Dim lineY As Integer = CInt(y + (worldY Mod 50))
                If lineX >= 0 And lineX <= Game_Canvas.Width Then
                    g.DrawLine(linePen, lineX, lineY, lineX, lineY + 25)
                End If
            Next
        Next
        ' Draw obstacles
        For i = 0 To obstacles.Count - 1
            Dim obs = obstacles(i)
            Dim screenX As Integer = CInt(obs.X - worldX + Game_Canvas.Width \ 2)
            Dim screenY As Integer = CInt(obs.Y - worldY + Game_Canvas.Height \ 2)

            If screenX > -50 And screenX < Game_Canvas.Width + 50 And screenY > -50 And screenY < Game_Canvas.Height + 50 Then
                Dim obsBrush As New SolidBrush(obstacleColors(i))
                g.FillRectangle(obsBrush, screenX, screenY, obs.Width, obs.Height)
                obsBrush.Dispose()
            End If
        Next
        ' Draw the car (rotated)
        g.TranslateTransform(carX, carY)
        g.RotateTransform(CSng(carAngle))

        Dim carBrush As New SolidBrush(Color.Red)
        g.FillRectangle(carBrush, -carWidth \ 2, -carHeight \ 2, carWidth, carHeight)
        ' Draw score
        Dim scoreFont As New Font("Arial", 16, FontStyle.Bold)
        g.DrawString("Score: " & score, scoreFont, Brushes.White, 10, 10)

        ' Draw game over
        If Not isAlive Then
            Dim gameOverFont As New Font("Arial", 24, FontStyle.Bold)
            Dim gameOverText As String = "CRASHED! Press R to restart"
            Dim textSize = g.MeasureString(gameOverText, gameOverFont)
            g.DrawString(gameOverText, gameOverFont, Brushes.Red,
                (Game_Canvas.Width - textSize.Width) / 2,
                (Game_Canvas.Height - textSize.Height) / 2)
            gameOverFont.Dispose()
        End If

        scoreFont.Dispose()
        ' Reset transforms
        g.ResetTransform()
        linePen.Dispose()
        carBrush.Dispose()
    End Sub


End Class
