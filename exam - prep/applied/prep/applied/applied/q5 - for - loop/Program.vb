Sub Main()
        Console.WriteLine("Original output (step 3):")
        For i As Integer = 1 To 10 Step 3
            Console.WriteLine(i)
        Next
        ' Output: 1, 4, 7, 10

        Console.WriteLine("--- Even numbers 1-10 ---")
        For j As Integer = 2 To 10 Step 2
            Console.WriteLine(j)
        Next

        Console.ReadLine()
    End Sub