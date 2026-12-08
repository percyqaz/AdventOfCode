from math import floor

# put in your own puzzle data
seed = "12345"
start = 60
length = 8

N = len(seed)
    
def block_start(i):
    return N + i * (i-1) // 2 if i else 0
    
def index_to_block(x):
    return 0 if x < N else 1 + floor(((1 + 8 * (x - N)) ** 0.5 - 1) / 2)
    
def digit_at(x):
    b = index_to_block(x)
    if b == 0:
        return seed[x]
    else:
        offset = x - block_start(b)
        return digit_at(2 * b - 2 - offset)
        
for x in range(start - 1, start - 1 + length): print(digit_at(x),end="")
print()

for x in range(start - 1 + 100000000000000, start - 1 + 100000000000000 + length): print(digit_at(x),end="")
print()