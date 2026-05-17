Sub Main()
        Dim grade As String = "B"
        Select Case grade
            Case "A+", "A", "A-"
                Console.WriteLine("Excellent")
            Case "B"
                Console.WriteLine("Good")
            Case "C"
                Console.WriteLine("Fair")
            Case Else
                Console.WriteLine("Invalid")
        End Select
        Console.ReadLine()
    End Sub    
    End Sub
    
    
