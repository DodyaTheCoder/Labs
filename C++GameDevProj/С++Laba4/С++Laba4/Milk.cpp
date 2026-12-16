#include "Milk.h"
#include"Settings.h"

int Milk::GetCount() {
	return count;
}

int Milk::GetValue() {
	return amount;
}

Milk::Milk() {
	cost = Settings::milkcost;
	name = "молоко";
}
