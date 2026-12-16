#include<iostream>
#include<vector>
#include"Productor.h"
#include"Resource.h"
#include"Farm.h"

int main()
{
	Farm farm = Farm(Market(), Storage());

	while (true) {
		farm.DoCycle();
	}
}