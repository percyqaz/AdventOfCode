lines = open("input.txt").read().split("\n")

output = 0

for line in lines:
    numbers = [int(n) for n in line.strip().split()]
    output += max(numbers) - min(numbers)

print(output)
