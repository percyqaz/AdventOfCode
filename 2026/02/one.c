#include <stdio.h>

int block = 0;
int color = 0;
	
void move(int i)
{
	if (i <= color)
	{
		block++;
	}
	color = i;
}

int main(void)
{
	char ch;
	while((ch = getchar()) != EOF && ch != '\n' && ch != '\0')
	{
		switch (ch)
		{
			case 'r':
				move(0);
				break;
			case 'o':
				move(1);
				break;
			case 'y':
				move(2);
				break;
			case 'g':
				move(3);
				break;
			case 'b':
				move(4);
				break;
			case 'v':
				move(5);
				break;
		}
	}
	
	int result = 6 * block + color;
	printf("%d\n", result);
	
	return 0;
}