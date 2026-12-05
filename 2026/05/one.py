def parse_button(button):
    button = button[1:-1]

    if button == "oct":
        return lambda x: oct(int(x))[2:]
    elif button == "bksp":
        return lambda x: str(int(x) // 10)
    elif button[0] == "*":
        mult = int(button[1])
        return lambda x: str(int(x) * mult)
    elif button[0] == "/":
        div = int(button[1])
        return lambda x: str(int(x) // div)
    elif "->" in button:
        pre, post = button.split("->")
        return lambda x: x.replace(pre, post)
    else:
        digit = int(button[0])
        return lambda x: str(int(x) * 10 + digit)

buttons = [ parse_button(b) for b in open("input.txt").read().strip().split() ]
seen = set()

for a in buttons:
    for b in buttons:
        for c in buttons:
            seen.add(int(c(b(a("0")))))

print(sum(seen))
