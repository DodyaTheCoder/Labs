#include<iostream>
#include<vector>
#include<windows.h>
#include"Productor.h"
#include"Resource.h"
#include"Farm.h"

int main()
{
	SetConsoleCP(CP_UTF8);
	SetConsoleOutputCP(CP_UTF8);
	std::cout << "\033[?25l";

	Farm farm = Farm();

	while (farm.gamin) {
		farm.DoCycle();
	}
}