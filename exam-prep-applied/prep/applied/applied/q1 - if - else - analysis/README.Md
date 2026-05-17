# Q1 – IF/ELSE Analysis

## Original Error
- Syntax error: `If mark > = 50` contains a space in the operator.
- Missing `Then` keyword.


## Corrected Code
- Operator `>=` used without spaces; `Then` added.
- Extended to include "Distinction" for marks ≥ 80.

## Behavior when mark = 45
- 45 >= 80 → False
- 45 >= 50 → False
- Executes Else block → prints "Fail".  - Executes Else block → prints "Fail".
- Executes Else block → prints "Fail".


## Modification
Added `ElseIf mark >= 80` branch to print "Distinction" for high marks, demonstrating multi‑branch conditional logic.