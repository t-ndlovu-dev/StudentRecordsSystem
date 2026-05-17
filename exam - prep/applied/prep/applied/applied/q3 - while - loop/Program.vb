Sub Main()
        ' Corrected loop that prints 1 to 5
        Dim count As Integer = 1
        While count <= 5
            Console.WriteLine(count)
            count += 1
        End While

        Console.WriteLine("--- Odd numbers 1-9 ---")

        ' Modified to print odd numbers 1-9
        Dim odd As Integer = 1
        While odd <= 9
            Console.WriteLine(odd)
            odd += 2
        End While

        Console.ReadLine()
    End Sub