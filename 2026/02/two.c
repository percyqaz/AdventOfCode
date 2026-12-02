#include <stdio.h>

int main(void)
{
	int colors[6] = {0};
	char* colors_string = "roygbv";
	
	char ch;
	while((ch = getchar()) != EOF && ch != '\n' && ch != '\0')
	{
		switch (ch)
		{
			case 'r':
				colors[0]++;
				break;
			case 'o':
				colors[1]++;
				break;
			case 'y':
				colors[2]++;
				break;
			case 'g':
				colors[3]++;
				break;
			case 'b':
				colors[4]++;
				break;
			case 'v':
				colors[5]++;
				break;
		}
	}
	
	int index = 6;
	
	while (index > 0) 
	{
		while (colors[index % 6] > 0)
		{
			colors[index % 6]--;
			putchar(colors_string[index % 6]);
		}
		
		index--;
	}
	
	putchar('\n');
	
	return 0;
}