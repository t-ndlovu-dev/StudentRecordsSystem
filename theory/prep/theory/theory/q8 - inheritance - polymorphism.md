# Question 8 – Inheritance & Polymorphism (5 marks)

## a) Explain method overriding with an example.
Overriding lets a child class provide a different implementation of a parent method. The parent marks it Overridable; the child uses Overrides.

```vb.net
Public Class Animal
    Public Overridable Sub Speak()
        Console.WriteLine("Animal sound")
    End Sub
End Class

Public Class Dog
    Inherits Animal
    Public Overrides Sub Speak()
        Console.WriteLine("Bark")
    End Sub
End Class


## b) Differentiate overloading vs overriding.
- Overloading: Same method name, different parameters within the same class.
- Overriding: Child class changes the behaviour of a parent method.


## c) Why is polymorphism important?
Polymorphism allows different objects to respond to the same method name in their own way, making code flexible and reusable. 