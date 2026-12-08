# put in your own puzzle data
seed = "12"
length = 100
start = 1
i = 0
while len(seed) < start + length: seed = seed + seed[i:1+2*i:][::-1]; i += 1
print(seed[start-1:start+length-1:])