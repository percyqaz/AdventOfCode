data = open("input.txt").read().strip()

output = 0

for i in range(len(data)):
    d1 = data[i]
    d2 = data[i - 1]
    if d1 == d2:
        output += int(d1)

print(output)
