# put in your own puzzle data
seed = "12345"
start = 100
length = 1

N = len(seed)
S = lambda i: i and N+i*(i-1)//2
B = lambda x: 0 if x<N else 1+int(((1+8*(x-N))**.5-1)/2)
D = lambda x: D(2*b-2-x+S(b)) if (b:=B(x)) else seed[x]
        
print("".join(map(D, range((start:=start-1), start+length))))
print("".join(map(D, range((start:=start+10**14), start+length))))