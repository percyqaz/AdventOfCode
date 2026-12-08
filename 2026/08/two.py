# Enter your puzzle data here
seed = "12345"
start = 100
length = 1

N = len(seed)
# Given a block number, what index does it start at
# (0 is the original seed, 1 is the block of length 1, 2 is the block of length 2
S = lambda i: i and N+i*(i-1)//2
# Given an index, what block does it fall under
# e.g. [0..N) are in block 0, [N] is in block 1, [N+1, N+2] in block 2, [N + b-1th triangle number .. N + bth triangle number) are in block b
# Solves via quadratic formula
B = lambda x: 0 if x<N else 1+int(((1+8*(x-N))**.5-1)/2)
# The digit at a given index - Work out what block b this index is in, if this is block 0 read it off the seed
# If not, this digit will be the same as the digit at index b + some offset, work all that out and recurse
D = lambda x: D(2*b-2-x+S(b)) if (b:=B(x)) else seed[x]
        
# Part 1: Correct start by - 1 since python is 0-indexed but the question is 1-indexed
print("".join(map(D, range((start:=start-1), start+length))))
# Part 2: Add 100000000000000
print("".join(map(D, range((start:=start+10**14), start+length))))