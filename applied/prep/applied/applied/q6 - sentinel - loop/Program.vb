Sub Main()
        Dim name As String = ""
        Console.WriteLine("Enter names. Type 'stop' to end.")
        Do Until name = "stop"
            Console.Write("Enter name: ")
            name = Console.ReadLine()
        Loop
        Console.WriteLine("Loop ended because user typed 'stop'.")
        Console.ReadLine()
    End Sub