#include "Milk.h"
#include"Settings.h"


int Milk::GetValue() {
	return amount;
}

Milk::Milk() {
	cost = Settings::milkcost;
	name = "молоко";
}
