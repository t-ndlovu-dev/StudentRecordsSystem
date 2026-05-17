# Q6 – Sentinel-Controlled Loop

## Logical Error
- The variable `name` was never updated – the program never read user input inside the loop, causing an infinite loop.


## Correction
- Added `name = Console.ReadLine()` inside the loop.

## How It Works
- User types names; when they type "stop", the condition `name = "stop"` becomes True and the loop exits.


## Summary
This demonstrates proper sentinel loop usage where the sentinel value ("stop") is checked immediately after reading input.  