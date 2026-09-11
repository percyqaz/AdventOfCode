data = open("input.txt").read().strip()

output = 0
length = len(data)

for i in range(length):
    d1 = data[i]
    d2 = data[(i + length // 2) % length]
    if d1 == d2:
        output += int(d1)

print(output)
