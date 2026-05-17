Sub Main()
        Console.WriteLine("Original output (step 2 from 1):")
        Dim x As Integer = 1
        Do Until x = 5
            Console.WriteLine(x)
            x += 2
        Loop
        ' Output: 1, 3

        Console.WriteLine("--- Modified to print 1-5 ---")
        Dim y As Integer = 1
        Do Until y > 5
            Console.WriteLine(y)
            y += 1
        Loop

        Console.ReadLine()
    End Sub