lines = open("input.txt").read().split("\n")

output = 0

def find_multiple(numbers):
    for i in range(len(numbers)):
        for j in range(i + 1, len(numbers)):
            if numbers[i] % numbers[j] == 0 or numbers[j] % numbers[i] == 0:
                return numbers[i] // numbers[j] + numbers[j] // numbers[i]

for line in lines:
    numbers = [int(n) for n in line.strip().split()]
    output += find_multiple(numbers)

print(output)
